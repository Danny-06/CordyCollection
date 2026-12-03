Shader "SilverTree/Metallic (Foreground)" {
Properties {
 _Color ("Main Color", Color) = (1,1,1,1)
 _MainTex ("Base (RGB)", 2D) = "white" {}
}
SubShader { 
 LOD 43
 Tags { "RenderType"="Opaque" "UseLOD"="true" }
 Pass {
  Name "HDFILL"
  Tags { "RenderType"="Opaque" "UseLOD"="true" }
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_fog
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
float4 _CustomScreenParams;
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
	float3 xlv_TEXCOORD1 : TEXCOORD1;
	UNITY_FOG_COORDS(2)
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float2 xlv_TEXCOORD0 = (float2)0;
	float3 xlv_TEXCOORD1 = (float3)0;
	float4 tmpvar_1 = 0;
	float4 tmpvar_2 = 0;
	tmpvar_2 = (mul(CORDY_MATRIX_MVP, v.vertex));
	tmpvar_1.xyw = tmpvar_2.xyw;
	float4 tmpvar_3 = 0;
	tmpvar_3.w = 0.0;
	tmpvar_3.xyz = normalize(v.normal);
	tmpvar_1.z = (tmpvar_2.z + (-0.05 * _CustomScreenParams.w));
	gl_Position = tmpvar_1;
	xlv_TEXCOORD0 = v.texcoord.xy;
	xlv_TEXCOORD1 = (mul(CORDY_MATRIX_MVP, tmpvar_3)).xyz;
	o.pos = CordyClipFromGL(gl_Position);
	UNITY_TRANSFER_FOG(o, o.pos);
	o.xlv_TEXCOORD0 = xlv_TEXCOORD0;
	o.xlv_TEXCOORD1 = xlv_TEXCOORD1;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	float2 xlv_TEXCOORD0 = i.xlv_TEXCOORD0;
	float3 xlv_TEXCOORD1 = i.xlv_TEXCOORD1;
	float4 texcol_1 = 0;
	float3 tmpvar_2 = 0;
	tmpvar_2 = normalize(xlv_TEXCOORD1);
	float4 tmpvar_3 = 0;
	tmpvar_3 = tex2D(_MainTex, xlv_TEXCOORD0);
	texcol_1 = tmpvar_3;
	float4 tmpvar_4 = 0;
	tmpvar_4 = ((_Color.xyz * texcol_1.xyz) * lerp(1.0, ((1.25 - (tmpvar_2.z * tmpvar_2.z)) + (1.5 * pow((tmpvar_2.z * tmpvar_2.z), 8.0))), texcol_1.w)).xyzz;
	gl_FragColor = tmpvar_4;
	UNITY_APPLY_FOG(i.fogCoord, gl_FragColor);
	return gl_FragColor;
}
ENDCG


 }
}

}
