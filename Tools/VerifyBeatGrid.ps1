$ErrorActionPreference = 'Stop'
Add-Type -Path (Join-Path $PSScriptRoot '../Assets/_Beatsprint/Scripts/Audio/BeatGrid.cs')
foreach ($bpm in @(90.0,120.0,134.0)) {
    $duration = 60.0 / $bpm
    for ($i=0; $i -lt 10000; $i++) {
        $time = ($i + .25) * $duration
        if ([Beatsprint.BeatGrid]::Index($time,$bpm,0) -ne $i) { throw "Wrong index at $bpm / $i" }
        if ([Math]::Abs([Beatsprint.BeatGrid]::Phase($time,$bpm,0) - .25) -gt 1e-8) { throw "Phase drift at $bpm / $i" }
    }
    if ([Beatsprint.BeatGrid]::Index(60.000001,$bpm,0) -ne [long]$bpm) { throw "60s check failed at $bpm" }
    Write-Output "PASS: $bpm BPM, 10000 absolute beat positions and 60-second boundary; duration $duration"
}
if ([Beatsprint.BeatGrid]::Index(.499,120,.5) -ne -1 -or
    [Beatsprint.BeatGrid]::Index(.5,120,.5) -ne 0 -or
    [Beatsprint.BeatGrid]::Index(0,120,-.5) -ne 1 -or
    [Beatsprint.BeatGrid]::FirstAtOrAfter(.7,120,0) -ne 2 -or
    [Beatsprint.BeatGrid]::FirstAtOrAfter(1,120,0) -ne 2) { throw 'Offset or seek boundary failed' }
Write-Output 'PASS: signed offsets and seek boundaries.'
