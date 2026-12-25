<#
.SYNOPSIS
  Verifica os asmdefs sob Assets/ contra tools/ci/assembly-matrix.json (ADR-007 secao 7).
.DESCRIPTION
  Sai com 1 se violar qualquer uma das 7 regras; 0 se limpo. Cada violacao e uma linha:
  "[regra N] <asmdef ou arquivo>: motivo". Compativel com PowerShell 5.1 e 7.
  1 referencia interna/externa fora da matriz (GUID: resolvido pelo .meta)
  2 runtime referenciando *.DevTools, *.Editor, *.Authoring ou Realm.Tests.*
  3 asmdef Realm.* sem linha na matriz
  4 runtime com autoReferenced true
  5 nome em InternalsVisibleTo (.cs) sem asmdef correspondente
  6 modulo puro (matriz: pureModules) sem noEngineReferences, ou referenciando assembly com engine
  7 .cs fora de qualquer asmdef sob Assets/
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

# Carrega asmdefs
$asm = @{}      # nome -> objeto
$byGuid = @{}   # guid -> nome
$dirOf = @{}    # nome -> pasta
foreach ($f in @(Get-ChildItem -LiteralPath $assets -Recurse -Filter '*.asmdef' -File)) {
  $j = Get-Content -LiteralPath $f.FullName -Raw | ConvertFrom-Json
  $asm[$j.name] = $j
  $dirOf[$j.name] = $f.DirectoryName
  $meta = $f.FullName + '.meta'
  if (Test-Path -LiteralPath $meta) {
    $m = Select-String -LiteralPath $meta -Pattern '^guid:\s*([0-9a-fA-F]+)' | Select-Object -First 1
    if ($m) { $byGuid[$m.Matches[0].Groups[1].Value] = $j.name }
  }
}

function Test-HasEngine($name, $refsExt) {
  $a = $asm[$name]
  if ($a.noEngineReferences -ne $true) { return $true }
  return $false
}
function Test-IsRuntime($name) {
  $a = $asm[$name]
  if ($name -match '\.(Editor|DevTools|Authoring)$' -or $name -match '^Realm\.Tests\.') { return $false }
  if (@($a.includePlatforms) -contains 'Editor' -and @($a.includePlatforms).Count -eq 1) { return $false }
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
    $ref = [string]$raw
    if ($ref.StartsWith('GUID:')) {
      $g = $ref.Substring(5)
      if ($byGuid.ContainsKey($g)) { $ref = $byGuid[$g] }
      else { Add-V 1 $name "referencia $ref nao resolve para nenhum asmdef"; continue }
    }
    $isInternal = $asm.ContainsKey($ref) -and $ref -like 'Realm.*'
    if ($isInternal -or $ref -like 'Realm.*') {
      if ($row -and ($allowInt -notcontains $ref)) { Add-V 1 $name "referencia interna $ref fora da matriz" }
    } else {
      if ($row -and ($allowExt -notcontains $ref)) { Add-V 1 $name "referencia externa $ref fora da matriz" }
    }
    if ($runtime -and ($ref -match '\.(DevTools|Editor|Authoring)$' -or $ref -match '^Realm\.Tests\.')) {
      Add-V 2 $name "runtime referencia $ref"
    }
    if ($pure -contains $name) {
      if ($ref -like 'Unity*') { Add-V 6 $name "modulo puro referencia externo com engine $ref" }
      elseif ($asm.ContainsKey($ref) -and (Test-HasEngine $ref)) { Add-V 6 $name "modulo puro referencia $ref, que tem engine (sem noEngineReferences)" }
    }
  }
  if ($runtime -and $a.autoReferenced -eq $true) { Add-V 4 $name 'runtime com autoReferenced: true' }
  if (($pure -contains $name) -and $a.noEngineReferences -ne $true) { Add-V 6 $name 'modulo puro sem noEngineReferences: true' }
}

# Regras 5 e 7: varre .cs
$asmDirs = @{}
foreach ($n in $asm.Keys) { $asmDirs[$dirOf[$n].TrimEnd('\')] = $n }
foreach ($cs in @(Get-ChildItem -LiteralPath $assets -Recurse -Filter '*.cs' -File)) {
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
