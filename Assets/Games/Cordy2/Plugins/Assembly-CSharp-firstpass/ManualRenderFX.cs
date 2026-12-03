using System.Collections.Generic;
using UnityEngine;

public class ManualRenderFX : ReloadableMonoBehaviour
{
	private struct Instance
	{
		public Mesh mesh;

		public Matrix4x4 localToWorldMatrix;

		public Material sharedMaterial;

		public int layer;

		public void Render()
		{
			Graphics.DrawMesh(mesh, localToWorldMatrix, sharedMaterial, layer);
		}
	}

	private Instance[] instances;

	private void Start()
	{
		List<Transform> list = new List<Transform>();
		List<Instance> list2 = new List<Instance>();
		Transform[] componentsInChildren = GetComponentsInChildren<Transform>();
		foreach (Transform item in componentsInChildren)
		{
			list.Add(item);
		}
		int count = list.Count;
		for (int j = 0; j < count; j++)
		{
			Transform transform = list[j];
			MeshRenderer[] componentsInChildren2 = transform.GetComponentsInChildren<MeshRenderer>(true);
			foreach (MeshRenderer meshRenderer in componentsInChildren2)
			{
				MeshFilter component = meshRenderer.GetComponent<MeshFilter>();
				if (component != null)
				{
					Instance item2 = new Instance
					{
						mesh = component.sharedMesh,
						localToWorldMatrix = meshRenderer.localToWorldMatrix,
						sharedMaterial = meshRenderer.sharedMaterial,
						layer = meshRenderer.gameObject.layer
					};
					list2.Add(item2);
				}
			}
			Object.Destroy(transform.gameObject);
		}
		instances = list2.ToArray();
	}

	private void Update()
	{
		RenderAll();
	}

	public void RenderAll()
	{
		int num = instances.Length;
		for (int i = 0; i < num; i++)
		{
			instances[i].Render();
		}
	}
}
