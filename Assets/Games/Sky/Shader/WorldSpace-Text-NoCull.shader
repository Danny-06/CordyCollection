Shader "SilverTree/World Space (Text) (No Cull)" {
Properties {
 _MainTex ("Atlas", 2D) = "white" {}
 _Color ("ModColor", Color) = (1,1,1,1)
 _OutlineColor ("OutlineColor", Color) = (0,0,0,0)
}
SubShader { 
 Tags { "Queue"="Transparent+399" "IgnoreProjector"="true" "RenderType"="Transparent" }
 Pass {
  Tags { "Queue"="Transparent+399" "IgnoreProjector"="true" "RenderType"="Transparent" }
  ZTest Always
  ZWrite Off
  Cull Off
  Fog { Mode Off }
  Blend SrcAlpha OneMinusSrcAlpha
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
sampler2D _MainTex;
float4 _Color;
float4 _OutlineColor;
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
	uv = v.texcoord.xy;
	gl_Position = mul(CORDY_MATRIX_MVP, v.vertex);
	o.pos = CordyClipFromGL(gl_Position);
	o.uv = uv;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	float2 uv = i.uv;
	float4 texcol = tex2D(_MainTex, uv);
	float4 tmp = _Color;
	tmp.xyz = tmp.xyz * (texcol.x + _OutlineColor.xyz);
	tmp.w = tmp.w * texcol.y;
	gl_FragColor = tmp;
	return gl_FragColor;
}
ENDCG

 }
}

}
