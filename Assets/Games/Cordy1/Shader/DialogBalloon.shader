Shader "SilverTree/Dialog Balloon" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" {}
}
SubShader { 
 Pass {
  Cull Off
  Fog { Mode Off }
  AlphaTest GEqual 0.4
  SetTexture [_MainTex] { combine texture }
 }
}
Fallback "Diffuse"
}