Shader "SilverTree/Texture Multiply" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _LerpTex ("Secondary (RBG)", 2D) = "secondary" {}
 _Color ("Main Color", Color) = (1,1,1,1)
 _Emissive ("Emissive Color", Color) = (0,0,0,0)
 _Norm ("Lerp Amount", Float) = 0
 _MinNorm ("Min Lerp Amount", Float) = 0
}
SubShader { 
 Pass {
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_fog
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
sampler2D _MainTex;
sampler2D _LerpTex;
float4 _Color;
float4 _Emissive;
float _Norm;
float _MinNorm;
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
	UNITY_FOG_COORDS(1)
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float2 uv = (float2)0;
	uv = v.texcoord.xy;
	gl_Position = mul(CORDY_MATRIX_MVP, v.vertex);
	o.pos = CordyClipFromGL(gl_Position);
	UNITY_TRANSFER_FOG(o, o.pos);
	o.uv = uv;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	float2 uv = i.uv;
	gl_FragColor = (_Color * tex2D(_MainTex, uv) * lerp(tex2D(_LerpTex, uv), float4(1.0, 1.0, 1.0, 1.0), _MinNorm + _Norm * (1.0 - _MinNorm)) + _Emissive).xyzz;
	UNITY_APPLY_FOG(i.fogCoord, gl_FragColor);
	return gl_FragColor;
}
ENDCG

 }
}

}
