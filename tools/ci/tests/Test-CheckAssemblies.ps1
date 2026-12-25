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
function Expect($case, [int]$rule, [string[]]$names) {
  $r = Run $case
  $ok = $r.Code -ne 0 -and $r.Out -match "regra $rule\]"
  foreach ($n in $names) { if ($r.Out -notmatch [regex]::Escape($n)) { $ok = $false } }
  $lines = ($r.Out -split "`r?`n") | Where-Object { $_ -match "regra $rule\]" }
  if ($ok) { Write-Host "PASS $case (exit $($r.Code), regra $rule)" } else { Write-Host "FAIL $case (exit $($r.Code))"; Write-Host $r.Out; $script:fail++ }
}
function ExpectOk($case) {
  $r = Run $case
  if ($r.Code -eq 0) { Write-Host "PASS $case (exit 0)" } else { Write-Host "FAIL $case (exit $($r.Code))"; Write-Host $r.Out; $script:fail++ }
}
ExpectOk 'limpo'
Expect 'regra-1' 1 @('Realm.Foundation.Abstractions')
Expect 'regra-2' 2 @('Realm.Foo','Realm.Foo.DevTools')
Expect 'regra-3' 3 @('Realm.Orphan')
Expect 'regra-4' 4 @('Realm.Shared')
Expect 'regra-5' 5 @('Realm.Shared','Realm.Ghost.Tests')
Expect 'regra-6' 6 @('Realm.Pure1','Realm.Pure2','Realm.Pure3')
Expect 'regra-7' 7 @('StrayScript.cs')
Expect 'template/sem-linha' 3 @('Realm.Template.Sample')
ExpectOk 'template/com-linha'
# regra 1 por GUID: a referencia resolvida pelo .meta deve aparecer pelo nome do asmdef
$r = Run 'regra-1'
if ($r.Out -match 'Realm\.Foundation\.Events fora da matriz' -and $r.Out -match 'Unity\.InputSystem fora da matriz') { Write-Host 'PASS regra-1 GUID e externo' } else { Write-Host 'FAIL regra-1 GUID e externo'; $fail++ }
if ($fail -gt 0) { Write-Host "Test-CheckAssemblies: $fail falhas"; exit 1 }
Write-Host 'Test-CheckAssemblies: tudo passou'; exit 0
