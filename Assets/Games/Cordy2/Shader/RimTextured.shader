Shader "Cordy2/SilverTree/RimTextured" {
Properties {
 _Color ("Main Color", Color) = (1,1,1,1)
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _Rim ("Rim", Float) = 1
 _Fill ("Fill", Float) = 0
}
SubShader { 
 Tags { "IgnoreProjector"="true" "RenderType"="Opaque" }
 Pass {
  Tags { "LightMode"="Always" "IgnoreProjector"="true" "RenderType"="Opaque" }
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_fog
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
float4 _Color;
float _Rim;
float _Fill;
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
	float3 xlv_TEXCOORD0 : TEXCOORD0;
	UNITY_FOG_COORDS(1)
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float3 xlv_TEXCOORD0 = (float3)0;
	float3 tmpvar_1 = 0;
	float4 tmpvar_2 = 0;
	tmpvar_2.w = 0.0;
	tmpvar_2.xyz = normalize(v.normal);
	float tmpvar_3 = 0;
	tmpvar_3 = -(normalize((mul(UNITY_MATRIX_IT_MV, tmpvar_2)).xyz).z);
	tmpvar_1.z = tmpvar_3;
	float2 tmpvar_4 = 0;
	tmpvar_4 = v.texcoord.xy;
	tmpvar_1.xy = tmpvar_4;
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
	float3 xlv_TEXCOORD0 = i.xlv_TEXCOORD0;
	float4 tmpvar_1 = 0;
	float tmpvar_2 = 0;
	tmpvar_2 = (1.0 + xlv_TEXCOORD0.z);
	float4 tmpvar_3 = 0;
	tmpvar_3 = tex2D(_MainTex, xlv_TEXCOORD0.xy);
	tmpvar_1 = ((_Color * (((tmpvar_2 * tmpvar_2) * _Rim) - (xlv_TEXCOORD0.z * _Fill))) * tmpvar_3);
	gl_FragColor = tmpvar_1;
	UNITY_APPLY_FOG(i.fogCoord, gl_FragColor);
	return gl_FragColor;
}
ENDCG


 }
}

}
