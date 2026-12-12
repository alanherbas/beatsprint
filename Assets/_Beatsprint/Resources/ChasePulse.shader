Shader "Beatsprint/Chase Energy" {
 Properties {_BaseColor("Danger",Color)=(1,.03,.25,.4) _MusicPhase("Song time",Float)=0 _Pulse("Beat",Float)=0 _Warning("Approach",Float)=0}
 SubShader {Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent"} Pass {Cull Off ZWrite Off ZTest LEqual Blend SrcAlpha One
 HLSLPROGRAM
 #pragma vertex Vert
 #pragma fragment Frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 CBUFFER_START(UnityPerMaterial)
 half4 _BaseColor;float _MusicPhase;half _Pulse;half _Warning;
 CBUFFER_END
 struct A {float4 vertex:POSITION;};struct V {float4 vertex:SV_POSITION;float2 uv:TEXCOORD0;};
 V Vert(A a){V o;o.vertex=TransformObjectToHClip(a.vertex.xyz);o.uv=a.vertex.xy+.5;return o;}
 half4 Frag(V i):SV_Target {float2 p=i.uv;float border=pow(saturate(abs(p.x-.5)*2),8)+pow(saturate(abs(p.y-.5)*2),10);float scan=pow(saturate(sin(p.y*90-_MusicPhase*5)),18);float diagonal=pow(saturate(sin((p.x*5+p.y*2-_MusicPhase*.35)*6.283)),22);float cell=1-smoothstep(.035,.06,abs(frac(p.x*22+floor(p.y*10)*.5)-.5));float wave=pow(saturate(1-abs(p.y-frac(_MusicPhase*.17))*10),4);float pattern=scan*.38+diagonal*.3+cell*.13+wave*.7+border*.6;float fade=smoothstep(0,.05,p.x)*smoothstep(0,.05,1-p.x)*smoothstep(0,.04,p.y)*smoothstep(0,.04,1-p.y);float alpha=_BaseColor.a*fade*(.09+pattern*.9+_Pulse*.14);return half4(lerp(_BaseColor.rgb,half3(1,.7,.9),pattern*.45)*(1+_Pulse*.4),alpha);}
 ENDHLSL }
 }
}
