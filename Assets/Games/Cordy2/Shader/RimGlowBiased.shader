Shader "SilverTree/Rim Glow (Biased)" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _Color ("Main Color", Color) = (0.82,0.82,0.82,1)
 _RimColor ("Rim Color", Color) = (0.48,0.72,0.96,1)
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
float4 _CustomScreenParams;
sampler2D _MainTex;
float4 _RimColor;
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
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float2 xlv_TEXCOORD0 = (float2)0;
	float3 xlv_TEXCOORD1 = (float3)0;
	float3 xlv_TEXCOORD2 = (float3)0;
	float4 tmpvar_1 = 0;
	float4 tmpvar_2 = 0;
	tmpvar_2.w = 0.0;
	tmpvar_2.xyz = normalize(v.normal);
	float4 tmpvar_3 = 0;
	tmpvar_3 = (mul(CORDY_MATRIX_MVP, v.vertex));
	tmpvar_1.xyw = tmpvar_3.xyw;
	tmpvar_1.z = (tmpvar_3.z + (-0.05 * _CustomScreenParams.w));
	gl_Position = tmpvar_1;
	xlv_TEXCOORD0 = v.texcoord.xy;
	xlv_TEXCOORD1 = (mul(unity_ObjectToWorld, tmpvar_2)).xyz;
	xlv_TEXCOORD2 = (mul(unity_ObjectToWorld, v.vertex)).xyz;
	o.pos = CordyClipFromGL(gl_Position);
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
	float4 tmpvar_1 = 0;
	float4 color2_2 = 0;
	float4 color1_3 = 0;
	float rim_4 = 0;
	float3 camDir_5 = 0;
	float3 tmpvar_6 = 0;
	tmpvar_6 = normalize((_WorldSpaceCameraPos - xlv_TEXCOORD2));
	camDir_5 = tmpvar_6;
	float tmpvar_7 = 0;
	tmpvar_7 = (1.0 - dot(camDir_5, xlv_TEXCOORD1));
	rim_4 = tmpvar_7;
	float tmpvar_8 = 0;
	tmpvar_8 = (rim_4 * rim_4);
	float4 tmpvar_9 = 0;
	tmpvar_9 = tex2D(_MainTex, xlv_TEXCOORD0);
	float4 tmpvar_10 = 0;
	tmpvar_10 = (_Color * tmpvar_9);
	color1_3 = tmpvar_10;
	float4 tmpvar_11 = 0;
	tmpvar_11 = (_RimColor * tmpvar_8);
	color2_2 = tmpvar_11;
	float4 tmpvar_12 = 0;
	tmpvar_12 = (color1_3 + color2_2);
	tmpvar_1 = tmpvar_12;
	gl_FragColor = tmpvar_1;
	return gl_FragColor;
}
ENDCG


 }
}

}
