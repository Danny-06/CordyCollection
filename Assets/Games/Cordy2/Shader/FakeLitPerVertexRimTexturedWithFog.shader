Shader "Cordy2/RimTexturedFakeLitPerVertexWithFog" {
Properties {
 _Color ("Main Color", Color) = (1,1,1,1)
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _RimFill ("Rim, Fill, _, _", Vector) = (1,0,0,0)
 _LightColor ("Light Color", Color) = (0.25,0.25,0.25,0)
}
SubShader { 
 Tags { "IgnoreProjector"="true" "RenderType"="Opaque" }
 Pass {
  Tags { "LightMode"="Always" "IgnoreProjector"="true" "RenderType"="Opaque" }
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_fog
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
float4 _CustomScreenParams;
float4 _CordyParams;
float4 _Color;
float2 _RimFill;
float4 _LightColor;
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
	float3 xlv_TEXCOORD0 : TEXCOORD0;
	float4 xlv_TEXCOORD1 : TEXCOORD1;
	UNITY_FOG_COORDS(2)
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float3 xlv_TEXCOORD0 = (float3)0;
	float4 xlv_TEXCOORD1 = (float4)0;
	float4 color_1 = 0;
	float fill_2 = 0;
	float3 tmpvar_3 = 0;
	float4 tmpvar_4 = 0;
	float4 tmpvar_5 = 0;
	tmpvar_5 = (mul(CORDY_MATRIX_MVP, v.vertex));
	float2 tmpvar_6 = 0;
	tmpvar_6 = v.texcoord.xy;
	tmpvar_3.xy = tmpvar_6;
	float4 tmpvar_7 = 0;
	tmpvar_7.w = 0.0;
	tmpvar_7.xyz = normalize(v.normal);
	float tmpvar_8 = 0;
	tmpvar_8 = -(normalize((mul(UNITY_MATRIX_IT_MV, tmpvar_7)).xyz).z);
	fill_2 = tmpvar_8;
	float tmpvar_9 = 0;
	tmpvar_9 = (1.0 + fill_2);
	float4 tmpvar_10 = 0;
	tmpvar_10 = (_Color * (((tmpvar_9 * tmpvar_9) * _RimFill.x) - (fill_2 * _RimFill.y)));
	color_1 = tmpvar_10;
	float3 pos_11 = 0;
	pos_11 = (tmpvar_5.xyz / tmpvar_5.w);
	float light_12 = 0;
	float3 tmpvar_13 = 0;
	tmpvar_13.yz = float2(1.0, 0.5);
	tmpvar_13.x = _CustomScreenParams.z;
	float3 arg0_14 = 0;
	arg0_14 = ((pos_11 - _CordyParams.xyz) * tmpvar_13);
	float tmpvar_15 = 0;
	tmpvar_15 = (1.1 - sqrt(dot(arg0_14, arg0_14)));
	light_12 = tmpvar_15;
	float tmpvar_16 = 0;
	tmpvar_16 = clamp(light_12, 0.0, 1.0);
	float4 tmpvar_17 = 0;
	tmpvar_17 = (((color_1 * tmpvar_16) * _LightColor) * 8.0);
	tmpvar_4 = tmpvar_17;
	gl_Position = tmpvar_5;
	xlv_TEXCOORD0 = tmpvar_3;
	xlv_TEXCOORD1 = tmpvar_4;
	o.pos = CordyClipFromGL(gl_Position);
	UNITY_TRANSFER_FOG(o, o.pos);
	o.xlv_TEXCOORD0 = xlv_TEXCOORD0;
	o.xlv_TEXCOORD1 = xlv_TEXCOORD1;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	float3 xlv_TEXCOORD0 = i.xlv_TEXCOORD0;
	float4 xlv_TEXCOORD1 = i.xlv_TEXCOORD1;
	float4 tmpvar_1 = 0;
	tmpvar_1 = (tex2D(_MainTex, xlv_TEXCOORD0.xy) * xlv_TEXCOORD1);
	gl_FragColor = tmpvar_1;
	UNITY_APPLY_FOG(i.fogCoord, gl_FragColor);
	return gl_FragColor;
}
ENDCG


 }
}

}
