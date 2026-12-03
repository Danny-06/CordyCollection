Shader "Cordy2/SilverTree/Vertex Color FX" {
Properties {
 _Color ("Main Color", Color) = (1,1,1,1)
}
SubShader { 
 Tags { "Queue"="Transparent" "RenderType"="Transparent" }
 Pass {
  Tags { "Queue"="Transparent" "RenderType"="Transparent" }
  Cull Off
  Fog { Mode Off }
  Blend SrcAlpha One
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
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
	float4 color : TEXCOORD0;
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float4 color = (float4)0;
	gl_Position = mul(CORDY_MATRIX_MVP, v.vertex);
	color = v.color * _Color;
	o.pos = CordyClipFromGL(gl_Position);
	o.color = color;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	float4 color = i.color;
	gl_FragColor = color;
	return gl_FragColor;
}
ENDCG

 }
}

}
