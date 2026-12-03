Shader "Cordy/OutlineMetallicTintedRGBB" {
Properties {
 _Tint ("Tint Color", Color) = (0.404,0.5,1,0.5)
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _OutlineThickness ("Outline Thickness in Pixels", Float) = 1.15
 _OutlineOpacity ("Outline Opacity", Float) = 0.5
 _OutlineColor ("Outline Color", Color) = (0,0,0,1)
}
SubShader { 
 LOD 43
 Tags { "RenderType"="Opaque" }
 Pass {
  Name "HDFILL"
  Tags { "RenderType"="Opaque" }
  Fog { Mode Off }
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
sampler2D _MainTex;
float4 _Tint;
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
	tmpvar_3.w = 0.0;
	tmpvar_3.xyz = normalize(v.normal);
	float3 tmpvar_4 = 0;
	tmpvar_4 = (mul(CORDY_MATRIX_MVP, tmpvar_3)).xyz;
	tmpvar_2 = tmpvar_4;
	float2 tmpvar_5 = 0;
	tmpvar_5 = v.texcoord.xy;
	tmpvar_1 = tmpvar_5;
	gl_Position = (mul(CORDY_MATRIX_MVP, v.vertex));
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
	float4 tmpvar_1 = 0;
	float3 colorOut_2 = 0;
	float4 outcolor_3 = 0;
	float4 tmpvar_4 = 0;
	tmpvar_4 = tex2D(_MainTex, xlv_TEXCOORD0);
	float tmpvar_5 = 0;
	tmpvar_5 = (tmpvar_4.y + tmpvar_4.y);
	outcolor_3.x = tmpvar_4.z;
	outcolor_3.y = tmpvar_4.x;
	outcolor_3.z = (tmpvar_5 - 1.0);
	outcolor_3.w = tmpvar_5;
	if ((tmpvar_5 < 1.0))
	{
		outcolor_3.xy = (tmpvar_4.zx + (-0.125 * tmpvar_5));
		outcolor_3.z = (tmpvar_4.x - tmpvar_4.y);
	}
	{
	}
	float tmpvar_6 = 0;
	tmpvar_6 = -(normalize(xlv_TEXCOORD1).z);
	float4 tmpvar_7 = 0;
	tmpvar_7 = clamp(outcolor_3, 0.0, 1.0);
	float3 tmpvar_8 = 0;
	tmpvar_8 = (tmpvar_7.xyz * lerp(1.0, ((1.25 - (tmpvar_6 * tmpvar_6)) + (1.5 * pow((tmpvar_6 * tmpvar_6), 8.0))), tmpvar_7.w));
	colorOut_2 = tmpvar_8;
	float3 tmpvar_9 = 0;
	tmpvar_9 = lerp(colorOut_2, _Tint.xyz, _Tint.www);
	colorOut_2 = tmpvar_9;
	tmpvar_1 = tmpvar_9.xyzz;
	gl_FragColor = tmpvar_1;
	return gl_FragColor;
}
ENDCG


 }
 Pass {
  Name "HDOUTLINE"
  Tags { "RenderType"="Opaque" }
  Fog { Mode Off }
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
float4 _CustomScreenParams;
float _OutlineThickness;
float4 _OutlineColor;
float _OutlineOpacity;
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
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float2 xlv_TEXCOORD0 = (float2)0;
	float2 norm2d_1 = 0;
	float4 tmpvar_2 = 0;
	float2 tmpvar_3 = 0;
	float4 tmpvar_4 = 0;
	tmpvar_4 = (mul(CORDY_MATRIX_MVP, v.vertex));
	tmpvar_2.w = tmpvar_4.w;
	float4 tmpvar_5 = 0;
	tmpvar_5.w = 0.0;
	tmpvar_5.xyz = normalize(v.normal);
	float2 tmpvar_6 = 0;
	tmpvar_6 = (mul(CORDY_MATRIX_MVP, tmpvar_5)).xy;
	norm2d_1 = tmpvar_6;
	float2 tmpvar_7 = 0;
	tmpvar_7 = normalize(norm2d_1);
	tmpvar_2.xy = (tmpvar_4.xy + ((((tmpvar_4.w * tmpvar_7) * 2.0) * _OutlineThickness) * _CustomScreenParams.xy));
	tmpvar_2.z = (tmpvar_4.z + (0.016 * _CustomScreenParams.w));
	float2 tmpvar_8 = 0;
	tmpvar_8 = v.texcoord.xy;
	tmpvar_3 = tmpvar_8;
	gl_Position = tmpvar_2;
	xlv_TEXCOORD0 = tmpvar_3;
	o.pos = CordyClipFromGL(gl_Position);
	o.xlv_TEXCOORD0 = xlv_TEXCOORD0;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	float2 xlv_TEXCOORD0 = i.xlv_TEXCOORD0;
	float4 tmpvar_1 = 0;
	float4 outcolor_2 = 0;
	float4 tmpvar_3 = 0;
	tmpvar_3 = tex2D(_MainTex, xlv_TEXCOORD0);
	float tmpvar_4 = 0;
	tmpvar_4 = (tmpvar_3.y + tmpvar_3.y);
	outcolor_2.x = tmpvar_3.z;
	outcolor_2.y = tmpvar_3.x;
	outcolor_2.z = (tmpvar_4 - 1.0);
	outcolor_2.w = tmpvar_4;
	if ((tmpvar_4 < 1.0))
	{
		outcolor_2.xy = (tmpvar_3.zx + (-0.125 * tmpvar_4));
		outcolor_2.z = (tmpvar_3.x - tmpvar_3.y);
	}
	{
	}
	float4 tmpvar_5 = 0;
	tmpvar_5 = lerp(outcolor_2, _OutlineColor, ((float4)(_OutlineOpacity)));
	outcolor_2 = tmpvar_5;
	tmpvar_1 = tmpvar_5;
	gl_FragColor = tmpvar_1;
	return gl_FragColor;
}
ENDCG


 }
}

}
