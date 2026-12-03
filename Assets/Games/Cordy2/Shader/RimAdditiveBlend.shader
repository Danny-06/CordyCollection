Shader "Cordy2/Rim Additive Blend" {
Properties {
 _RimColor ("Rim Color", Color) = (0,0,0,1)
}
SubShader { 
 Tags { "Queue"="Transparent+3" "RenderType"="TransparentWeak" }
 Pass {
  Tags { "Queue"="Transparent+3" "RenderType"="TransparentWeak" }
  ZWrite Off
  Fog { Mode Off }
  Blend OneMinusDstColor SrcAlpha
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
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
	float3 xlv_TEXCOORD1 : TEXCOORD0;
	float3 xlv_TEXCOORD2 : TEXCOORD1;
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float3 xlv_TEXCOORD1 = (float3)0;
	float3 xlv_TEXCOORD2 = (float3)0;
	float3 tmpvar_1 = 0;
	float4 tmpvar_2 = 0;
	tmpvar_2.w = 0.0;
	tmpvar_2.xyz = normalize(v.normal);
	float3 tmpvar_3 = 0;
	tmpvar_3 = (mul(unity_ObjectToWorld, tmpvar_2)).xyz;
	tmpvar_1 = tmpvar_3;
	gl_Position = (mul(CORDY_MATRIX_MVP, v.vertex));
	xlv_TEXCOORD1 = (mul(unity_ObjectToWorld, v.vertex)).xyz;
	xlv_TEXCOORD2 = tmpvar_1;
	o.pos = CordyClipFromGL(gl_Position);
	o.xlv_TEXCOORD1 = xlv_TEXCOORD1;
	o.xlv_TEXCOORD2 = xlv_TEXCOORD2;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	float3 xlv_TEXCOORD1 = i.xlv_TEXCOORD1;
	float3 xlv_TEXCOORD2 = i.xlv_TEXCOORD2;
	float4 tmpvar_1 = 0;
	float3 camDir_2 = 0;
	float3 tmpvar_3 = 0;
	tmpvar_3 = normalize((_WorldSpaceCameraPos - xlv_TEXCOORD1));
	camDir_2 = tmpvar_3;
	float tmpvar_4 = 0;
	tmpvar_4 = (1.0 - dot(camDir_2, xlv_TEXCOORD2));
	float tmpvar_5 = 0;
	tmpvar_5 = ((tmpvar_4 * tmpvar_4) * 4.0);
	float4 tmpvar_6 = 0;
	tmpvar_6.x = tmpvar_5;
	tmpvar_6.y = tmpvar_5;
	tmpvar_6.z = tmpvar_5;
	tmpvar_6.w = ((tmpvar_4 + 0.8) * clamp((3.5 - tmpvar_5), 0.0, 1.0));
	tmpvar_1 = (_RimColor * tmpvar_6);
	gl_FragColor = tmpvar_1;
	return gl_FragColor;
}
ENDCG


 }
}

}
