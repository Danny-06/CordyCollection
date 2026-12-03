Shader "Cordy2/Gradient Y Emissive" {
Properties {
 _TopColor ("Top Color", Color) = (0,0,0,0)
 _BottomColor ("Bottom Color", Color) = (0,0,0,1)
 _MainTex ("Base (RGB)", 2D) = "white" {}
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
float4 _TopColor;
float4 _BottomColor;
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
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float2 xlv_TEXCOORD0 = (float2)0;
	float4 xlv_TEXCOORD1 = (float4)0;
	float factor_1 = 0;
	float2 tmpvar_2 = 0;
	float4 tmpvar_3 = 0;
	float4 tmpvar_4 = 0;
	tmpvar_4 = (mul(CORDY_MATRIX_MVP, v.vertex));
	float2 tmpvar_5 = 0;
	tmpvar_5 = v.texcoord.xy;
	tmpvar_2 = tmpvar_5;
	float tmpvar_6 = 0;
	tmpvar_6 = (((tmpvar_4.y / tmpvar_4.w) * 0.5) + 0.5);
	factor_1 = tmpvar_6;
	float4 tmpvar_7 = 0;
	tmpvar_7 = (lerp(_BottomColor, _TopColor, ((float4)(factor_1))) * 2.0);
	tmpvar_3 = tmpvar_7;
	gl_Position = tmpvar_4;
	xlv_TEXCOORD0 = tmpvar_2;
	xlv_TEXCOORD1 = tmpvar_3;
	o.pos = CordyClipFromGL(gl_Position);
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
	tmpvar_2 = (tmpvar_1 * lerp(xlv_TEXCOORD1, float4(1.0, 1.0, 1.0, 1.0), ((float4)(((1.0 - tmpvar_1.w) * xlv_TEXCOORD1.w)))));
	gl_FragColor = tmpvar_2;
	return gl_FragColor;
}
ENDCG


 }
}

}
