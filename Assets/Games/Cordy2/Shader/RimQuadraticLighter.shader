Shader "SilverTree/Additive Rim Ripple (Quadratic Falloff)" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _Color ("Main Color", Color) = (1,1,1,1)
 _RimColor ("Rim Color", Color) = (0,0,0,1)
 _LightenColor ("Lighten Color", Color) = (1,1,1,1)
 _RippleParams ("RippleParams", Vector) = (0.6,2,0.008,0)
}
SubShader { 
 LOD 43
 Tags { "RenderType"="Opaque" }
 Pass {
  Tags { "RenderType"="Opaque" }
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_fog
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
float4 _RimColor;
float4 _RippleParams;
sampler2D _MainTex;
float4 _Color;
float4 _LightenColor;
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
	float3 xlv_TEXCOORD1 : TEXCOORD1;
	UNITY_FOG_COORDS(2)
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float3 xlv_TEXCOORD0 = (float3)0;
	float3 xlv_TEXCOORD1 = (float3)0;
	float rim_1 = 0;
	float3 tmpvar_2 = 0;
	float4 tmpvar_3 = 0;
	tmpvar_3 = (mul(CORDY_MATRIX_MVP, v.vertex));
	float4 tmpvar_4 = 0;
	tmpvar_4.w = 0.0;
	tmpvar_4.xyz = normalize(v.normal);
	float tmpvar_5 = 0;
	tmpvar_5 = (1.0 - normalize((mul(UNITY_MATRIX_IT_MV, tmpvar_4)).xyz).z);
	rim_1 = tmpvar_5;
	tmpvar_2.xy = v.texcoord.xy;
	tmpvar_2.z = ((tmpvar_3.y * _RippleParams.x) - (_Time.w * _RippleParams.y));
	gl_Position = tmpvar_3;
	xlv_TEXCOORD0 = tmpvar_2;
	xlv_TEXCOORD1 = ((rim_1 * rim_1) * _RimColor.xyz);
	o.pos = CordyClipFromGL(gl_Position);
	UNITY_TRANSFER_FOG(o, o.pos);
	o.xlv_TEXCOORD0 = xlv_TEXCOORD0;
	o.xlv_TEXCOORD1 = xlv_TEXCOORD1;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	float3 xlv_TEXCOORD0 = i.xlv_TEXCOORD0;
	float3 xlv_TEXCOORD1 = i.xlv_TEXCOORD1;
	float4 tmpvar_1 = 0;
	float3 tmpvar_2 = 0;
	tmpvar_2.yz = xlv_TEXCOORD0.yz;
	tmpvar_2.x = (xlv_TEXCOORD0.x + (sin(xlv_TEXCOORD0.z) * _RippleParams.z));
	float4 tmpvar_3 = 0;
	tmpvar_3 = tex2D(_MainTex, tmpvar_2.xy);
	float4 tmpvar_4 = 0;
	tmpvar_4.w = 0.0;
	tmpvar_4.xyz = xlv_TEXCOORD1;
	float4 tmpvar_5 = 0;
	tmpvar_5 = lerp(((tmpvar_3 * _Color) + tmpvar_4), _LightenColor, ((float4)((tmpvar_3.x * 0.75))));
	tmpvar_1 = tmpvar_5;
	gl_FragColor = tmpvar_1;
	UNITY_APPLY_FOG(i.fogCoord, gl_FragColor);
	return gl_FragColor;
}
ENDCG


 }
}

}
