$ErrorActionPreference='Stop'
$project=(Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
Set-Location -LiteralPath $project
$settings=@{}
foreach($name in @('ProjectSettings.asset','EditorBuildSettings.asset','UnityConnectSettings.asset')){$path=Join-Path $project ('ProjectSettings/'+$name);$settings[$path]=[IO.File]::ReadAllBytes($path)}
try {
 $p=Start-Process -FilePath 'C:/Program Files/Unity/Hub/Editor/6000.5.5f1/Editor/Unity.exe' -ArgumentList @('-batchmode','-quit','-projectPath',('"'+$project+'"'),'-executeMethod','Beatsprint.Editor.FinalPolishBuild.Windows','-logFile','TestResults/FinalPolish/Build.log') -PassThru -WindowStyle Hidden
 $p.WaitForExit();if($p.ExitCode -ne 0){throw 'Unity build failed; see TestResults/FinalPolish/Build.log'}
 $target=Join-Path $project 'Builds/Beatsprint_Final';$previous=Join-Path $project 'Builds/BeforeFinal'
 foreach($folder in @('DemoContent','Musica_para_importar','Licenses')){if(!(Test-Path -LiteralPath (Join-Path $target $folder)) -and (Test-Path -LiteralPath (Join-Path $previous $folder))){Copy-Item -LiteralPath (Join-Path $previous $folder) -Destination $target -Recurse}}
 foreach($name in @('Formulario.txt','LEEME_PRIMERO.txt','LICENSES_CREDITOS.txt')){if(!(Test-Path -LiteralPath (Join-Path $target $name)) -and (Test-Path -LiteralPath (Join-Path $previous $name))){Copy-Item -LiteralPath (Join-Path $previous $name) -Destination $target}}
 New-Item -ItemType Directory -Force (Join-Path $target 'Licenses/Kenney') | Out-Null
 foreach($kit in @('City','Modular','Platformer')){Copy-Item -LiteralPath ('Assets/_Beatsprint/ThirdParty/Kenney/'+$kit+'/License.txt') -Destination (Join-Path $target ('Licenses/Kenney/'+$kit+'.txt')) -Force}
 Copy-Item -LiteralPath 'Assets/TextMesh Pro/Fonts/LiberationSans - OFL.txt' -Destination (Join-Path $target 'Licenses/LiberationSans-OFL.txt') -Force
 $credits=Join-Path $target 'LICENSES_CREDITOS.txt'
 if((Test-Path -LiteralPath $credits) -and !(Select-String -LiteralPath $credits -Pattern 'Kenney' -Quiet)){Add-Content -LiteralPath $credits -Value '
Kenney: City Kit Commercial, Modular Buildings, Platformer Kit. CC0. Licencias en Licenses/Kenney/. https://kenney.nl' -Encoding UTF8}
 Write-Output ('Build ready: '+$target)
}finally{foreach($path in $settings.Keys){[IO.File]::WriteAllBytes($path,$settings[$path])}}
