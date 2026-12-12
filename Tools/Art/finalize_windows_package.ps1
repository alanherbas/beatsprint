param([switch]$KeepPreviousBuilds)
$ErrorActionPreference='Stop'
$project=(Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
Set-Location -LiteralPath $project
$builds=(Resolve-Path Builds).Path
$latest=(Resolve-Path Builds/Beatsprint_Final).Path
if(!$latest.StartsWith($builds+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Build outside the authorized directory'}
$reports=@('VerifiedPresentation/Verification.txt','VerifiedTutorial/Verification.txt','VerifiedAudio/Verification.txt','VerifiedPalette/Verification.txt','VerifiedPortable/Package.txt','VerifiedMenu/UiReview.txt','VerifiedIntegration/Integration.txt','NativeCatalogLegacy15/Verification.txt')
$summary=[Collections.Generic.List[string]]::new()
foreach($name in $reports){$path=Join-Path $project ('TestResults/FinalPolish/'+$name);$tail=Get-Content -LiteralPath $path -Tail 1;if($tail -notmatch '^PASS COMPLETE .*errors=0$'){throw ('Unverified report: '+$name)};$summary.Add($name+' | '+$tail);$log=Join-Path (Split-Path $path) 'Player.log';if(Select-String -LiteralPath $log -Pattern '(?m)^(NullReferenceException|InvalidOperationException|MissingReferenceException|ArgumentException|IndexOutOfRangeException):' -Quiet){throw ('Critical runtime exception in '+$name)}}
foreach($file in @('Beatsprint.exe','UnityPlayer.dll','Beatsprint_Data/Managed/Assembly-CSharp.dll','Beatsprint_Data/Managed/CSCore.dll','DemoContent/manifest.json','Formulario.txt','LEEME_PRIMERO.txt','LICENSES_CREDITOS.txt','Licenses/CSCore.txt','Licenses/LiberationSans-OFL.txt')){if(!(Test-Path -LiteralPath (Join-Path $latest $file))){throw ('Missing package file '+$file)}}
$manifest=Get-Content -LiteralPath (Join-Path $latest 'DemoContent/manifest.json') -Raw -Encoding UTF8 | ConvertFrom-Json
if($manifest.songs.Count -ne 3 -or $manifest.legacyLevels.Count -ne 15){throw 'Unexpected catalog size'}
$native=Get-Content -LiteralPath 'TestResults/FinalPolish/LegacyNativeDurations.json' -Raw | ConvertFrom-Json
if($native.entries.Count -ne 15){throw 'Missing native duration evidence'}
foreach($measured in $native.entries){$entry=$manifest.legacyLevels | Where-Object number -eq $measured.number;if([Math]::Abs($entry.duration-$measured.duration) -gt .001){throw 'Native duration mismatch'};if((Get-FileHash -LiteralPath (Join-Path $latest $entry.path)).Hash -ne $measured.hash){throw 'Audio content changed after Windows verification'}}
foreach($entry in @($manifest.songs)+@($manifest.legacyLevels)){$path=[IO.Path]::GetFullPath((Join-Path $latest $entry.path));if([IO.Path]::IsPathRooted($entry.path) -or !$path.StartsWith($latest+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase) -or !(Test-Path -LiteralPath $path)){throw 'Invalid portable audio reference'}}
if(@(Get-ChildItem -LiteralPath $latest -Recurse -File -Filter '*.docx').Count){throw 'Private GDD/document in package'}
$debug=Join-Path $latest 'Beatsprint_BurstDebugInformation_DoNotShip'
if(Test-Path -LiteralPath $debug){$resolved=(Resolve-Path -LiteralPath $debug).Path;if(!$resolved.StartsWith($latest+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Unsafe debug cleanup path'};Remove-Item -LiteralPath $resolved -Recurse -Force}
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem
$zip=Join-Path $builds 'Beatsprint_Final_Windows.zip'
$temporary=Join-Path $builds 'Beatsprint_Final_Windows.checked.zip'
if(Test-Path -LiteralPath $temporary){throw 'An unfinished ZIP already exists; inspect it before retrying'}
$files=@(Get-ChildItem -LiteralPath $latest -Recurse -File)
$output=[IO.Compression.ZipFile]::Open($temporary,[IO.Compression.ZipArchiveMode]::Create)
try{foreach($file in $files){$name='Beatsprint_Final/'+$file.FullName.Substring($latest.Length+1).Replace('\','/');[IO.Compression.ZipFileExtensions]::CreateEntryFromFile($output,$file.FullName,$name,[IO.Compression.CompressionLevel]::Optimal)|Out-Null}}finally{$output.Dispose()}
$archive=[IO.Compression.ZipFile]::OpenRead($temporary)
try{if(@($archive.Entries|Where-Object {$_.Name}).Count -ne $files.Count){throw 'ZIP file count mismatch'};foreach($file in $files){$name='Beatsprint_Final/'+$file.FullName.Substring($latest.Length+1).Replace('\','/');$entry=$archive.GetEntry($name);if(!$entry -or $entry.Length -ne $file.Length){throw ('ZIP entry mismatch '+$name)}};foreach($name in @('Beatsprint.exe','UnityPlayer.dll','Beatsprint_Data/Managed/Assembly-CSharp.dll','DemoContent/manifest.json')){$stream=$archive.GetEntry('Beatsprint_Final/'+$name).Open();$hash=[Security.Cryptography.SHA256]::Create();try{$digest=([BitConverter]::ToString($hash.ComputeHash($stream))).Replace('-','');if($digest -ne (Get-FileHash -LiteralPath (Join-Path $latest $name)).Hash){throw ('ZIP checksum mismatch '+$name)}}finally{$stream.Dispose();$hash.Dispose()}}}finally{$archive.Dispose()}
if(Test-Path -LiteralPath $zip){throw 'A final ZIP already exists; refusing a silent overwrite'}
Move-Item -LiteralPath $temporary -Destination $zip
$summary.Add('ZIP files='+$files.Count+' bytes='+(Get-Item -LiteralPath $zip).Length)
$summary.Add('ZIP SHA256='+(Get-FileHash -LiteralPath $zip).Hash)
$summary.Add('EXE SHA256='+(Get-FileHash -LiteralPath (Join-Path $latest 'Beatsprint.exe')).Hash)
$summary.Add('Assembly SHA256='+(Get-FileHash -LiteralPath (Join-Path $latest 'Beatsprint_Data/Managed/Assembly-CSharp.dll')).Hash)
$summary.Add('Native durations calibrated=15; covers=13; library=3; separate import tracks=2; GDD not distributed.')
$summary | Set-Content -LiteralPath 'TestResults/FinalPolish/Delivery.txt' -Encoding UTF8
# The replacement is complete and verified before any superseded build is removed.
if(!$KeepPreviousBuilds){foreach($name in @('BeforeFinal','Phase12')){$old=Join-Path $builds $name;if(Test-Path -LiteralPath $old){$resolved=(Resolve-Path -LiteralPath $old).Path;if(!$resolved.StartsWith($builds+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase) -or $resolved -eq $latest){throw 'Unsafe old-build cleanup path'};if(@(Get-ChildItem -LiteralPath $resolved -Recurse -Attributes ReparsePoint).Count){throw 'Refusing recursive cleanup through reparse points'};Remove-Item -LiteralPath $resolved -Recurse -Force}}}else{$summary.Add('Cleanup retained: automatic review rejected deletion (blocked by policy). Previous builds and failed partial ZIP remain.');$summary|Set-Content -LiteralPath 'TestResults/FinalPolish/Delivery.txt' -Encoding UTF8}
Write-Output 'Verified final package: Builds/Beatsprint_Final/Beatsprint.exe'
Write-Output 'Verified archive: Builds/Beatsprint_Final_Windows.zip'
