// Added during the port: helpers for shaders translated from the game's original OpenGL ES GLSL.
#ifndef CORDY_GLSL_INCLUDED
#define CORDY_GLSL_INCLUDED

// The original shaders work in OpenGL clip space (z from -w to w, y up). These two helpers let the
// translated code keep doing that on every graphics API: matrices that produce clip space are converted
// to the OpenGL convention, and the final position is converted back to the current API's convention.
#if defined(SHADER_API_GLCORE) || defined(SHADER_API_GLES) || defined(SHADER_API_GLES3)
	#define CORDY_GL_CLIP 1
#endif

inline float4x4 CordyClipMatrixToGL(float4x4 m)
{
#ifndef CORDY_GL_CLIP
	m[1] = m[1] * _ProjectionParams.x;
	#if defined(UNITY_REVERSED_Z)
	m[2] = m[3] - 2.0 * m[2];
	#else
	m[2] = 2.0 * m[2] - m[3];
	#endif
#endif
	return m;
}

inline float4 CordyClipFromGL(float4 p)
{
#ifndef CORDY_GL_CLIP
	p.y = p.y * _ProjectionParams.x;
	#if defined(UNITY_REVERSED_Z)
	p.z = (p.w - p.z) * 0.5;
	#else
	p.z = (p.z + p.w) * 0.5;
	#endif
#endif
	return p;
}

#define CORDY_MATRIX_MVP CordyClipMatrixToGL(mul(UNITY_MATRIX_VP, unity_ObjectToWorld))
#define CORDY_MATRIX_P CordyClipMatrixToGL(UNITY_MATRIX_P)

// GLSL mod(): result takes the sign of the divisor (HLSL fmod does not).
#define glsl_mod(a, b) ((a) - (b) * floor((a) / (b)))

// GLSL matrices are indexed by column; HLSL by row.
inline float4 glsl_col4(float4x4 m, int c) { return float4(m[0][c], m[1][c], m[2][c], m[3][c]); }
inline float3 glsl_col3(float3x3 m, int c) { return float3(m[0][c], m[1][c], m[2][c]); }
inline float2 glsl_col2(float2x2 m, int c) { return float2(m[0][c], m[1][c]); }
#define glsl_setcol4(m, c, value) { float4 _col = (value); m[0][c] = _col.x; m[1][c] = _col.y; m[2][c] = _col.z; m[3][c] = _col.w; }
#define glsl_setcol3(m, c, value) { float3 _col = (value); m[0][c] = _col.x; m[1][c] = _col.y; m[2][c] = _col.z; }
#define glsl_setcol2(m, c, value) { float2 _col = (value); m[0][c] = _col.x; m[1][c] = _col.y; }
inline float4x4 glsl_diag4(float s) { return float4x4(s, 0, 0, 0, 0, s, 0, 0, 0, 0, s, 0, 0, 0, 0, s); }
inline float3x3 glsl_diag3(float s) { return float3x3(s, 0, 0, 0, s, 0, 0, 0, s); }
inline float2x2 glsl_diag2(float s) { return float2x2(s, 0, 0, s); }

#endif
