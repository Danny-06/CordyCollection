Shader "Cordy2/SilverTree/Additive Particle" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" {}
}
SubShader { 
 Tags { "Queue"="Geometry+800" }
 Pass {
  Tags { "Queue"="Geometry+800" }
  BindChannels {
   Bind "vertex", Vertex
   Bind "color", Color
   Bind "texcoord", TexCoord
  }
  ZWrite Off
  Cull Off
  Fog { Mode Off }
  Blend One One
  SetTexture [_MainTex] { combine primary * texture }
 }
}
}