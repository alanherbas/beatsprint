using System;
using UnityEngine;
namespace Beatsprint.Parkour.Generation {
public enum ParkourModuleKind { WideStraight,WideCurveLeft,WideCurveRight,AscendingRamp,DescendingRamp,PlatformGap,SteppingPlatforms,ElevatedPlatform,LedgeClimb,SlideTunnel,SplitAndRejoin,WallRunLeft,WallRunRight,WallJump,WallToWall,JumpPadLaunch,BounceChain,ZiplineCrossing,AdvancedParkourCombination,ZiplineOneWay,ZiplineBidirectional,WallJumpChain,PrecisionPlatformChain,SquareStaircaseLeft,SquareStaircaseRight,TowerAscent,VerticalDescent,MultilevelStructure,RooftopTransfer,SquareSpiral,PrecisionGauntlet,VerticalBranch,CombinedVerticalParkour }
public enum ParkourTraversalAction { Walk,ShortJump,HeldJump,Crouch,Climb,WallRun,WallJump,WallToWall,JumpPad,Zipline }
[Flags] public enum ParkourCapabilities { Walk=1,Jump=2,Crouch=4,Climb=8,ChooseBranch=16,WallRun=32,WallJump=64,JumpPad=128,Zipline=256 }
[CreateAssetMenu(menuName="Beatsprint/Parkour/3D Module")]
public sealed class ParkourModuleDefinition : ScriptableObject {
 public string identifier;public ParkourModuleKind kind;public bool enabledModule=true;
 [Min(.01f)]public float selectionWeight=1;
 [Min(10)]public float length=18;
 [Range(4,14)]public float width=8;
 [Range(-3,3)]public float rise=.35f;
 [Range(.8f,2.3f)]public float gap=1.6f;
 [Range(8,18)]public float curveRadius=12;
 [Range(.98f,1.3f)]public float tunnelClearance=1.1f;
 [Range(1.6f,2.3f)]public float ledgeHeight=2.2f;
 [Range(0,1)]public float estimatedDifficulty=.4f;
 [Min(.1f)]public float reactionAllowance=.35f;
 public bool checkpointAtExit=true;
 public ParkourCapabilities requiredCapabilities=ParkourCapabilities.Walk;
 [Tooltip("Available local ground NOVA positions are resolved on the validated route. No lanes.")]
 [Range(.5f,2)]public float novaLateralAmplitude=1.1f;
 [Tooltip("Extra handling time used by fair-chase planning, not a player cooldown.")]
 [Range(0,3)]public float chaseRestAllowance=.8f;
 public ParkourModuleKind[] possibleSuccessors=Array.Empty<ParkourModuleKind>();
 public ParkourModuleSpec Snapshot()=>new ParkourModuleSpec {identifier=identifier,kind=kind,length=length,width=width,rise=rise,gap=gap,curveRadius=curveRadius,tunnelClearance=tunnelClearance,ledgeHeight=ledgeHeight,difficulty=estimatedDifficulty,reactionAllowance=reactionAllowance,novaLateralAmplitude=novaLateralAmplitude,chaseRestAllowance=chaseRestAllowance,checkpointAtExit=checkpointAtExit,requiredCapabilities=requiredCapabilities,possibleSuccessors=(ParkourModuleKind[])possibleSuccessors.Clone()};
 void OnValidate(){length=Mathf.Clamp(length,12,40);width=Mathf.Clamp(width,4,14);gap=Mathf.Clamp(gap,.8f,2.3f);}
}
[Serializable]public sealed class ParkourModuleSpec {
 public string identifier;public ParkourModuleKind kind;public float length,width,rise,gap,curveRadius,tunnelClearance,ledgeHeight,difficulty,reactionAllowance,novaLateralAmplitude,chaseRestAllowance;public bool checkpointAtExit;public ParkourCapabilities requiredCapabilities;public ParkourModuleKind[] possibleSuccessors=Array.Empty<ParkourModuleKind>();
}
}
