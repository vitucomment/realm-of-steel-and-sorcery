$ErrorActionPreference = 'Stop'
Set-Location (Resolve-Path "$PSScriptRoot/../..")
$lab = Join-Path $PWD '.animation-lab'
$pilot = Join-Path $lab 'Pilot2'
$editor = Join-Path $pilot 'Assets/Editor'
$log = Join-Path $lab 'combo/unity.log'
$unity = 'C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe'
$blender = 'C:\Program Files\Blender Foundation\Blender 5.3\blender.exe'
if (Test-Path "$pilot/Temp/UnityLockfile") { throw 'Close Pilot2 first' }
if (!(Test-Path $pilot)) {
    New-Item -ItemType Directory $editor,"$pilot/ProjectSettings" | Out-Null
    Set-Content "$pilot/ProjectSettings/ProjectVersion.txt" 'm_EditorVersion: 6000.7.1f1' -Encoding ascii
}
& $blender -b --factory-startup --python-exit-code 1 -P tools/animation/combo.py
if ($LASTEXITCODE) { throw 'Blender export failed' }
Copy-Item "$lab/combo/Combo.fbx" "$pilot/Assets/"
Copy-Item tools/animation/ComboCheck.cs $editor
$started = Get-Date
$argsUnity = "-batchmode -nographics -quit -projectPath `"$pilot`" -executeMethod ComboCheck.Run -logFile `"$log`""
$result = Start-Process -FilePath $unity -ArgumentList $argsUnity -WindowStyle Hidden -Wait -PassThru
if ($result.ExitCode -ne 0 -or !(Select-String 'COMBO PASS' $log -Quiet) -or (Get-Item "$pilot/samples.json").LastWriteTime -lt $started) {
    throw "Humanoid validation failed. See $log"
}
Select-String 'COMBO Humanoid|animation import warnings' $log
python tools/animation/review.py
if ($LASTEXITCODE) { throw 'Sword trajectory check failed' }
