Shader "Beatsprint/Aero Surface" {
 Properties { _BaseColor("Surface",Color)=(.3,.65,.9,1) _EmissionColor("Musical accent",Color)=(0,0,0,1) _Smoothness("Gloss",Range(0,1))=.7 _Metallic("Metal",Range(0,1))=.18 _WallRunSurface("Wall running",Float)=0 _WallVariant("Wall finish",Float)=0 }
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
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
   CBUFFER_START(UnityPerMaterial)
   half4 _BaseColor;half4 _EmissionColor;half _Smoothness;half _Metallic;half _WallRunSurface;half _WallVariant;
   CBUFFER_END
   float _BSNightAmount;
   struct Attributes {float4 positionOS:POSITION;float3 normalOS:NORMAL;UNITY_VERTEX_INPUT_INSTANCE_ID};
   struct Varyings {float4 positionCS:SV_POSITION;float3 positionWS:TEXCOORD0;half3 normalWS:TEXCOORD1;half fog:TEXCOORD2;UNITY_VERTEX_INPUT_INSTANCE_ID UNITY_VERTEX_OUTPUT_STEREO};
   Varyings Vert(Attributes a){Varyings o=(Varyings)0;UNITY_SETUP_INSTANCE_ID(a);UNITY_TRANSFER_INSTANCE_ID(a,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);VertexPositionInputs p=GetVertexPositionInputs(a.positionOS.xyz);o.positionCS=p.positionCS;o.positionWS=p.positionWS;o.normalWS=TransformObjectToWorldNormal(a.normalOS);o.fog=ComputeFogFactor(o.positionCS.z);return o;}
   half4 Frag(Varyings a):SV_Target {UNITY_SETUP_INSTANCE_ID(a);UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(a);
    half3 n=NormalizeNormalPerPixel(a.normalWS);float2 uv=abs(n.y)>.6?a.positionWS.xz:abs(n.x)>.6?a.positionWS.zy:a.positionWS.xy;
    // Inlaid panels and thin printed rhythm marks, not displacement or collision geometry.
    float2 grid=abs(frac(uv*.45)-.5);float2 aa=max(fwidth(uv*.45),.001);float seam=1-smoothstep(.014,.014+max(aa.x,aa.y),min(grid.x,grid.y));float stripe=1-smoothstep(.012,.025,abs(frac(uv.x*.12+uv.y*.12)-.5));
    SurfaceData surface=(SurfaceData)0;surface.albedo=_BaseColor.rgb*(.91+seam*.09)+half3(.02,.04,.05)*stripe;float chevron=1-smoothstep(.04,.13,abs(frac(uv.y*.6+abs(frac(uv.x*.3)-.5))-.5));half3 wallTint=_WallVariant<.5?half3(.02,.8,1):_WallVariant<1.5?half3(1,.03,.45):half3(.55,1,.01);surface.albedo=lerp(surface.albedo,wallTint*(.3+chevron*.7),_WallRunSurface*.8);surface.metallic=_Metallic;surface.smoothness=_Smoothness;surface.normalTS=half3(0,0,1);surface.occlusion=1;surface.alpha=1;surface.emission=wallTint*chevron*_WallRunSurface*(.45+_BSNightAmount*4)+_BaseColor.rgb*seam*_BSNightAmount*.9+_EmissionColor.rgb*(.28+seam*.8)+_BaseColor.rgb*seam*.055;
    InputData data=(InputData)0;data.positionWS=a.positionWS;data.normalWS=n;data.viewDirectionWS=GetWorldSpaceNormalizeViewDir(a.positionWS);data.shadowCoord=TransformWorldToShadowCoord(a.positionWS);data.bakedGI=SampleSH(n);data.normalizedScreenSpaceUV=GetNormalizedScreenSpaceUV(a.positionCS);data.shadowMask=half4(1,1,1,1);
    half4 color=UniversalFragmentPBR(data,surface);color.rgb=MixFog(color.rgb,a.fog);return color;
   }
   ENDHLSL
  }
  UsePass "Universal Render Pipeline/Lit/ShadowCaster"
  UsePass "Universal Render Pipeline/Lit/DepthOnly"
 }
}
