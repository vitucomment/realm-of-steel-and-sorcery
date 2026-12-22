# Kimodo generation -> FBX -> Unity Humanoid retarget onto the Fencer -> review.
#   .\Test-Kimodo.ps1 -Bvh .animation-lab\teste-XXXX\passos.bvh
# The matching .npz (foot contacts) must sit next to the BVH. Pilot2 must be closed,
# and Assets/Step.fbx must already be imported (run Test-Step.ps1 once).
param([Parameter(Mandatory)][string]$Bvh)
$ErrorActionPreference = 'Stop'
Set-Location (Resolve-Path "$PSScriptRoot/../..")
$Bvh = (Resolve-Path $Bvh).Path
$npz = [IO.Path]::ChangeExtension($Bvh, '.npz')
$lab = Join-Path $PWD '.animation-lab'
$pilot = Join-Path $lab 'Pilot2'
$log = Join-Path $lab 'kimodo/unity.log'
$unity = 'C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe'
$blender = 'C:\Program Files\Blender Foundation\Blender 5.3\blender.exe'
if (Test-Path "$pilot/Temp/UnityLockfile") { throw 'Close Pilot2 first' }
if (!(Test-Path "$pilot/Assets/Step.fbx")) { throw 'Run Test-Step.ps1 first (Fencer mannequin missing)' }
& $blender -b --factory-startup --python-exit-code 1 -P tools/animation/kimodo_to_fbx.py -- $Bvh "$lab/kimodo"
if ($LASTEXITCODE) { throw 'BVH conversion failed' }
# A stale .meta would carry the previous avatar skeleton and force its pose back onto the model.
foreach ($f in 'Kimodo','KimodoRest') {
    if (Test-Path "$pilot/Assets/$f.fbx.meta") { Remove-Item "$pilot/Assets/$f.fbx.meta" }
    Copy-Item "$lab/kimodo/$f.fbx" "$pilot/Assets/"
}
Copy-Item tools/animation/KimodoCheck.cs "$pilot/Assets/Editor/"
$started = Get-Date
$argsUnity = "-batchmode -nographics -quit -projectPath `"$pilot`" -executeMethod KimodoCheck.Run -logFile `"$log`""
$result = Start-Process -FilePath $unity -ArgumentList $argsUnity -WindowStyle Hidden -Wait -PassThru
if ($result.ExitCode -ne 0 -or !(Select-String 'KIMODO SAMPLED' $log -Quiet) -or (Get-Item "$pilot/kimodo-samples.json").LastWriteTime -lt $started) {
    throw "Kimodo retarget failed. See $log"
}
Select-String 'KIMODO (retarget|import)' $log
& "$lab/venv/Scripts/python.exe" tools/animation/kimodo_review.py $npz
if ($LASTEXITCODE) { throw 'Kimodo review failed' }
