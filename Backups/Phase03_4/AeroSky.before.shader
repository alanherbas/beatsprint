Shader "Beatsprint/AeroSky" {
 Properties {
  _SkyColor("Zenith", Color) = (0.04,0.45,0.9,1)
  _HorizonColor("Horizon", Color) = (0.48,0.86,1,1)
 }
 SubShader {
  Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" "RenderPipeline"="UniversalPipeline" }
  Cull Off ZWrite Off
  Pass {
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   CBUFFER_START(UnityPerMaterial)
    half4 _SkyColor;
    half4 _HorizonColor;
   CBUFFER_END
   struct Attributes {float4 positionOS:POSITION;};
   struct Varyings {float4 positionCS:SV_POSITION;float3 direction:TEXCOORD0;};
   Varyings vert(Attributes i) {Varyings o;o.positionCS=TransformObjectToHClip(i.positionOS.xyz);o.direction=i.positionOS.xyz;return o;}
   half4 frag(Varyings i):SV_Target {
    float h=normalize(i.direction).y;
    float t=pow(saturate(h*.85+.15),.7);
    return half4(lerp(_HorizonColor.rgb,_SkyColor.rgb,t),1);
   }
   ENDHLSL
  }
 }
}
