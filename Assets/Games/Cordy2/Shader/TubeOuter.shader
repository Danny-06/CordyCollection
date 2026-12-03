Shader "Cordy2/SilverTree/Tube (Outer)" {
Properties {
 _RimColor ("Rim Color", Color) = (0,0,0,1)
}
SubShader { 
 LOD 43
 Tags { "Queue"="Transparent" "RenderType"="Transparent" }
 Pass {
  Tags { "Queue"="Transparent" "RenderType"="Transparent" }
  ZWrite Off
  Blend SrcAlpha OneMinusSrcAlpha
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_fog
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
float4 _RimColor;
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
	UNITY_FOG_COORDS(1)
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float3 nrml = (float3)0;
	gl_Position = mul(CORDY_MATRIX_MVP, v.vertex);
	nrml = (mul(CORDY_MATRIX_MVP, float4(v.normal, 0.0))).xyz;
	o.pos = CordyClipFromGL(gl_Position);
	UNITY_TRANSFER_FOG(o, o.pos);
	o.nrml = nrml;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	float3 nrml = i.nrml;
	float rim = -normalize(nrml).z;
	float rim2 = (1.0 - rim * rim) * 0.75 + pow(rim * rim, 8.0);
	gl_FragColor = rim2 * _RimColor;
	UNITY_APPLY_FOG(i.fogCoord, gl_FragColor);
	return gl_FragColor;
}
ENDCG

 }
}

}
