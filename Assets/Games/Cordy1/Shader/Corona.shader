Shader "SilverTree/Corona" {
Properties {
 _MainTex ("Particle Texture", 2D) = "white" {}
}
SubShader { 
 Tags { "Queue"="Geometry-5" "IgnoreProjector"="true" }
 Pass {
  Tags { "Queue"="Geometry-5" "IgnoreProjector"="true" }
  BindChannels {
   Bind "vertex", Vertex
   Bind "color", Color
   Bind "texcoord", TexCoord
  }
  ZWrite Off
  Cull Off
  Fog { Mode Off }
  Blend SrcAlpha One
  SetTexture [_MainTex] { combine texture * primary double }
 }
}
}