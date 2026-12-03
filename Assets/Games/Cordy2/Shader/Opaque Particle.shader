Shader "Cordy2/SilverTree/Opaque Particle" {
Properties {
 _Color ("Main Color", Color) = (1,1,1,1)
}
SubShader { 
 Tags { "RenderType"="OpaqueNoCull" }
 Pass {
  Tags { "RenderType"="OpaqueNoCull" }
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