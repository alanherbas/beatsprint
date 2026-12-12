Shader "Beatsprint/UI/Premium Glass" {
 Properties { [PerRendererData]_MainTex("Texture",2D)="white"{} _Color("Tint",Color)=(1,1,1,1) _StencilComp("Stencil Comp",Float)=8 _Stencil("Stencil",Float)=0 _StencilOp("Stencil Op",Float)=0 _StencilWriteMask("Write",Float)=255 _StencilReadMask("Read",Float)=255 _ColorMask("Mask",Float)=15 [Toggle(UNITY_UI_ALPHACLIP)]_UseUIAlphaClip("Clip",Float)=0 }
 SubShader {Tags {"Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "CanUseSpriteAtlas"="True"}
 Stencil {Ref [_Stencil] Comp [_StencilComp] Pass [_StencilOp] ReadMask [_StencilReadMask] WriteMask [_StencilWriteMask]}
 Cull Off Lighting Off ZWrite Off ZTest [unity_GUIZTestMode] Blend SrcAlpha OneMinusSrcAlpha ColorMask [_ColorMask]
 Pass {HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
 #pragma multi_compile_local _ UNITY_UI_ALPHACLIP
 #include "UnityCG.cginc"
 #include "UnityUI.cginc"
 struct appdata {float4 vertex:POSITION;float4 color:COLOR;float2 uv:TEXCOORD0;};struct v2f {float4 vertex:SV_POSITION;float4 color:COLOR;float2 uv:TEXCOORD0;float4 world:TEXCOORD1;};
 sampler2D _MainTex;float4 _Color,_ClipRect;
 v2f vert(appdata v){v2f o;o.world=v.vertex;o.vertex=UnityObjectToClipPos(v.vertex);o.color=v.color*_Color;o.uv=v.uv;return o;}
 fixed4 frag(v2f i):SV_Target {float2 uv=i.uv;float edge=min(min(uv.x,1-uv.x),min(uv.y,1-uv.y));float rim=1-smoothstep(.005,.021,edge);float gloss=pow(saturate(uv.y),9)*.42+exp(-pow((uv.y-.73)*17,2))*.10;float engraving=step(.98,frac(uv.x*36+uv.y*2))*.018;
 float3 c=i.color.rgb*(.78+uv.y*.24)+float3(.18,.31,.42)*gloss; c=lerp(c,float3(.72,.96,1),rim*.42);c+=engraving;float alpha=i.color.a*tex2D(_MainTex,uv).a;
 #ifdef UNITY_UI_CLIP_RECT
 alpha*=UnityGet2DClipping(i.world.xy,_ClipRect);
 #endif
 #ifdef UNITY_UI_ALPHACLIP
 clip(alpha-.001);
 #endif
 return fixed4(c,alpha);}
 ENDHLSL}
 }
}
