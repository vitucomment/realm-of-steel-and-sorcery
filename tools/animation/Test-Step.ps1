# Step-in combo rehearsal: Blender (IK, bake) -> FBX -> Unity Humanoid root motion -> review.
# Run from anywhere; Pilot2 must be closed in the Unity editor.
#   .\Test-Step.ps1                         one-handed step-in combo (step.py)
#   .\Test-Step.ps1 -Clip TwoHand -Tip 1.15  two-handed greatsword (twohand.py)
param([string]$Clip = 'Step', [string]$Tip = '0.86')
$ErrorActionPreference = 'Stop'
Set-Location (Resolve-Path "$PSScriptRoot/../..")
$lab = Join-Path $PWD '.animation-lab'
$pilot = Join-Path $lab 'Pilot2'
$editor = Join-Path $pilot 'Assets/Editor'
$folder = $Clip.ToLower()
$log = Join-Path $lab "$folder/unity.log"
$unity = 'C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe'
$blender = 'C:\Program Files\Blender Foundation\Blender 5.3\blender.exe'
if (Test-Path "$pilot/Temp/UnityLockfile") { throw 'Close Pilot2 first' }
if (!(Test-Path $pilot)) {
    New-Item -ItemType Directory $editor,"$pilot/ProjectSettings" | Out-Null
    Set-Content "$pilot/ProjectSettings/ProjectVersion.txt" 'm_EditorVersion: 6000.7.1f1' -Encoding ascii
}
& $blender -b --factory-startup --python-exit-code 1 -P "tools/animation/$folder.py"
if ($LASTEXITCODE) { throw 'Blender export or IK check failed' }
Copy-Item "$lab/$folder/$Clip.fbx" "$pilot/Assets/"
Copy-Item tools/animation/StepCheck.cs $editor
$started = Get-Date
$argsUnity = "-batchmode -nographics -quit -projectPath `"$pilot`" -executeMethod StepCheck.Run -clip $Clip -tip $Tip -logFile `"$log`""
$result = Start-Process -FilePath $unity -ArgumentList $argsUnity -WindowStyle Hidden -Wait -PassThru
if ($result.ExitCode -ne 0 -or !(Select-String 'STEP SAMPLED' $log -Quiet) -or (Get-Item "$pilot/$folder-samples.json").LastWriteTime -lt $started) {
    throw "Humanoid root motion sampling failed. See $log"
}
Select-String 'STEP Humanoid|animation import warnings' $log
python tools/animation/step_review.py $folder
if ($LASTEXITCODE) { throw 'Step review failed' }
