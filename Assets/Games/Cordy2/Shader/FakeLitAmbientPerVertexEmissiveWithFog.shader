Shader "Cordy2/EmissiveFakeLitWithAmbientPerVertexWithFog" {
Properties {
 _MainTex ("Base (RGBA)", 2D) = "white" {}
 _LightColor ("Light Color", Color) = (0.25,0.25,0.25,0)
 _Ambient ("Ambient Color", Color) = (0,0,0,0)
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
	float4 xlv_TEXCOORD1 : TEXCOORD1;
	UNITY_FOG_COORDS(2)
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float2 xlv_TEXCOORD0 = (float2)0;
	float4 xlv_TEXCOORD1 = (float4)0;
	float2 tmpvar_1 = 0;
	float4 tmpvar_2 = 0;
	tmpvar_2 = (mul(CORDY_MATRIX_MVP, v.vertex));
	float2 tmpvar_3 = 0;
	tmpvar_3 = v.texcoord.xy;
	tmpvar_1 = tmpvar_3;
	float3 pos_4 = 0;
	pos_4 = (tmpvar_2.xyz / 8.5);
	float light_5 = 0;
	float3 tmpvar_6 = 0;
	tmpvar_6.yz = float2(1.0, 0.5);
	tmpvar_6.x = _CustomScreenParams.z;
	float3 arg0_7 = 0;
	arg0_7 = ((pos_4 - _CordyParams.xyz) * tmpvar_6);
	float tmpvar_8 = 0;
	tmpvar_8 = (1.1 - sqrt(dot(arg0_7, arg0_7)));
	light_5 = tmpvar_8;
	float4 tmpvar_9 = 0;
	tmpvar_9 = clamp(((light_5 * _LightColor) * 8.0), 0.0, 1.0);
	gl_Position = tmpvar_2;
	xlv_TEXCOORD0 = tmpvar_1;
	xlv_TEXCOORD1 = (_Ambient + tmpvar_9);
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
	float4 xlv_TEXCOORD1 = i.xlv_TEXCOORD1;
	float4 tmpvar_1 = 0;
	tmpvar_1 = tex2D(_MainTex, xlv_TEXCOORD0);
	float4 tmpvar_2 = 0;
	tmpvar_2 = (tmpvar_1 * lerp(float4(1.0, 1.0, 1.0, 1.0), xlv_TEXCOORD1, tmpvar_1.wwww));
	gl_FragColor = tmpvar_2;
	UNITY_APPLY_FOG(i.fogCoord, gl_FragColor);
	return gl_FragColor;
}
ENDCG


 }
}

}
