Shader "Cordy2/SilverTree/Blended Simple" {
Properties {
 _MainTex ("Base (RGBA)", 2D) = "white" {}
}
SubShader { 
 Tags { "Queue"="Transparent+2" "IgnoreProjector"="true" "RenderType"="Transparent" }
 Pass {
  Tags { "Queue"="Transparent+2" "IgnoreProjector"="true" "RenderType"="Transparent" }
  BindChannels {
   Bind "vertex", Vertex
   Bind "color", Color
   Bind "texcoord", TexCoord
  }
  ZWrite Off
  Cull Off
  Fog { Mode Off }
  Blend SrcColor OneMinusSrcColor
  SetTexture [_MainTex] { combine texture * primary }
 }
}
}