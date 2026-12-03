Shader "SilverTree/OutlineMetallicRGBB_Black" {
Properties {
 _RColor ("Red Color", Color) = (1,0,0,1)
 _GColor ("Green Color", Color) = (0,1,0,1)
 _BColor ("Blue Color", Color) = (0,0,1,1)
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
	float4 tmpvar_1 = 0;
	float2 tmpvar_2 = 0;
	float3 tmpvar_3 = 0;
	float4 tmpvar_4 = 0;
	tmpvar_4 = (mul(CORDY_MATRIX_MVP, v.vertex));
	tmpvar_1.xyw = tmpvar_4.xyw;
	float4 tmpvar_5 = 0;
	tmpvar_5.w = 0.0;
	tmpvar_5.xyz = normalize(v.normal);
	float3 tmpvar_6 = 0;
	tmpvar_6 = (mul(CORDY_MATRIX_MVP, tmpvar_5)).xyz;
	tmpvar_3 = tmpvar_6;
	float2 tmpvar_7 = 0;
	tmpvar_7 = v.texcoord.xy;
	tmpvar_2 = tmpvar_7;
	tmpvar_1.z = (tmpvar_4.z + -0.05);
	gl_Position = tmpvar_1;
	xlv_TEXCOORD0 = tmpvar_2;
	xlv_TEXCOORD1 = tmpvar_3;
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
	float3 colorOut_1 = 0;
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
	float tmpvar_5 = 0;
	tmpvar_5 = -(normalize(xlv_TEXCOORD1).z);
	float4 tmpvar_6 = 0;
	tmpvar_6 = clamp(outcolor_2, 0.0, 1.0);
	float tmpvar_7 = 0;
	tmpvar_7 = (tmpvar_3.y + tmpvar_3.z);
	float tmpvar_8 = 0;
	tmpvar_8 = (tmpvar_7 * tmpvar_7);
	float arg2_9 = 0;
	arg2_9 = (tmpvar_6.w * 2.0);
	float3 tmpvar_10 = 0;
	tmpvar_10 = lerp(tmpvar_6.xyz, float3(0.0, 0.0, 0.0), ((float3)(clamp((tmpvar_8 * tmpvar_8), 0.0, 1.0))));
	float3 tmpvar_11 = 0;
	tmpvar_11 = (tmpvar_10 * lerp(1.0, ((1.25 - (tmpvar_5 * tmpvar_5)) + (1.5 * pow((tmpvar_5 * tmpvar_5), 8.0))), arg2_9));
	colorOut_1 = tmpvar_11;
	float4 tmpvar_12 = 0;
	tmpvar_12 = colorOut_1.xyzz;
	gl_FragColor = tmpvar_12;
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
	tmpvar_2.z = (tmpvar_4.z + -0.034);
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
	tmpvar_1 = tmpvar_5;
	gl_FragColor = tmpvar_1;
	return gl_FragColor;
}
ENDCG


 }
}

}
