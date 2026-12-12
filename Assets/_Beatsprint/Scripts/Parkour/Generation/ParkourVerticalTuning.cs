using System;
using UnityEngine;
namespace Beatsprint.Parkour.Generation {
public enum ParkourGeometryDifficulty { Easy,Normal,Hard,Expert }
// Does not change the motor. Every dimension is still checked against its captured capabilities.
[Serializable]public sealed class ParkourVerticalTuning {
 [Range(.05f,1)]public float minimumVerticalShare=.45f;
 [Range(3.2f,7)]public float easyIslandWidth=5.4f;
 [Range(2.4f,5)]public float expertIslandWidth=3.2f;
 [Range(.2f,1)]public float easyRise=.35f,expertRise=.8f;
 [Range(2,5)]public int easyChainLength=3;
 [Range(4,10)]public int expertChainLength=6;
 [Range(.1f,.6f)]public float quietComplexity=.2f;
 public static bool IsVertical(ParkourModuleKind k)=>k>=ParkourModuleKind.PrecisionPlatformChain;
 public static ParkourGeometryDifficulty Tier(float d)=>d<.3f?ParkourGeometryDifficulty.Easy:d<.6f?ParkourGeometryDifficulty.Normal:d<.85f?ParkourGeometryDifficulty.Hard:ParkourGeometryDifficulty.Expert;
 public void Validate(){foreach(float value in new[]{minimumVerticalShare,easyIslandWidth,expertIslandWidth,easyRise,expertRise,quietComplexity})if(!float.IsFinite(value))throw new ArgumentException("Nonfinite vertical geometry tuning.");if(!float.IsFinite(easyIslandWidth)||!float.IsFinite(expertIslandWidth)||easyIslandWidth<3.2f||expertIslandWidth<2.4f||easyRise<.2f||expertRise>1||easyChainLength<2||expertChainLength>10||minimumVerticalShare<.05f||minimumVerticalShare>1)throw new ArgumentException("Invalid vertical geometry tuning.");}
 public void Apply(ParkourModuleSpec s,float difficulty,float intensity){
  float d=(int)Tier(difficulty)/3f;float demand=Mathf.Clamp01(d*.85f+intensity*.15f);
  s.difficulty=demand;
  if(IsVertical(s.kind)){s.width=Mathf.Lerp(easyIslandWidth,expertIslandWidth,demand);s.rise=Mathf.Lerp(easyRise,expertRise,demand);s.length=Mathf.RoundToInt(Mathf.Lerp(easyChainLength,expertChainLength,demand));s.gap=Mathf.Lerp(.95f,1.8f,demand);s.novaLateralAmplitude=Mathf.Min(.45f,s.width*.1f);s.chaseRestAllowance=Mathf.Lerp(.9f,1.5f,demand);}
  else if(s.kind==ParkourModuleKind.PlatformGap){s.width=Mathf.Lerp(7,4,demand);s.gap=Mathf.Lerp(1,1.8f,demand);}
  else if(s.kind==ParkourModuleKind.AscendingRamp||s.kind==ParkourModuleKind.DescendingRamp){s.width=Mathf.Lerp(8,4.6f,demand);s.rise=Mathf.Lerp(1.6f,3.2f,demand);}
  else if(s.kind==ParkourModuleKind.WideStraight)s.length=Mathf.Lerp(18,12,demand);
 }
 public float Weight(ParkourModuleKind k,MusicalSectionPlan phrase,float difficulty){
  if(!IsVertical(k))return k==ParkourModuleKind.WideStraight?.5f:1;
  bool chain=k==ParkourModuleKind.PrecisionGauntlet||k==ParkourModuleKind.CombinedVerticalParkour;
  if(phrase.section==MusicSectionKind.LowEnergy)return chain?quietComplexity*.2f:quietComplexity;
  if(phrase.section==MusicSectionKind.RisingEnergy)return k==ParkourModuleKind.TowerAscent||k==ParkourModuleKind.SquareSpiral||k==ParkourModuleKind.SquareStaircaseLeft||k==ParkourModuleKind.SquareStaircaseRight?4:1.5f;
  if(phrase.intensity>.64f)return chain?Mathf.Lerp(1.2f,5,difficulty):3;
  return chain?Mathf.Lerp(.2f,2,difficulty):2;
 }
}
}
