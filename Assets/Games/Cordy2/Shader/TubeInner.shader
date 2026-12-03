Shader "Cordy2/SilverTree/Tube (Inner)" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _GlowTex ("Glow", 2D) = "white" {}
 _GlowRatio ("Glow Ratio", Float) = 0
 _RotationsPerSecond ("Rotation Speed", Float) = 1
}
SubShader { 
 Pass {
  Fog { Mode Off }
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
float _GlowRatio;
float _RotationsPerSecond;
float4 _WrappedTime;
sampler2D _MainTex;
sampler2D _GlowTex;
float saturate_g(float val)
{
	return max(0.0, min(val, 1.0));
}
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
	float2 uv2 : TEXCOORD1;
	float glow : TEXCOORD2;
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float2 uv = (float2)0;
	float2 uv2 = (float2)0;
	float glow = (float)0;
	float2 uvtemp = v.texcoord.xy;
	uvtemp.y += glsl_mod(_RotationsPerSecond * _WrappedTime.w, 1.0);
	uv = v.texcoord.xy;
	uv2 = uvtemp;
	gl_Position = mul(CORDY_MATRIX_MVP, v.vertex);
	glow = saturate_g((-1.0 / 0.01) * uv.x + (-1.0 + (1.05 * _GlowRatio) / 0.01));
	o.pos = CordyClipFromGL(gl_Position);
	o.uv = uv;
	o.uv2 = uv2;
	o.glow = glow;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	float2 uv = i.uv;
	float2 uv2 = i.uv2;
	float glow = i.glow;
	gl_FragColor = tex2D(_MainTex, uv) + glow * tex2D(_GlowTex, uv2);
	return gl_FragColor;
}
ENDCG

 }
}

}
