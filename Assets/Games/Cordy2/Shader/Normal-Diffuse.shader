// Upgrade NOTE: replaced '_LightMatrix0' with 'unity_WorldToLight'

Shader "Diffuse" {
Properties {
 _Color ("Main Color", Color) = (1,1,1,1)
 _MainTex ("Base (RGB)", 2D) = "white" {}
}
SubShader { 
 LOD 200
 Tags { "RenderType"="Opaque" }
 Pass {
  Name "FORWARD"
  Tags { "LightMode"="ForwardBase" "ShadowSupport"="true" "RenderType"="Opaque" }
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_fog
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
float4 unity_SHAr;
float4 unity_SHAg;
float4 unity_SHAb;
float4 unity_SHBr;
float4 unity_SHBg;
float4 unity_SHBb;
float4 unity_SHC;
float4 _MainTex_ST;
float4 _LightColor0;
sampler2D _MainTex;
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
	float3 xlv_TEXCOORD1 : TEXCOORD1;
	float3 xlv_TEXCOORD2 : TEXCOORD2;
	UNITY_FOG_COORDS(3)
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float2 xlv_TEXCOORD0 = (float2)0;
	float3 xlv_TEXCOORD1 = (float3)0;
	float3 xlv_TEXCOORD2 = (float3)0;
	float3 shlight_1 = 0;
	float3 tmpvar_2 = 0;
	float3 tmpvar_3 = 0;
	float3x3 tmpvar_4 = (float3x3)0;
	glsl_setcol3(tmpvar_4, 0, (glsl_col4(unity_ObjectToWorld, 0)).xyz);
	glsl_setcol3(tmpvar_4, 1, (glsl_col4(unity_ObjectToWorld, 1)).xyz);
	glsl_setcol3(tmpvar_4, 2, (glsl_col4(unity_ObjectToWorld, 2)).xyz);
	float3 tmpvar_5 = 0;
	tmpvar_5 = (mul(tmpvar_4, (normalize(v.normal) * float4(1.0, 1.0, 1.0, 1.0).w)));
	tmpvar_2 = tmpvar_5;
	float4 tmpvar_6 = 0;
	tmpvar_6.w = 1.0;
	tmpvar_6.xyz = tmpvar_5;
	float3 tmpvar_7 = 0;
	float4 normal_8 = 0;
	normal_8 = tmpvar_6;
	float vC_9 = 0;
	float3 x3_10 = 0;
	float3 x2_11 = 0;
	float3 x1_12 = 0;
	float tmpvar_13 = 0;
	tmpvar_13 = dot(unity_SHAr, normal_8);
	x1_12.x = tmpvar_13;
	float tmpvar_14 = 0;
	tmpvar_14 = dot(unity_SHAg, normal_8);
	x1_12.y = tmpvar_14;
	float tmpvar_15 = 0;
	tmpvar_15 = dot(unity_SHAb, normal_8);
	x1_12.z = tmpvar_15;
	float4 tmpvar_16 = 0;
	tmpvar_16 = (normal_8.xyzz * normal_8.yzzx);
	float tmpvar_17 = 0;
	tmpvar_17 = dot(unity_SHBr, tmpvar_16);
	x2_11.x = tmpvar_17;
	float tmpvar_18 = 0;
	tmpvar_18 = dot(unity_SHBg, tmpvar_16);
	x2_11.y = tmpvar_18;
	float tmpvar_19 = 0;
	tmpvar_19 = dot(unity_SHBb, tmpvar_16);
	x2_11.z = tmpvar_19;
	float tmpvar_20 = 0;
	tmpvar_20 = ((normal_8.x * normal_8.x) - (normal_8.y * normal_8.y));
	vC_9 = tmpvar_20;
	float3 tmpvar_21 = 0;
	tmpvar_21 = (unity_SHC.xyz * vC_9);
	x3_10 = tmpvar_21;
	tmpvar_7 = ((x1_12 + x2_11) + x3_10);
	shlight_1 = tmpvar_7;
	tmpvar_3 = shlight_1;
	gl_Position = (mul(CORDY_MATRIX_MVP, v.vertex));
	xlv_TEXCOORD0 = ((v.texcoord.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
	xlv_TEXCOORD1 = tmpvar_2;
	xlv_TEXCOORD2 = tmpvar_3;
	o.pos = CordyClipFromGL(gl_Position);
	UNITY_TRANSFER_FOG(o, o.pos);
	o.xlv_TEXCOORD0 = xlv_TEXCOORD0;
	o.xlv_TEXCOORD1 = xlv_TEXCOORD1;
	o.xlv_TEXCOORD2 = xlv_TEXCOORD2;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	float2 xlv_TEXCOORD0 = i.xlv_TEXCOORD0;
	float3 xlv_TEXCOORD1 = i.xlv_TEXCOORD1;
	float3 xlv_TEXCOORD2 = i.xlv_TEXCOORD2;
	float4 c_1 = 0;
	float4 tmpvar_2 = 0;
	tmpvar_2 = (tex2D(_MainTex, xlv_TEXCOORD0) * _Color);
	float4 c_3 = 0;
	c_3.xyz = ((tmpvar_2.xyz * _LightColor0.xyz) * (max(0.0, dot(xlv_TEXCOORD1, _WorldSpaceLightPos0.xyz)) * 2.0));
	c_3.w = tmpvar_2.w;
	c_1.w = c_3.w;
	c_1.xyz = (c_3.xyz + (tmpvar_2.xyz * xlv_TEXCOORD2));
	gl_FragColor = c_1;
	UNITY_APPLY_FOG(i.fogCoord, gl_FragColor);
	return gl_FragColor;
}
ENDCG


 }
 Pass {
  Name "FORWARD"
  Tags { "LightMode"="ForwardAdd" "RenderType"="Opaque" }
  ZWrite Off
  Fog {
   Color (0,0,0,0)
  }
  Blend One One
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_fog
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
float4x4 unity_WorldToLight;
float4 _MainTex_ST;
float4 _LightColor0;
sampler2D _LightTexture0;
sampler2D _MainTex;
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
	float3 xlv_TEXCOORD1 : TEXCOORD1;
	float3 xlv_TEXCOORD2 : TEXCOORD2;
	float3 xlv_TEXCOORD3 : TEXCOORD3;
	UNITY_FOG_COORDS(4)
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float2 xlv_TEXCOORD0 = (float2)0;
	float3 xlv_TEXCOORD1 = (float3)0;
	float3 xlv_TEXCOORD2 = (float3)0;
	float3 xlv_TEXCOORD3 = (float3)0;
	float3 tmpvar_1 = 0;
	float3 tmpvar_2 = 0;
	float3x3 tmpvar_3 = (float3x3)0;
	glsl_setcol3(tmpvar_3, 0, (glsl_col4(unity_ObjectToWorld, 0)).xyz);
	glsl_setcol3(tmpvar_3, 1, (glsl_col4(unity_ObjectToWorld, 1)).xyz);
	glsl_setcol3(tmpvar_3, 2, (glsl_col4(unity_ObjectToWorld, 2)).xyz);
	float3 tmpvar_4 = 0;
	tmpvar_4 = (mul(tmpvar_3, (normalize(v.normal) * float4(1.0, 1.0, 1.0, 1.0).w)));
	tmpvar_1 = tmpvar_4;
	float3 tmpvar_5 = 0;
	tmpvar_5 = (_WorldSpaceLightPos0.xyz - (mul(unity_ObjectToWorld, v.vertex)).xyz);
	tmpvar_2 = tmpvar_5;
	gl_Position = (mul(CORDY_MATRIX_MVP, v.vertex));
	xlv_TEXCOORD0 = ((v.texcoord.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
	xlv_TEXCOORD1 = tmpvar_1;
	xlv_TEXCOORD2 = tmpvar_2;
	xlv_TEXCOORD3 = (mul(unity_WorldToLight, (mul(unity_ObjectToWorld, v.vertex)))).xyz;
	o.pos = CordyClipFromGL(gl_Position);
	UNITY_TRANSFER_FOG(o, o.pos);
	o.xlv_TEXCOORD0 = xlv_TEXCOORD0;
	o.xlv_TEXCOORD1 = xlv_TEXCOORD1;
	o.xlv_TEXCOORD2 = xlv_TEXCOORD2;
	o.xlv_TEXCOORD3 = xlv_TEXCOORD3;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	float2 xlv_TEXCOORD0 = i.xlv_TEXCOORD0;
	float3 xlv_TEXCOORD1 = i.xlv_TEXCOORD1;
	float3 xlv_TEXCOORD2 = i.xlv_TEXCOORD2;
	float3 xlv_TEXCOORD3 = i.xlv_TEXCOORD3;
	float4 c_1 = 0;
	float3 lightDir_2 = 0;
	float4 tmpvar_3 = 0;
	tmpvar_3 = (tex2D(_MainTex, xlv_TEXCOORD0) * _Color);
	float3 tmpvar_4 = 0;
	tmpvar_4 = normalize(xlv_TEXCOORD2);
	lightDir_2 = tmpvar_4;
	float tmpvar_5 = 0;
	tmpvar_5 = dot(xlv_TEXCOORD3, xlv_TEXCOORD3);
	float4 c_6 = 0;
	c_6.xyz = ((tmpvar_3.xyz * _LightColor0.xyz) * ((max(0.0, dot(xlv_TEXCOORD1, lightDir_2)) * tex2D(_LightTexture0, ((float2)(tmpvar_5))).w) * 2.0));
	c_6.w = tmpvar_3.w;
	c_1.xyz = c_6.xyz;
	c_1.w = 0.0;
	gl_FragColor = c_1;
	UNITY_APPLY_FOG_COLOR(i.fogCoord, gl_FragColor, fixed4(0, 0, 0, 0));
	return gl_FragColor;
}
ENDCG


 }
 Pass {
  Name "PREPASS"
  Tags { "LightMode"="PrePassBase" "RenderType"="Opaque" }
  Fog { Mode Off }
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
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
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float3 xlv_TEXCOORD0 = (float3)0;
	float3 tmpvar_1 = 0;
	float3x3 tmpvar_2 = (float3x3)0;
	glsl_setcol3(tmpvar_2, 0, (glsl_col4(unity_ObjectToWorld, 0)).xyz);
	glsl_setcol3(tmpvar_2, 1, (glsl_col4(unity_ObjectToWorld, 1)).xyz);
	glsl_setcol3(tmpvar_2, 2, (glsl_col4(unity_ObjectToWorld, 2)).xyz);
	float3 tmpvar_3 = 0;
	tmpvar_3 = (mul(tmpvar_2, (normalize(v.normal) * float4(1.0, 1.0, 1.0, 1.0).w)));
	tmpvar_1 = tmpvar_3;
	gl_Position = (mul(CORDY_MATRIX_MVP, v.vertex));
	xlv_TEXCOORD0 = tmpvar_1;
	o.pos = CordyClipFromGL(gl_Position);
	o.xlv_TEXCOORD0 = xlv_TEXCOORD0;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	float3 xlv_TEXCOORD0 = i.xlv_TEXCOORD0;
	float4 res_1 = 0;
	res_1.xyz = ((xlv_TEXCOORD0 * 0.5) + 0.5);
	res_1.w = 0.0;
	gl_FragColor = res_1;
	return gl_FragColor;
}
ENDCG


 }
 Pass {
  Name "PREPASS"
  Tags { "LightMode"="PrePassFinal" "RenderType"="Opaque" }
  ZWrite Off
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_fog
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
float4 unity_SHAr;
float4 unity_SHAg;
float4 unity_SHAb;
float4 unity_SHBr;
float4 unity_SHBg;
float4 unity_SHBb;
float4 unity_SHC;
float4 _MainTex_ST;
sampler2D _MainTex;
float4 _Color;
sampler2D _LightBuffer;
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
	float4 xlv_TEXCOORD1 : TEXCOORD1;
	float3 xlv_TEXCOORD2 : TEXCOORD2;
	UNITY_FOG_COORDS(3)
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float2 xlv_TEXCOORD0 = (float2)0;
	float4 xlv_TEXCOORD1 = (float4)0;
	float3 xlv_TEXCOORD2 = (float3)0;
	float3 tmpvar_1 = 0;
	float4 tmpvar_2 = 0;
	tmpvar_2 = (mul(CORDY_MATRIX_MVP, v.vertex));
	float4 o_3 = 0;
	float4 tmpvar_4 = 0;
	tmpvar_4 = (tmpvar_2 * 0.5);
	float2 tmpvar_5 = 0;
	tmpvar_5.x = tmpvar_4.x;
	tmpvar_5.y = (tmpvar_4.y * _ProjectionParams.x);
	o_3.xy = (tmpvar_5 + tmpvar_4.w);
	o_3.zw = tmpvar_2.zw;
	float3x3 tmpvar_6 = (float3x3)0;
	glsl_setcol3(tmpvar_6, 0, (glsl_col4(unity_ObjectToWorld, 0)).xyz);
	glsl_setcol3(tmpvar_6, 1, (glsl_col4(unity_ObjectToWorld, 1)).xyz);
	glsl_setcol3(tmpvar_6, 2, (glsl_col4(unity_ObjectToWorld, 2)).xyz);
	float4 tmpvar_7 = 0;
	tmpvar_7.w = 1.0;
	tmpvar_7.xyz = (mul(tmpvar_6, (normalize(v.normal) * float4(1.0, 1.0, 1.0, 1.0).w)));
	float3 tmpvar_8 = 0;
	float4 normal_9 = 0;
	normal_9 = tmpvar_7;
	float vC_10 = 0;
	float3 x3_11 = 0;
	float3 x2_12 = 0;
	float3 x1_13 = 0;
	float tmpvar_14 = 0;
	tmpvar_14 = dot(unity_SHAr, normal_9);
	x1_13.x = tmpvar_14;
	float tmpvar_15 = 0;
	tmpvar_15 = dot(unity_SHAg, normal_9);
	x1_13.y = tmpvar_15;
	float tmpvar_16 = 0;
	tmpvar_16 = dot(unity_SHAb, normal_9);
	x1_13.z = tmpvar_16;
	float4 tmpvar_17 = 0;
	tmpvar_17 = (normal_9.xyzz * normal_9.yzzx);
	float tmpvar_18 = 0;
	tmpvar_18 = dot(unity_SHBr, tmpvar_17);
	x2_12.x = tmpvar_18;
	float tmpvar_19 = 0;
	tmpvar_19 = dot(unity_SHBg, tmpvar_17);
	x2_12.y = tmpvar_19;
	float tmpvar_20 = 0;
	tmpvar_20 = dot(unity_SHBb, tmpvar_17);
	x2_12.z = tmpvar_20;
	float tmpvar_21 = 0;
	tmpvar_21 = ((normal_9.x * normal_9.x) - (normal_9.y * normal_9.y));
	vC_10 = tmpvar_21;
	float3 tmpvar_22 = 0;
	tmpvar_22 = (unity_SHC.xyz * vC_10);
	x3_11 = tmpvar_22;
	tmpvar_8 = ((x1_13 + x2_12) + x3_11);
	tmpvar_1 = tmpvar_8;
	gl_Position = tmpvar_2;
	xlv_TEXCOORD0 = ((v.texcoord.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
	xlv_TEXCOORD1 = o_3;
	xlv_TEXCOORD2 = tmpvar_1;
	o.pos = CordyClipFromGL(gl_Position);
	UNITY_TRANSFER_FOG(o, o.pos);
	o.xlv_TEXCOORD0 = xlv_TEXCOORD0;
	o.xlv_TEXCOORD1 = xlv_TEXCOORD1;
	o.xlv_TEXCOORD2 = xlv_TEXCOORD2;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	float2 xlv_TEXCOORD0 = i.xlv_TEXCOORD0;
	float4 xlv_TEXCOORD1 = i.xlv_TEXCOORD1;
	float3 xlv_TEXCOORD2 = i.xlv_TEXCOORD2;
	float4 tmpvar_1 = 0;
	float4 c_2 = 0;
	float4 light_3 = 0;
	float4 tmpvar_4 = 0;
	tmpvar_4 = (tex2D(_MainTex, xlv_TEXCOORD0) * _Color);
	float4 tmpvar_5 = 0;
	tmpvar_5 = tex2Dproj(_LightBuffer, xlv_TEXCOORD1);
	light_3 = tmpvar_5;
	float4 tmpvar_6 = 0;
	tmpvar_6 = -(log2(max(light_3, float4(0.001, 0.001, 0.001, 0.001))));
	light_3.w = tmpvar_6.w;
	float3 tmpvar_7 = 0;
	tmpvar_7 = (tmpvar_6.xyz + xlv_TEXCOORD2);
	light_3.xyz = tmpvar_7;
	float4 c_8 = 0;
	float3 tmpvar_9 = 0;
	tmpvar_9 = (tmpvar_4.xyz * light_3.xyz);
	c_8.xyz = tmpvar_9;
	c_8.w = tmpvar_4.w;
	c_2 = c_8;
	tmpvar_1 = c_2;
	gl_FragColor = tmpvar_1;
	UNITY_APPLY_FOG(i.fogCoord, gl_FragColor);
	return gl_FragColor;
}
ENDCG


 }
}

Fallback "VertexLit"
}
