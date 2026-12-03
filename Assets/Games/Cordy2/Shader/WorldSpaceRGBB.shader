Shader "Cordy2/SilverTree/World Space RGBB" {
Properties {
 _MainTex ("Atlas", 2D) = "white" {}
 _Color ("ModColor", Color) = (1,1,1,1)
}
SubShader { 
 Tags { "Queue"="Transparent+4" "IgnoreProjector"="true" "RenderType"="Transparent" }
 Pass {
  Tags { "Queue"="Transparent+4" "IgnoreProjector"="true" "RenderType"="Transparent" }
  ZWrite Off
  Cull Off
  Fog { Mode Off }
  Blend SrcAlpha OneMinusSrcAlpha
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
float4 _Color;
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
	float4 color : TEXCOORD1;
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float2 uv = (float2)0;
	float4 color = (float4)0;
	uv = v.texcoord.xy;
	color = v.color * _Color;
	gl_Position = mul(CORDY_MATRIX_MVP, v.vertex);
	o.pos = CordyClipFromGL(gl_Position);
	o.uv = uv;
	o.color = color;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	float2 uv = i.uv;
	float4 color = i.color;
	float4 incolor = tex2D(_MainTex, uv);
	float4 outcolor = 0;
	float key = incolor.y + incolor.y;
	outcolor.x = incolor.z;
	outcolor.y = incolor.x;
	outcolor.z = key - 1.0;
	outcolor.w = key;
	if (key < 1.0)
	{
		outcolor.xy += -0.125 * key;
		outcolor.z = incolor.x;
	}
	gl_FragColor = color * outcolor;
	return gl_FragColor;
}
ENDCG

 }
}

}
