Shader "Cordy1/SilverTree/Vertex Colored" {
Properties {
 _Color ("Main Color", Color) = (1,1,1,1)
 _Emission ("Emmisive Color", Color) = (0,0,0,0)
 _MainTex ("Base (RGB)", 2D) = "black" {}
}
SubShader { 
 Pass {
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_fog
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
float4 _Emission;
sampler2D _MainTex;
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
	float2 uv : TEXCOORD0;
	float4 vertexColor : TEXCOORD1;
	UNITY_FOG_COORDS(2)
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float2 uv = (float2)0;
	float4 vertexColor = (float4)0;
	uv = v.texcoord.xy;
	gl_Position = mul(CORDY_MATRIX_MVP, v.vertex);
	vertexColor = v.color + _Emission;
	o.pos = CordyClipFromGL(gl_Position);
	UNITY_TRANSFER_FOG(o, o.pos);
	o.uv = uv;
	o.vertexColor = vertexColor;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	float2 uv = i.uv;
	float4 vertexColor = i.vertexColor;
	gl_FragColor = tex2D(_MainTex, uv) * vertexColor;
	UNITY_APPLY_FOG(i.fogCoord, gl_FragColor);
	return gl_FragColor;
}
ENDCG

 }
}

}
