using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("Mesh/Merge And Remove Internal Faces")]
public class MergeChildrenFX : MonoBehaviour
{
	public struct MeshInstance
	{
		public Mesh mesh;

		public int subMeshIndex;

		public Matrix4x4 transform;

		public int[] triWorkSpace;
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

	public bool generateTriangleStrips = true;

	public bool stripVertexColors = true;

	public bool stripSecondaryUVs = true;

	public bool stripTangents = true;

	public bool stripNormals = true;

	public bool mergeAlignedBoxCollision = true;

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
			MeshInstance meshInstance = default(MeshInstance);
			meshInstance.mesh = (Mesh)UnityEngine.Object.Instantiate(meshFilter.sharedMesh, Vector3.zero, Quaternion.identity);
			meshInstance.triWorkSpace = new int[meshInstance.mesh.triangles.Length];
			Array.Copy(meshInstance.mesh.triangles, meshInstance.triWorkSpace, meshInstance.mesh.triangles.Length);
			if (!(renderer != null) || !renderer.enabled || !(meshInstance.mesh != null))
			{
				continue;
			}
			meshInstance.transform = worldToLocalMatrix * meshFilter.transform.localToWorldMatrix;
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
				meshFilter2.mesh = Combine(combines, generateTriangleStrips);
				base.GetComponent<Renderer>().material = (Material)item.Key;
				base.GetComponent<Renderer>().enabled = true;
			}
			else
			{
				GameObject gameObject = new GameObject("Merged mesh");
				gameObject.transform.parent = base.transform;
				gameObject.transform.localScale = Vector3.one;
				gameObject.transform.localRotation = Quaternion.identity;
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.AddComponent(typeof(MeshFilter));
				gameObject.AddComponent<MeshRenderer>();
				gameObject.GetComponent<Renderer>().material = (Material)item.Key;
				MeshFilter meshFilter3 = (MeshFilter)gameObject.GetComponent(typeof(MeshFilter));
				meshFilter3.mesh = Combine(combines, generateTriangleStrips);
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
		float magnitude = (v0 - v1).magnitude;
		if (magnitude < vertexPositionEpsilon)
		{
			return true;
		}
		if (mVertexPositionMinFailedDistance > magnitude)
		{
			mVertexPositionMinFailedDistance = magnitude;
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
			int num4 = 0;
			for (int l = 0; l < triWorkSpace2.Length; l++)
			{
				if (triWorkSpace2[l] != -1)
				{
					num4++;
				}
			}
			if (num4 != 0)
			{
				int[] array2 = new int[num4];
				int num5 = 0;
				for (int m = 0; m < triWorkSpace2.Length; m++)
				{
					if (triWorkSpace2[m] != -1)
					{
						array2[num5] = triWorkSpace2[m];
						num5++;
						if (num5 > num4)
						{
							Debug.LogError("Index Out of Bound!!!");
						}
					}
				}
				meshList[k].mesh.triangles = array2;
			}
			else
			{
				meshList[k].mesh.triangles = null;
			}
		}
		Debug.Log("----------------------------------------------------\n!!! Remove Internal Faces Reports !!!\n----------------------------------------------------\nRemoved Triangles:               " + mRemovedTriangles + "\nCoplanar Failed Min Distance:    " + mCoplanarMinFailedDistance + "\nCoplanar Failed Min Angle:       " + Mathf.Acos(mCoplanarFailedAngle) * 57.29578f + "\nVertex Position Failed Distance: " + mVertexPositionMinFailedDistance + "\n----------------------------------------------------");
	}

