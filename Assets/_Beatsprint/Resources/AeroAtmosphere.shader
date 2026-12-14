Shader "Beatsprint/Aero Atmosphere" {
Properties{_BaseColor("Tint",Color)=(.1,.6,1,.25) _Phase("Music time",Float)=0 _Pulse("Pulse",Float)=0 _Mode("Mode",Float)=0}
SubShader{Tags{"RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent"} Pass{Blend SrcAlpha OneMinusSrcAlpha ZWrite Off ZTest LEqual Cull Off
HLSLPROGRAM
#pragma vertex Vert
#pragma fragment Frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
CBUFFER_START(UnityPerMaterial)
half4 _BaseColor;float _Phase,_Pulse,_Mode;
CBUFFER_END
struct A{float4 positionOS:POSITION;float2 uv:TEXCOORD0;};struct V{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};
V Vert(A a){V v;v.pos=TransformObjectToHClip(a.positionOS.xyz);v.uv=a.uv;return v;}
float hash21(float2 p){return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453);}
float noise21(float2 p){float2 i=floor(p),f=frac(p);f=f*f*(3-2*f);return lerp(lerp(hash21(i),hash21(i+float2(1,0)),f.x),lerp(hash21(i+float2(0,1)),hash21(i+1),f.x),f.y);}
half4 Frag(V v):SV_Target{float edge=saturate(1-length((v.uv-.5)*2));float wave=.85+.15*sin(v.uv.x*18+v.uv.y*12+_Phase*.3);float alpha=_Mode>1.5?1:_Mode<.5?pow(edge,.7)*lerp(.3,1,smoothstep(.15,.8,noise21(v.uv*7+_Phase*.007)+noise21(v.uv*17-_Phase*.004)*.3)):saturate(1-v.uv.y)*(.55+.45*sin(v.uv.x*9+_Phase*.25));return half4(_BaseColor.rgb*(1+_Pulse*.2),_BaseColor.a*alpha);}
ENDHLSL}}}
