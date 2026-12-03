using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Spawnable))]
public class AssetBundleProxy : MonoBehaviour
{
	private class AssetEntry
	{
		public int refCount;

		public AssetBundle bundle;

		public GameObject prefab;
	}

	public string assetBundleName;

	private static Dictionary<string, AssetEntry> mDict = new Dictionary<string, AssetEntry>();

	private GameObject mGOPrefab;

	private GameObject mGO;

	private bool mLoadedFromPrefab;

	private Spawnable mFromPool;

	private void Awake()
	{
		Spawnable.RegisterCallbacks(this, null, OnAfterWake, OnBeforeSleep);
	}

	private IEnumerator DoInstantiatePrefab(GameObject prefab)
	{
		Spawnable subSpawnable = prefab.GetComponent<Spawnable>();
		if (subSpawnable != null)
		{
			float spawnHeight = base.transform.localPosition.y - subSpawnable.extraSpawnDistance;
			Transform cordyRoot = Cordy.Inst.Root;
			while (cordyRoot.localPosition.y < spawnHeight)
			{
				yield return null;
			}
		}
		mGO = Object.Instantiate(prefab, base.transform.localPosition, base.transform.localRotation) as GameObject;
	}

	private IEnumerator DoLoadPrefab(AssetEntry entry, bool load)
	{
		if (entry.bundle == null)
		{
			if (load)
			{
				WWW www = new WWW("jar:file://" + Application.dataPath + "!/assets/" + assetBundleName + ".unity3d");
				while (!www.isDone)
				{
					yield return null;
				}
				if (www.error != null && www.error != string.Empty)
				{
					Debug.LogError("Failed To Load: " + www.error + " " + base.gameObject.name);
					entry.refCount--;
					yield break;
				}
				entry.bundle = www.assetBundle;
			}
			else
			{
				while (entry.bundle == null)
				{
					yield return null;
				}
			}
		}
		if (entry.bundle == null)
		{
			entry.refCount--;
			yield break;
		}
		if (entry.prefab == null)
		{
			if (load)
			{
				AssetBundleRequest req = entry.bundle.LoadAssetAsync(assetBundleName, typeof(GameObject));
				while (!req.isDone)
				{
					yield return null;
				}
				entry.prefab = req.asset as GameObject;
				if (entry.prefab == null)
				{
					entry.refCount--;
					yield break;
				}
			}
			else
			{
				while (entry.prefab == null)
				{
					yield return null;
				}
			}
		}
		yield return null;
		Object[] mats = entry.bundle.LoadAllAssets(typeof(Material));
		yield return null;
		yield return null;
		Object[] array = mats;
		for (int i = 0; i < array.Length; i++)
		{
			Material mat = (Material)array[i];
			if (mat.shader != null)
			{
				mat.shader = GameScope.FindShader(mat.shader.name);
			}
		}
		yield return null;
		mGOPrefab = entry.prefab;
		yield return UpdateMgr.Inst.StartSequence(base.gameObject, DoInstantiatePrefab(mGOPrefab), SequenceType.RealTime, true);
		yield return null;
		ReleaseIfNeeded(entry);
	}

	private void ReleaseIfNeeded(AssetEntry entry)
	{
		if (entry.refCount == 0)
		{
			if (entry.prefab != null)
			{
				Object.DestroyImmediate(entry.prefab, true);
				entry.prefab = null;
			}
			if (entry.bundle != null)
			{
				entry.bundle.Unload(false);
				entry.bundle = null;
			}
			Memory.ReleaseUnused();
		}
	}

	private void OnAfterWake(bool firstTime)
	{
		if (AssetBundleProxyPool.Inst != null)
		{
			mFromPool = AssetBundleProxyPool.Inst.GetPrefabByAssetBundleName(assetBundleName, base.transform.localPosition, base.transform.localEulerAngles);
		}
		else
		{
			mFromPool = null;
		}
		if (mFromPool == null)
		{
			AssetEntry value = null;
			if (!mDict.TryGetValue(assetBundleName, out value))
			{
				value = new AssetEntry();
				value.refCount = 0;
				value.bundle = null;
				mDict.Add(assetBundleName, value);
			}
			value.refCount++;
			mLoadedFromPrefab = false;
			UpdateMgr.Inst.StartSequence(base.gameObject, DoLoadPrefab(value, value.refCount == 1), SequenceType.RealTime, true);
		}
	}

	private bool OnBeforeSleep()
	{
		if (mFromPool != null)
		{
			SpawnMgr.Inst.Unspawn(mFromPool);
			mFromPool = null;
		}
		else
		{
			AssetEntry assetEntry = mDict[assetBundleName];
			if (!mLoadedFromPrefab)
			{
				assetEntry.refCount--;
			}
			if (assetEntry.refCount < 0)
			{
				Debug.LogError("ref count error: " + base.gameObject.name);
				assetEntry.refCount = 0;
			}
			if (mGO != null)
			{
				Object.Destroy(mGO);
				mGO = null;
			}
			ReleaseIfNeeded(assetEntry);
		}
		return true;
	}
}
