$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot -Parent
Add-Type -Path @(
 (Join-Path $root 'Assets/_Beatsprint/Scripts/Player/RhythmJumpGate.cs'),
 (Join-Path $root 'Assets/_Beatsprint/Scripts/Player/JumpFlight.cs'),
 (Join-Path $PSScriptRoot 'RhythmJumpTests.cs')
)
[RhythmJumpTests]::Run()
