using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("Mesh/Merge And Remove Internal Faces")]
public class MergeChildrenFX : MonoBehaviour
{
	public class MeshInstance
	{
		public Mesh mesh;

		public int subMeshIndex;

		public Matrix4x4 transform;

		public int[] triWorkSpace;

		public Vector3 up;

		public bool hasCollider;
	}

	public class Triangle
	{
		public int[] idx = new int[3];

		public bool isUp;

		public bool isUsed;
	}

	public struct Vertex
	{
		public Vector3 vertex;

		public Vector3 normal;

		public Vector4 tangent;

		public Vector2 uv;

		public Vector2 uv2;

		public Color color;

		public static bool IsSame(Vertex l, Vertex r)
		{
			Vector3 vector = l.vertex - r.vertex;
			Vector3 vector2 = l.normal - r.normal;
			if (vector.sqrMagnitude >= 0.01f)
			{
				return false;
			}
			if (vector2.sqrMagnitude > 0.01f)
			{
				Debug.Log(string.Concat("c2: ", vector2.sqrMagnitude, " ", vector2, " ", l.normal, " ", r.normal));
				return false;
			}
			return true;
		}
	}

	public class Rectangle
	{
		public int index;

		public Vertex[] vtx = new Vertex[4];

		public bool isUp;

		public bool isUsed;

		public Vector3 normal;

		public void Print()
		{
			Debug.Log(string.Concat("idx: ", index, "nor: ", normal, " => ", vtx[0].vertex, " ", vtx[1].vertex, " ", vtx[2].vertex, " ", vtx[3].vertex));
		}
	}

	private enum BoxesAlignedResult
	{
		Unknown = 0,
		NotAligned = 1,
		Aligned = 2,
		AlignedAndAdjacent = 3
	}

	private class BoxConverter
	{
		public Transform t;

		public BoxCollider c;
	}

	public const float mergeCollisionFudgeDist = 0.01f;

	public const string MERGED_BOXES_PREFIX = "MergedBoxes";

	public bool stripVertexColors = true;

	public bool stripSecondaryUVs = true;

	public bool stripTangents = true;

	public bool stripNormals;

	public bool mergeRectangles = true;

	public bool mergeAlignedBoxCollision = true;

	public bool createMeshCollision = true;

	public bool deleteBackfaces = true;

	public Vector3 forwardDirection = Vector3.forward;

	public Vector3 upDirection = Vector3.up;

	public float upAngle = 0.001f;

	public float coplanarDistanceEpsilon = 0.01f;

	public float coplanarAngle = 179f;

	public float vertexPositionEpsilon = 0.01f;

	[HideInInspector]
	public bool mIsMerged;

	private float mCosCoplanarAngle;

	private float mCoplanarMinFailedDistance;

	private float mCoplanarFailedAngle;

	private float mVertexPositionMinFailedDistance;

	private int mRemovedTriangles;

	public bool IsMerged
	{
		get
		{
			return mIsMerged;
		}
	}

	public void SetMerged(bool merged)
	{
		mIsMerged = merged;
	}

