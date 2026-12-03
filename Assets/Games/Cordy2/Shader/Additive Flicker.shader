Shader "SilverTree/Additive Flicker" {
Properties {
 _MainTex ("Base (RGBA)", 2D) = "white" {}
 _Params ("Speed,Factor,Base,_", Vector) = (500,0.05,0.97,0)
}
SubShader { 
 Tags { "Queue"="Transparent" "IgnoreProjector"="true" "RenderType"="Transparent" }
 Pass {
  Tags { "Queue"="Transparent" "IgnoreProjector"="true" "RenderType"="Transparent" }
  ZWrite Off
  Cull Off
  Fog { Mode Off }
  Blend SrcAlpha One
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
sampler2D _MainTex;
float4 _Params;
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
	float2 tmpvar_2 = 0;
	tmpvar_2 = v.texcoord.xy;
	tmpvar_1 = tmpvar_2;
	gl_Position = (mul(CORDY_MATRIX_MVP, v.vertex));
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
	float4 color_2 = 0;
	float4 tmpvar_3 = 0;
	tmpvar_3 = tex2D(_MainTex, xlv_TEXCOORD0);
	float4 tmpvar_4 = 0;
	tmpvar_4 = (tmpvar_3 * ((frac((_Time.w * _Params.x)) * _Params.y) + _Params.z));
	color_2 = tmpvar_4;
	tmpvar_1 = color_2;
	gl_FragColor = tmpvar_1;
	return gl_FragColor;
}
ENDCG


 }
}

}
