Shader "Cordy2/Skyglobe1" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _Params ("uf,vf,vo,_", Vector) = (2,0.015,0.4,0)
}
SubShader { 
 Tags { "IgnoreProjector"="true" "RenderType"="OpaqueInsideOut" }
 Pass {
  Tags { "LightMode"="Always" "IgnoreProjector"="true" "RenderType"="OpaqueInsideOut" }
  Cull Front
  Fog { Mode Off }
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
float4 _Params;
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
	float2 tmpvar_2 = 0;
	tmpvar_2.x = (v.texcoord.x * _Params.x);
	tmpvar_2.y = ((v.vertex.y * _Params.y) + _Params.z);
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
	float4 tmpvar_2 = 0;
	tmpvar_2 = tex2D(_MainTex, xlv_TEXCOORD0);
	tmpvar_1 = tmpvar_2;
	gl_FragColor = tmpvar_1;
	return gl_FragColor;
}
ENDCG


 }
}

}
