Shader "SilverTree/Diffuse Ripple" {
Properties {
 _Color ("Main Color", Color) = (1,1,1,1)
 _MainTex ("Base (RGBA)", 2D) = "white" {}
 _RippleParams ("RippleParams", Vector) = (0.6,2,0.008,0)
}
SubShader { 
 LOD 43
 Tags { "IgnoreProjector"="true" "RenderType"="Opaque" }
 Pass {
  Tags { "IgnoreProjector"="true" "RenderType"="Opaque" }
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_fog
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
float4 _RippleParams;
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
	tmpvar_1.xy = v.texcoord.xy;
	tmpvar_1.z = ((tmpvar_2.y * _RippleParams.x) - (_Time.w * _RippleParams.y));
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
	float3 tmpvar_1 = 0;
	tmpvar_1.yz = xlv_TEXCOORD0.yz;
	float4 rv_2 = 0;
	tmpvar_1.x = (xlv_TEXCOORD0.x + (sin(xlv_TEXCOORD0.z) * _RippleParams.z));
	float4 tmpvar_3 = 0;
	tmpvar_3 = tex2D(_MainTex, tmpvar_1.xy);
	rv_2 = tmpvar_3;
	float4 tmpvar_4 = 0;
	tmpvar_4 = lerp(rv_2, _Color, ((float4)((rv_2.x * 0.75))));
	rv_2 = tmpvar_4;
	gl_FragColor = tmpvar_4;
	UNITY_APPLY_FOG(i.fogCoord, gl_FragColor);
	return gl_FragColor;
}
ENDCG


 }
}

}
