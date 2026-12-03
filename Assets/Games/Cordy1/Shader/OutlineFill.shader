Shader "Cordy1/SilverTree/OutlineFill" {
Properties {
 _Color ("Main Color", Color) = (1,1,1,1)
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
	gl_Position = mul(CORDY_MATRIX_MVP, v.vertex);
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
	UNITY_FOG_COORDS(1)
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float2 xlv_TEXCOORD0 = (float2)0;
	float4 tmpvar_1 = 0;
	float4 tmpvar_2 = 0;
	tmpvar_2 = (mul(CORDY_MATRIX_MVP, v.vertex));
	tmpvar_1.w = tmpvar_2.w;
	float4 tmpvar_3 = 0;
	tmpvar_3.w = 0.0;
	tmpvar_3.xyz = normalize(v.normal);
	tmpvar_1.xy = (tmpvar_2.xy + ((((tmpvar_2.w * normalize((mul(CORDY_MATRIX_MVP, tmpvar_3)).xy)) * 2.0) * _OutlineThickness) / _ScreenParams.xy));
	tmpvar_1.z = (tmpvar_2.z + 0.016);
	gl_Position = tmpvar_1;
	xlv_TEXCOORD0 = v.texcoord.xy;
	o.pos = CordyClipFromGL(gl_Position);
	UNITY_TRANSFER_FOG(o, o.pos);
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
	tmpvar_2 = lerp(tmpvar_1, _OutlineColor, ((float4)(_OutlineOpacity)));
	gl_FragColor = tmpvar_2;
	UNITY_APPLY_FOG(i.fogCoord, gl_FragColor);
	return gl_FragColor;
}
ENDCG


 }
}

}
