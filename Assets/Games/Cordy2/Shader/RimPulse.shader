Shader "Cordy2/Rim Pulse" {
Properties {
 _Color ("Main Color", Color) = (1,1,1,1)
 _RimColor ("Rim Color", Color) = (0,0,0,0)
}
SubShader { 
 Tags { "RenderType"="Opaque" }
 Pass {
  Tags { "RenderType"="Opaque" }
  Fog { Mode Off }
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
float4 _Color;
float4 _RimColor;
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
	float4 xlv_TEXCOORD0 : TEXCOORD0;
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float4 xlv_TEXCOORD0 = (float4)0;
	float r2_1 = 0;
	float rim_2 = 0;
	float4 tmpvar_3 = 0;
	tmpvar_3.w = 0.0;
	tmpvar_3.xyz = normalize(v.normal);
	float tmpvar_4 = 0;
	tmpvar_4 = (1.0 - normalize((mul(UNITY_MATRIX_IT_MV, tmpvar_3)).xyz).z);
	rim_2 = tmpvar_4;
	float tmpvar_5 = 0;
	tmpvar_5 = (rim_2 * rim_2);
	float tmpvar_6 = 0;
	tmpvar_6 = ((sin(((_Time.w + rim_2) * 3.0)) * (0.375 - (0.375 * tmpvar_5))) + tmpvar_5);
	r2_1 = tmpvar_6;
	gl_Position = (mul(CORDY_MATRIX_MVP, v.vertex));
	xlv_TEXCOORD0 = ((r2_1 * _RimColor) + _Color);
	o.pos = CordyClipFromGL(gl_Position);
	o.xlv_TEXCOORD0 = xlv_TEXCOORD0;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	float4 xlv_TEXCOORD0 = i.xlv_TEXCOORD0;
	float4 tmpvar_1 = 0;
	tmpvar_1 = xlv_TEXCOORD0;
	gl_FragColor = tmpvar_1;
	return gl_FragColor;
}
ENDCG


 }
}

}
