Shader "Cordy2/Albedo WorldUV" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _Params ("xf,yf,xo,yo", Vector) = (1,1,0,0)
 _RippleParams ("RippleParams", Vector) = (0.6,2,0.008,0)
}
SubShader { 
 LOD 43
 Tags { "RenderType"="Opaque" }
 Pass {
  Tags { "RenderType"="Opaque" }
  Fog { Mode Off }
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
float4 _Params;
float3 _RippleParams;
float4 _WrappedTime;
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
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float3 xlv_TEXCOORD0 = (float3)0;
	float3 tmpvar_1 = 0;
	float3 tmpvar_2 = 0;
	tmpvar_2 = (mul(unity_ObjectToWorld, v.vertex)).xyz;
	tmpvar_1.xy = ((_Params.zw + tmpvar_2.xy) * _Params.xy);
	tmpvar_1.z = ((tmpvar_2.y * _RippleParams.x) - (_WrappedTime.w * _RippleParams.y));
	gl_Position = (mul(CORDY_MATRIX_MVP, v.vertex));
	xlv_TEXCOORD0 = tmpvar_1;
	o.pos = CordyClipFromGL(gl_Position);
	o.xlv_TEXCOORD0 = xlv_TEXCOORD0;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	float3 xlv_TEXCOORD0 = i.xlv_TEXCOORD0;
	float3 tmpvar_1 = 0;
	tmpvar_1.yz = xlv_TEXCOORD0.yz;
	tmpvar_1.x = (xlv_TEXCOORD0.x + (sin(xlv_TEXCOORD0.z) * _RippleParams.z));
	float4 tmpvar_2 = 0;
	tmpvar_2 = tex2D(_MainTex, tmpvar_1.xy);
	gl_FragColor = tmpvar_2;
	return gl_FragColor;
}
ENDCG


 }
}

}
