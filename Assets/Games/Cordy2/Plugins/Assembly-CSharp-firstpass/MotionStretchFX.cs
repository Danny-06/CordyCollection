using System.Collections.Generic;
using UnityEngine;

public class MotionStretchFX : ReloadableMonoBehaviour
{
	private List<Material> mats;

	private Transform root;

	private Vector3 pos;

	private float time;

	private Vector3 displacement;

	private void Awake()
	{
		root = base.transform;
		pos = root.position;
	}

	private void Start()
	{
		mats = new List<Material>();
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
		foreach (Renderer renderer in componentsInChildren)
		{
			Material sharedMaterial = renderer.sharedMaterial;
			if (sharedMaterial.HasProperty("_Displacement"))
			{
				Material item = (renderer.sharedMaterial = new Material(sharedMaterial));
				mats.Add(item);
			}
		}
	}

	private void OnDestroy()
	{
		if (mats == null)
		{
			return;
		}
		foreach (Material mat in mats)
		{
			MeshHelper.DelayDestroy(mat);
		}
	}

	private void LateUpdate()
	{
		float num = Time.time;
		if (num - time < 1f / 60f)
		{
			return;
		}
		Vector3 position = root.position;
		Vector3 vector = pos - position;
		if (!(vector == displacement))
		{
			int count = mats.Count;
			for (int i = 0; i < count; i++)
			{
				mats[i].SetVector("_Displacement", vector);
			}
			pos = position;
			time = num;
			displacement = vector;
		}
	}
}
