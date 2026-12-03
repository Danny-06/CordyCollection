Shader "SilverTree/Quadratic Rim, Static Specular" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _Color ("Main Color", Color) = (1,1,1,1)
 _RimColor ("Rim Color", Color) = (0.39,0.31,0.2,1)
 _HighlightColor ("Highlight Color", Color) = (0.39,0.31,0.2,1)
 _RemapParams ("x0,y0,xf,yf", Vector) = (0,0,1,1)
}
SubShader { 
 Tags { "RenderType"="Opaque" }
 Pass {
  Tags { "RenderType"="Opaque" }
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_fog
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
float4 _RimColor;
float4 _RemapParams;
float4 _HighlightColor;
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
	float3 xlv_TEXCOORD1 : TEXCOORD1;
	float4 xlv_TEXCOORD2 : TEXCOORD2;
	UNITY_FOG_COORDS(3)
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float2 xlv_TEXCOORD0 = (float2)0;
	float3 xlv_TEXCOORD1 = (float3)0;
	float4 xlv_TEXCOORD2 = (float4)0;
	float rim_1 = 0;
	float2 tmpvar_2 = 0;
	float4 tmpvar_3 = 0;
	tmpvar_3.zw = v.vertex.zw;
	float2x2 tmpvar_4 = (float2x2)0;
	glsl_setcol2(tmpvar_4, 0, (glsl_col4(unity_ObjectToWorld, 0)).xy);
	glsl_setcol2(tmpvar_4, 1, (glsl_col4(unity_ObjectToWorld, 1)).xy);
	tmpvar_3.xy = (((mul(tmpvar_4, v.vertex.xy)) * (_RemapParams.zw * float4(1.0, 1.0, 1.0, 1.0).w)) + _RemapParams.xy);
	float4 tmpvar_5 = 0;
	tmpvar_5.w = 0.0;
	tmpvar_5.xyz = normalize(v.normal);
	float tmpvar_6 = 0;
	tmpvar_6 = (1.0 - normalize((mul(UNITY_MATRIX_IT_MV, tmpvar_5)).xyz).z);
	rim_1 = tmpvar_6;
	float2 tmpvar_7 = 0;
	tmpvar_7 = v.texcoord.xy;
	tmpvar_2 = tmpvar_7;
	gl_Position = (mul(CORDY_MATRIX_MVP, v.vertex));
	xlv_TEXCOORD0 = tmpvar_2;
	xlv_TEXCOORD1 = ((rim_1 * rim_1) * _RimColor.xyz);
	xlv_TEXCOORD2 = tmpvar_3;
	o.pos = CordyClipFromGL(gl_Position);
	UNITY_TRANSFER_FOG(o, o.pos);
	o.xlv_TEXCOORD0 = xlv_TEXCOORD0;
	o.xlv_TEXCOORD1 = xlv_TEXCOORD1;
	o.xlv_TEXCOORD2 = xlv_TEXCOORD2;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	float2 xlv_TEXCOORD0 = i.xlv_TEXCOORD0;
	float3 xlv_TEXCOORD1 = i.xlv_TEXCOORD1;
	float4 xlv_TEXCOORD2 = i.xlv_TEXCOORD2;
	float4 tmpvar_1 = 0;
	float4 color1_2 = 0;
	float highlight_3 = 0;
	float tmpvar_4 = 0;
	tmpvar_4 = (1.0 - tex2D(_MainTex, xlv_TEXCOORD2.xy).w);
	highlight_3 = tmpvar_4;
	float4 tmpvar_5 = 0;
	tmpvar_5 = tex2D(_MainTex, xlv_TEXCOORD0);
	color1_2.w = tmpvar_5.w;
	color1_2.xyz = ((tmpvar_5.xyz * _Color.xyz) + xlv_TEXCOORD1);
	float4 tmpvar_6 = 0;
	tmpvar_6 = (color1_2 + ((highlight_3 * 4.0) * _HighlightColor));
	tmpvar_1 = tmpvar_6;
	gl_FragColor = tmpvar_1;
	UNITY_APPLY_FOG(i.fogCoord, gl_FragColor);
	return gl_FragColor;
}
ENDCG


 }
}

}
