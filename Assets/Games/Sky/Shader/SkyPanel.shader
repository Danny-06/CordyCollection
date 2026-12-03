Shader "SilverTree/SkyPanel" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _Params ("ScaleX, ScaleY, OffsetX, OffsetY", Vector) = (1,1,0,0)
 _Params2 ("NextScaleX, NextScaleY, Unused, Unused", Vector) = (1,1,0,0)
}
SubShader { 
 Tags { "Queue"="Transparent-420" "RenderType"="Background" }
 Pass {
  Tags { "Queue"="Transparent-420" "RenderType"="Background" }
  ZWrite Off
  Cull Off
  Fog { Mode Off }
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
float4 _Params;
float2 _Params2;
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
	float2 xlv_TEXCOORD0 : TEXCOORD0;
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float2 xlv_TEXCOORD0 = (float2)0;
	float4 tmpvar_1 = 0;
	tmpvar_1.zw = v.vertex.zw;
	float tmpvar_2 = 0;
	tmpvar_2 = lerp(_Params.x, _Params2.x, v.texcoord.y);
	tmpvar_1.x = (v.vertex.x * tmpvar_2);
	tmpvar_1.y = (v.vertex.y * _Params.y);
	tmpvar_1.xy = (tmpvar_1.xy + _Params.zw);
	tmpvar_1.z = 1.0;
	gl_Position = tmpvar_1;
	xlv_TEXCOORD0 = v.texcoord.xy;
	o.pos = CordyClipFromGL(gl_Position);
	o.xlv_TEXCOORD0 = xlv_TEXCOORD0;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	float2 xlv_TEXCOORD0 = i.xlv_TEXCOORD0;
	float4 tmpvar_1 = 0;
	tmpvar_1 = tex2D(_MainTex, xlv_TEXCOORD0);
	gl_FragColor = tmpvar_1;
	return gl_FragColor;
}
ENDCG


 }
}

}
