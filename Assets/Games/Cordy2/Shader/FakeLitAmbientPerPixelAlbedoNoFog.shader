Shader "Cordy2/AlbedoFakeLitWithAmbientPerPixelNoFog" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _LightColor ("Light Color", Color) = (0.25,0.25,0.25,0)
 _Ambient ("Ambient Color", Color) = (0,0,0,0)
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
float4 _CustomScreenParams;
float4 _CordyParams;
float4 _LightColor;
float4 _Ambient;
sampler2D _MainTex;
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
	float3 xlv_TEXCOORD1 : TEXCOORD1;
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float2 xlv_TEXCOORD0 = (float2)0;
	float3 xlv_TEXCOORD1 = (float3)0;
	float2 tmpvar_1 = 0;
	float3 tmpvar_2 = 0;
	float4 tmpvar_3 = 0;
	tmpvar_3 = (mul(CORDY_MATRIX_MVP, v.vertex));
	float2 tmpvar_4 = 0;
	tmpvar_4 = v.texcoord.xy;
	tmpvar_1 = tmpvar_4;
	float3 tmpvar_5 = 0;
	tmpvar_5.yz = float2(1.0, 0.5);
	tmpvar_5.x = _CustomScreenParams.z;
	float3 tmpvar_6 = 0;
	tmpvar_6 = (tmpvar_5 * 8.0);
	float3 tmpvar_7 = 0;
	tmpvar_7 = (((tmpvar_3.xyz / tmpvar_3.w) - _CordyParams.xyz) * tmpvar_6);
	tmpvar_2 = tmpvar_7;
	gl_Position = tmpvar_3;
	xlv_TEXCOORD0 = tmpvar_1;
	xlv_TEXCOORD1 = tmpvar_2;
	o.pos = CordyClipFromGL(gl_Position);
	o.xlv_TEXCOORD0 = xlv_TEXCOORD0;
	o.xlv_TEXCOORD1 = xlv_TEXCOORD1;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	float2 xlv_TEXCOORD0 = i.xlv_TEXCOORD0;
	float3 xlv_TEXCOORD1 = i.xlv_TEXCOORD1;
	float tmpvar_1 = 0;
	float tmpvar_2 = 0;
	tmpvar_2 = sqrt(dot(xlv_TEXCOORD1, xlv_TEXCOORD1));
	tmpvar_1 = (8.8 - tmpvar_2);
	float4 tmpvar_3 = 0;
	tmpvar_3 = clamp((tmpvar_1 * _LightColor), 0.0, 1.0);
	float4 tmpvar_4 = 0;
	tmpvar_4 = (tex2D(_MainTex, xlv_TEXCOORD0) * (_Ambient + tmpvar_3));
	gl_FragColor = tmpvar_4;
	return gl_FragColor;
}
ENDCG


 }
}

}
