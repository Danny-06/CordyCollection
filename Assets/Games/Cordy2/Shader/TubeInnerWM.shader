Shader "SilverTree/Tube (InnerWM)" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _GlowTex ("Glow", 2D) = "white" {}
 _GlowRatio ("Glow Ratio", Float) = 0
 _RotationsPerSecond ("Rotation Speed", Float) = 1
}
SubShader { 
 Pass {
  Fog { Mode Off }
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
float _GlowRatio;
float4 _WrappedTime;
float _RotationsPerSecond;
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
	float2 xlv_TEXCOORD1 : TEXCOORD1;
	float xlv_TEXCOORD2 : TEXCOORD2;
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float2 xlv_TEXCOORD0 = (float2)0;
	float2 xlv_TEXCOORD1 = (float2)0;
	float xlv_TEXCOORD2 = (float)0;
	float2 uvtemp_1 = 0;
	float2 tmpvar_2 = 0;
	float tmpvar_3 = 0;
	float2 tmpvar_4 = 0;
	tmpvar_4 = v.texcoord.xy;
	uvtemp_1 = tmpvar_4;
	float tmpvar_5 = 0;
	tmpvar_5 = (uvtemp_1.y + frac((_RotationsPerSecond * _WrappedTime.y)));
	uvtemp_1.y = tmpvar_5;
	float2 tmpvar_6 = 0;
	tmpvar_6 = v.texcoord.xy;
	tmpvar_2 = tmpvar_6;
	float tmpvar_7 = 0;
	tmpvar_7 = ((float)((tmpvar_2.x < _GlowRatio)));
	tmpvar_3 = tmpvar_7;
	gl_Position = (mul(CORDY_MATRIX_MVP, v.vertex));
	xlv_TEXCOORD0 = tmpvar_2;
	xlv_TEXCOORD1 = uvtemp_1;
	xlv_TEXCOORD2 = tmpvar_3;
	o.pos = CordyClipFromGL(gl_Position);
	o.xlv_TEXCOORD0 = xlv_TEXCOORD0;
	o.xlv_TEXCOORD1 = xlv_TEXCOORD1;
	o.xlv_TEXCOORD2 = xlv_TEXCOORD2;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	float2 xlv_TEXCOORD1 = i.xlv_TEXCOORD1;
	float xlv_TEXCOORD2 = i.xlv_TEXCOORD2;
	float4 tmpvar_1 = 0;
	tmpvar_1 = tex2D(_MainTex, xlv_TEXCOORD1);
	float4 tmpvar_2 = 0;
	tmpvar_2 = (xlv_TEXCOORD2 * tmpvar_1);
	gl_FragColor = tmpvar_2;
	return gl_FragColor;
}
ENDCG


 }
}

}
