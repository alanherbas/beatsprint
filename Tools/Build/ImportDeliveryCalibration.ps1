param([string]$InputJson='Backups/Delivery20261214/rhythm-calibration.json')
$ErrorActionPreference='Stop'
Set-Location (Resolve-Path (Join-Path $PSScriptRoot '../..'))
$cal=Get-Content -LiteralPath $InputJson -Raw -Encoding utf8|ConvertFrom-Json
$m=Get-Content Content/manifest.json -Raw -Encoding utf8|ConvertFrom-Json
if($cal.version-ne1-or!$cal.songs){throw 'Invalid author calibration'}
$seen=@{};$rows=@();$byHash=@{}
foreach($v in $cal.songs){if($seen.ContainsKey($v.id)-or$v.bpm-lt30-or$v.bpm-gt300-or[double]::IsNaN($v.bpm)-or[double]::IsInfinity($v.bpm)-or[double]::IsNaN($v.offsetMs)-or[double]::IsInfinity($v.offsetMs)-or[math]::Abs($v.offsetMs)-gt60000){throw 'Invalid/duplicate calibration'};$seen[$v.id]=$true
 if($v.id -match '^legacy:(\d+):(.+)$'){$e=@($m.legacyLevels|Where-Object {$_.number-eq[int]$Matches[1] -and [IO.Path]::GetFileNameWithoutExtension($_.path)-eq$Matches[2]});if($e.Count-ne1){throw ('Unmatched ID '+$v.id)};$e=$e[0];$hash=(Get-FileHash -LiteralPath $e.path).Hash}
 elseif($v.id -match '^song:(.+):([A-Fa-f0-9]{64})$'){$hash=$Matches[2];$e=@($m.songs|Where-Object {$_.contentHash-eq$hash});if($e.Count-ne1){throw ('Unmatched song '+$v.id)};$e=$e[0]}
 else{throw ('Unknown identity '+$v.id)}
 $rows+=[pscustomobject]@{Id=$v.id;Track=$e.title;OldBpm=$e.bpm;Bpm=$v.bpm;OldOffsetMs=[math]::Round($e.offset*1000,4);OffsetMs=$v.offsetMs}
 if($byHash.ContainsKey($hash)-and($byHash[$hash].bpm-ne$v.bpm-or$byHash[$hash].offsetMs-ne$v.offsetMs)){throw ('Conflicting values for same audio '+$hash)};$byHash[$hash]=$v
}
# Restore the two historical factory entries using existing packaged Legacy bytes, not developer paths.
foreach($n in @(8,14)){$e=$m.legacyLevels|Where-Object number -eq $n;$hash=(Get-FileHash -LiteralPath $e.path).Hash;if(!@($m.songs|Where-Object contentHash -eq $hash).Count){$id=if($n-eq8){'demo095-2'}else{'demo095-1'};$m.songs+= [pscustomobject]@{id=$id;title=$e.title;artist=$e.artist;path=$e.path;contentHash=$hash;bpm=$e.bpm;offset=$e.offset;seed=100+$n;duration=$e.duration;manualBpm=$true;bpmSource='Author';analysisState='Ready'};$m.songArtwork+=[pscustomobject]@{songId=$id;contentHash=$hash;path=$e.coverPath}}}
foreach($e in @($m.songs)+@($m.legacyLevels)){$hash=if($e.contentHash){$e.contentHash}else{(Get-FileHash -LiteralPath $e.path).Hash};if($byHash.ContainsKey($hash)){$v=$byHash[$hash];$e.bpm=$v.bpm;$e.offset=$v.offsetMs/1000.0}}
$m|Add-Member -NotePropertyName calibrationRevision -NotePropertyValue 1 -Force
$utf=[Text.UTF8Encoding]::new($false);[IO.File]::WriteAllText('Content/manifest.json',($m|ConvertTo-Json -Depth 15),$utf)
New-Item -ItemType Directory -Path 'CONTEXTO IA/Calibration' -Force|Out-Null
Copy-Item -LiteralPath $InputJson -Destination 'CONTEXTO IA/Calibration/AuthorCalibration_20261214.json'
$rows|Export-Csv TestResults/Delivery20261214/Calibration.csv -NoTypeInformation -Encoding utf8
('Author entries='+$rows.Count+'; factory songs='+$m.songs.Count+'; unmatched=0')|Set-Content TestResults/Delivery20261214/CalibrationImport.txt
$rows|Format-Table Track,Bpm,OffsetMs
