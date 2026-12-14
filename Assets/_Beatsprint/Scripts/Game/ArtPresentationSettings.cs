using UnityEngine;
namespace Beatsprint.Game {
[CreateAssetMenu(menuName="Beatsprint/Art/Presentation")]
public sealed class ArtPresentationSettings:ScriptableObject {
 [Header("Menu and accessibility")][Range(40,200)]public float menuBpm=134;
 [Range(0,1)]public float visualIntensity=.75f;public bool reducedFlashes;
 [Range(.1f,.45f)]public float ziplineEdgeOffset=.3f;
 [Header("Previews")][Range(.1f,1)]public float previewDebounce=.28f;
 [Range(.1f,1)]public float previewFade=.3f;[Range(.1f,.8f)]public float previewStartFraction=.42f;
 [Range(5,20)]public float previewSeconds=18;
 [Header("Initial level reveal")][Range(0,8)]public float introSeconds=4.4f;
 [Range(2,4)]public float victorySeconds=2.8f;
 [Range(0,3)]public float nightCharacterRim=1.8f;
 [Range(16,120)]public int skylineBuildings=72;
 [Range(0,16)]public int distantBeams=10;
 [Range(0,.22f)]public float whiteBeatVignette=.11f;
 [Header("World decor budgets")][Range(8,96)]public int decorStations=48;
 [Range(30,160)]public float decorDistance=85;
 [Header("World moods — deterministic bars, not an inferred drop detector")]
 [Min(4)]public int barsPerMood=8;
 [Range(.5f,5)]public float moodTransitionSeconds=2;
 [Range(0,1)]public float nightAmbient=.13f;
 [Header("Club lights — real URP spotlights, no shadows")]
 [Range(0,8)]public int maximumSpotLights=8;
 [Range(2,60)]public float spotIntensity=28;
 [Range(15,80)]public float spotRange=42;
 [Range(25,95)]public float spotAngle=64;
 [Range(0,30)]public float spotSweepDegrees=18;
 [Range(.1f,.9f)]public float lowerMistOpacity=.65f;
 static ArtPresentationSettings cached;public static ArtPresentationSettings Current {get {if(!cached)cached=Resources.Load<ArtPresentationSettings>("ArtPresentation");if(!cached){cached=CreateInstance<ArtPresentationSettings>();cached.hideFlags=HideFlags.HideAndDontSave;}return cached;}}
}
}
