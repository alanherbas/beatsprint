using System;
using UnityEngine;
namespace Beatsprint.Parkour {
public enum ChaseRecoveryBehavior { ExpectedPace,RestoreLeadSmoothly }
[Serializable]public sealed class ChasePressureParameters {
 [Min(.1f)]public float targetLeadTime=5,minimumLeadTime=2.5f,maximumChaseSpeed=5;
 [Min(.1f)]public float chaseAcceleration=.9f,chaseDeceleration=1.8f;
 [Range(1,2)]public float backtrackingPressureMultiplier=1.3f;
 [Range(.5f,1.2f)]public float expectedPaceInfluence=.95f;
 [Range(0,1)]public float excessLeadPressure=.35f;
 public ChaseRecoveryBehavior recoveryBehavior=ChaseRecoveryBehavior.RestoreLeadSmoothly;
 static bool Finite(float value)=>!float.IsNaN(value)&&!float.IsInfinity(value);
 public void Validate(){if(!Finite(targetLeadTime)||!Finite(minimumLeadTime)||!Finite(maximumChaseSpeed)||!Finite(chaseAcceleration)||!Finite(chaseDeceleration)||!Finite(backtrackingPressureMultiplier)||!Finite(expectedPaceInfluence)||!Finite(excessLeadPressure)||expectedPaceInfluence<.5f||expectedPaceInfluence>1.2f||excessLeadPressure<0||excessLeadPressure>1||targetLeadTime<1||minimumLeadTime<=0||minimumLeadTime>=targetLeadTime||maximumChaseSpeed<1||maximumChaseSpeed>8||chaseAcceleration<=0||chaseDeceleration<=0||backtrackingPressureMultiplier<1||backtrackingPressureMultiplier>2)throw new ArgumentException("Invalid chase pressure time/speed/acceleration ranges.");}
}
[CreateAssetMenu(menuName="Beatsprint/Parkour/Chase Pressure")]
public sealed class ChasePressureSettings : ScriptableObject {public ChasePressureParameters parameters=new ChasePressureParameters();}
public static class ChasePressureModel {
 public static float Step(ChasePressureParameters p,float speed,float lead,float playerRate,float expectedRate,float baseSpeed,float difficulty,bool difficult,float dt){
  expectedRate=Mathf.Max(.5f,expectedRate);float leadTime=lead/expectedRate;
  float desired=Mathf.Max(baseSpeed*difficulty,expectedRate*p.expectedPaceInfluence);
  desired+=Mathf.Max(0,leadTime-p.targetLeadTime)*p.excessLeadPressure;
  if(playerRate<-.15f)desired*=p.backtrackingPressureMultiplier;
  if(p.recoveryBehavior==ChaseRecoveryBehavior.RestoreLeadSmoothly&&leadTime<p.minimumLeadTime)desired=Mathf.Min(desired,expectedRate*.75f);
  if(difficult)desired=Mathf.Min(desired,Mathf.Max(speed,expectedRate*.85f)); // no new pressure spike during a manoeuvre
  desired=Mathf.Clamp(desired,.5f,p.maximumChaseSpeed);
  return Mathf.MoveTowards(speed,desired,(desired>speed?p.chaseAcceleration:p.chaseDeceleration)*dt);
 }
}
}
