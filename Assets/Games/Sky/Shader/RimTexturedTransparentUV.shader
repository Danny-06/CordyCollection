Shader "Sky/SilverTree/RimTexturedTransparentUV" {
Properties {
 _Color ("Main Color", Color) = (1,1,1,1)
 _RimColor ("Rim Color", Color) = (1,1,1,1)
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _Speed ("Speed", Vector) = (5,0,0,0)
}
SubShader { 
 Tags { "LightMode"="Always" "Queue"="Transparent" "IgnoreProjector"="true" "RenderType"="Transparent" }
 Pass {
  Tags { "LightMode"="Always" "Queue"="Transparent" "IgnoreProjector"="true" "RenderType"="Transparent" }
  ZWrite Off
  Cull Off
  Blend SrcAlpha One
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_fog
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
float4 _Speed;
float4 _Color;
float4 _RimColor;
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
	tmpvar_2 = (mul(CORDY_MATRIX_MVP, v.vertex));
	float4 tmpvar_3 = 0;
	tmpvar_3.w = 0.0;
	tmpvar_3.xyz = normalize(v.normal);
	tmpvar_1.z = (mul(UNITY_MATRIX_IT_MV, tmpvar_3)).z;
	float2 tmpvar_4 = 0;
	tmpvar_4 = (_Speed.xy * _Time.xx);
	float2 tmpvar_5 = 0;
	tmpvar_5 = frac(abs(tmpvar_4));
	float tmpvar_6 = 0;
	if ((tmpvar_4.x >= 0.0))
	{
		tmpvar_6 = tmpvar_5.x;
	}
	else
	{
		tmpvar_6 = -(tmpvar_5.x);
	}
	{
	}
	float tmpvar_7 = 0;
	if ((tmpvar_4.y >= 0.0))
	{
		tmpvar_7 = tmpvar_5.y;
	}
	else
	{
		tmpvar_7 = -(tmpvar_5.y);
	}
	{
	}
	float2 tmpvar_8 = 0;
	tmpvar_8.x = tmpvar_6;
	tmpvar_8.y = tmpvar_7;
	tmpvar_1.xy = (v.texcoord.xy + tmpvar_8);
	gl_Position = tmpvar_2;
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
	float tmpvar_1 = 0;
	tmpvar_1 = abs(xlv_TEXCOORD0.z);
	float tmpvar_2 = 0;
	tmpvar_2 = (1.0 - tmpvar_1);
	float4 tmpvar_3 = 0;
	tmpvar_3 = tex2D(_MainTex, xlv_TEXCOORD0.xy);
	float4 tmpvar_4 = 0;
	tmpvar_4 = ((2.0 * (((_Color * tmpvar_1) * tmpvar_1) + (((_RimColor * tmpvar_2) * tmpvar_2) * tmpvar_2))) * tmpvar_3);
	gl_FragColor = tmpvar_4;
	UNITY_APPLY_FOG_COLOR(i.fogCoord, gl_FragColor, fixed4(0, 0, 0, 0));
	return gl_FragColor;
}
ENDCG


 }
}

}