	public void Merge()
	{
		if (mIsMerged)
		{
			return;
		}
		mIsMerged = true;
		Component[] componentsInChildren = GetComponentsInChildren(typeof(MeshFilter));
		Matrix4x4 worldToLocalMatrix = base.transform.worldToLocalMatrix;
		Hashtable hashtable = new Hashtable();
		List<MeshInstance> list = new List<MeshInstance>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			MeshFilter meshFilter = (MeshFilter)componentsInChildren[i];
			Renderer renderer = componentsInChildren[i].GetComponent<Renderer>();
			MeshInstance meshInstance = new MeshInstance();
			meshInstance.mesh = (Mesh)UnityEngine.Object.Instantiate(meshFilter.sharedMesh, Vector3.zero, Quaternion.identity);
			meshInstance.triWorkSpace = new int[meshInstance.mesh.triangles.Length];
			Array.Copy(meshInstance.mesh.triangles, meshInstance.triWorkSpace, meshInstance.mesh.triangles.Length);
			if (!(renderer != null) || !renderer.enabled || !(meshInstance.mesh != null))
			{
				continue;
			}
			meshInstance.transform = worldToLocalMatrix * meshFilter.transform.localToWorldMatrix;
			meshInstance.up = meshFilter.transform.TransformDirection(upDirection).normalized;
			Collider[] componentsInChildren2 = meshFilter.GetComponentsInChildren<Collider>();
			if (componentsInChildren2 != null && componentsInChildren2.Length > 0)
			{
				meshInstance.hasCollider = true;
			}
			else
			{
				meshInstance.hasCollider = false;
			}
			list.Add(meshInstance);
			Material[] sharedMaterials = renderer.sharedMaterials;
			for (int j = 0; j < sharedMaterials.Length; j++)
			{
				meshInstance.subMeshIndex = Math.Min(j, meshInstance.mesh.subMeshCount - 1);
				ArrayList arrayList = (ArrayList)hashtable[sharedMaterials[j]];
				if (arrayList != null)
				{
					arrayList.Add(meshInstance);
					continue;
				}
				arrayList = new ArrayList();
				arrayList.Add(meshInstance);
				hashtable.Add(sharedMaterials[j], arrayList);
			}
			renderer.enabled = false;
		}
		RemoveInternalFaces(list);
		foreach (DictionaryEntry item in hashtable)
		{
			ArrayList arrayList2 = (ArrayList)item.Value;
			MeshInstance[] combines = (MeshInstance[])arrayList2.ToArray(typeof(MeshInstance));
			if (hashtable.Count == 1)
			{
				if (GetComponent(typeof(MeshFilter)) == null)
				{
					base.gameObject.AddComponent(typeof(MeshFilter));
				}
				if (!GetComponent("MeshRenderer"))
				{
					base.gameObject.AddComponent<MeshRenderer>();
				}
				MeshFilter meshFilter2 = (MeshFilter)GetComponent(typeof(MeshFilter));
				meshFilter2.sharedMesh = Combine(combines, false);
				if (createMeshCollision)
				{
					GameObject gameObject = new GameObject("_Collision");
					MeshCollider meshCollider = gameObject.AddComponent<MeshCollider>();
					gameObject.transform.parent = base.transform;
					gameObject.transform.localPosition = Vector3.zero;
					gameObject.transform.localScale = Vector3.one;
					gameObject.transform.localRotation = Quaternion.identity;
					meshCollider.sharedMesh = Combine(combines, true);
				}
				base.GetComponent<Renderer>().material = (Material)item.Key;
				base.GetComponent<Renderer>().enabled = true;
			}
			else
			{
				Material material = item.Key as Material;
				Debug.LogError("Multiple Materials are used here: " + material.name);
			}
		}
		if (mergeAlignedBoxCollision)
		{
			List<BoxCollider> unmergedBoxes = new List<BoxCollider>(GetComponentsInChildren<BoxCollider>());
			List<BoxCollider> obsoleteBoxes = new List<BoxCollider>();
			List<BoxCollider> newBoxes = new List<BoxCollider>();
			if (!TryMergeBoxes(unmergedBoxes, newBoxes, obsoleteBoxes))
			{
			}
		}
	}

	private void GetBoxFaceCenters(BoxCollider box, Transform boxT, Vector3[] faceCenters, float extrudeDist)
	{
		faceCenters[0] = box.center + new Vector3(box.size.x * 0.5f + extrudeDist, 0f, 0f);
		faceCenters[1] = box.center + new Vector3(0f, box.size.y * 0.5f + extrudeDist, 0f);
		faceCenters[2] = box.center + new Vector3(0f, 0f, box.size.z * 0.5f + extrudeDist);
		faceCenters[3] = box.center + new Vector3(box.size.x * -0.5f - extrudeDist, 0f, 0f);
		faceCenters[4] = box.center + new Vector3(0f, box.size.y * -0.5f - extrudeDist, 0f);
		faceCenters[5] = box.center + new Vector3(0f, 0f, box.size.z * -0.5f - extrudeDist);
		for (int i = 0; i < 6; i++)
		{
			faceCenters[i] = boxT.TransformPoint(faceCenters[i]);
		}
	}

	private BoxesAlignedResult AreBoxesAligned(BoxCollider[] boxes, Transform[] boxTs, Vector3[][] faceCenters)
	{
		Vector3 vector = boxTs[1].TransformPoint(boxes[1].center) - boxTs[0].TransformPoint(boxes[0].center);
		float magnitude = vector.magnitude;
		bool flag = false;
		for (int i = 0; i < 2; i++)
		{
			int num = 1 - i;
			int num2 = 0;
			for (int j = 0; j < 6; j++)
			{
				RaycastHit hitInfo;
				if (boxes[num].Raycast(new Ray(faceCenters[i][j] - vector, vector), out hitInfo, float.PositiveInfinity))
				{
					num2++;
					if (hitInfo.distance - magnitude <= 0.1f)
					{
						flag = true;
					}
				}
			}
			if (num2 != 2)
			{
				return BoxesAlignedResult.NotAligned;
			}
			vector = -vector;
		}
		return (!flag) ? BoxesAlignedResult.Aligned : BoxesAlignedResult.AlignedAndAdjacent;
	}

	private BoxCollider CreateUberBox(List<BoxCollider> boxes, string name)
	{
		Quaternion quaternion = new Quaternion(0f, 0f, 0f, 0f);
		Vector3 zero = Vector3.zero;
		Vector3 zero2 = Vector3.zero;
		Quaternion quaternion2 = Quaternion.identity;
		List<BoxConverter> list = new List<BoxConverter>();
		int count = boxes.Count;
		for (int i = 0; i < count; i++)
		{
			BoxCollider boxCollider = boxes[i];
			BoxConverter boxConverter = new BoxConverter();
			boxConverter.c = boxCollider;
			boxConverter.t = boxCollider.transform;
			list.Add(boxConverter);
			if (i == 0)
			{
				quaternion2 = boxConverter.t.rotation;
			}
			zero += boxConverter.t.position;
			zero2 += boxConverter.t.localScale;
			Quaternion rotation = boxConverter.t.rotation;
			if (Quaternion.Angle(rotation, quaternion2) < 85f)
			{
				if (Quaternion.Dot(rotation, quaternion) > 0f)
				{
					quaternion.x += rotation.x;
					quaternion.y += rotation.y;
					quaternion.z += rotation.z;
					quaternion.w += rotation.w;
				}
				else
				{
					quaternion.x -= rotation.x;
					quaternion.y -= rotation.y;
					quaternion.z -= rotation.z;
					quaternion.w -= rotation.w;
				}
			}
		}
		GameObject gameObject = new GameObject(name);
		Transform transform = gameObject.transform;
		zero /= (float)count;
		zero2 /= (float)count;
		float num = Mathf.Sqrt(quaternion.x * quaternion.x + quaternion.y * quaternion.y + quaternion.z * quaternion.z + quaternion.w * quaternion.w);
		if (num > 0.0001f)
		{
			quaternion.x /= num;
			quaternion.y /= num;
			quaternion.z /= num;
			quaternion.w /= num;
		}
		else
		{
			quaternion = quaternion2;
		}
		int num2 = -1;
		float num3 = float.PositiveInfinity;
		Bounds bounds = new Bounds(Vector3.zero, Vector3.zero);
		Bounds bounds2 = new Bounds(Vector3.zero, Vector3.zero);
		for (int num4 = count - 1; num4 >= -2; num4--)
		{
			if (num4 >= 0)
			{
				Transform transform2 = boxes[num4].transform;
				transform.parent = transform2.parent;
				transform.position = transform2.position;
				transform.rotation = transform2.rotation;
				transform.localScale = transform2.localScale;
			}
			else
			{
				switch (num4)
				{
				case -1:
					transform.parent = boxes[0].transform.parent;
					transform.position = boxes[0].transform.position;
					transform.rotation = Quaternion.identity;
					transform.localScale = new Vector3(1f, 1f, 1f);
					break;
				case -2:
					transform.parent = boxes[0].transform.parent;
					transform.position = zero;
					transform.rotation = quaternion;
					transform.localScale = zero2;
					break;
				}
			}
			bounds2.size = Vector3.zero;
			float num5 = 0f;
			for (int j = 0; j < count; j++)
			{
				BoxConverter boxConverter2 = list[j];
				BoxCollider c = boxConverter2.c;
				Transform t = boxConverter2.t;
				Vector3 vector = transform.InverseTransformPoint(t.TransformPoint(c.center + c.size * 0.5f));
				Vector3 vector2 = transform.InverseTransformPoint(t.TransformPoint(c.center - c.size * 0.5f));
				Vector3 point = transform.InverseTransformPoint(t.TransformPoint(c.center + new Vector3(c.size.x, c.size.y, 0f - c.size.z) * 0.5f));
				Vector3 point2 = transform.InverseTransformPoint(t.TransformPoint(c.center + new Vector3(c.size.x, 0f - c.size.y, c.size.z) * 0.5f));
				Vector3 point3 = transform.InverseTransformPoint(t.TransformPoint(c.center + new Vector3(c.size.x, 0f - c.size.y, 0f - c.size.z) * 0.5f));
				Vector3 point4 = transform.InverseTransformPoint(t.TransformPoint(c.center + new Vector3(0f - c.size.x, c.size.y, c.size.z) * 0.5f));
				Vector3 point5 = transform.InverseTransformPoint(t.TransformPoint(c.center + new Vector3(0f - c.size.x, 0f - c.size.y, c.size.z) * 0.5f));
				Vector3 point6 = transform.InverseTransformPoint(t.TransformPoint(c.center + new Vector3(0f - c.size.x, c.size.y, 0f - c.size.z) * 0.5f));
				if (j == 0)
				{
					bounds2.center = (vector + vector2) * 0.5f;
				}
				bounds2.Encapsulate(vector);
				bounds2.Encapsulate(vector2);
				bounds2.Encapsulate(point);
				bounds2.Encapsulate(point2);
				bounds2.Encapsulate(point3);
				bounds2.Encapsulate(point4);
				bounds2.Encapsulate(point5);
				bounds2.Encapsulate(point6);
				num5 += Mathf.Max(vector.y, Mathf.Max(vector2.y, Mathf.Max(point.y, Mathf.Max(point2.y, Mathf.Max(point3.y, Mathf.Max(point4.y, Mathf.Max(point5.y, point6.y)))))));
			}
			Vector3 size = bounds2.size;
			float num6 = size.x * size.y * size.z;
			num5 /= (float)count;
			bounds2.max = new Vector3(bounds2.max.x, Mathf.Max(num5, bounds2.max.y - 0.02f), bounds2.max.z);
			if (num6 < num3)
			{
				num3 = num6;
				bounds.center = bounds2.center;
				bounds.size = bounds2.size;
				num2 = num4;
			}
		}
		if (num2 >= 0)
		{
			Transform transform3 = boxes[num2].transform;
			transform.parent = transform3.parent;
			transform.position = transform3.position;
			transform.rotation = transform3.rotation;
			transform.localScale = transform3.localScale;
		}
		else
		{
			switch (num2)
			{
			case -1:
				transform.parent = boxes[0].transform.parent;
				transform.position = boxes[0].transform.position;
				transform.rotation = Quaternion.identity;
				transform.localScale = new Vector3(1f, 1f, 1f);
				break;
			case -2:
				transform.parent = boxes[0].transform.parent;
				transform.position = zero;
				transform.rotation = quaternion;
				transform.localScale = zero2;
				break;
			}
		}
		BoxCollider boxCollider2 = (BoxCollider)gameObject.AddComponent(typeof(BoxCollider));
		boxCollider2.center = bounds.center;
		boxCollider2.size = bounds.size;
		return boxCollider2;
	}

	private bool TryMergeBoxes(List<BoxCollider> unmergedBoxes, List<BoxCollider> newBoxes, List<BoxCollider> obsoleteBoxes)
	{
		Vector3[][] array = new Vector3[2][]
		{
			new Vector3[6],
			new Vector3[6]
		};
		BoxCollider[] array2 = new BoxCollider[2];
		Transform[] array3 = new Transform[2];
		int count = unmergedBoxes.Count;
		BoxesAlignedResult[,] array4 = new BoxesAlignedResult[count, count];
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		List<int> list = new List<int>();
		int count2 = newBoxes.Count;
		int num = 0;
		for (int i = 0; i < count; i++)
		{
			array2[0] = unmergedBoxes[i];
			array3[0] = array2[0].transform;
			GetBoxFaceCenters(array2[0], array3[0], array[0], 0.01f);
			for (int j = i + 1; j < count; j++)
			{
				array2[1] = unmergedBoxes[j];
				array3[1] = array2[1].transform;
				GetBoxFaceCenters(array2[1], array3[1], array[1], 0.01f);
				array4[j, i] = (array4[i, j] = AreBoxesAligned(array2, array3, array));
			}
		}
		for (int k = 0; k < count; k++)
		{
			for (int l = k + 1; l < count; l++)
			{
				BoxesAlignedResult boxesAlignedResult = array4[k, l];
				if (boxesAlignedResult != BoxesAlignedResult.AlignedAndAdjacent)
				{
					continue;
				}
				bool flag = dictionary.ContainsKey(k);
				bool flag2 = dictionary.ContainsKey(l);
				if (flag || flag2)
				{
					if (flag && flag2)
					{
						if (dictionary[k] == dictionary[l])
						{
							continue;
						}
						bool flag3 = false;
						int num2 = dictionary[k];
						foreach (KeyValuePair<int, int> item in dictionary)
						{
							if (item.Value == num2 && item.Key != k && item.Key != l && array4[l, item.Key] == BoxesAlignedResult.NotAligned)
							{
								flag3 = true;
								break;
							}
						}
						if (!flag3)
						{
							int num3 = dictionary[l];
							foreach (KeyValuePair<int, int> item2 in dictionary)
							{
								if (item2.Value == num3 && item2.Key != l && item2.Key != k && array4[k, item2.Key] == BoxesAlignedResult.NotAligned)
								{
									flag3 = true;
									break;
								}
							}
						}
						if (flag3)
						{
							continue;
						}
						int value = dictionary[k];
						int num4 = dictionary[l];
						list.Clear();
						foreach (KeyValuePair<int, int> item3 in dictionary)
						{
							if (item3.Value == num4)
							{
								list.Add(item3.Key);
							}
						}
						foreach (int item4 in list)
						{
							dictionary[item4] = value;
						}
						continue;
					}
					if (flag)
					{
						bool flag4 = false;
						int num5 = dictionary[k];
						foreach (KeyValuePair<int, int> item5 in dictionary)
						{
							if (item5.Value == num5 && item5.Key != k && array4[l, item5.Key] == BoxesAlignedResult.NotAligned)
							{
								flag4 = true;
								break;
							}
						}
						if (!flag4)
						{
							dictionary[l] = dictionary[k];
						}
						continue;
					}
					bool flag5 = false;
					int num6 = dictionary[l];
					foreach (KeyValuePair<int, int> item6 in dictionary)
					{
						if (item6.Value == num6 && item6.Key != l && array4[k, item6.Key] == BoxesAlignedResult.NotAligned)
						{
							flag5 = true;
							break;
						}
					}
					if (!flag5)
					{
						dictionary[k] = dictionary[l];
					}
				}
				else
				{
					dictionary[k] = num;
					dictionary[l] = num;
					num++;
				}
			}
		}
		List<int> list2 = new List<int>();
		foreach (int value2 in dictionary.Values)
		{
			if (!list2.Contains(value2))
			{
				list2.Add(value2);
			}
		}
		foreach (int item7 in list2)
		{
			list.Clear();
			foreach (KeyValuePair<int, int> item8 in dictionary)
			{
				if (item8.Value == item7)
				{
					list.Add(item8.Key);
				}
			}
			string text = "MergedBoxes";
			foreach (int item9 in list)
			{
				text = text + " " + item9;
			}
			List<BoxCollider> list3 = new List<BoxCollider>();
			foreach (int item10 in list)
			{
				BoxCollider boxCollider = unmergedBoxes[item10];
				obsoleteBoxes.Add(boxCollider);
				list3.Add(boxCollider);
				boxCollider.gameObject.active = false;
			}
			if (list3.Count > 0)
			{
				newBoxes.Add(CreateUberBox(list3, text));
			}
		}
		return newBoxes.Count > count2;
	}

	private Plane CreatePlane(Vector3[] v)
	{
		Vector3 lhs = v[1] - v[0];
		Vector3 rhs = v[2] - v[0];
		lhs.Normalize();
		rhs.Normalize();
		Plane result = default(Plane);
		Vector3 vector = Vector3.Cross(lhs, rhs);
		vector.Normalize();
		float num = Vector3.Dot(vector, v[0]);
		result.normal = vector;
		result.distance = 0f - num;
		return result;
	}

	private bool CheckPlaneDistance(Plane plane, Vector3 point)
	{
		float num = Mathf.Abs(plane.GetDistanceToPoint(point));
		if (num > coplanarDistanceEpsilon)
		{
			if (mCoplanarMinFailedDistance > num)
			{
				mCoplanarMinFailedDistance = num;
			}
			return false;
		}
		return true;
	}

	private bool IsCoplanar(Plane sPlane, Plane plane, Vector3[] v)
	{
		float num = Vector3.Dot(sPlane.normal, plane.normal);
		if (num > mCosCoplanarAngle)
		{
			if (num < mCoplanarFailedAngle)
			{
				mCoplanarFailedAngle = num;
			}
			return false;
		}
		if (!CheckPlaneDistance(sPlane, v[0]))
		{
			return false;
		}
		if (!CheckPlaneDistance(sPlane, v[1]))
		{
			return false;
		}
		if (!CheckPlaneDistance(sPlane, v[2]))
		{
			return false;
		}
		return true;
	}

	private bool IsSamePosition(Vector3 v0, Vector3 v1)
	{
		float sqrMagnitude = (v0 - v1).sqrMagnitude;
		if (sqrMagnitude < vertexPositionEpsilon * vertexPositionEpsilon)
		{
			return true;
		}
		if (mVertexPositionMinFailedDistance * mVertexPositionMinFailedDistance > sqrMagnitude)
		{
			mVertexPositionMinFailedDistance = Mathf.Sqrt(sqrMagnitude);
		}
		return false;
	}

	private int GetOtherVertexIndex(int[] edge)
	{
		for (int i = 0; i < 3; i++)
		{
			bool flag = false;
			for (int j = 0; j < 2; j++)
			{
				if (i == edge[j])
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return i;
			}
		}
		Debug.LogError("error");
		return -1;
	}

	private bool IsShareVertex(Vector3[] s, Vector3[] v)
	{
		int num = 0;
		int[] array = new int[3] { -1, -1, -1 };
		int[] array2 = new int[3] { -1, -1, -1 };
		for (int i = 0; i < 3; i++)
		{
			for (int j = 0; j < 3; j++)
			{
				if (IsSamePosition(s[i], v[j]))
				{
					array[num] = i;
					array2[num] = j;
					num++;
				}
			}
		}
		if (num >= 3)
		{
			return true;
		}
		if (num < 2)
		{
			return false;
		}
		Vector3 vector = (s[array[0]] + s[array[1]]) * 0.5f;
		Vector3 vector2 = (v[array2[0]] + v[array2[1]]) * 0.5f;
		Vector3 vector3 = s[GetOtherVertexIndex(array)];
		Vector3 vector4 = v[GetOtherVertexIndex(array2)];
		Vector3 lhs = vector3 - vector;
		Vector3 rhs = vector4 - vector2;
		lhs.Normalize();
		rhs.Normalize();
		float num2 = Vector3.Dot(lhs, rhs);
		if (num2 > 0f)
		{
			return true;
		}
		return false;
	}

	private bool CheckInternalFaces(Vector3[] s, Plane sPlane, int currentMesh, List<MeshInstance> meshList)
	{
		if (deleteBackfaces && Vector3.Dot(sPlane.normal, forwardDirection) > 0.667f)
		{
			return true;
		}
		for (int i = 0; i < meshList.Count; i++)
		{
			if (i == currentMesh)
			{
				continue;
			}
			int[] triangles = meshList[i].mesh.triangles;
			Vector3[] vertices = meshList[i].mesh.vertices;
			Matrix4x4 matrix4x = meshList[i].transform;
			for (int j = 0; j < triangles.Length; j += 3)
			{
				int num = triangles[j];
				int num2 = triangles[j + 1];
				int num3 = triangles[j + 2];
				if (num != -1 && num2 != -1 && num3 != -1)
				{
					Vector3[] v = new Vector3[3]
					{
						matrix4x.MultiplyPoint(vertices[num]),
						matrix4x.MultiplyPoint(vertices[num2]),
						matrix4x.MultiplyPoint(vertices[num3])
					};
					Plane plane = CreatePlane(v);
					if (IsCoplanar(sPlane, plane, v) && IsShareVertex(s, v))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private void RemoveInternalFaces(List<MeshInstance> meshList)
	{
		mCosCoplanarAngle = Mathf.Cos(coplanarAngle);
		mCoplanarMinFailedDistance = float.MaxValue;
		mCoplanarFailedAngle = 1f;
		mVertexPositionMinFailedDistance = float.MaxValue;
		mRemovedTriangles = 0;
		for (int i = 0; i < meshList.Count; i++)
		{
			int[] triWorkSpace = meshList[i].triWorkSpace;
			Vector3[] vertices = meshList[i].mesh.vertices;
			Matrix4x4 matrix4x = meshList[i].transform;
			for (int j = 0; j < triWorkSpace.Length; j += 3)
			{
				int num = triWorkSpace[j];
				int num2 = triWorkSpace[j + 1];
				int num3 = triWorkSpace[j + 2];
				if (num != -1 && num2 != -1 && num3 != -1)
				{
					Vector3[] array = new Vector3[3]
					{
						matrix4x.MultiplyPoint(vertices[num]),
						matrix4x.MultiplyPoint(vertices[num2]),
						matrix4x.MultiplyPoint(vertices[num3])
					};
					Plane sPlane = CreatePlane(array);
					if (CheckInternalFaces(array, sPlane, i, meshList))
					{
						triWorkSpace[j] = -1;
						triWorkSpace[j + 1] = -1;
						triWorkSpace[j + 2] = -1;
						mRemovedTriangles++;
					}
				}
			}
		}
		for (int k = 0; k < meshList.Count; k++)
		{
			int[] triWorkSpace2 = meshList[k].triWorkSpace;
			int[] array2 = new int[meshList[k].mesh.vertexCount];
			int[] array3 = new int[meshList[k].mesh.vertexCount];
			int[] array4 = new int[meshList[k].mesh.vertexCount];
			for (int l = 0; l < triWorkSpace2.Length; l++)
			{
				if (triWorkSpace2[l] != -1)
				{
					array2[triWorkSpace2[l]]++;
				}
			}
			int num4 = 0;
			for (int m = 0; m < array2.Length; m++)
			{
				if (array2[m] > 0)
				{
					array4[num4] = m;
					array3[m] = num4;
					num4++;
				}
			}
			if (num4 == meshList[k].mesh.vertexCount)
			{
				continue;
			}
			for (int n = 0; n < triWorkSpace2.Length; n++)
			{
				if (triWorkSpace2[n] != -1)
				{
					triWorkSpace2[n] = array3[triWorkSpace2[n]];
				}
			}
			Vector3[] array5 = new Vector3[num4];
			Vector3[] array6 = new Vector3[num4];
			Vector4[] array7 = new Vector4[num4];
			Vector2[] array8 = new Vector2[num4];
			Vector2[] array9 = new Vector2[num4];
			Color[] array10 = new Color[num4];
			Vector3[] vertices2 = meshList[k].mesh.vertices;
			for (int num5 = 0; num5 < num4; num5++)
			{
				array5[num5] = vertices2[array4[num5]];
			}
			Vector3[] normals = meshList[k].mesh.normals;
			for (int num6 = 0; num6 < num4; num6++)
			{
				array6[num6] = normals[array4[num6]];
			}
			if (!stripTangents)
			{
				Vector4[] tangents = meshList[k].mesh.tangents;
				for (int num7 = 0; num7 < num4; num7++)
				{
					array7[num7] = tangents[array4[num7]];
				}
			}
			Vector2[] uv = meshList[k].mesh.uv;
			for (int num8 = 0; num8 < num4; num8++)
			{
				array8[num8] = uv[array4[num8]];
			}
			if (!stripSecondaryUVs)
			{
				Vector2[] uv2 = meshList[k].mesh.uv2;
				for (int num9 = 0; num9 < num4; num9++)
				{
					array9[num9] = uv2[array4[num9]];
				}
			}
			if (!stripVertexColors)
			{
				Color[] colors = meshList[k].mesh.colors;
				for (int num10 = 0; num10 < num4; num10++)
				{
					array10[num10] = colors[array4[num10]];
				}
			}
			meshList[k].mesh.vertices = array5;
			meshList[k].mesh.normals = array6;
			if (!stripTangents)
			{
				meshList[k].mesh.tangents = array7;
			}
			meshList[k].mesh.uv = array8;
			if (!stripSecondaryUVs)
			{
				meshList[k].mesh.uv2 = array9;
			}
			if (!stripVertexColors)
			{
				meshList[k].mesh.colors = array10;
			}
		}
		for (int num11 = 0; num11 < meshList.Count; num11++)
		{
			int[] triWorkSpace3 = meshList[num11].triWorkSpace;
			int num12 = 0;
			for (int num13 = 0; num13 < triWorkSpace3.Length; num13++)
			{
				if (triWorkSpace3[num13] != -1)
				{
					num12++;
				}
			}
			if (num12 != 0)
			{
				int[] array11 = new int[num12];
				int num14 = 0;
				for (int num15 = 0; num15 < triWorkSpace3.Length; num15++)
				{
					if (triWorkSpace3[num15] != -1)
					{
						array11[num14] = triWorkSpace3[num15];
						num14++;
						if (num14 > num12)
						{
							Debug.LogError("Index Out of Bound!!!");
						}
					}
				}
				meshList[num11].mesh.triangles = array11;
			}
			else
			{
				meshList[num11].mesh.triangles = null;
			}
		}
		Debug.Log("----------------------------------------------------\n!!! Remove Internal Faces Reports !!!\n----------------------------------------------------\nRemoved Triangles:               " + mRemovedTriangles + "\nCoplanar Failed Min Distance:    " + mCoplanarMinFailedDistance + "\nCoplanar Failed Min Angle:       " + Mathf.Acos(mCoplanarFailedAngle) * 57.29578f + "\nVertex Position Failed Distance: " + mVertexPositionMinFailedDistance + "\n----------------------------------------------------");
	}

	private Mesh Combine(MeshInstance[] combines, bool forCollision)
	{
		int num = 0;
		int num2 = 0;
		foreach (MeshInstance meshInstance in combines)
		{
			if ((bool)meshInstance.mesh)
			{
				num += meshInstance.mesh.vertexCount;
				num2 += meshInstance.mesh.GetTriangles(meshInstance.subMeshIndex).Length;
			}
		}
		Vector3[] array = new Vector3[num];
		Vector3[] array2 = new Vector3[num];
		Vector4[] array3 = new Vector4[(!stripTangents) ? num : 0];
		Vector2[] array4 = new Vector2[num];
		Vector2[] array5 = new Vector2[(!stripSecondaryUVs) ? num : 0];
		Color[] array6 = new Color[(!stripVertexColors) ? num : 0];
		bool[] array7 = new bool[num];
		int[] array8 = new int[num2];
		int offset = 0;
		foreach (MeshInstance meshInstance2 in combines)
		{
			if ((bool)meshInstance2.mesh)
			{
				Copy(meshInstance2.mesh.vertexCount, meshInstance2.mesh.vertices, array, ref offset, meshInstance2.transform);
			}
		}
		offset = 0;
		foreach (MeshInstance meshInstance3 in combines)
		{
			if (!meshInstance3.mesh)
			{
				continue;
			}
			Matrix4x4 matrix4x = meshInstance3.transform;
			matrix4x = matrix4x.inverse.transpose;
			for (int l = 0; l < meshInstance3.mesh.normals.Length; l++)
			{
				Vector3 normalized = matrix4x.MultiplyVector(meshInstance3.mesh.normals[l]).normalized;
				if (meshInstance3.hasCollider && Vector3.Dot(normalized, meshInstance3.up) >= upAngle)
				{
					array7[l + offset] = true;
				}
				else
				{
					array7[l + offset] = false;
				}
			}
			offset += meshInstance3.mesh.vertexCount;
		}
		offset = 0;
		foreach (MeshInstance meshInstance4 in combines)
		{
			if ((bool)meshInstance4.mesh)
			{
				Matrix4x4 matrix4x2 = meshInstance4.transform;
				matrix4x2 = matrix4x2.inverse.transpose;
				CopyNormal(meshInstance4.mesh.vertexCount, meshInstance4.mesh.normals, array2, ref offset, matrix4x2);
			}
		}
		if (!stripTangents)
		{
			offset = 0;
			foreach (MeshInstance meshInstance5 in combines)
			{
				if ((bool)meshInstance5.mesh)
				{
					Matrix4x4 matrix4x3 = meshInstance5.transform;
					matrix4x3 = matrix4x3.inverse.transpose;
					CopyTangents(meshInstance5.mesh.vertexCount, meshInstance5.mesh.tangents, array3, ref offset, matrix4x3);
				}
			}
		}
		offset = 0;
		foreach (MeshInstance meshInstance6 in combines)
		{
			if ((bool)meshInstance6.mesh)
			{
				Copy(meshInstance6.mesh.vertexCount, meshInstance6.mesh.uv, array4, ref offset);
			}
		}
		if (!stripSecondaryUVs)
		{
			offset = 0;
			foreach (MeshInstance meshInstance7 in combines)
			{
				if ((bool)meshInstance7.mesh)
				{
					Copy(meshInstance7.mesh.vertexCount, meshInstance7.mesh.uv2, array5, ref offset);
				}
			}
		}
		if (!stripVertexColors)
		{
			offset = 0;
			foreach (MeshInstance meshInstance8 in combines)
			{
				if ((bool)meshInstance8.mesh)
				{
					CopyColors(meshInstance8.mesh.vertexCount, meshInstance8.mesh.colors, array6, ref offset);
				}
			}
		}
		int num6 = 0;
		int num7 = 0;
		foreach (MeshInstance meshInstance9 in combines)
		{
			if ((bool)meshInstance9.mesh)
			{
				int[] triangles = meshInstance9.mesh.GetTriangles(meshInstance9.subMeshIndex);
				for (int num9 = 0; num9 < triangles.Length; num9++)
				{
					array8[num9 + num6] = triangles[num9] + num7;
				}
				num6 += triangles.Length;
				num7 += meshInstance9.mesh.vertexCount;
			}
		}
		return MergeRectangle(array, array2, array3, array4, array5, array6, array7, array8, forCollision);
	}

	private List<Rectangle> MakeBiggerRectangles(List<Rectangle> rects)
	{
		List<Rectangle> list = new List<Rectangle>();
		while (rects.Count > 0)
		{
			Rectangle rectangle = rects[0];
			rects.RemoveAt(0);
			if (rectangle.isUsed)
			{
				Debug.Log("b1: " + rectangle.index + "<>");
				continue;
			}
			for (int i = 0; i < rects.Count; i++)
			{
				if (rects[i].isUsed)
				{
					Debug.Log("b2: " + rectangle.index + "<>" + rects[i].index);
					continue;
				}
				Vector3 vector = rectangle.normal - rects[i].normal;
				if (vector.sqrMagnitude >= 0.01f)
				{
					if (vector.sqrMagnitude < 0.707f)
					{
						Debug.Log("diffNor: " + vector.sqrMagnitude);
					}
					Debug.Log("b3: " + rectangle.index + "<>" + rects[i].index);
					continue;
				}
				int[] array = new int[2] { -1, -1 };
				int[] array2 = new int[2] { -1, -1 };
				int num = 0;
				for (int j = 0; j < 4; j++)
				{
					for (int k = 0; k < 4; k++)
					{
						if (Vertex.IsSame(rectangle.vtx[j], rects[i].vtx[k]))
						{
							switch (num)
							{
							case 0:
								array[0] = j;
								array2[0] = k;
								break;
							case 1:
								array[1] = j;
								array2[1] = k;
								break;
							default:
								Debug.LogError("Overlapped Rectangles???");
								break;
							}
							num++;
						}
					}
				}
				if (num != 2)
				{
					Debug.Log("b4: " + rectangle.index + "<>" + rects[i].index + " ??? " + num);
					continue;
				}
				int[] array3 = new int[2]
				{
					GetPairIndex(array[0], array[1]),
					GetPairIndex(array[1], array[0])
				};
				int[] array4 = new int[2]
				{
					GetPairIndex(array2[0], array2[1]),
					GetPairIndex(array2[1], array2[0])
				};
				for (int l = 0; l < 2; l++)
				{
					Vector2 vector2 = rects[i].vtx[array4[l]].uv - rects[i].vtx[array2[l]].uv;
					Vector2 vector3 = rects[i].vtx[array4[l]].uv2 - rects[i].vtx[array2[l]].uv2;
					rectangle.vtx[array[l]].vertex = rects[i].vtx[array4[l]].vertex;
					rectangle.vtx[array[l]].normal = rects[i].vtx[array4[l]].normal;
					rectangle.vtx[array[l]].tangent = rects[i].vtx[array4[l]].tangent;
					rectangle.vtx[array[l]].color = rects[i].vtx[array4[l]].color;
					if (rectangle.vtx[array[l]].uv.x >= rectangle.vtx[array3[l]].uv.x)
					{
						rectangle.vtx[array[l]].uv.x += MathUtil.Abs(vector2.x);
					}
					else
					{
						rectangle.vtx[array[l]].uv.x -= MathUtil.Abs(vector2.x);
					}
					if (rectangle.vtx[array[l]].uv.y >= rectangle.vtx[array3[l]].uv.y)
					{
						rectangle.vtx[array[l]].uv.y += MathUtil.Abs(vector2.y);
					}
					else
					{
						rectangle.vtx[array[l]].uv.y -= MathUtil.Abs(vector2.y);
					}
					if (rectangle.vtx[array[l]].uv2.x >= rectangle.vtx[array3[l]].uv2.x)
					{
						rectangle.vtx[array[l]].uv2.x += MathUtil.Abs(vector3.x);
					}
					else
					{
						rectangle.vtx[array[l]].uv2.x -= MathUtil.Abs(vector3.x);
					}
					if (rectangle.vtx[array[l]].uv2.y >= rectangle.vtx[array3[l]].uv2.y)
					{
						rectangle.vtx[array[l]].uv2.y += MathUtil.Abs(vector3.y);
					}
					else
					{
						rectangle.vtx[array[l]].uv2.y -= MathUtil.Abs(vector3.y);
					}
				}
				rects[i].isUsed = true;
				i = -1;
			}
			list.Add(rectangle);
		}
		return list;
	}

	private int GetPairIndex(int s1, int s2)
	{
		if (s1 == 0 && s2 == 1)
		{
			return 2;
		}
		if (s1 == 0 && s2 == 2)
		{
			return 1;
		}
		if (s1 == 1 && s2 == 0)
		{
			return 3;
		}
		if (s1 == 1 && s2 == 3)
		{
			return 0;
		}
		if (s1 == 2 && s2 == 0)
		{
			return 3;
		}
		if (s1 == 2 && s2 == 3)
		{
			return 0;
		}
		if (s1 == 3 && s2 == 1)
		{
			return 2;
		}
		if (s1 == 3 && s2 == 2)
		{
			return 1;
		}
		Debug.LogError("Inpossible Rectangle...");
		return 0;
	}

	private bool IsSame(int left, int right, Vector3[] vertices, Vector3[] normals, Vector4[] tangents, Vector2[] uv, Vector2[] uv2, Color[] colors)
	{
		Vector3 vector = vertices[left] - vertices[right];
		Vector3 vector2 = normals[left] - normals[right];
		Vector2 vector3 = uv[left] - uv[right];
		if (vector.sqrMagnitude < 0.01f && vector2.sqrMagnitude < 0.01f && vector3.sqrMagnitude < 0.01f)
		{
			return true;
		}
		return false;
	}

	private Rectangle CreateRectangle(Triangle left, Triangle right, Vector3[] vertices, Vector3[] normals, Vector4[] tangents, Vector2[] uv, Vector2[] uv2, Color[] colors)
	{
		Vector3 normalized = (normals[left.idx[0]] + normals[left.idx[1]] + normals[left.idx[2]]).normalized;
		Vector3 normalized2 = (normals[right.idx[0]] + normals[right.idx[1]] + normals[right.idx[2]]).normalized;
		if (Vector3.Dot(normalized, normalized2) < 0.9998f)
		{
			if (Vector3.Dot(normalized, normalized2) > 0.8f)
			{
				Debug.Log("cc1: " + Vector3.Dot(normalized, normalized2));
			}
			return null;
		}
		int num = -1;
		int num2 = -1;
		int num3 = -1;
		int num4 = -1;
		int num5 = -1;
		int num6 = -1;
		int num7 = 0;
		for (int i = 0; i < 3; i++)
		{
			for (int j = 0; j < 3; j++)
			{
				if (IsSame(left.idx[i], right.idx[j], vertices, normals, tangents, uv, uv2, colors))
				{
					switch (num7)
					{
					case 0:
						num = left.idx[i];
						num4 = right.idx[j];
						break;
					case 1:
						num2 = left.idx[i];
						num5 = right.idx[j];
						break;
					default:
						Debug.LogError("too close vtx");
						return null;
					}
					num7++;
				}
			}
		}
		if (num7 != 2)
		{
			return null;
		}
		for (int k = 0; k < 3; k++)
		{
			if (left.idx[k] != num && left.idx[k] != num2)
			{
				num3 = left.idx[k];
			}
		}
		for (int l = 0; l < 3; l++)
		{
			if (right.idx[l] != num4 && right.idx[l] != num5)
			{
				num6 = right.idx[l];
			}
		}
		Vector3 vector = vertices[num] - vertices[num3];
		Vector3 to = vertices[num2] - vertices[num3];
		if (Vector3.Angle(vector, to) < 89f)
		{
			Debug.Log("##################1");
			return null;
		}
		Vector3 vector2 = vertices[num4] - vertices[num6];
		Vector3 to2 = vertices[num5] - vertices[num6];
		if (Vector3.Angle(vector2, to2) < 89f)
		{
			Debug.Log("##################2");
			return null;
		}
		Rectangle rectangle = new Rectangle();
		rectangle.vtx[0].vertex = vertices[num3];
		rectangle.vtx[0].normal = normals[num3];
		rectangle.vtx[0].uv = uv[num3];
		rectangle.vtx[1].vertex = vertices[num];
		rectangle.vtx[1].normal = normals[num];
		rectangle.vtx[1].uv = uv[num];
		rectangle.vtx[2].vertex = vertices[num2];
		rectangle.vtx[2].normal = normals[num2];
		rectangle.vtx[2].uv = uv[num2];
		rectangle.vtx[3].vertex = vertices[num6];
		rectangle.vtx[3].normal = normals[num6];
		rectangle.vtx[3].uv = uv[num6];
		if (tangents.Length > 0)
		{
			rectangle.vtx[0].tangent = tangents[num3];
			rectangle.vtx[1].tangent = tangents[num];
			rectangle.vtx[2].tangent = tangents[num2];
			rectangle.vtx[3].tangent = tangents[num6];
		}
		if (uv2.Length > 0)
		{
			rectangle.vtx[0].uv2 = uv2[num3];
			rectangle.vtx[1].uv2 = uv2[num];
			rectangle.vtx[2].uv2 = uv2[num2];
			rectangle.vtx[3].uv2 = uv2[num6];
		}
		if (colors.Length > 0)
		{
			rectangle.vtx[0].color = colors[num3];
			rectangle.vtx[1].color = colors[num];
			rectangle.vtx[2].color = colors[num2];
			rectangle.vtx[3].color = colors[num6];
		}
		if (left.isUp && right.isUp)
		{
			rectangle.isUp = true;
		}
		else
		{
			rectangle.isUp = false;
		}
		rectangle.isUsed = false;
		rectangle.normal = normalized;
		return rectangle;
	}

	private Mesh MergeRectangle(Vector3[] vertices, Vector3[] normals, Vector4[] tangents, Vector2[] uv, Vector2[] uv2, Color[] colors, bool[] isUpVertex, int[] indices, bool forCollision)
	{
		List<Triangle> list = new List<Triangle>();
		int num = indices.Length / 3;
		for (int i = 0; i < num; i++)
		{
			Triangle triangle = new Triangle();
			triangle.idx[0] = indices[3 * i];
			triangle.idx[1] = indices[3 * i + 1];
			triangle.idx[2] = indices[3 * i + 2];
			if (isUpVertex[indices[3 * i]] && isUpVertex[indices[3 * i + 1]] && isUpVertex[indices[3 * i + 2]])
			{
				triangle.isUp = true;
			}
			else
			{
				triangle.isUp = false;
			}
			triangle.isUsed = false;
			list.Add(triangle);
		}
		List<Triangle> list2 = new List<Triangle>();
		List<Rectangle> list3 = new List<Rectangle>();
		int num2 = 0;
		for (int j = 0; j < num; j++)
		{
			if (list[j].isUsed)
			{
				continue;
			}
			bool flag = false;
			Triangle triangle2 = list[j];
			if (mergeRectangles)
			{
				for (int k = j + 1; k < num; k++)
				{
					if (!list[k].isUsed)
					{
						Triangle triangle3 = list[k];
						Rectangle rectangle = CreateRectangle(triangle2, triangle3, vertices, normals, tangents, uv, uv2, colors);
						if (rectangle != null)
						{
							rectangle.index = num2;
							num2++;
							rectangle.Print();
							list3.Add(rectangle);
							flag = true;
							triangle2.isUsed = true;
							triangle3.isUsed = true;
							break;
						}
					}
				}
			}
			if (flag)
			{
				continue;
			}
			triangle2.isUsed = true;
			if (forCollision)
			{
				if (triangle2.isUp)
				{
					list2.Add(triangle2);
				}
			}
			else
			{
				list2.Add(triangle2);
			}
		}
		Debug.Log("rec count; " + list3.Count);
		int count = list3.Count;
		if (count > 0)
		{
			list3 = MakeBiggerRectangles(list3);
			count = list3.Count;
			int num3 = vertices.Length;
			int newSize = num3 + count * 4;
			Array.Resize(ref vertices, newSize);
			Array.Resize(ref normals, newSize);
			Array.Resize(ref tangents, newSize);
			Array.Resize(ref uv, newSize);
			Array.Resize(ref uv2, newSize);
			Array.Resize(ref colors, newSize);
			for (int l = 0; l < count; l++)
			{
				Rectangle rectangle2 = list3[l];
				for (int m = 0; m < 4; m++)
				{
					vertices[num3 + m] = rectangle2.vtx[m].vertex;
					normals[num3 + m] = rectangle2.vtx[m].normal;
					tangents[num3 + m] = rectangle2.vtx[m].tangent;
					uv[num3 + m] = rectangle2.vtx[m].uv;
					uv2[num3 + m] = rectangle2.vtx[m].uv2;
					colors[num3 + m] = rectangle2.vtx[m].color;
				}
				Triangle triangle4 = new Triangle();
				triangle4.idx[0] = num3;
				triangle4.idx[1] = num3 + 1;
				triangle4.idx[2] = num3 + 2;
				triangle4.isUp = rectangle2.isUp;
				triangle4.isUsed = true;
				Triangle triangle5 = new Triangle();
				triangle5.idx[0] = num3 + 2;
				triangle5.idx[1] = num3 + 1;
				triangle5.idx[2] = num3 + 3;
				triangle5.isUp = rectangle2.isUp;
				triangle5.isUsed = true;
				if (forCollision)
				{
					if (triangle4.isUp)
					{
						list2.Add(triangle4);
					}
					if (triangle5.isUp)
					{
						list2.Add(triangle5);
					}
				}
				else
				{
					list2.Add(triangle4);
					list2.Add(triangle5);
				}
				num3 += 4;
			}
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		int[] array = new int[list2.Count * 3];
		int num4 = 0;
		for (int n = 0; n < list2.Count; n++)
		{
			for (int num5 = 0; num5 < 3; num5++)
			{
				int value = 0;
				if (dictionary.TryGetValue(list2[n].idx[num5], out value))
				{
					array[3 * n + num5] = value;
					continue;
				}
				array[3 * n + num5] = num4;
				dictionary[list2[n].idx[num5]] = num4;
				num4++;
			}
		}
		int count2 = dictionary.Count;
		Vector3[] array2 = new Vector3[count2];
		foreach (KeyValuePair<int, int> item in dictionary)
		{
			array2[item.Value] = vertices[item.Key];
		}
		Vector3[] array3 = null;
		if (!stripNormals || forCollision)
		{
			array3 = new Vector3[count2];
			foreach (KeyValuePair<int, int> item2 in dictionary)
			{
				array3[item2.Value] = normals[item2.Key];
			}
		}
		else
		{
			array3 = new Vector3[0];
		}
		Vector4[] array4 = null;
		if (!stripTangents && !forCollision)
		{
			array4 = new Vector4[count2];
			foreach (KeyValuePair<int, int> item3 in dictionary)
			{
				array4[item3.Value] = tangents[item3.Key];
			}
		}
		else
		{
			array4 = new Vector4[0];
		}
		Vector2[] array5 = null;
		if (!forCollision)
		{
			array5 = new Vector2[count2];
			foreach (KeyValuePair<int, int> item4 in dictionary)
			{
				array5[item4.Value] = uv[item4.Key];
			}
		}
		else
		{
			array5 = new Vector2[0];
		}
		Vector2[] array6 = null;
		if (!stripSecondaryUVs && !forCollision)
		{
			array6 = new Vector2[count2];
			foreach (KeyValuePair<int, int> item5 in dictionary)
			{
				array6[item5.Value] = uv2[item5.Key];
			}
		}
		else
		{
			array6 = new Vector2[0];
		}
		Color[] array7 = null;
		if (!stripVertexColors && !forCollision)
		{
			array7 = new Color[count2];
			foreach (KeyValuePair<int, int> item6 in dictionary)
			{
				array7[item6.Value] = colors[item6.Key];
			}
		}
		else
		{
			array7 = new Color[0];
		}
		Mesh mesh = new Mesh();
		if (forCollision)
		{
			mesh.name = "Collision Mesh";
		}
		else
		{
			mesh.name = "Visual Mesh";
		}
		mesh.vertices = array2;
		mesh.normals = array3;
		mesh.colors = array7;
		mesh.uv = array5;
		mesh.uv2 = array6;
		mesh.tangents = array4;
		mesh.triangles = array;
		return mesh;
	}

	private void Copy(int vertexcount, Vector3[] src, Vector3[] dst, ref int offset, Matrix4x4 transform)
	{
		for (int i = 0; i < src.Length; i++)
		{
			dst[i + offset] = transform.MultiplyPoint(src[i]);
		}
		offset += vertexcount;
	}

	private void CopyNormal(int vertexcount, Vector3[] src, Vector3[] dst, ref int offset, Matrix4x4 transform)
	{
		for (int i = 0; i < src.Length; i++)
		{
			dst[i + offset] = transform.MultiplyVector(src[i]).normalized;
		}
		offset += vertexcount;
	}

	private void Copy(int vertexcount, Vector2[] src, Vector2[] dst, ref int offset)
	{
		for (int i = 0; i < src.Length; i++)
		{
			dst[i + offset] = src[i];
		}
		offset += vertexcount;
	}

	private void CopyColors(int vertexcount, Color[] src, Color[] dst, ref int offset)
	{
		for (int i = 0; i < src.Length; i++)
		{
			dst[i + offset] = src[i];
		}
		offset += vertexcount;
	}

	private void CopyTangents(int vertexcount, Vector4[] src, Vector4[] dst, ref int offset, Matrix4x4 transform)
	{
		for (int i = 0; i < src.Length; i++)
		{
			Vector4 vector = src[i];
			Vector3 v = new Vector3(vector.x, vector.y, vector.z);
			v = transform.MultiplyVector(v).normalized;
			dst[i + offset] = new Vector4(v.x, v.y, v.z, vector.w);
		}
		offset += vertexcount;
	}
}
