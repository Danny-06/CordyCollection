Shader "SilverTree/Emissive (Alpha Test)" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _Color ("Main Color", Color) = (1,1,1,1)
}
SubShader { 
 Pass {
  Cull Off
  Fog { Mode Off }
  AlphaTest GEqual 0.4
  SetTexture [_MainTex] { ConstantColor [_Color] combine texture * constant }
 }
}
Fallback "Diffuse"
}