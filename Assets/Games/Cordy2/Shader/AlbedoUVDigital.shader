Shader "Cordy2/AlbedoUVDigital" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _Speed ("Xjump, Yjump, Xdelay, Ydelay", Vector) = (0.1,0,1,1.0625)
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
float4 _Speed;
float4 _WrappedTime;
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
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float2 xlv_TEXCOORD0 = (float2)0;
	float2 tmpvar_1 = 0;
	float4 tmpvar_2 = 0;
	tmpvar_2 = (mul(CORDY_MATRIX_MVP, v.vertex));
	tmpvar_1 = v.texcoord.xy;
	float2 tmpvar_3 = 0;
	tmpvar_3 = (_WrappedTime.ww / _Speed.zw);
	float2 tmpvar_4 = 0;
	tmpvar_4 = (frac(abs(tmpvar_3)) * _Speed.zw);
	float tmpvar_5 = 0;
	if ((tmpvar_3.x >= 0.0))
	{
		tmpvar_5 = tmpvar_4.x;
	}
	else
	{
		tmpvar_5 = -(tmpvar_4.x);
	}
	{
	}
	float tmpvar_6 = 0;
	if ((tmpvar_3.y >= 0.0))
	{
		tmpvar_6 = tmpvar_4.y;
	}
	else
	{
		tmpvar_6 = -(tmpvar_4.y);
	}
	{
	}
	float2 tmpvar_7 = 0;
	tmpvar_7.x = tmpvar_5;
	tmpvar_7.y = tmpvar_6;
	tmpvar_1 = (v.texcoord.xy + (((_WrappedTime.ww - tmpvar_7) / _Speed.zw) * _Speed.xy));
	gl_Position = tmpvar_2;
	xlv_TEXCOORD0 = tmpvar_1;
	o.pos = CordyClipFromGL(gl_Position);
	o.xlv_TEXCOORD0 = xlv_TEXCOORD0;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	float2 xlv_TEXCOORD0 = i.xlv_TEXCOORD0;
	float4 tmpvar_1 = 0;
	tmpvar_1 = tex2D(_MainTex, xlv_TEXCOORD0);
	gl_FragColor = tmpvar_1;
	return gl_FragColor;
}
ENDCG


 }
}

}
