Shader "Cordy2/SilverTree/Rim Lookup Additive" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" {}
}
SubShader { 
 Tags { "Queue"="Transparent+3" "RenderType"="Transparent" }
 Pass {
  Tags { "Queue"="Transparent+3" "RenderType"="Transparent" }
  ZWrite Off
  Fog { Mode Off }
  Blend One One
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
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
	float2 uv : TEXCOORD0;
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float2 uv = (float2)0;
	float3 nrml = (((mul(CORDY_MATRIX_MVP, float4(v.normal, 0.0)))).xyz);
	uv = float2(1.0 + nrml.z, v.texcoord.y);
	gl_Position = mul(CORDY_MATRIX_MVP, v.vertex);
	o.pos = CordyClipFromGL(gl_Position);
	o.uv = uv;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	float2 uv = i.uv;
	float3 colorOut = tex2D(_MainTex, uv).xyz;
	gl_FragColor = colorOut.xyzz;
	return gl_FragColor;
}
ENDCG

 }
}

}
