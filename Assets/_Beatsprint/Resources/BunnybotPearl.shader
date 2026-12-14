Shader "Beatsprint/Bunnybot Pearl" {
 Properties { _BaseColor("Surface",Color)=(.94,.98,1,1) _EmissionColor("Musical accent",Color)=(0,0,0,1) _Smoothness("Gloss",Range(0,1))=.91 _Metallic("Metal",Range(0,1))=.08 _RimColor("Acrylic edge tint",Color)=(.01,.25,.9,1) _GradientStrength("Depth gradient",Range(0,1))=1 _DepthColor("Depth tint",Color)=(.008,.16,.88,1) }
 SubShader { Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
  Pass { Name "ForwardLit" Tags { "LightMode"="UniversalForward" }
   HLSLPROGRAM
   #pragma vertex Vert
   #pragma fragment Frag
   #pragma multi_compile_instancing
   #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
   #pragma multi_compile_fragment _ _SHADOWS_SOFT
   #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
   #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
   #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
   #pragma multi_compile_fog
   #define _CLEARCOAT 1
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
   CBUFFER_START(UnityPerMaterial)
   half4 _BaseColor;half4 _EmissionColor;half4 _RimColor;half4 _DepthColor;half _Smoothness;half _Metallic;half _GradientStrength;
   CBUFFER_END
   float _BSNightAmount,_BSCharacterRim;
   struct Attributes {float4 positionOS:POSITION;float3 normalOS:NORMAL;float4 color:COLOR;UNITY_VERTEX_INPUT_INSTANCE_ID};
   struct Varyings {float4 positionCS:SV_POSITION;float3 positionWS:TEXCOORD0;half3 normalWS:TEXCOORD1;half fog:TEXCOORD2;half pearl:TEXCOORD3;UNITY_VERTEX_INPUT_INSTANCE_ID UNITY_VERTEX_OUTPUT_STEREO};
   Varyings Vert(Attributes a){Varyings o=(Varyings)0;UNITY_SETUP_INSTANCE_ID(a);UNITY_TRANSFER_INSTANCE_ID(a,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);VertexPositionInputs p=GetVertexPositionInputs(a.positionOS.xyz);o.positionCS=p.positionCS;o.positionWS=p.positionWS;o.normalWS=TransformObjectToWorldNormal(a.normalOS);o.fog=ComputeFogFactor(o.positionCS.z);o.pearl=a.color.r;return o;}
   half4 Frag(Varyings a):SV_Target {UNITY_SETUP_INSTANCE_ID(a);UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(a);
    half3 n=NormalizeNormalPerPixel(a.normalWS);half rim=pow(1-saturate(dot(n,GetWorldSpaceNormalizeViewDir(a.positionWS))),3);
    SurfaceData surface=(SurfaceData)0;surface.albedo=lerp(_BaseColor.rgb,_DepthColor.rgb,saturate(a.pearl*_GradientStrength));surface.albedo=lerp(surface.albedo,_RimColor.rgb,rim*.45);surface.metallic=_Metallic;surface.smoothness=_Smoothness;surface.normalTS=half3(0,0,1);surface.occlusion=1;surface.alpha=1;surface.emission=_EmissionColor.rgb+_RimColor.rgb*(rim*.045+pow(1-saturate(dot(n,GetWorldSpaceNormalizeViewDir(a.positionWS))),1.65)*_BSNightAmount*_BSCharacterRim*2.2)+surface.albedo*(.06+_BSNightAmount*.14);surface.clearCoatMask=1;surface.clearCoatSmoothness=.97;
    InputData data=(InputData)0;data.positionWS=a.positionWS;data.normalWS=n;data.viewDirectionWS=GetWorldSpaceNormalizeViewDir(a.positionWS);data.shadowCoord=TransformWorldToShadowCoord(a.positionWS);data.bakedGI=SampleSH(n);data.normalizedScreenSpaceUV=GetNormalizedScreenSpaceUV(a.positionCS);data.shadowMask=half4(1,1,1,1);
    half4 color=UniversalFragmentPBR(data,surface);color.rgb=MixFog(color.rgb,a.fog);return color;
   }
   ENDHLSL
  }
  UsePass "Universal Render Pipeline/Lit/ShadowCaster"
  UsePass "Universal Render Pipeline/Lit/DepthOnly"
 }
}
