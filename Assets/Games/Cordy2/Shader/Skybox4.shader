Shader "Cordy2/Skybox4" {
Properties {
 _BackTex ("Texture", 2D) = "white" {}
 _TopColor ("Top Color", Color) = (0,0,0,1)
 _BottomColor ("Bottom Color", Color) = (0,0,0,1)
}
SubShader { 
 Tags { "Queue"="Background" "RenderType"="Background" }
 Pass {
  Tags { "Queue"="Background" "RenderType"="Background" }
  ZWrite Off
  Fog { Mode Off }
  SetTexture [_BackTex] { combine texture }
 }
 Pass {
  Tags { "Queue"="Background" "RenderType"="Background" }
  ZWrite Off
  Fog { Mode Off }
  SetTexture [_BackTex] { combine texture }
 }
 Pass {
  Tags { "Queue"="Background" "RenderType"="Background" }
  ZWrite Off
  Fog { Mode Off }
  SetTexture [_BackTex] { combine texture }
 }
 Pass {
  Tags { "Queue"="Background" "RenderType"="Background" }
  ZWrite Off
  Fog { Mode Off }
  SetTexture [_BackTex] { combine texture }
 }
 Pass {
  Tags { "Queue"="Background" "RenderType"="Background" }
  ZWrite Off
  Fog { Mode Off }
  SetTexture [_BackTex] { ConstantColor [_TopColor] combine constant }
 }
 Pass {
  Tags { "Queue"="Background" "RenderType"="Background" }
  ZWrite Off
  Fog { Mode Off }
  SetTexture [_BackTex] { ConstantColor [_BottomColor] combine constant }
 }
}
}