Shader "Hidden/Render Normals" {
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
	float3 xlv_TEXCOORD1 : TEXCOORD0;
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float3 xlv_TEXCOORD1 = (float3)0;
	float4 tmpvar_1 = 0;
	tmpvar_1.w = 0.0;
	tmpvar_1.xyz = normalize(v.normal);
	gl_Position = (mul(CORDY_MATRIX_MVP, v.vertex));
	xlv_TEXCOORD1 = (mul(CORDY_MATRIX_MVP, tmpvar_1)).xyz;
	o.pos = CordyClipFromGL(gl_Position);
	o.xlv_TEXCOORD1 = xlv_TEXCOORD1;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	float3 xlv_TEXCOORD1 = i.xlv_TEXCOORD1;
	float3 tmpvar_1 = 0;
	tmpvar_1 = normalize(xlv_TEXCOORD1);
	float4 tmpvar_2 = 0;
	tmpvar_2.w = 1.0;
	tmpvar_2.x = tmpvar_1.x;
	tmpvar_2.y = tmpvar_1.y;
	tmpvar_2.z = -(tmpvar_1.z);
	gl_FragColor = tmpvar_2;
	return gl_FragColor;
}
ENDCG


 }
}

}
