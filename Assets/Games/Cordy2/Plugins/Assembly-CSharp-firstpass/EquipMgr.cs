using System.Collections;
using UnityEngine;

public class EquipMgr : ReloadableMonoBehaviour
{
	public class DataV1 : IStorable
	{
		public string propId;

		public string materialId;

		public object Clone()
		{
			return MemberwiseClone();
		}

		public void InitializeData(object userdata, int arrayIndex)
		{
			EquipMgr equipMgr = (EquipMgr)userdata;
			propId = ((equipMgr.PropId != null) ? equipMgr.PropId : string.Empty);
			materialId = ((equipMgr.MaterialId != null) ? equipMgr.MaterialId : string.Empty);
		}
	}

	public const string kFileName = "equipment.bin";

	public GameObject dressUpPropPrefab;

	public Material dressUpMaterial;

	private static EquipMgr sInst;

	private static bool sIsDataLoaded;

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
				if (MetagameHelper.loadedSceneName != "Bootstrap" && !sIsDataLoaded)
				{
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
		if (!sIsDataLoaded)
		{
			sIsDataLoaded = true;
			DataV1 data = GamePrefs.Get<DataV1>("equipment.bin", null);
			if (data != null)
			{
				data.InitializeData(this, -1);
			}
		}
		yield break;
	}

	public IEnumerator Save()
	{
		if (!sIsDataLoaded)
		{
			yield return StartCoroutine(Load());
		}
		DataV1 data = new DataV1();
		data.InitializeData(this, -1);
		GamePrefs.Set("equipment.bin", data);
		yield return null;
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
		SceneHelper.Immortalize(base.gameObject);
		sInst = this;
	}

	private void OnDestroy()
	{
		if (sInst == this)
		{
			sInst = null;
		}
	}
}
