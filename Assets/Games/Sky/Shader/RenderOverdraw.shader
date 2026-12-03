Shader "Hidden/Render Overdraw Z" {
SubShader { 
 Tags { "RenderType"="Opaque" }
 Pass {
  Tags { "RenderType"="Opaque" }
  Color (0.1,0.04,0.02,0)
  ZTest Always
  ZWrite Off
  Fog { Mode Off }
  Blend One One
 }
}

}
