Shader "Cordy2/SilverTree/Cordy Logo" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _Color ("Main Color", Color) = (0.82,0.82,0.82,1)
 _RimColor ("Rim Color", Color) = (0.48,0.72,0.96,1)
 _OutlineThickness ("Outline Thickness in Pixels", Float) = 1.5
 _OutlineColor ("Outline Color", Color) = (0,0,0,0.5)
}
SubShader { 
 Tags { "RenderType"="Opaque" }
 Pass {
  Tags { "RenderType"="Opaque" }
  Fog { Mode Off }
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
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
	float2 xlv_TEXCOORD0 : TEXCOORD0;
	float3 xlv_TEXCOORD1 : TEXCOORD1;
	float3 xlv_TEXCOORD2 : TEXCOORD2;
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float2 xlv_TEXCOORD0 = (float2)0;
	float3 xlv_TEXCOORD1 = (float3)0;
	float3 xlv_TEXCOORD2 = (float3)0;
	float4 tmpvar_1 = 0;
	tmpvar_1.w = 0.0;
	tmpvar_1.xyz = normalize(v.normal);
	gl_Position = (mul(CORDY_MATRIX_MVP, v.vertex));
	xlv_TEXCOORD0 = v.texcoord.xy;
	xlv_TEXCOORD1 = (mul(unity_ObjectToWorld, tmpvar_1)).xyz;
	xlv_TEXCOORD2 = (mul(unity_ObjectToWorld, v.vertex)).xyz;
	o.pos = CordyClipFromGL(gl_Position);
	o.xlv_TEXCOORD0 = xlv_TEXCOORD0;
	o.xlv_TEXCOORD1 = xlv_TEXCOORD1;
	o.xlv_TEXCOORD2 = xlv_TEXCOORD2;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	float2 xlv_TEXCOORD0 = i.xlv_TEXCOORD0;
	float3 xlv_TEXCOORD1 = i.xlv_TEXCOORD1;
	float3 xlv_TEXCOORD2 = i.xlv_TEXCOORD2;
	float tmpvar_1 = 0;
	tmpvar_1 = (1.0 - dot(normalize((_WorldSpaceCameraPos - xlv_TEXCOORD2)), xlv_TEXCOORD1));
	float4 tmpvar_2 = 0;
	tmpvar_2 = tex2D(_MainTex, xlv_TEXCOORD0);
	float4 tmpvar_3 = 0;
	tmpvar_3 = ((_Color * tmpvar_2) + (_RimColor * (tmpvar_1 * tmpvar_1)));
	gl_FragColor = tmpvar_3;
	return gl_FragColor;
}
ENDCG


 }
 Pass {
  Name "HDOUTLINE"
  Tags { "RenderType"="Opaque" }
  Cull Off
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_fog
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
float4 _CustomScreenParams;
float _OutlineThickness;
float4 _OutlineColor;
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
	UNITY_FOG_COORDS(1)
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float2 xlv_TEXCOORD0 = (float2)0;
	float2 norm2d_1 = 0;
	float4 tmpvar_2 = 0;
	float4 tmpvar_3 = 0;
	tmpvar_3 = (mul(CORDY_MATRIX_MVP, v.vertex));
	tmpvar_2.w = tmpvar_3.w;
	float4 tmpvar_4 = 0;
	tmpvar_4.w = 0.0;
	tmpvar_4.xyz = normalize(v.normal);
	float2 tmpvar_5 = 0;
	tmpvar_5 = (mul(CORDY_MATRIX_MVP, tmpvar_4)).xy;
	norm2d_1 = tmpvar_5;
	float2 tmpvar_6 = 0;
	tmpvar_6 = normalize(norm2d_1);
	tmpvar_2.xy = (tmpvar_3.xy + ((((tmpvar_3.w * tmpvar_6) * 2.0) * _OutlineThickness) * _CustomScreenParams.xy));
	tmpvar_2.z = (tmpvar_3.z + (0.016 * _CustomScreenParams.w));
	gl_Position = tmpvar_2;
	xlv_TEXCOORD0 = v.texcoord.xy;
	o.pos = CordyClipFromGL(gl_Position);
	UNITY_TRANSFER_FOG(o, o.pos);
	o.xlv_TEXCOORD0 = xlv_TEXCOORD0;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	float2 xlv_TEXCOORD0 = i.xlv_TEXCOORD0;
	float4 tmpvar_1 = 0;
	float4 rv_2 = 0;
	rv_2.xyz = lerp(tex2D(_MainTex, xlv_TEXCOORD0), _OutlineColor, _OutlineColor.wwww).xyz;
	rv_2.w = 1.0;
	tmpvar_1 = rv_2;
	gl_FragColor = tmpvar_1;
	UNITY_APPLY_FOG(i.fogCoord, gl_FragColor);
	return gl_FragColor;
}
ENDCG


 }
}

}
