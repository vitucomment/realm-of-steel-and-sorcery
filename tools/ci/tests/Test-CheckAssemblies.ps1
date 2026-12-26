# Testa Check-Assemblies.ps1 contra fixtures (sem Pester). PowerShell 5.1 e 7.
$ErrorActionPreference = 'Stop'
$here = $PSScriptRoot
$check = Join-Path $here '..\Check-Assemblies.ps1'
$fx = Join-Path $here 'fixtures'
$ps = (Get-Process -Id $PID).Path
$fail = 0
function Run($case) {
  $dir = Join-Path $fx $case
  $out = & $ps -NoProfile -ExecutionPolicy Bypass -File $check -AssetsPath (Join-Path $dir 'Assets') -MatrixPath (Join-Path $dir 'assembly-matrix.json') 2>&1 | Out-String
  return @{ Code = $LASTEXITCODE; Out = $out }
}
# $expected: lista de @(regra, nome, regexDaMensagem). Cada uma exige uma linha "[regra N] nome: ...msg".
# Nenhuma linha de violacao pode ter regra fora do conjunto esperado.
function Expect($case, $expected) {
  $r = Run $case
  $lines = @(($r.Out -split "`r?`n") | Where-Object { $_ -match '^\[regra \d\]' })
  $problems = @()
  if ($r.Code -eq 0) { $problems += 'exit 0 inesperado' }
  $rules = @{}
  foreach ($e in $expected) {
    $rules[[string]$e[0]] = $true
    $pat = '^\[regra ' + $e[0] + '\] ' + [regex]::Escape($e[1]) + ': .*' + $e[2]
    if (-not ($lines | Where-Object { $_ -match $pat })) { $problems += "faltou linha: regra $($e[0]) $($e[1]) /$($e[2])/" }
  }
  foreach ($l in $lines) { if (-not $rules.ContainsKey($l.Substring(7, 1))) { $problems += "regra extra: $l" } }
  if ($problems.Count -eq 0) { Write-Host "PASS $case (exit $($r.Code))" }
  else { Write-Host "FAIL $case (exit $($r.Code))"; $problems | ForEach-Object { Write-Host "  $_" }; Write-Host $r.Out; $script:fail++ }
}
function ExpectOk($case, $warn) {
  $r = Run $case
  $ok = ($r.Code -eq 0) -and -not ($r.Out -match '\[regra')
  if ($warn -and $r.Out -notmatch 'WARN') { $ok = $false }
  if ($ok) { Write-Host "PASS $case (exit 0)" } else { Write-Host "FAIL $case (exit $($r.Code))"; Write-Host $r.Out; $script:fail++ }
}
ExpectOk 'limpo' $true     # pureModules da matriz sem asmdef: WARN, nao falha
ExpectOk 'isencoes' $false
ExpectOk 'ignorados' $false
ExpectOk 'template/com-linha' $false
ExpectOk 'regra-1-escrita-ok' $false   # atributos-001: leitor listado na matriz pode referenciar Writing
Expect 'regra-1' @(@(1,'Realm.Foundation.Abstractions','Realm.Foundation.Events fora da matriz'), @(1,'Realm.Foundation.Abstractions','Unity.InputSystem fora da matriz'))
Expect 'regra-1-escrita' @(,@(1,'Realm.Fake.Leitor','Realm.Core.Attributes.Writing fora da matriz'))
Expect 'regra-2' @(@(2,'Realm.A','Realm.A.Editor'), @(2,'Realm.B','Realm.Other.Authoring'), @(2,'Realm.C','Realm.Tests.Y'), @(2,'Realm.Foo','Realm.Foo.DevTools'))
Expect 'regra-3' @(,@(3,'Realm.Orphan','sem linha na matriz'))
Expect 'regra-3-duplicado' @(,@(3,'Realm.Shared','asmdef duplicado'))
Expect 'regra-3-sem-nome' @(,@(3,'N\Anon.asmdef','sem "name"'))
Expect 'regra-4' @(,@(4,'Realm.Shared','autoReferenced'))
Expect 'regra-5' @(,@(5,'Realm.Shared','Realm.Ghost.Tests'))
Expect 'regra-6' @(@(6,'Realm.Pure1','Realm.Engine'), @(6,'Realm.Pure2','Unity.InputSystem'), @(6,'Realm.Pure3','sem noEngineReferences'), @(6,'Realm.Pure4','Realm.Hidden, que tem engine'), @(6,'Realm.Pure5','UnityEngine.Foo'))
Expect 'regra-7' @(,@(7,'StrayScript.cs','fora de qualquer asmdef'))
Expect 'template/sem-linha' @(,@(3,'Realm.Template.Sample','sem linha na matriz'))
if ($fail -gt 0) { Write-Host "Test-CheckAssemblies: $fail falhas"; exit 1 }
Write-Host 'Test-CheckAssemblies: tudo passou'; exit 0
