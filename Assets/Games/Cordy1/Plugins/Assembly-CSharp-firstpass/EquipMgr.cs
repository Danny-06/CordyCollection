using System.Collections;
using UnityEngine;

public class EquipMgr : MonoBehaviour
{
	public class DataV1 : IStorable
	{
		public string propId;

		public string materialId;

		public void InitializeData(object userdata, int arrayIndex)
		{
			EquipMgr equipMgr = (EquipMgr)userdata;
			propId = ((equipMgr.PropId != null) ? equipMgr.PropId : string.Empty);
			materialId = ((equipMgr.MaterialId != null) ? equipMgr.MaterialId : string.Empty);
		}
	}

	private const string kFileName = "equipment.bin";

	public GameObject dressUpPropPrefab;

	public Material dressUpMaterial;

	private static EquipMgr sInst;

	private static bool sIsDataLoaded;

	private StorageHandle mHandle;

	// Port: has the saved outfit been read? (Asked by PortCompat when the window is closed; unlike Inst this
	// creates and loads nothing.)
	public static bool IsDataLoaded
	{
		get
		{
			return sIsDataLoaded && sInst != null;
		}
	}

	public static EquipMgr Inst
	{
		get
		{
			if (sInst == null)
			{
				sInst = SceneHelper.Find<EquipMgr>();
				if (sInst == null)
				{
					new GameObject("EquipMgr", typeof(EquipMgr));
				}
				if (MetagameHelper.loadedLevelName != "Bootstrap" && !sIsDataLoaded)
				{
					if (!InventoryMgr.Inst.IsDataLoaded)
					{
						Debug.LogError("inventory manager data must be loaded first!");
					}
					sInst.StartCoroutine(sInst.Load());
				}
			}
			return sInst;
		}
	}

	public string PropId
	{
		get
		{
			return (!(dressUpPropPrefab == null)) ? dressUpPropPrefab.name : null;
		}
	}

	public string MaterialId
	{
		get
		{
			return (!(dressUpMaterial == null)) ? dressUpMaterial.name : null;
		}
	}

	public IEnumerator Load()
	{
		if (sIsDataLoaded)
		{
			yield break;
		}
		sIsDataLoaded = true;
		if (!Storage<DataV1, EncryptedIO<DataV1>>.DoesFileExist("equipment.bin"))
		{
			yield break;
		}
		DataV1 data = new DataV1();
		data.InitializeData(this, -1);
		mHandle = Storage<DataV1, EncryptedIO<DataV1>>.StartRead("equipment.bin", data);
		while (mHandle.MoveNext())
		{
			yield return null;
		}
		if (mHandle.GetResult() == StorageHandle.Result.OK)
		{
			if (data.propId != string.Empty)
			{
				InventoryMgr.Record propRecord = InventoryMgr.Inst.GetRecordById(data.propId);
				if (propRecord != null && propRecord.isUnlocked && propRecord.HasResource)
				{
					AssetResource<GameObject> asset = propRecord.Resource as AssetResource<GameObject>;
					asset.Retain();
					while (!asset.IsLoaded)
					{
						yield return null;
					}
					if (!asset.IsFailed)
					{
						SetProp(asset.Asset);
					}
				}
			}
			if (data.materialId != string.Empty)
			{
				InventoryMgr.Record matRecord = InventoryMgr.Inst.GetRecordById(data.materialId);
				if (matRecord != null && matRecord.isUnlocked && matRecord.HasResource)
				{
					AssetResource<Material> asset2 = matRecord.Resource as AssetResource<Material>;
					asset2.Retain();
					while (!asset2.IsLoaded)
					{
						yield return null;
					}
					if (!asset2.IsFailed)
					{
						SetMaterial(asset2.Asset);
					}
				}
			}
		}
		mHandle = null;
	}

	public IEnumerator Save()
	{
		DataV1 data = new DataV1();
		data.InitializeData(this, -1);
		while (mHandle != null)
		{
			yield return null;
		}
		mHandle = Storage<DataV1, EncryptedIO<DataV1>>.StartWrite("equipment.bin", data);
		while (mHandle.MoveNext())
		{
			yield return null;
		}
		if (mHandle.GetResult() != StorageHandle.Result.OK)
		{
			Debug.LogError("failed to save the data");
		}
		mHandle = null;
	}

	public void SetProp(GameObject prefab)
	{
		if ((prefab != null && prefab.name == PropId) || (prefab == null && dressUpPropPrefab == null))
		{
			return;
		}
		dressUpPropPrefab = prefab;
		if ((bool)Cordy.Inst)
		{
			if (prefab != null)
			{
				Cordy.Inst.Rig.SetCustomProp(prefab);
			}
			else
			{
				Cordy.Inst.Rig.ClearCustomProp();
			}
		}
	}

	public void SetMaterial(Material mat)
	{
		if ((mat != null && mat.name == MaterialId) || (mat == null && dressUpMaterial == null))
		{
			return;
		}
		dressUpMaterial = ((!(mat != null)) ? null : new Material(mat));
		if ((bool)Cordy.Inst)
		{
			if (mat != null)
			{
				Cordy.Inst.Rig.SetCustomMaterial(dressUpMaterial);
			}
			else
			{
				Cordy.Inst.Rig.ClearCustomMaterial();
			}
		}
	}

	internal void OnRigAwake(CordyRig rig)
	{
		rig.ClearCustomProp();
		if (dressUpPropPrefab != null)
		{
			rig.SetCustomProp(dressUpPropPrefab);
		}
		rig.ClearCustomMaterial();
		if (dressUpMaterial != null)
		{
			rig.SetCustomMaterial(dressUpMaterial);
		}
	}

	private void Awake()
	{
		Object.DontDestroyOnLoad(base.gameObject);
		sInst = this;
	}
}
