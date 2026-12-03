using System;
using System.Collections;
using UnityEngine;

public class MeshHelper
{
	public static Mesh ExtrudeSpline(Parametric spline, Transform root, int resolutionAlong, int resolutionAround, float radius, float uStart, float uEnd, bool flipNormals)
	{
		Vector3[] array = new Vector3[resolutionAlong * resolutionAround];
		Vector3[] array2 = new Vector3[array.Length];
		Vector2[] array3 = new Vector2[array.Length];
		int[] array4 = new int[3 * (resolutionAlong - 1) * (2 * (resolutionAround - 1))];
		Vector3 vector = spline.GetDirectionAt(uStart);
		Vector3 vector2 = ((!(Mathf.Abs(Vector3.Dot(vector, Vector3.up)) > 0.5f)) ? Vector3.Cross(vector, Vector3.up) : Vector3.Cross(vector, Vector3.forward));
		vector2.Normalize();
		int num = 0;
		float num2 = 1f / ((float)resolutionAlong - 1f);
		float num3 = 1f / ((float)resolutionAround - 1f);
		float num4 = 0f;
		float u = uStart;
		Complex complex = Complex.Rotation((float)Math.PI * 2f / ((float)resolutionAround - 1f));
		int num5 = 0;
		for (int i = 0; i < resolutionAlong; i++)
		{
			Vector3 positionAt = spline.GetPositionAt(u);
			Vector3 vector3 = Vector3.Cross(vector, vector2);
			Complex complex2 = Complex.One;
			for (int j = 0; j < resolutionAround; j++)
			{
				Vector3 vector4 = complex2.x * vector2 + complex2.y * vector3;
				array[num] = root.InverseTransformPoint(positionAt + radius * vector4);
				array2[num] = root.InverseTransformDirection(vector4);
				if (flipNormals)
				{
					array2[num] *= -1f;
				}
				array3[num].x = num4;
				array3[num].y = (float)j * num3;
				num++;
				complex2 = complex * complex2;
			}
			if (i < resolutionAlong - 1)
			{
				num4 += num2;
				u = uStart + num4 * (uEnd - uStart);
				positionAt = spline.GetPositionAt(u);
				Vector3 directionAt = spline.GetDirectionAt(u);
				Quaternion quaternion = Quaternion.FromToRotation(vector, directionAt);
				vector2 = quaternion * vector2;
				vector2.Normalize();
				vector = directionAt;
				Vector3 lhs = Vector3.Cross(vector, vector2);
				vector2 = Vector3.Cross(lhs, vector);
			}
		}
		for (int k = 0; k < resolutionAlong - 1; k++)
		{
			int num6 = resolutionAround * k;
			int num7 = num6;
			for (int l = 0; l < resolutionAround - 1; l++)
			{
				int num8 = num7 + 1;
				if (flipNormals)
				{
					array4[num5++] = num7;
					array4[num5++] = num8 + resolutionAround;
					array4[num5++] = num8;
					array4[num5++] = num7;
					array4[num5++] = num7 + resolutionAround;
					array4[num5++] = num8 + resolutionAround;
				}
				else
				{
					array4[num5++] = num7;
					array4[num5++] = num8;
					array4[num5++] = num8 + resolutionAround;
					array4[num5++] = num7;
					array4[num5++] = num8 + resolutionAround;
					array4[num5++] = num7 + resolutionAround;
				}
				num7++;
			}
		}
		MeshFilter meshFilter = root.GetComponent<MeshFilter>();
		if (meshFilter == null)
		{
			meshFilter = root.gameObject.AddComponent<MeshFilter>();
		}
		MeshRenderer component = root.GetComponent<MeshRenderer>();
		if (component == null)
		{
			component = root.gameObject.AddComponent<MeshRenderer>();
		}
		Mesh mesh = new Mesh();
		mesh.vertices = array;
		mesh.normals = array2;
		mesh.uv = array3;
		mesh.triangles = array4;
		meshFilter.sharedMesh = mesh;
		mesh.RecalculateBounds();
		return mesh;
	}

	public static void DelayDestroy(UnityEngine.Object o)
	{
		if (o != null && UpdateMgr.Inst != null)
		{
			UpdateMgr.Inst.StartSequence(null, DoDelayDestroy(o));
		}
	}

	private static IEnumerator DoDelayDestroy(UnityEngine.Object o)
	{
		yield return null;
		yield return null;
		yield return null;
		yield return null;
		if ((bool)o)
		{
			UnityEngine.Object.Destroy(o);
		}
	}
}