	private Mesh Combine(MeshInstance[] combines, bool generateStrips)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		for (int i = 0; i < combines.Length; i++)
		{
			MeshInstance meshInstance = combines[i];
			if (!meshInstance.mesh)
			{
				continue;
			}
			num += meshInstance.mesh.vertexCount;
			if (!generateStrips)
			{
				continue;
			}
			int num4 = 0; // Port: Unity no longer has triangle strips, so the triangle-list path below is always used.
			if (num4 != 0)
			{
				if (num3 != 0)
				{
					num3 = (((num3 & 1) != 1) ? (num3 + 2) : (num3 + 3));
				}
				num3 += num4;
			}
			else
			{
				generateStrips = false;
			}
		}
		if (!generateStrips)
		{
			for (int j = 0; j < combines.Length; j++)
			{
				MeshInstance meshInstance2 = combines[j];
				if ((bool)meshInstance2.mesh)
				{
					num2 += meshInstance2.mesh.GetTriangles(meshInstance2.subMeshIndex).Length;
				}
			}
		}
		Vector3[] array = new Vector3[num];
		Vector3[] array2 = new Vector3[(!stripNormals) ? num : 0];
		Vector4[] array3 = new Vector4[(!stripTangents) ? num : 0];
		Vector2[] array4 = new Vector2[num];
		Vector2[] array5 = new Vector2[(!stripSecondaryUVs) ? num : 0];
		Color[] array6 = new Color[(!stripVertexColors) ? num : 0];
		int[] array7 = new int[num2];
		int[] array8 = new int[num3];
		int offset = 0;
		for (int k = 0; k < combines.Length; k++)
		{
			MeshInstance meshInstance3 = combines[k];
			if ((bool)meshInstance3.mesh)
			{
				Copy(meshInstance3.mesh.vertexCount, meshInstance3.mesh.vertices, array, ref offset, meshInstance3.transform);
			}
		}
		if (!stripNormals)
		{
			offset = 0;
			for (int l = 0; l < combines.Length; l++)
			{
				MeshInstance meshInstance4 = combines[l];
				if ((bool)meshInstance4.mesh)
				{
					Matrix4x4 matrix4x = meshInstance4.transform;
					matrix4x = matrix4x.inverse.transpose;
					CopyNormal(meshInstance4.mesh.vertexCount, meshInstance4.mesh.normals, array2, ref offset, matrix4x);
				}
			}
		}
		if (!stripTangents)
		{
			offset = 0;
			for (int m = 0; m < combines.Length; m++)
			{
				MeshInstance meshInstance5 = combines[m];
				if ((bool)meshInstance5.mesh)
				{
					Matrix4x4 matrix4x2 = meshInstance5.transform;
					matrix4x2 = matrix4x2.inverse.transpose;
					CopyTangents(meshInstance5.mesh.vertexCount, meshInstance5.mesh.tangents, array3, ref offset, matrix4x2);
				}
			}
		}
		offset = 0;
		for (int n = 0; n < combines.Length; n++)
		{
			MeshInstance meshInstance6 = combines[n];
			if ((bool)meshInstance6.mesh)
			{
				Copy(meshInstance6.mesh.vertexCount, meshInstance6.mesh.uv, array4, ref offset);
			}
		}
		if (!stripSecondaryUVs)
		{
			offset = 0;
			for (int num5 = 0; num5 < combines.Length; num5++)
			{
				MeshInstance meshInstance7 = combines[num5];
				if ((bool)meshInstance7.mesh)
				{
					Copy(meshInstance7.mesh.vertexCount, meshInstance7.mesh.uv2, array5, ref offset);
				}
			}
		}
		if (!stripVertexColors)
		{
			offset = 0;
			for (int num6 = 0; num6 < combines.Length; num6++)
			{
				MeshInstance meshInstance8 = combines[num6];
				if ((bool)meshInstance8.mesh)
				{
					CopyColors(meshInstance8.mesh.vertexCount, meshInstance8.mesh.colors, array6, ref offset);
				}
			}
		}
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		for (int num10 = 0; num10 < combines.Length; num10++)
		{
			MeshInstance meshInstance9 = combines[num10];
			if (!meshInstance9.mesh)
			{
				continue;
			}
			if (generateStrips)
			{
				int[] triangleStrip = new int[0]; // Port: never reached, see Combine() above.
				if (num8 != 0)
				{
					if ((num8 & 1) == 1)
					{
						array8[num8] = array8[num8 - 1];
						array8[num8 + 1] = triangleStrip[0] + num9;
						array8[num8 + 2] = triangleStrip[0] + num9;
						num8 += 3;
					}
					else
					{
						array8[num8] = array8[num8 - 1];
						array8[num8 + 1] = triangleStrip[0] + num9;
						num8 += 2;
					}
				}
				for (int num11 = 0; num11 < triangleStrip.Length; num11++)
				{
					array8[num11 + num8] = triangleStrip[num11] + num9;
				}
				num8 += triangleStrip.Length;
			}
			else
			{
				int[] triangles = meshInstance9.mesh.GetTriangles(meshInstance9.subMeshIndex);
				for (int num12 = 0; num12 < triangles.Length; num12++)
				{
					array7[num12 + num7] = triangles[num12] + num9;
				}
				num7 += triangles.Length;
			}
			num9 += meshInstance9.mesh.vertexCount;
		}
		Mesh mesh = new Mesh();
		mesh.name = "Merged Mesh";
		mesh.vertices = array;
		mesh.normals = array2;
		mesh.colors = array6;
		mesh.uv = array4;
		mesh.uv2 = array5;
		mesh.tangents = array3;
		if (generateStrips)
		{
			mesh.triangles = array7; // Port: never reached, see Combine() above.
		}
		else
		{
			mesh.triangles = array7;
		}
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
