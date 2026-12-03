// Upgrade NOTE: replaced 'unity_World2Shadow' with 'unity_WorldToShadow'

Shader "VertexLit" {
Properties {
 _Color ("Main Color", Color) = (1,1,1,1)
 _SpecColor ("Spec Color", Color) = (1,1,1,1)
 _Emission ("Emissive Color", Color) = (0,0,0,0)
 _Shininess ("Shininess", Range(0.01,1)) = 0.7
 _MainTex ("Base (RGB)", 2D) = "white" {}
}
SubShader { 
 LOD 100
 Tags { "RenderType"="Opaque" }
 Pass {
  Tags { "LightMode"="Vertex" "RenderType"="Opaque" }
  Lighting On
  SeparateSpecular On
  Material {
   Ambient [_Color]
   Diffuse [_Color]
   Emission [_Emission]
   Specular [_SpecColor]
   Shininess [_Shininess]
  }
  SetTexture [_MainTex] { combine texture * primary double, texture alpha * primary alpha }
 }
 Pass {
  Tags { "LightMode"="VertexLM" "RenderType"="Opaque" }
  BindChannels {
   Bind "vertex", Vertex
   Bind "normal", Normal
   Bind "texcoord1", TexCoord0
   Bind "texcoord", TexCoord1
  }
  SetTexture [unity_Lightmap] { Matrix [unity_LightmapMatrix] ConstantColor [_Color] combine texture * constant }
  SetTexture [_MainTex] { combine texture * previous double, texture alpha * primary alpha }
 }
 Pass {
  Tags { "LightMode"="VertexLMRGBM" "RenderType"="Opaque" }
  BindChannels {
   Bind "vertex", Vertex
   Bind "normal", Normal
   Bind "texcoord1", TexCoord0
   Bind "texcoord1", TexCoord1
   Bind "texcoord", TexCoord2
  }
  SetTexture [unity_Lightmap] { Matrix [unity_LightmapMatrix] combine texture * texture alpha double }
  SetTexture [unity_Lightmap] { ConstantColor [_Color] combine previous * constant }
  SetTexture [_MainTex] { combine texture * previous quad, texture alpha * primary alpha }
 }
 Pass {
  Name "SHADOWCASTER"
  Tags { "LightMode"="SHADOWCASTER" "ShadowSupport"="true" "RenderType"="Opaque" }
  Cull Off
  Fog { Mode Off }
  Offset 1, 1
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
float4 unity_LightShadowBias;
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
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float4 tmpvar_1 = 0;
	float4 tmpvar_2 = 0;
	tmpvar_2 = (mul(CORDY_MATRIX_MVP, v.vertex));
	tmpvar_1.xyw = tmpvar_2.xyw;
	tmpvar_1.z = (tmpvar_2.z + unity_LightShadowBias.x);
	tmpvar_1.z = lerp(tmpvar_1.z, max(tmpvar_1.z, (tmpvar_2.w * -1.0)), unity_LightShadowBias.y);
	gl_Position = tmpvar_1;
	o.pos = CordyClipFromGL(gl_Position);
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	return gl_FragColor;
}
ENDCG


 }
 Pass {
  Name "SHADOWCOLLECTOR"
  Tags { "LightMode"="SHADOWCOLLECTOR" "RenderType"="Opaque" }
  Fog { Mode Off }
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
float4x4 unity_WorldToShadow[4];
float4 _LightSplitsNear;
float4 _LightSplitsFar;
float4 _LightShadowData;
sampler2D _ShadowMapTexture;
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
	float3 xlv_TEXCOORD0 : TEXCOORD0;
	float3 xlv_TEXCOORD1 : TEXCOORD1;
	float3 xlv_TEXCOORD2 : TEXCOORD2;
	float3 xlv_TEXCOORD3 : TEXCOORD3;
	float4 xlv_TEXCOORD4 : TEXCOORD4;
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float3 xlv_TEXCOORD0 = (float3)0;
	float3 xlv_TEXCOORD1 = (float3)0;
	float3 xlv_TEXCOORD2 = (float3)0;
	float3 xlv_TEXCOORD3 = (float3)0;
	float4 xlv_TEXCOORD4 = (float4)0;
	float4 tmpvar_1 = 0;
	float4 tmpvar_2 = 0;
	tmpvar_2 = (mul(unity_ObjectToWorld, v.vertex));
	tmpvar_1.xyz = tmpvar_2.xyz;
	tmpvar_1.w = -((mul(UNITY_MATRIX_MV, v.vertex)).z);
	gl_Position = (mul(CORDY_MATRIX_MVP, v.vertex));
	xlv_TEXCOORD0 = (glsl_col4(unity_WorldToShadow, 0) * tmpvar_2).xyz;
	xlv_TEXCOORD1 = (glsl_col4(unity_WorldToShadow, 1) * tmpvar_2).xyz;
	xlv_TEXCOORD2 = (glsl_col4(unity_WorldToShadow, 2) * tmpvar_2).xyz;
	xlv_TEXCOORD3 = (glsl_col4(unity_WorldToShadow, 3) * tmpvar_2).xyz;
	xlv_TEXCOORD4 = tmpvar_1;
	o.pos = CordyClipFromGL(gl_Position);
	o.xlv_TEXCOORD0 = xlv_TEXCOORD0;
	o.xlv_TEXCOORD1 = xlv_TEXCOORD1;
	o.xlv_TEXCOORD2 = xlv_TEXCOORD2;
	o.xlv_TEXCOORD3 = xlv_TEXCOORD3;
	o.xlv_TEXCOORD4 = xlv_TEXCOORD4;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	float3 xlv_TEXCOORD0 = i.xlv_TEXCOORD0;
	float3 xlv_TEXCOORD1 = i.xlv_TEXCOORD1;
	float3 xlv_TEXCOORD2 = i.xlv_TEXCOORD2;
	float3 xlv_TEXCOORD3 = i.xlv_TEXCOORD3;
	float4 xlv_TEXCOORD4 = i.xlv_TEXCOORD4;
	float4 tmpvar_1 = 0;
	float4 res_2 = 0;
	float4 zFar_3 = 0;
	float4 zNear_4 = 0;
	bool4 tmpvar_5 = 0;
	tmpvar_5 = greaterThanEqual(xlv_TEXCOORD4.wwww, _LightSplitsNear);
	float4 tmpvar_6 = 0;
	tmpvar_6 = ((float4)(tmpvar_5));
	zNear_4 = tmpvar_6;
	bool4 tmpvar_7 = 0;
	tmpvar_7 = lessThan(xlv_TEXCOORD4.wwww, _LightSplitsFar);
	float4 tmpvar_8 = 0;
	tmpvar_8 = ((float4)(tmpvar_7));
	zFar_3 = tmpvar_8;
	float4 tmpvar_9 = 0;
	tmpvar_9 = (zNear_4 * zFar_3);
	float tmpvar_10 = 0;
	tmpvar_10 = clamp(((xlv_TEXCOORD4.w * _LightShadowData.z) + _LightShadowData.w), 0.0, 1.0);
	float4 tmpvar_11 = 0;
	tmpvar_11.w = 1.0;
	tmpvar_11.xyz = ((((xlv_TEXCOORD0 * tmpvar_9.x) + (xlv_TEXCOORD1 * tmpvar_9.y)) + (xlv_TEXCOORD2 * tmpvar_9.z)) + (xlv_TEXCOORD3 * tmpvar_9.w));
	float4 tmpvar_12 = 0;
	tmpvar_12 = tex2D(_ShadowMapTexture, tmpvar_11.xy);
	float tmpvar_13 = 0;
	if ((tmpvar_12.x < tmpvar_11.z))
	{
		tmpvar_13 = _LightShadowData.x;
	}
	else
	{
		tmpvar_13 = 1.0;
	}
	{
	}
	res_2.x = clamp((tmpvar_13 + tmpvar_10), 0.0, 1.0);
	res_2.y = 1.0;
	float2 enc_14 = 0;
	float2 tmpvar_15 = 0;
	tmpvar_15 = frac((float2(1.0, 255.0) * (1.0 - (xlv_TEXCOORD4.w * _ProjectionParams.w))));
	enc_14.y = tmpvar_15.y;
	enc_14.x = (tmpvar_15.x - (tmpvar_15.y * 0.00392157));
	res_2.zw = enc_14;
	tmpvar_1 = res_2;
	gl_FragColor = tmpvar_1;
	return gl_FragColor;
}
ENDCG


 }
}

}
