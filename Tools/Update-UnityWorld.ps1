param(
 [string]$Project = 'D:\study\game\Robot-Apocalypse-URP',
 [string]$OldGame = 'D:\study\111\Robot-Apocalypse-v09'
)
$ErrorActionPreference = 'Stop'
$Source = Split-Path -Parent $PSScriptRoot
$src = Join-Path $Source 'Assets\TRUTHTRAP\OpenWorld'
$dst = Join-Path $Project 'Assets\TRUTHTRAP\OpenWorld'
$versionFile = Join-Path $Project 'ProjectSettings\ProjectVersion.txt'
if (!(Test-Path $versionFile) -or !(Test-Path "$src\WorldLocomotion.cs")) { throw 'Incorrect Unity project or source folder.' }
if (Get-Process Unity -ErrorAction SilentlyContinue) { throw 'Save your work and close Unity Editor before running this updater.' }
$version = (Get-Content $versionFile | Select-String '^m_EditorVersion:').Line.Split(':')[1].Trim()
$unity = Join-Path $env:ProgramFiles "Unity\Hub\Editor\$version\Editor\Unity.exe"
if (!(Test-Path $unity)) { throw "Unity editor not found: $unity" }
$backup = Join-Path (Split-Path $Project -Parent) ("RA-Backup-" + (Get-Date -Format 'yyyyMMdd-HHmmss'))
New-Item -ItemType Directory -Path $backup -Force | Out-Null
if (Test-Path $dst) { Copy-Item $dst (Join-Path $backup 'OpenWorld') -Recurse }
Copy-Item (Join-Path $Project 'ProjectSettings') (Join-Path $backup 'ProjectSettings') -Recurse
New-Item -ItemType Directory -Path "$dst\Editor","$dst\Art\Models" -Force | Out-Null
# Copy only changed source files, keeping Unity API-updated WorldVehicle.cs and imported assets.
foreach ($file in @('WorldPlayer.cs','WorldRobot.cs','WorldLocomotion.cs','Editor\UrpWorldBuilder.cs')) {
 Copy-Item (Join-Path $src $file) (Join-Path $dst $file) -Force
}
$suv = Join-Path $OldGame 'public\models\suv.glb'
if (Test-Path $suv) { Copy-Item $suv "$dst\Art\Models\suv.glb" -Force }
$log = Join-Path $backup 'UnityBuild.log'
$argsList = @('-batchmode','-quit','-projectPath',('"' + $Project + '"'),'-executeMethod','TruthTrap.OpenWorld.EditorTools.UrpWorldBuilder.Build','-logFile',('"' + $log + '"'))
Write-Host "Generating updated scene. Log: $log"
$p = Start-Process -FilePath $unity -ArgumentList $argsList -PassThru -Wait
if ($p.ExitCode -ne 0 -or !(Test-Path $log) -or !(Select-String -Path $log -Pattern '^RA_WORLD_BUILD_COMPLETE' -Quiet)) {
 Write-Warning "Scene generation not confirmed. Backup: $backup"
 if (Test-Path $log) { Get-Content $log -Tail 60 }
 exit 1
}
Write-Host "Scene generated. Backup: $backup" -ForegroundColor Green
$scene = Join-Path $dst 'Generated\OpenWorld.unity'
Start-Process -FilePath $unity -ArgumentList @('-projectPath',('"' + $Project + '"'),'-openfile',('"' + $scene + '"'))
