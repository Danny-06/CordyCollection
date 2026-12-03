Shader "Cordy2/Diffuse Tinted" {
Properties {
 _Color ("Main Color", Color) = (1,1,1,1)
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _Tint ("Tint Color", Color) = (0.404,0.5,1,0.5)
}
SubShader { 
 Tags { "RenderType"="Opaque" }
 Pass {
  Tags { "RenderType"="Opaque" }
  Fog { Mode Off }
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
sampler2D _MainTex;
float4 _Tint;
float4 _Color;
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
	float2 xlv_TEXCOORD0 : TEXCOORD0;
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float2 xlv_TEXCOORD0 = (float2)0;
	float2 tmpvar_1 = 0;
	float2 tmpvar_2 = 0;
	tmpvar_2 = v.texcoord.xy;
	tmpvar_1 = tmpvar_2;
	gl_Position = (mul(CORDY_MATRIX_MVP, v.vertex));
	xlv_TEXCOORD0 = tmpvar_1;
	o.pos = CordyClipFromGL(gl_Position);
	o.xlv_TEXCOORD0 = xlv_TEXCOORD0;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	float2 xlv_TEXCOORD0 = i.xlv_TEXCOORD0;
	float4 colorOut_1 = 0;
	float4 tmpvar_2 = 0;
	tmpvar_2 = (_Color * tex2D(_MainTex, xlv_TEXCOORD0));
	colorOut_1.w = tmpvar_2.w;
	colorOut_1.xyz = lerp(tmpvar_2.xyz, _Tint.xyz, _Tint.www);
	gl_FragColor = colorOut_1;
	return gl_FragColor;
}
ENDCG


 }
}

}
