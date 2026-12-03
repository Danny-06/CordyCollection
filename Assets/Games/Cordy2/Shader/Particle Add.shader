Shader "Cordy2/Particles/Additive" {
Properties {
 _TintColor ("Tint Color", Color) = (0.5,0.5,0.5,0.5)
 _MainTex ("Particle Texture", 2D) = "white" {}
 _InvFade ("Soft Particles Factor", Range(0.01,3)) = 1
}
SubShader { 
 Tags { "Queue"="Transparent" "IgnoreProjector"="true" "RenderType"="Transparent" }
 Pass {
  Tags { "Queue"="Transparent" "IgnoreProjector"="true" "RenderType"="Transparent" }
  ZWrite Off
  Cull Off
  Fog {
   Color (0,0,0,0)
  }
  Blend SrcAlpha One
  AlphaTest Greater 0.01
  ColorMask RGB
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_fog
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
float4 _MainTex_ST;
sampler2D _MainTex;
float4 _TintColor;
struct appdata
{
	float4 vertex : POSITION;
	float3 normal : NORMAL;
	float4 texcoord : TEXCOORD0;
	float4 texcoord1 : TEXCOORD1;
	float4 tangent : TANGENT;
	float4 color : COLOR;
};
struct v2f
{
	float4 pos : SV_POSITION;
	float4 xlv_COLOR : TEXCOORD0;
	float2 xlv_TEXCOORD0 : TEXCOORD1;
	UNITY_FOG_COORDS(2)
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float4 xlv_COLOR = (float4)0;
	float2 xlv_TEXCOORD0 = (float2)0;
	gl_Position = (mul(CORDY_MATRIX_MVP, v.vertex));
	xlv_COLOR = v.color;
	xlv_TEXCOORD0 = ((v.texcoord.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
	o.pos = CordyClipFromGL(gl_Position);
	UNITY_TRANSFER_FOG(o, o.pos);
	o.xlv_COLOR = xlv_COLOR;
	o.xlv_TEXCOORD0 = xlv_TEXCOORD0;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	float4 xlv_COLOR = i.xlv_COLOR;
	float2 xlv_TEXCOORD0 = i.xlv_TEXCOORD0;
	float4 tmpvar_1 = 0;
	tmpvar_1 = (((2.0 * xlv_COLOR) * _TintColor) * tex2D(_MainTex, xlv_TEXCOORD0));
	gl_FragColor = tmpvar_1;
	UNITY_APPLY_FOG_COLOR(i.fogCoord, gl_FragColor, fixed4(0, 0, 0, 0));
	return gl_FragColor;
}
ENDCG


 }
}

}
