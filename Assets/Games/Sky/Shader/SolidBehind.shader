Shader "SilverTree/Solid (Behind)" {
Properties {
 _Color ("Color", Color) = (1,1,1,1)
}
SubShader { 
 Pass {
  Cull Off
  Fog { Mode Off }
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
#include "CordyGLSL.cginc"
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
};
v2f vert(appdata v)
{
	v2f o;
	float4 gl_Position = float4(0.0, 0.0, 0.0, 1.0);
	float4 tmpvar_1 = 0;
	float4 tmpvar_2 = 0;
	tmpvar_2 = (mul(CORDY_MATRIX_MVP, v.vertex));
	tmpvar_1.xyw = tmpvar_2.xyw;
	tmpvar_1.z = (tmpvar_2.z + 0.05);
	gl_Position = tmpvar_1;
	o.pos = CordyClipFromGL(gl_Position);
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 gl_FragColor = float4(0.0, 0.0, 0.0, 0.0);
	float4 tmpvar_1 = 0;
	tmpvar_1 = _Color;
	gl_FragColor = tmpvar_1;
	return gl_FragColor;
}
ENDCG


 }
}

}
