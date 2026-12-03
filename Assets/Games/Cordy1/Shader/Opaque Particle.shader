Shader "Cordy1/SilverTree/Opaque Particle" {
Properties {
 _Color ("Main Color", Color) = (1,1,1,1)
}
SubShader { 
 Pass {
  BindChannels {
   Bind "vertex", Vertex
   Bind "color", Color
  }
  Cull Off
  Fog { Mode Off }
  SetTexture [_Color] { combine primary }
 }
}
}