using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SharedParticleFX : ReloadableMonoBehaviour
{
	public enum PlayOrder
	{
		RoundRobin = 0,
		Seesaw = 1,
		Random = 2
	}

	private class ParticlesData
	{
		public List<ParticleEmitter> sharedParticles = new List<ParticleEmitter>();

		public List<GameObject> sharedParticlesInUseBy = new List<GameObject>();

		public int sharedParticlePlayedCount;

		public int sharedParticlesRefcount;

		public GameObject go;
	}

	public GameObject ParticlesPrefab;

	public bool oneShotEmit = true;

	public PlayOrder playOrder;

	private static Dictionary<string, ParticlesData> ParticleDataMap;

	private ParticlesData mParticleData;

	public static void StaticInitialize()
	{
		ParticleDataMap = new Dictionary<string, ParticlesData>();
	}

	private void Start()
	{
		if (!ParticlesPrefab || ParticleDataMap == null)
		{
			return;
		}
		string key = ParticlesPrefab.name;
		if (!ParticleDataMap.ContainsKey(key))
		{
			ParticleDataMap[key] = new ParticlesData();
			ParticleDataMap[key].go = SceneHelper.DuplicateOrReuseOnReloadGO(ParticlesPrefab, false);
		}
		mParticleData = ParticleDataMap[key];
		if (mParticleData.sharedParticlesRefcount == 0 && mParticleData.go != null)
		{
			Component[] componentsInChildren = mParticleData.go.GetComponentsInChildren<ParticleEmitter>();
			mParticleData.sharedParticles.Clear();
			mParticleData.sharedParticlesInUseBy.Clear();
			Component[] array = componentsInChildren;
			foreach (Component component in array)
			{
				mParticleData.sharedParticles.Add((ParticleEmitter)component);
				mParticleData.sharedParticlesInUseBy.Add(null);
			}
		}
		mParticleData.sharedParticlesRefcount++;
	}

	private void OnDestroy()
	{
		if (mParticleData != null)
		{
			mParticleData.sharedParticlesRefcount--;
			if (mParticleData.sharedParticlesRefcount == 0)
			{
				mParticleData.sharedParticles.Clear();
				mParticleData.sharedParticlesInUseBy.Clear();
				mParticleData.sharedParticlePlayedCount = 0;
			}
		}
	}

	[NotSignal]
	public void Play(float duration = float.PositiveInfinity)
	{
		Play(base.transform.position, duration);
	}

	[NotSignal]
	public void Play(Vector3 position, float duration = float.PositiveInfinity)
	{
		if (mParticleData == null)
		{
			return;
		}
		List<ParticleEmitter> sharedParticles = mParticleData.sharedParticles;
		if (sharedParticles.Count <= 0)
		{
			return;
		}
		int num;
		switch (playOrder)
		{
		default:
			num = mParticleData.sharedParticlePlayedCount++ % sharedParticles.Count;
			break;
		case PlayOrder.Seesaw:
		{
			int num2 = sharedParticles.Count * 2 - 2;
			num = mParticleData.sharedParticlePlayedCount++ % num2;
			if (num >= sharedParticles.Count)
			{
				num = num2 - num;
			}
			break;
		}
		case PlayOrder.Random:
			num = Random.Range(0, sharedParticles.Count);
			break;
		}
		ParticleEmitter particleEmitter = sharedParticles[num];
		if (!particleEmitter)
		{
			return;
		}
		if (!particleEmitter.useWorldSpace)
		{
			particleEmitter.ClearParticles();
		}
		particleEmitter.transform.position = position;
		if (!particleEmitter.enabled)
		{
			particleEmitter.enabled = true;
		}
		if (oneShotEmit)
		{
			particleEmitter.Emit();
			particleEmitter.emit = false;
			return;
		}
		particleEmitter.emit = true;
		mParticleData.sharedParticlesInUseBy[num] = base.gameObject;
		if (duration < float.PositiveInfinity)
		{
			StartCoroutine(StopEmitterAfterDelay(num, duration, base.gameObject));
		}
	}

	private IEnumerator StopEmitterAfterDelay(int index, float delay, GameObject owner)
	{
		yield return new WaitForSeconds(delay);
		if (!(owner != mParticleData.sharedParticlesInUseBy[index]))
		{
			ParticleEmitter emitter = mParticleData.sharedParticles[index];
			emitter.emit = false;
			yield return new WaitForSeconds(emitter.maxEnergy);
			if (!(owner != mParticleData.sharedParticlesInUseBy[index]))
			{
				emitter.enabled = false;
			}
		}
	}
}
