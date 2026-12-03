Shader "SilverTree/ColorizeByBlueWithOutline" {
Properties {
 _Color ("Main Color", Color) = (1,1,1,1)
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _OutlineThickness ("Outline Thickness in Pixels", Float) = 1.5
 _OutlineColor ("Outline Color", Color) = (0,0,0,1)
}
SubShader { 
 LOD 45
 Tags { "RenderType"="Opaque" }
 Pass {
  Tags { "RenderType"="Opaque" }
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_fog
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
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
	float2 xlv_TEXCOORD0 : TEXCOORD0;
	UNITY_FOG_COORDS(1)
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float2 xlv_TEXCOORD0 = (float2)0;
	float2 tmpvar_1 = 0;
	float2 tmpvar_2 = 0;
	tmpvar_2 = v.texcoord.xy;
	tmpvar_1 = tmpvar_2;
	gl_Position = (mul(CORDY_MATRIX_MVP, v.vertex));
	xlv_TEXCOORD0 = tmpvar_1;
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
	float4 tmpvar_2 = 0;
	tmpvar_2 = tex2D(_MainTex, xlv_TEXCOORD0);
	float4 tmpvar_3 = 0;
	tmpvar_3 = lerp(tmpvar_2, (_Color * dot(tmpvar_2, float4(0.333333, 0.333333, 0.333333, 0.333333))), ((float4)((_Color.w * (1.0 - tmpvar_2.z)))));
	tmpvar_1 = tmpvar_3;
	gl_FragColor = tmpvar_1;
	UNITY_APPLY_FOG(i.fogCoord, gl_FragColor);
	return gl_FragColor;
}
ENDCG


 }
 Pass {
  Name "HDOUTLINE"
  Tags { "RenderType"="Opaque" }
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
	float2 tmpvar_3 = 0;
	float4 tmpvar_4 = 0;
	tmpvar_4 = (mul(CORDY_MATRIX_MVP, v.vertex));
	tmpvar_2.w = tmpvar_4.w;
	float4 tmpvar_5 = 0;
	tmpvar_5.w = 0.0;
	tmpvar_5.xyz = normalize(v.normal);
	float2 tmpvar_6 = 0;
	tmpvar_6 = (mul(CORDY_MATRIX_MVP, tmpvar_5)).xy;
	norm2d_1 = tmpvar_6;
	float2 tmpvar_7 = 0;
	tmpvar_7 = normalize(norm2d_1);
	tmpvar_2.xy = (tmpvar_4.xy + ((((tmpvar_4.w * tmpvar_7) * 2.0) * _OutlineThickness) * _CustomScreenParams.xy));
	tmpvar_2.z = (tmpvar_4.z + 0.066);
	float2 tmpvar_8 = 0;
	tmpvar_8 = v.texcoord.xy;
	tmpvar_3 = tmpvar_8;
	gl_Position = tmpvar_2;
	xlv_TEXCOORD0 = tmpvar_3;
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
