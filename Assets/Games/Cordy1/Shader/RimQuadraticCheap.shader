Shader "Cordy1/SilverTree/Additive Rim (Quadratic Falloff) (Cheap)" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _Color ("Main Color", Color) = (1,1,1,1)
 _RimColor ("Rim Color", Color) = (0,0,0,1)
}
SubShader { 
 LOD 41
 Pass {
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_fog
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
sampler2D _MainTex;
float4 _RimColor;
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
	float3 nrml : TEXCOORD0;
	float2 uv : TEXCOORD1;
	UNITY_FOG_COORDS(2)
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float3 nrml = (float3)0;
	float2 uv = (float2)0;
	nrml = (((mul(CORDY_MATRIX_MVP, float4(v.normal, 0.0)))).xyz);
	uv = v.texcoord.xy;
	gl_Position = mul(CORDY_MATRIX_MVP, v.vertex);
	o.pos = CordyClipFromGL(gl_Position);
	UNITY_TRANSFER_FOG(o, o.pos);
	o.nrml = nrml;
	o.uv = uv;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	float3 nrml = i.nrml;
	float2 uv = i.uv;
	float rim = 1.0 + (nrml).z;
	float rim2 = rim * rim;
	float4 color1 = _Color * tex2D(_MainTex, uv);
	float4 color2 = _RimColor * rim2;
	float4 colorOut = color1 + color2;
	gl_FragColor = colorOut.xyzz;
	UNITY_APPLY_FOG(i.fogCoord, gl_FragColor);
	return gl_FragColor;
}
ENDCG

 }
}

}
