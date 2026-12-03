Shader "Cordy2/SilverTree/Emissive with No Fog (biased)" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _Color ("Main Color", Color) = (1,1,1,1)
 _Emissive ("Emissive Color", Color) = (0,0,0,0)
}
SubShader { 
 Pass {
  Fog { Mode Off }
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
float4 _CustomScreenParams;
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
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float2 xlv_TEXCOORD0 = (float2)0;
	float4 tmpvar_1 = 0;
	float2 tmpvar_2 = 0;
	float4 tmpvar_3 = 0;
	tmpvar_3 = (mul(CORDY_MATRIX_MVP, v.vertex));
	tmpvar_1.xyw = tmpvar_3.xyw;
	float2 tmpvar_4 = 0;
	tmpvar_4 = v.texcoord.xy;
	tmpvar_2 = tmpvar_4;
	tmpvar_1.z = (tmpvar_3.z + (-0.05 * _CustomScreenParams.w));
	gl_Position = tmpvar_1;
	xlv_TEXCOORD0 = tmpvar_2;
	o.pos = CordyClipFromGL(gl_Position);
	o.xlv_TEXCOORD0 = xlv_TEXCOORD0;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	float2 xlv_TEXCOORD0 = i.xlv_TEXCOORD0;
	float4 tmpvar_1 = 0;
	float3 tmpvar_2 = 0;
	tmpvar_2 = (_Color * tex2D(_MainTex, xlv_TEXCOORD0)).xyz;
	tmpvar_1 = tmpvar_2.xyzz;
	gl_FragColor = tmpvar_1;
	return gl_FragColor;
}
ENDCG


 }
}

}
