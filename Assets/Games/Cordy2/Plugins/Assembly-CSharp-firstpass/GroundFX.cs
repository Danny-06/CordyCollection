using System;
using System.Collections.Generic;
using UnityEngine;

public class GroundFX : ReloadableMonoBehaviour
{
	[Serializable]
	public class Entry
	{
		public int gridX;

		public int gridY;

		public Vector3 worldPos;

		public Mesh sharedMesh;

		public bool extraDetailed;

		public Transform transform;

		[NonSerialized]
		public MeshRenderer meshRenderer;

		[NonSerialized]
		public MeshFilter meshFilter;
	}

	public bool leftClickEdit = true;

	public bool rightClickEdit = true;

	public bool editOnlyWhenSelected = true;

	public Material material;

	public float gridSize = 8f;

	public float uFactor = 1f;

	public float vFactor = 1f;

	public float planeThickness = 1f;

	public float zOffset;

	public int subGridResolution = 64;

	public UnityEngine.Object meshesAsset;

	public int meshesId = -1;

	public List<Entry> entries;

	[NonSerialized]
	private Transform root;

	private void Awake()
	{
		root = base.transform;
		if (entries != null)
		{
			int count = entries.Count;
			for (int i = 0; i < count; i++)
			{
				UpdateMatrix(entries[i]);
			}
		}
	}

	private void UpdateMatrix(Entry e)
	{
		float num = (float)e.gridX * gridSize;
		float num2 = (float)e.gridY * gridSize;
		float z = root.position.z + zOffset;
		if (e.transform == null)
		{
			GameObject gameObject = new GameObject();
			e.transform = gameObject.transform;
			e.transform.parent = root;
		}
		if (e.meshRenderer == null)
		{
			e.meshRenderer = e.transform.GetComponent<MeshRenderer>();
			if (e.meshRenderer == null)
			{
				e.meshRenderer = e.transform.gameObject.AddComponent<MeshRenderer>();
			}
		}
		if (e.meshFilter == null)
		{
			e.meshFilter = e.transform.GetComponent<MeshFilter>();
			if (e.meshFilter == null)
			{
				e.meshFilter = e.transform.gameObject.AddComponent<MeshFilter>();
			}
		}
		e.transform.position = new Vector3(num, num2, z);
		e.transform.rotation = Quaternion.identity;
		e.transform.gameObject.name = string.Format("tile ({0:0.##},{1:0.##})", num, num2);
		e.meshRenderer.sharedMaterial = material;
		if ((bool)e.sharedMesh)
		{
			e.meshFilter.sharedMesh = e.sharedMesh;
		}
	}
}
