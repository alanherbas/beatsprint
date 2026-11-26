using UnityEngine;
namespace Beatsprint.Parkour.Generation {
public enum NovaCameraFacingMode { Fixed,SpinYaw,FaceCamera }
[CreateAssetMenu(menuName="Beatsprint/Parkour/NOVA Visual Settings")]
public sealed class ParkourNovaVisualSettings : ScriptableObject {
 [Range(.2f,1)]public float novaVisualScale=.62f;
 [Range(0,.1f)]public float novaHoverAmplitude=.035f;
 [Range(0,180)]public float novaRotationSpeed=45;
 [Tooltip("Visual breathing only; does not scale the collection collider.")]
 [Range(0,.12f)]public float novaScaleBreathAmplitude=.065f;
 [Range(1,6)]public float novaScaleBreathPeriodSeconds=2.8f;
 [Range(0,2)]public float novaEmissionIntensity=.65f;
 [Range(0,.4f)]public float novaGroundClearance=.16f;
 public NovaCameraFacingMode novaCameraFacingMode=NovaCameraFacingMode.SpinYaw;
}
}
