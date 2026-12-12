using UnityEngine;
using UnityEngine.Audio;
namespace Beatsprint.Parkour {
[CreateAssetMenu(menuName="Beatsprint/Parkour Rhythm Feel")]
public sealed class ParkourRhythmFeelSettings : ScriptableObject {
 [Header("Optional rhythm feedback — seconds, full beats only")]
 [Range(.01f,.1f)] public float perfectWindow=.05f;
 [Range(.05f,.2f)] public float goodWindow=.12f;
 [Tooltip("Small timing allowance; GOOD remains wider. Does not change music tempo.")][Range(1,1.2f)] public float perfectWindowScale=1.12f;
 public float EffectivePerfectWindow=>Mathf.Min(perfectWindow*perfectWindowScale,goodWindow*.9f);
 [Range(1,1.5f)] public float perfectMultiplier=1.25f,goodMultiplier=1.12f;
 public bool enableStyleScore,showActionLabel;
 [Header("Action effects — visual only")]
 [Range(.15f,.8f)] public float ringDuration=.42f;
 [Range(.2f,1.5f)] public float ringRadius=1.05f;
 [Range(0,2)] public float emissionAccent=.65f;
 [Range(.05f,.5f)] public float pulseDecay=.18f;
 [Range(0,20)] public float earMotionDegrees=9;
 [Range(0,.05f)] public float idleBob=.018f;
 public Color freeColor=new Color(.1f,.85f,1),goodColor=new Color(.9f,.35f,.8f),perfectColor=new Color(.65f,1,.2f);
 [Header("Audio — independent gain layers, no music pitch changes")]
 [Range(0,1)] public float sfxVolume=.55f,musicVolume=.75f,rhythmFeedbackVolume=.35f,uiVolume=.5f;
 [Range(1,8)] public int maximumSimultaneousSfx=6;
 public AudioClip jumpSfx,landingSfx,slideSfx,bounceSfx,perfectSfx;
 public AudioClip landHardSfx,ledgeGrabSfx,climbSfx,goodSfx,novaCollectSfx,checkpointSfx,deathSfx;
 [Header("Optional existing mixer groups — otherwise independent per-source gains")]
 public AudioMixerGroup musicGroup,gameplayGroup,rhythmGroup,uiGroup;
 [Range(0,.15f)] public float sameSoundCooldown=.04f;
 [Range(8,18)] public float hardLandingSfxSpeed=11.5f;
 [Header("Visible rhythm HUD")]
 public bool showRhythmHud=true;
 [Range(.35f,1.5f)] public float judgementDuration=.8f;
 [HideInInspector] public bool synthesizeMissingSfx; // Legacy serialized field; 05.1b uses assigned clips.
 [Header("Debug")]
 public bool showDebugPanel;
 void OnValidate(){goodWindow=Mathf.Max(perfectWindow,goodWindow);}
}
}
