<#
.SYNOPSIS
  Verifica os asmdefs sob Assets/ contra tools/ci/assembly-matrix.json (ADR-007 secao 7).
.DESCRIPTION
  Sai com 1 se violar qualquer uma das 7 regras; 0 se limpo. Cada violacao e uma linha:
  "[regra N] <asmdef ou arquivo>: motivo". Compativel com PowerShell 5.1 e 7.
  1 referencia interna/externa fora da matriz (GUID: resolvido pelo .meta)
  2 runtime referenciando *.DevTools, *.Editor, *.Authoring de OUTRO modulo ou Realm.Tests.*
    (runtime -> X.Authoring do proprio modulo X e permitido, manifesto linha 468)
  3 asmdef Realm.* sem linha na matriz (tambem: asmdef duplicado ou sem "name")
  4 runtime com autoReferenced true (runtime = nao termina em .Editor/.DevTools, nao e Realm.Tests.*,
    nao e Editor-only; um asmdef *.Authoring e runtime para esta regra)
  5 nome em InternalsVisibleTo (.cs) sem asmdef correspondente
  6 modulo puro (matriz: pureModules) sem noEngineReferences, ou referenciando assembly com engine.
    "Tem engine" = sem noEngineReferences: true OU com referencia externa Unity*/UnityEngine*.
  7 .cs fora de qualquer asmdef sob Assets/
  Notas: asmdefs que nao se chamam Realm.* (de terceiros) nao exigem linha (regra 3) e suas
  referencias nao sao checadas (regra 1). Pastas terminadas em "~" ou iniciadas por "." sao
  ignoradas, como a Unity faz. pureModules sem asmdef correspondente geram WARN (nao falham).
#>
param(
  [string]$AssetsPath = (Join-Path $PSScriptRoot '..\..\realm-of-steel-and-sorcery\Assets'),
  [string]$MatrixPath = (Join-Path $PSScriptRoot 'assembly-matrix.json')
)
$ErrorActionPreference = 'Stop'
$violations = New-Object System.Collections.ArrayList
function Add-V([int]$n, [string]$who, [string]$msg) { [void]$violations.Add("[regra $n] ${who}: $msg") }

