Shader "Cordy2/RimFakeLitWithAmbientPerVertexWithFog" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _Color ("Main Color", Color) = (1,1,1,1)
 _RimColor ("Rim Color", Color) = (1,1,1,1)
 _LightColor ("Light Color", Color) = (0.25,0.25,0.25,0)
 _AmbientColor ("Ambient Color", Color) = (0,0,0,0)
}
SubShader { 
 Tags { "RenderType"="Opaque" }
 Pass {
  Tags { "RenderType"="Opaque" }
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_fog
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
float4 _CustomScreenParams;
float4 _CordyParams;
float4 _Color;
float4 _LightColor;
float4 _AmbientColor;
float4 _RimColor;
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
	float3 xlv_TEXCOORD0 : TEXCOORD0;
	float4 xlv_TEXCOORD1 : TEXCOORD1;
	UNITY_FOG_COORDS(2)
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float3 xlv_TEXCOORD0 = (float3)0;
	float4 xlv_TEXCOORD1 = (float4)0;
	float rim_1 = 0;
	float3 tmpvar_2 = 0;
	float4 tmpvar_3 = 0;
	tmpvar_3 = (mul(CORDY_MATRIX_MVP, v.vertex));
	float2 tmpvar_4 = 0;
	tmpvar_4 = v.texcoord.xy;
	tmpvar_2.xy = tmpvar_4;
	float4 tmpvar_5 = 0;
	tmpvar_5.w = 0.0;
	tmpvar_5.xyz = normalize(v.normal);
	float tmpvar_6 = 0;
	tmpvar_6 = (1.0 + (mul(CORDY_MATRIX_MVP, tmpvar_5)).z);
	rim_1 = tmpvar_6;
	tmpvar_2.z = (rim_1 * rim_1);
	float3 pos_7 = 0;
	pos_7 = (tmpvar_3.xyz / tmpvar_3.w);
	float light_8 = 0;
	float3 tmpvar_9 = 0;
	tmpvar_9.yz = float2(1.0, 0.5);
	tmpvar_9.x = _CustomScreenParams.z;
	float3 arg0_10 = 0;
	arg0_10 = ((pos_7 - _CordyParams.xyz) * tmpvar_9);
	float tmpvar_11 = 0;
	tmpvar_11 = (1.1 - sqrt(dot(arg0_10, arg0_10)));
	light_8 = tmpvar_11;
	float4 tmpvar_12 = 0;
	tmpvar_12 = clamp((((light_8 * _Color) * _LightColor) * 8.0), 0.0, 1.0);
	gl_Position = tmpvar_3;
	xlv_TEXCOORD0 = tmpvar_2;
	xlv_TEXCOORD1 = (_AmbientColor + tmpvar_12);
	o.pos = CordyClipFromGL(gl_Position);
	UNITY_TRANSFER_FOG(o, o.pos);
	o.xlv_TEXCOORD0 = xlv_TEXCOORD0;
	o.xlv_TEXCOORD1 = xlv_TEXCOORD1;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	float3 xlv_TEXCOORD0 = i.xlv_TEXCOORD0;
	float4 xlv_TEXCOORD1 = i.xlv_TEXCOORD1;
	float4 cbase_1 = 0;
	float4 tmpvar_2 = 0;
	tmpvar_2 = (xlv_TEXCOORD0.z * _RimColor);
	cbase_1 = tmpvar_2;
	float4 tmpvar_3 = 0;
	tmpvar_3 = (cbase_1 + (tex2D(_MainTex, xlv_TEXCOORD0.xy) * xlv_TEXCOORD1));
	gl_FragColor = tmpvar_3;
	UNITY_APPLY_FOG(i.fogCoord, gl_FragColor);
	return gl_FragColor;
}
ENDCG


 }
}

}
