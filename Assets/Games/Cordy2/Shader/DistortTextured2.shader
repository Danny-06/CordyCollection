Shader "Cordy2/SilverTree/DistortTextured2" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _IntensityTex ("Intensity Texture (Alpha)", 2D) = "white" {}
 _Tint ("Tint Color", Color) = (0.5,0.5,0.5,0.5)
}
SubShader { 
 Tags { "Queue"="Transparent+10" "IgnoreProjector"="true" "RenderType"="Transparent" }
 Pass {
  Tags { "LightMode"="Always" "Queue"="Transparent+10" "IgnoreProjector"="true" "RenderType"="Transparent" }
  ZWrite Off
  Cull Off
  Fog { Mode Off }
  Blend SrcAlpha OneMinusSrcAlpha
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
sampler2D _MainTex;
sampler2D _IntensityTex;
float4 _Tint;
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
	float4 xlv_TEXCOORD0 : TEXCOORD0;
	float3 xlv_TEXCOORD1 : TEXCOORD1;
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float4 xlv_TEXCOORD0 = (float4)0;
	float3 xlv_TEXCOORD1 = (float3)0;
	float4 tmpvar_1 = 0;
	float3 tmpvar_2 = 0;
	float4 tmpvar_3 = 0;
	tmpvar_3 = (mul(CORDY_MATRIX_MVP, v.vertex));
	float2 tmpvar_4 = 0;
	tmpvar_4 = ((tmpvar_3.xy + tmpvar_3.w) * 0.5);
	tmpvar_1.xy = tmpvar_4;
	float2 tmpvar_5 = 0;
	tmpvar_5 = tmpvar_3.zw;
	tmpvar_1.zw = tmpvar_5;
	float2 tmpvar_6 = 0;
	tmpvar_6 = v.texcoord.xy;
	tmpvar_2.xy = tmpvar_6;
	float tmpvar_7 = 0;
	tmpvar_7 = v.color.w;
	tmpvar_2.z = tmpvar_7;
	gl_Position = tmpvar_3;
	xlv_TEXCOORD0 = tmpvar_1;
	xlv_TEXCOORD1 = tmpvar_2;
	o.pos = CordyClipFromGL(gl_Position);
	o.xlv_TEXCOORD0 = xlv_TEXCOORD0;
	o.xlv_TEXCOORD1 = xlv_TEXCOORD1;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	float4 xlv_TEXCOORD0 = i.xlv_TEXCOORD0;
	float3 xlv_TEXCOORD1 = i.xlv_TEXCOORD1;
	float4 tmpvar_1 = 0;
	float4 tmpvar_2 = 0;
	tmpvar_2.zw = xlv_TEXCOORD0.zw;
	float4 col_3 = 0;
	float4 tmpvar_4 = 0;
	tmpvar_4 = tex2D(_IntensityTex, xlv_TEXCOORD1.xy);
	float tmpvar_5 = 0;
	tmpvar_5 = ((tmpvar_4.y * xlv_TEXCOORD1.z) * 1.5);
	tmpvar_2.xy = (xlv_TEXCOORD0.xy * lerp(1.0, 0.925, tmpvar_5));
	col_3.w = tmpvar_5;
	col_3.xyz = (tex2Dproj(_MainTex, tmpvar_2).xyz + (_Tint.xyz - 0.5));
	tmpvar_1 = col_3;
	gl_FragColor = tmpvar_1;
	return gl_FragColor;
}
ENDCG


 }
}

}
