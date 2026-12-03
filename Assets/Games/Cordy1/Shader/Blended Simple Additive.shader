Shader "Cordy1/SilverTree/Blended Simple Additive" {
Properties {
 _MainTex ("Base (RGBA)", 2D) = "white" {}
}
SubShader { 
 Tags { "Queue"="Transparent+9" "IgnoreProjector"="true" "RenderType"="Transparent" }
 Pass {
  Tags { "Queue"="Transparent+9" "IgnoreProjector"="true" "RenderType"="Transparent" }
  BindChannels {
   Bind "vertex", Vertex
   Bind "color", Color
   Bind "texcoord", TexCoord
  }
  ZWrite Off
  Cull Off
  Fog { Mode Off }
  Blend SrcColor One
  SetTexture [_MainTex] { combine texture * primary }
 }
}
}