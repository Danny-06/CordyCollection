Shader "Cordy2/SilverTree/Screen Space (Text)" {
Properties {
 _MainTex ("Atlas", 2D) = "white" {}
 _Color ("ModColor", Color) = (1,1,1,1)
 _OutlineColor ("OutlineColor", Color) = (0,0,0,0)
 _CanvasSize ("Canvas Size", Vector) = (1280,752,1,0)
 _RotationVector1 ("RotationVector1", Vector) = (1,0,0,0)
 _RotationVector2 ("RotationVector2", Vector) = (0,1,0,0)
}
SubShader { 
 Tags { "Queue"="Overlay" "RenderType"="ScreenSpaceTextTransparent" }
 Pass {
  Tags { "Queue"="Overlay" "RenderType"="ScreenSpaceTextTransparent" }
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
float4 _CanvasSize;
float4 _RotationVector1;
float4 _RotationVector2;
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
	float4x4 canvas = transpose(float4x4(2.0 / _CanvasSize.x, 0.0, 0.0, 0.0, 0.0, 2.0 / _CanvasSize.y, 0.0, 0.0, 0.0, 0.0, 1.0, 0.0, -1.0, 1.0, 0.0, 1.0));
	float4x4 rot = transpose(float4x4(_RotationVector1, _RotationVector2, 0.0, 0.0, 1.0, 0.0, 0.0, 0.0, 0.0, 1.0));
	gl_Position = mul(rot, (mul(canvas, (mul(unity_ObjectToWorld, v.vertex)))));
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
