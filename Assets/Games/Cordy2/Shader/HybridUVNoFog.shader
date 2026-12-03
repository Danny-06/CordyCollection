Shader "Cordy2/HybridBlendUVNoFog" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _Speed ("X, Y, _, _", Vector) = (0.1,0,0,0)
 _Color ("Main Color", Color) = (1,1,1,1)
}
SubShader { 
 Tags { "Queue"="Transparent" "RenderType"="Transparent" }
 Pass {
  Tags { "Queue"="Transparent" "RenderType"="Transparent" }
  ZWrite Off
  Fog { Mode Off }
  Blend One OneMinusSrcAlpha
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
float2 _Speed;
float4 _WrappedTime;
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
	gl_Position = (mul(CORDY_MATRIX_MVP, v.vertex));
	xlv_TEXCOORD0 = (v.texcoord.xy + (_WrappedTime.w * _Speed));
	o.pos = CordyClipFromGL(gl_Position);
	o.xlv_TEXCOORD0 = xlv_TEXCOORD0;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	float2 xlv_TEXCOORD0 = i.xlv_TEXCOORD0;
	float4 tmpvar_1 = 0;
	tmpvar_1 = (_Color * tex2D(_MainTex, xlv_TEXCOORD0));
	gl_FragColor = tmpvar_1;
	return gl_FragColor;
}
ENDCG


 }
}

}
