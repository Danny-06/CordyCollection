Shader "Cordy2/RimUVWithFog" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _Speed ("X, Y, _, _", Vector) = (0.1,0,0,0)
 _Color ("Main Color", Color) = (1,1,1,1)
 _RimColor ("Rim Color", Color) = (0,0,0,1)
 _FillColor ("Fill Color", Color) = (1,1,1,1)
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
float2 _Speed;
float4 _WrappedTime;
float4 _RimColor;
float4 _FillColor;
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
	UNITY_FOG_COORDS(2)
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float2 xlv_TEXCOORD0 = (float2)0;
	float3 xlv_TEXCOORD1 = (float3)0;
	float rim_1 = 0;
	float2 tmpvar_2 = 0;
	float2 tmpvar_3 = 0;
	tmpvar_3 = v.texcoord.xy;
	tmpvar_2 = tmpvar_3;
	float2 tmpvar_4 = 0;
	tmpvar_4 = (tmpvar_2 + (_WrappedTime.w * _Speed));
	tmpvar_2 = tmpvar_4;
	float4 tmpvar_5 = 0;
	tmpvar_5.w = 0.0;
	tmpvar_5.xyz = normalize(v.normal);
	float tmpvar_6 = 0;
	tmpvar_6 = (1.0 - normalize((mul(UNITY_MATRIX_IT_MV, tmpvar_5)).xyz).z);
	rim_1 = tmpvar_6;
	gl_Position = (mul(CORDY_MATRIX_MVP, v.vertex));
	xlv_TEXCOORD0 = tmpvar_2;
	xlv_TEXCOORD1 = lerp(_FillColor.xyz, _RimColor.xyz, ((float3)((rim_1 * rim_1))));
	o.pos = CordyClipFromGL(gl_Position);
	UNITY_TRANSFER_FOG(o, o.pos);
	o.xlv_TEXCOORD0 = xlv_TEXCOORD0;
	o.xlv_TEXCOORD1 = xlv_TEXCOORD1;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	float2 xlv_TEXCOORD0 = i.xlv_TEXCOORD0;
	float3 xlv_TEXCOORD1 = i.xlv_TEXCOORD1;
	float4 color1_1 = 0;
	float4 tmpvar_2 = 0;
	tmpvar_2 = tex2D(_MainTex, xlv_TEXCOORD0);
	color1_1.w = tmpvar_2.w;
	color1_1.xyz = ((tmpvar_2.xyz * _Color.xyz) + xlv_TEXCOORD1);
	gl_FragColor = color1_1;
	UNITY_APPLY_FOG(i.fogCoord, gl_FragColor);
	return gl_FragColor;
}
ENDCG


 }
}

}
