Shader "SilverTree/AdditiveMetallicChannelMixed" {
Properties {
 _RColor ("Red Color", Color) = (1,0,0,1)
 _GColor ("Green Color", Color) = (0,1,0,1)
 _BColor ("Blue Color", Color) = (0,0,1,1)
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _OutlineThickness ("Outline Thickness in Pixels", Float) = 1.15
 _OutlineOpacity ("Outline Opacity", Float) = 0.5
 _OutlineColor ("Outline Color", Color) = (0,0,0,1)
}
SubShader { 
 Tags { "Queue"="Transparent+1" }
 Pass {
  Name "HDFILL"
  Tags { "Queue"="Transparent+1" }
  ZWrite Off
  Cull Off
  Fog { Mode Off }
  Blend One One
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
sampler2D _MainTex;
float4 _RColor;
float4 _GColor;
float4 _BColor;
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
	float3 nrml : TEXCOORD0;
	float2 uv : TEXCOORD1;
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float3 nrml = (float3)0;
	float2 uv = (float2)0;
	nrml = ((mul(CORDY_MATRIX_MVP, float4(v.normal, 0.0)))).xyz;
	uv = v.texcoord.xy;
	gl_Position = mul(CORDY_MATRIX_MVP, v.vertex);
	o.pos = CordyClipFromGL(gl_Position);
	o.nrml = nrml;
	o.uv = uv;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	float3 nrml = i.nrml;
	float2 uv = i.uv;
	float rim = normalize(nrml).z;
	float rim2 = 1.25 - rim * rim + 1.5 * (pow(rim * rim, 8.0));
	float4 texcol = tex2D(_MainTex, uv);
	float unshiny = texcol.w;
	float rim3 = lerp(rim2, 1.0, unshiny);
	float3x3 tints = transpose(float3x3(_RColor.xyz, _GColor.xyz, _BColor.xyz));
	float3 colorOut = (lerp(mul(tints, texcol.xyz), texcol.xyz, unshiny)) * (rim3 - 1.0);
	gl_FragColor = colorOut.xyzz;
	return gl_FragColor;
}
ENDCG

 }
}

}
