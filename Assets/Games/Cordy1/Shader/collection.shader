Shader "Cordy1/SilverTree/SparklyParticle" {
Properties {
 _Color ("Main Color", Color) = (1,1,1,1)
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
  Blend DstColor One
  SetTexture [_MainTex] { combine primary * texture }
 }
}
}