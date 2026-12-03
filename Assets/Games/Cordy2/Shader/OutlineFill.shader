Shader "Cordy2/SilverTree/OutlineFill" {
Properties {
 _Color ("Main Color", Color) = (1,1,1,1)
 _OutlineThickness ("Outline Thickness in Pixels", Float) = 1.15
 _OutlineColor ("Outline Color", Color) = (0,0,0,1)
}
SubShader { 
 Tags { "UseLOD"="true" }
 Pass {
  Name "HDFILL"
  Tags { "UseLOD"="true" }
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_fog
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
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
	UNITY_FOG_COORDS(0)
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	gl_Position = (mul(CORDY_MATRIX_MVP, v.vertex));
	o.pos = CordyClipFromGL(gl_Position);
	UNITY_TRANSFER_FOG(o, o.pos);
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	gl_FragColor = _Color;
	UNITY_APPLY_FOG(i.fogCoord, gl_FragColor);
	return gl_FragColor;
}
ENDCG


 }
 Pass {
  Name "HDOUTLINE"
  Tags { "UseLOD"="true" }
  Cull Off
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_fog
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
float4 _CustomScreenParams;
float _OutlineThickness;
float4 _OutlineColor;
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
	UNITY_FOG_COORDS(0)
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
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
	tmpvar_2.z = (tmpvar_3.z + (0.016 * _CustomScreenParams.w));
	gl_Position = tmpvar_2;
	o.pos = CordyClipFromGL(gl_Position);
	UNITY_TRANSFER_FOG(o, o.pos);
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	gl_FragColor = _OutlineColor;
	UNITY_APPLY_FOG(i.fogCoord, gl_FragColor);
	return gl_FragColor;
}
ENDCG


 }
}

}
