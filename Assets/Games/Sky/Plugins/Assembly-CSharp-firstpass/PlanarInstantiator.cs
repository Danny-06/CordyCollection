using System;
using System.Collections;
using UnityEngine;

public class PlanarInstantiator : MonoBehaviour
{
	public const string fakePrefabsRootName = "FakePrefabs";

	public PlanarStream.SpawnInfo[] spawnInfo;

	[NonSerialized]
	public Plane inputPlane;

	private Transform root;

	private PlanarStream stream;

	private void Awake()
	{
		root = base.transform;
		Transform transform = root.Find("FakePrefabs");
		if (transform != null)
		{
			transform.gameObject.SetActiveRecursively(false);
		}
		stream = new PlanarStream(root);
	}

	private IEnumerator Start()
	{
		yield return null;
		yield return null;
		yield return null;
		stream.Add(spawnInfo);
		for (int i = 0; i < 2; i++)
		{
			stream.UpdateByCamera();
		}
	}

	private void LateUpdate()
	{
		stream.UpdateByCamera();
	}
}
