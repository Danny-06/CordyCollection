Shader "Cordy2/Albedo Static Specular" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" {}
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
float4 _RemapParams;
float4 _HighlightColor;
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
	UNITY_FOG_COORDS(2)
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float2 xlv_TEXCOORD0 = (float2)0;
	float4 xlv_TEXCOORD1 = (float4)0;
	float2 tmpvar_1 = 0;
	float4 tmpvar_2 = 0;
	tmpvar_2.zw = v.vertex.zw;
	float2x2 tmpvar_3 = (float2x2)0;
	glsl_setcol2(tmpvar_3, 0, (glsl_col4(unity_ObjectToWorld, 0)).xy);
	glsl_setcol2(tmpvar_3, 1, (glsl_col4(unity_ObjectToWorld, 1)).xy);
	tmpvar_2.xy = (((mul(tmpvar_3, v.vertex.xy)) * (_RemapParams.zw * float4(1.0, 1.0, 1.0, 1.0).w)) + _RemapParams.xy);
	float2 tmpvar_4 = 0;
	tmpvar_4 = v.texcoord.xy;
	tmpvar_1 = tmpvar_4;
	gl_Position = (mul(CORDY_MATRIX_MVP, v.vertex));
	xlv_TEXCOORD0 = tmpvar_1;
	xlv_TEXCOORD1 = tmpvar_2;
	o.pos = CordyClipFromGL(gl_Position);
	UNITY_TRANSFER_FOG(o, o.pos);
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
	float highlight_2 = 0;
	float tmpvar_3 = 0;
	tmpvar_3 = (1.0 - tex2D(_MainTex, xlv_TEXCOORD1.xy).w);
	highlight_2 = tmpvar_3;
	float4 tmpvar_4 = 0;
	tmpvar_4 = tex2D(_MainTex, xlv_TEXCOORD0);
	float4 tmpvar_5 = 0;
	tmpvar_5 = (tmpvar_4 + ((highlight_2 * 4.0) * _HighlightColor));
	tmpvar_1 = tmpvar_5;
	gl_FragColor = tmpvar_1;
	UNITY_APPLY_FOG(i.fogCoord, gl_FragColor);
	return gl_FragColor;
}
ENDCG


 }
}

}
