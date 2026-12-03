using System;
using System.Collections;
using UnityEngine;

public class PlanarInstantiator : ReloadableMonoBehaviour
{
	public const string fakePrefabsRootName = "FakePrefabs";

	public int hilightIndex = -1;

	public PlanarStream.SpawnInfo[] spawnInfo;

	public bool isDecoration;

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
			transform.gameObject.SetActive(false);
		}
		stream = new PlanarStream(root);
	}

	private void Start()
	{
		UpdateMgr.Inst.StartSequence(null, DoStart(), SequenceType.RealTime, true);
	}

	private IEnumerator DoStart()
	{
		yield return null;
		yield return null;
		yield return null;
		if (stream != null)
		{
			stream.Add(spawnInfo);
		}
	}

	private void OnDestroy()
	{
		if (stream != null)
		{
			stream.OnDestroy();
		}
		stream = null;
	}

	private void LateUpdate()
	{
		if (!PauseManager.Inst.IsPaused())
		{
			stream.UpdateByCamera();
		}
	}

	public void ForceImmediateUpdate()
	{
		stream.UpdateByCamera();
		stream.UpdateByCamera();
	}

	public void HidePlane(Dispatcher sender = null)
	{
		stream.HidePlane(true);
	}

	public void ShowPlane(Dispatcher sender = null)
	{
		stream.HidePlane(false);
	}

	public void ImmediateDestroyHack()
	{
		PlanarStream.SpawnInfo[] array = this.spawnInfo;
		foreach (PlanarStream.SpawnInfo spawnInfo in array)
		{
			if ((bool)spawnInfo.prefab)
			{
				UnityEngine.Object.Destroy(spawnInfo.prefab.gameObject);
			}
		}
	}

	public float GetZ()
	{
		return root.position.z;
	}
}
