Shader "SilverTree/Vertex Color Blended" {
Properties {
 _Color ("Main Color", Color) = (1,1,1,1)
 _MainTex ("Base (RGBA)", 2D) = "white" {}
}
SubShader { 
 Tags { "Queue"="Transparent" "RenderType"="Transparent" }
 Pass {
  Tags { "Queue"="Transparent" "RenderType"="Transparent" }
  ZWrite Off
  Fog { Mode Off }
  Blend SrcAlpha OneMinusSrcAlpha
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
float4 _Color;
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
	float4 xlv_COLOR : TEXCOORD0;
	float2 xlv_TEXCOORD0 : TEXCOORD1;
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float4 xlv_COLOR = (float4)0;
	float2 xlv_TEXCOORD0 = (float2)0;
	float4 tmpvar_1 = 0;
	float2 tmpvar_2 = 0;
	float2 tmpvar_3 = 0;
	tmpvar_3 = v.texcoord.xy;
	tmpvar_2 = tmpvar_3;
	float4 tmpvar_4 = 0;
	tmpvar_4 = (v.color * _Color);
	tmpvar_1 = tmpvar_4;
	gl_Position = (mul(CORDY_MATRIX_MVP, v.vertex));
	xlv_COLOR = tmpvar_1;
	xlv_TEXCOORD0 = tmpvar_2;
	o.pos = CordyClipFromGL(gl_Position);
	o.xlv_COLOR = xlv_COLOR;
	o.xlv_TEXCOORD0 = xlv_TEXCOORD0;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	float4 xlv_COLOR = i.xlv_COLOR;
	float2 xlv_TEXCOORD0 = i.xlv_TEXCOORD0;
	float4 tmpvar_1 = 0;
	float4 tmpvar_2 = 0;
	tmpvar_2 = tex2D(_MainTex, xlv_TEXCOORD0);
	tmpvar_1 = (xlv_COLOR * tmpvar_2);
	gl_FragColor = tmpvar_1;
	return gl_FragColor;
}
ENDCG


 }
}

}
