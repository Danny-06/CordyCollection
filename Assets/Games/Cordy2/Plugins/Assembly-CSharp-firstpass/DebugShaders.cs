using UnityEngine;

[RequireComponent(typeof(Camera))]
[ExecuteInEditMode]
public class DebugShaders : ReloadableMonoBehaviour
{
	public enum Type
	{
		None = 0,
		Overdraw = 1,
		OverdrawWithoutZBuffer = 2,
		VertexNormals = 3,
		UVCoordinates = 4,
		Albedo = 5,
		Color = 6,
		VertexCount = 7,
		TriangleCount = 8
	}

	public Type type;

	public Shader shaderWithZ;

	public Shader shaderWithoutZ;

	public Shader shaderNormals;

	public Shader shaderUVs;

	public Shader shaderAlbedo;

	public Shader shaderColor;

	public int vertexCountTarget = 10000;

	public int triangleCountTarget = 12000;

	public Material solidSurfaceMaterial;
}