$assets = (Resolve-Path -LiteralPath $AssetsPath).Path.TrimEnd('\')
$matrix = Get-Content -LiteralPath $MatrixPath -Raw | ConvertFrom-Json
$pure = @($matrix.pureModules)

function Get-UnityFiles([string]$ext) {
  foreach ($f in @(Get-ChildItem -LiteralPath $assets -Recurse -File)) {
    if ($f.Extension -ne $ext) { continue }
    $rel = $f.FullName.Substring($assets.Length).TrimStart('\')
    $segs = @($rel.Split('\'))
    $skip = $false
    for ($i = 0; $i -lt $segs.Count - 1; $i++) { if ($segs[$i].EndsWith('~') -or $segs[$i].StartsWith('.')) { $skip = $true } }
    if (-not $skip) { $f }
  }
}

$asm = @{}; $byGuid = @{}; $dirOf = @{}; $asmDirs = @{}
foreach ($f in @(Get-UnityFiles '.asmdef')) {
  $rel = $f.FullName.Substring($assets.Length).TrimStart('\')
  $j = Get-Content -LiteralPath $f.FullName -Raw | ConvertFrom-Json
  $asmDirs[$f.DirectoryName.TrimEnd('\')] = $true   # a pasta tem asmdef, mesmo invalido: seus .cs nao sao regra 7
  if (-not $j.name) { Add-V 3 $rel 'asmdef sem "name"'; continue }
  if ($asm.ContainsKey($j.name)) { Add-V 3 $j.name "asmdef duplicado ($rel)"; continue }
  $asm[$j.name] = $j
  $dirOf[$j.name] = $f.DirectoryName
  $meta = $f.FullName + '.meta'
  if (Test-Path -LiteralPath $meta) {
    $m = Select-String -LiteralPath $meta -Pattern '^guid:\s*([0-9a-fA-F]+)' | Select-Object -First 1
    if ($m) { $byGuid[$m.Matches[0].Groups[1].Value] = $j.name }
  }
}

function Resolve-Ref([string]$ref) {
  if ($ref.StartsWith('GUID:')) { $g = $ref.Substring(5); if ($byGuid.ContainsKey($g)) { return $byGuid[$g] }; return $null }
  return $ref
}
# Tem engine: sem noEngineReferences true OU com referencia externa Unity*/UnityEngine*.
function Test-HasEngine([string]$name) {
  $a = $asm[$name]
  if ($a.noEngineReferences -ne $true) { return $true }
  foreach ($raw in @($a.references)) {
    $r = Resolve-Ref ([string]$raw)
    if ($r -and $r -like 'Unity*') { return $true }
  }
  return $false
}
function Test-IsRuntime([string]$name) {
  $a = $asm[$name]
  if ($name -match '\.(Editor|DevTools)$' -or $name -match '^Realm\.Tests\.') { return $false }
  $p = @($a.includePlatforms)
  if ($p.Count -eq 1 -and $p[0] -eq 'Editor') { return $false }
  return $true
}

foreach ($name in $asm.Keys) {
  $a = $asm[$name]
  $row = $null
  if ($matrix.assemblies.PSObject.Properties[$name]) { $row = $matrix.assemblies.PSObject.Properties[$name].Value }
  $runtime = Test-IsRuntime $name
  if ($name -like 'Realm.*' -and -not $row) { Add-V 3 $name 'asmdef Realm.* sem linha na matriz' }
  $allowInt = @(); $allowExt = @()
  if ($row) { $allowInt = @($row.internal); $allowExt = @($row.external) }

  foreach ($raw in @($a.references)) {
    $ref = Resolve-Ref ([string]$raw)
    if (-not $ref) { Add-V 1 $name "referencia $raw nao resolve para nenhum asmdef"; continue }
    if ($ref -like 'Realm.*') {
      if ($row -and ($allowInt -notcontains $ref)) { Add-V 1 $name "referencia interna $ref fora da matriz" }
    } else {
      if ($row -and ($allowExt -notcontains $ref)) { Add-V 1 $name "referencia externa $ref fora da matriz" }
    }
    if ($runtime) {
      $own = ($ref -eq "$name.Authoring")
      if ($ref -match '\.(DevTools|Editor)$' -or $ref -match '^Realm\.Tests\.' -or ($ref -match '\.Authoring$' -and -not $own)) {
        Add-V 2 $name "runtime referencia $ref"
      }
    }
    if ($pure -contains $name) {
      if ($ref -like 'Unity*') { Add-V 6 $name "modulo puro referencia externo com engine $ref" }
      elseif ($asm.ContainsKey($ref) -and (Test-HasEngine $ref)) { Add-V 6 $name "modulo puro referencia $ref, que tem engine" }
    }
  }
  if ($runtime -and $a.autoReferenced -eq $true) { Add-V 4 $name 'runtime com autoReferenced: true' }
  if (($pure -contains $name) -and $a.noEngineReferences -ne $true) { Add-V 6 $name 'modulo puro sem noEngineReferences: true' }
}
foreach ($p in $pure) { if (-not $asm.ContainsKey($p)) { Write-Host "WARN pureModules: $p sem asmdef correspondente (ainda nao criado?)" } }

foreach ($n in $asm.Keys) { $asmDirs[$dirOf[$n].TrimEnd('\')] = $n }
foreach ($cs in @(Get-UnityFiles '.cs')) {
  $d = $cs.DirectoryName.TrimEnd('\')
  $owner = $null
  while ($d.Length -ge $assets.Length) {
    if ($asmDirs.ContainsKey($d)) { $owner = $asmDirs[$d]; break }
    $parent = Split-Path -Parent $d
    if (-not $parent -or $parent -eq $d) { break }
    $d = $parent
  }
  $rel = $cs.FullName.Substring($assets.Length).TrimStart('\')
  if (-not $owner) { Add-V 7 $rel '.cs fora de qualquer asmdef (Assembly-CSharp)' }
  $txt = Get-Content -LiteralPath $cs.FullName -Raw
  foreach ($m in [regex]::Matches($txt, 'InternalsVisibleTo\s*\(\s*"([^"]+)"')) {
    $t = $m.Groups[1].Value.Split(',')[0].Trim()
    if (-not $asm.ContainsKey($t)) {
      $who = $owner; if (-not $who) { $who = $rel }
      Add-V 5 $who "InternalsVisibleTo(`"$t`") em $rel sem asmdef correspondente"
    }
  }
}

if ($violations.Count -gt 0) {
  $violations | Sort-Object | ForEach-Object { Write-Host $_ }
  Write-Host "Check-Assemblies: FALHOU ($($violations.Count) violacoes)"
  exit 1
}
Write-Host "Check-Assemblies: OK ($($asm.Count) asmdefs)"
exit 0
