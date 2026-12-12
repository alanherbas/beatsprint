param([string]$Editor='C:/Program Files/Unity/Hub/Editor/6000.5.5f1/Editor/Unity.exe')
$ErrorActionPreference='Stop'
$project=(Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
Set-Location -LiteralPath $project
$original=@{}
foreach($name in @('ProjectSettings.asset','UnityConnectSettings.asset','EditorBuildSettings.asset')){$path=Join-Path $project ('ProjectSettings/'+$name);$original[$path]=[IO.File]::ReadAllBytes($path)}
try {
 $log=Join-Path $project ('TestResults/Phase12/Build_'+[DateTime]::UtcNow.Ticks+'.log')
 $process=Start-Process -FilePath $Editor -ArgumentList @('-batchmode','-quit','-projectPath',('"'+$project+'"'),'-executeMethod','Beatsprint.Editor.Phase12Build.Windows','-logFile',('"'+$log+'"')) -PassThru -WindowStyle Hidden
 $process.WaitForExit()
 if($process.ExitCode -ne 0){throw ('Unity build failed; inspect '+$log)}
 $target=Join-Path $project 'Builds/Phase12/WindowsReview'
 # Preserve the already-authorized local class-demo content and its save namespace.
 # Never add songs or user profiles to Assets or Git.
 foreach($folder in @('DemoContent','Musica_para_importar')){$source=Join-Path $project ('Builds/Beatsprint_Fase11/'+$folder);if((Test-Path -LiteralPath $source) -and !(Test-Path -LiteralPath (Join-Path $target $folder))){Copy-Item -LiteralPath $source -Destination $target -Recurse}}
 foreach($name in @('Formulario.txt','LEEME_PRIMERO.txt','LICENSES_CREDITOS.txt')){$source=Join-Path $project ('Builds/Beatsprint_Fase11/'+$name);if((Test-Path -LiteralPath $source) -and !(Test-Path -LiteralPath (Join-Path $target $name))){Copy-Item -LiteralPath $source -Destination (Join-Path $target $name)}}
 Write-Output ('Build: '+(Join-Path $project 'Builds/Phase12/WindowsReview/Beatsprint.exe'))
} finally {
 # Restore after Editor has fully exited: it can reserialize cached settings on shutdown.
 foreach($path in $original.Keys){[IO.File]::WriteAllBytes($path,$original[$path])}
}
