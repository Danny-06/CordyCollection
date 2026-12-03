Shader "Cordy2/SilverTree/SimpleOpaqueParticle" {
Properties {
 _Color ("Main Color", Color) = (1,1,1,1)
}
SubShader { 
 Tags { "LightMode"="Always" "IgnoreProjector"="true" }
 Pass {
  Tags { "LightMode"="Always" "IgnoreProjector"="true" }
  Cull Off
  Fog { Mode Off }
  Color [_Color]
 }
}
}