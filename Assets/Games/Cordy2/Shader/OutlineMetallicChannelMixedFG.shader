Shader "SilverTree/OutlineMetallicChannelMixedFG" {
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
 Tags { "UseLOD"="true" }
 Pass {
  Name "HDFILL"
  Tags { "UseLOD"="true" }
  Fog { Mode Off }
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
float4 _CustomScreenParams;
sampler2D _MainTex;
float4 _RColor;
float4 _GColor;
float4 _BColor;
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
	float4 tmpvar_2 = 0;
	tmpvar_2 = (mul(CORDY_MATRIX_MVP, v.vertex));
	tmpvar_1.xyw = tmpvar_2.xyw;
	float4 tmpvar_3 = 0;
	tmpvar_3.w = 0.0;
	tmpvar_3.xyz = normalize(v.normal);
	tmpvar_1.z = (tmpvar_2.z + (-0.05 * _CustomScreenParams.w));
	gl_Position = tmpvar_1;
	xlv_TEXCOORD0 = v.texcoord.xy;
	xlv_TEXCOORD1 = (mul(CORDY_MATRIX_MVP, tmpvar_3)).xyz;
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
	float4 texcol_1 = 0;
	float tmpvar_2 = 0;
	tmpvar_2 = -(normalize(xlv_TEXCOORD1).z);
	float4 tmpvar_3 = 0;
	tmpvar_3 = tex2D(_MainTex, xlv_TEXCOORD0);
	texcol_1 = tmpvar_3;
	float3 tmpvar_4 = 0;
	float3 tmpvar_5 = 0;
	float3 tmpvar_6 = 0;
	tmpvar_4 = _RColor.xyz;
	tmpvar_5 = _GColor.xyz;
	tmpvar_6 = _BColor.xyz;
	float3x3 tmpvar_7 = (float3x3)0;
	tmpvar_7[0][0] = tmpvar_4.x;
	tmpvar_7[1][0] = tmpvar_5.x;
	tmpvar_7[2][0] = tmpvar_6.x;
	tmpvar_7[0][1] = tmpvar_4.y;
	tmpvar_7[1][1] = tmpvar_5.y;
	tmpvar_7[2][1] = tmpvar_6.y;
	tmpvar_7[0][2] = tmpvar_4.z;
	tmpvar_7[1][2] = tmpvar_5.z;
	tmpvar_7[2][2] = tmpvar_6.z;
	float4 tmpvar_8 = 0;
	tmpvar_8 = (lerp(texcol_1.xyz, (mul(texcol_1.xyz, tmpvar_7)), texcol_1.www) * lerp(1.0, ((1.25 - (tmpvar_2 * tmpvar_2)) + (1.5 * pow((tmpvar_2 * tmpvar_2), 8.0))), texcol_1.w)).xyzz;
	gl_FragColor = tmpvar_8;
	return gl_FragColor;
}
ENDCG


 }
 Pass {
  Name "HDOUTLINE"
  Tags { "UseLOD"="true" }
  Cull Off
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
	float4 tmpvar_3 = 0;
	tmpvar_3 = (mul(CORDY_MATRIX_MVP, v.vertex));
	tmpvar_2.w = tmpvar_3.w;
	float4 tmpvar_4 = 0;
	tmpvar_4.w = 0.0;
	tmpvar_4.xyz = normalize(v.normal);
	float2 tmpvar_5 = 0;
	tmpvar_5 = (mul(CORDY_MATRIX_MVP, tmpvar_4)).xy;
	norm2d_1 = tmpvar_5;
	float2 tmpvar_6 = 0;
	tmpvar_6 = normalize(norm2d_1);
	tmpvar_2.xy = (tmpvar_3.xy + ((((tmpvar_3.w * tmpvar_6) * 2.0) * _OutlineThickness) * _CustomScreenParams.xy));
	tmpvar_2.z = (tmpvar_3.z + (-0.05 * _CustomScreenParams.w));
	tmpvar_2.z = (tmpvar_2.z + (0.016 * _CustomScreenParams.w));
	gl_Position = tmpvar_2;
	xlv_TEXCOORD0 = v.texcoord.xy;
	o.pos = CordyClipFromGL(gl_Position);
	o.xlv_TEXCOORD0 = xlv_TEXCOORD0;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	float2 xlv_TEXCOORD0 = i.xlv_TEXCOORD0;
	float4 tmpvar_1 = 0;
	tmpvar_1 = tex2D(_MainTex, xlv_TEXCOORD0);
	float4 tmpvar_2 = 0;
	tmpvar_2 = lerp(tmpvar_1, _OutlineColor, ((float4)(_OutlineOpacity))).xyzz;
	gl_FragColor = tmpvar_2;
	return gl_FragColor;
}
ENDCG


 }
}

}
