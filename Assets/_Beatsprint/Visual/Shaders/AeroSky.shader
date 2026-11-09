Shader "Beatsprint/AeroSky" {
 Properties {
  _SkyColor("Zenith", Color) = (0.04,0.45,0.9,1)
  _HorizonColor("Horizon", Color) = (0.48,0.86,1,1)
  _BackdropStrength("Backdrop Intensity", Range(0,1)) = 0
  _WaveAmplitude("Large Wave Amplitude", Float) = 0.16
  _SkyMotion("Musical Motion", Float) = 0
  _BeatPulse("Beat", Float) = 0
  _AudioEnergy("Audio", Float) = 0
  _Overdrive("Multi Visualizer Density", Range(0,1)) = 0
  _BackdropPrimary("Primary", Color) = (0.02,0.8,1,1)
  _BackdropSecondary("Secondary", Color) = (1,0.1,0.55,1)
  _BackdropAccent("Accent", Color) = (0.8,1,0.1,1)
 }
 SubShader {
  Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" "RenderPipeline"="UniversalPipeline" }
  Cull Off ZWrite Off
  Pass {
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 3.5
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   CBUFFER_START(UnityPerMaterial)
    half4 _SkyColor;
    half4 _HorizonColor;
    half4 _BackdropPrimary, _BackdropSecondary, _BackdropAccent;
    float _BackdropStrength, _WaveAmplitude, _SkyMotion, _BeatPulse, _AudioEnergy;
    float _SkyWave[64];
    float _Overdrive;
    float4 _SpectrumA, _SpectrumB;
   CBUFFER_END
   struct Attributes {float4 positionOS:POSITION;};
   struct Varyings {float4 positionCS:SV_POSITION;float3 direction:TEXCOORD0;};
   Varyings vert(Attributes i) {Varyings o;o.positionCS=TransformObjectToHClip(i.positionOS.xyz);o.direction=i.positionOS.xyz;return o;}
   half4 frag(Varyings i):SV_Target {
    float3 d=normalize(i.direction);
    float h=d.y;
    float t=pow(saturate(h*.85+.15),.7);
    half3 baseColor=lerp(_HorizonColor.rgb,_SkyColor.rgb,t);
    float u=atan2(d.x,d.z), v=d.y, motion=_SkyMotion;
    float index=(u/6.2831853+.5)*63;
    int k=min(62,(int)index);
    float audio=lerp(_SkyWave[k],_SkyWave[k+1],frac(index));
    // Three huge ribbons wrap the whole sky, including the lower hemisphere visible
    // behind the floating road. Periodic angular functions avoid a hard panorama seam.
    float shape=sin(u*3+motion)*_WaveAmplitude;
    float waveA=abs(v-(-.38+shape+audio*.11));
    float waveB=abs(v-(.08+sin(u*2-motion*.6)*_WaveAmplitude*1.5));
    float waveC=abs(v-(-.72+sin(u*4+motion*.4)*_WaveAmplitude*.7));
    float thickness=.014+_BeatPulse*.009+_AudioEnergy*.009;
    float lineA=1-smoothstep(thickness,thickness+.012,waveA);
    float lineB=1-smoothstep(.009,.02,waveB);
    float lineC=1-smoothstep(.009,.025,waveC);
    float bandA=1-smoothstep(.06,.12,waveA);
    float bandB=1-smoothstep(.07,.15,waveB);
    half3 art=lerp(baseColor,_BackdropPrimary.rgb,bandA*.33);
    art=lerp(art,_BackdropSecondary.rgb,bandB*.3);
    art=lerp(art,_BackdropAccent.rgb,lineA*.7);
    art=lerp(art,lerp(_BackdropSecondary.rgb,half3(1,1,1),.3),lineB*.8);
    art=lerp(art,_BackdropPrimary.rgb,lineC*.8);
    // Large angular circles/echoes in the background, not physical props.
    float circle=dot(d,normalize(float3(.8,-.28,1)));
    float echo=abs(frac((circle+.025*sin(motion*.5))*6)-.5);
    float arcs=(1-smoothstep(.012,.035,echo))*smoothstep(.5,.7,circle);
    art=lerp(art,_BackdropSecondary.rgb,arcs*(.35+_BeatPulse*.15));
    float diagonal=.5+.5*sin(u*2+v*5-motion*.25);
    art=lerp(art,lerp(_HorizonColor.rgb,_BackdropPrimary.rgb,.3),diagonal*.18);
    // Simultaneous wallpaper layers: mirrored FFT towers, signal traces,
    // twin radial echoes, flowing chevrons and sweeping electronic bands.
    float cell=frac((u/6.2831853+.5)*64);
    int band=(int)floor((u/6.2831853+.5)*64)%8;
    float energy=band<4?_SpectrumA[band]:_SpectrumB[band-4];
    float barHeight=.07+energy*.24+_BeatPulse*.035;
    float bars=(1-smoothstep(.28,.42,abs(cell-.5)))*(1-smoothstep(barHeight,barHeight+.018,abs(v+.42)));
    float trace1=abs(v-(-.1+sin(u*12-motion*1.3)*(.04+_AudioEnergy*.04)+audio*.14));
    float trace2=abs(v-(-.76+sin(u*9+motion)*.06-audio*.11));
    float traces=1-smoothstep(.004,.014,min(trace1,trace2));
    float circle2=dot(d,normalize(float3(-.9,-.35,.75)));
    float radial=(1-smoothstep(.018,.045,abs(frac((circle2+_BeatPulse*.015)*10)-.5)))*smoothstep(.55,.8,circle2);
    float diagonalBand=abs(frac(u*1.5+v*2.5+motion*.08)-.5);
    float slashes=(1-smoothstep(.018,.045,diagonalBand))*.22;
    float dots=(1-smoothstep(.06,.15,length(float2(frac(u*10)-.5,frac(v*15)-.5))))*.18;
    half3 driven=lerp(art,_BackdropPrimary.rgb*.7+_BackdropAccent.rgb*.3,bars*.6);
    driven=lerp(driven,_BackdropSecondary.rgb,traces*.8);
    driven=lerp(driven,_BackdropAccent.rgb,radial*.55);
    driven=lerp(driven,_BackdropSecondary.rgb,slashes);
    driven=lerp(driven,half3(.85,1,1),dots);
    art=lerp(art,driven,saturate(_Overdrive));
    return half4(lerp(baseColor,art,saturate(_BackdropStrength)),1);
   }
   ENDHLSL
  }
 }
}
