Shader "SilverTree/World Space Cordy Face (biased)" {
Properties {
 _MainTex ("Atlas", 2D) = "white" {}
 _Color ("ModColor", Color) = (1,1,1,1)
}
SubShader { 
 Tags { "Queue"="Transparent+4" "IgnoreProjector"="true" "RenderType"="Transparent" }
 Pass {
  Tags { "Queue"="Transparent+4" "IgnoreProjector"="true" "RenderType"="Transparent" }
  ZWrite Off
  Fog { Mode Off }
  Blend SrcAlpha OneMinusSrcAlpha
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
float4 _CustomScreenParams;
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
	float2 xlv_TEXCOORD0 : TEXCOORD0;
	float4 xlv_TEXCOORD1 : TEXCOORD1;
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float2 xlv_TEXCOORD0 = (float2)0;
	float4 xlv_TEXCOORD1 = (float4)0;
	float4 tmpvar_1 = 0;
	tmpvar_1.xyw = v.vertex.xyw;
	float4 tmpvar_2 = 0;
	float4 tmpvar_3 = 0;
	float4 tmpvar_4 = 0;
	tmpvar_4 = (v.color * _Color);
	tmpvar_3 = tmpvar_4;
	float tmpvar_5 = 0;
	tmpvar_5 = (1.0 - (v.vertex.x * 0.00390625));
	tmpvar_1.z = (v.vertex.z + (((64.0 * tmpvar_5) * tmpvar_5) - 16.0));
	float4 tmpvar_6 = 0;
	tmpvar_6 = (mul(CORDY_MATRIX_MVP, tmpvar_1));
	tmpvar_2.xyw = tmpvar_6.xyw;
	tmpvar_2.z = (tmpvar_6.z + (-0.055 * _CustomScreenParams.w));
	gl_Position = tmpvar_2;
	xlv_TEXCOORD0 = v.texcoord.xy;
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
	tmpvar_2 = (xlv_TEXCOORD1 * tmpvar_1);
	gl_FragColor = tmpvar_2;
	return gl_FragColor;
}
ENDCG


 }
}

}
