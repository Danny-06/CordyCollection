Shader "Cordy2/AlbedoMotionStretch" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _Displacement ("X, Y, Z, _", Vector) = (0,0,0,0)
}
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
float3 _Displacement;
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
	float4 pos_1 = 0;
	float4 tmpvar_2 = 0;
	tmpvar_2.w = 0.0;
	tmpvar_2.xyz = normalize(v.normal);
	float4 tmpvar_3 = 0;
	tmpvar_3 = (mul(unity_ObjectToWorld, v.vertex));
	pos_1.w = tmpvar_3.w;
	float3 tmpvar_4 = 0;
	tmpvar_4 = normalize(_Displacement);
	pos_1.xyz = (tmpvar_3.xyz + (_Displacement * clamp(dot(tmpvar_4, (mul(tmpvar_2, unity_WorldToObject)).xyz), 0.0, 1.0)));
	pos_1 = (mul(unity_WorldToObject, pos_1));
	pos_1.xyz = (pos_1.xyz * float4(1.0, 1.0, 1.0, 1.0).w);
	gl_Position = (mul(CORDY_MATRIX_MVP, pos_1));
	xlv_TEXCOORD0 = v.texcoord.xy;
	o.pos = CordyClipFromGL(gl_Position);
	o.xlv_TEXCOORD0 = xlv_TEXCOORD0;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	float2 xlv_TEXCOORD0 = i.xlv_TEXCOORD0;
	float4 tmpvar_1 = 0;
	tmpvar_1 = tex2D(_MainTex, xlv_TEXCOORD0);
	gl_FragColor = tmpvar_1;
	return gl_FragColor;
}
ENDCG


 }
}

}
