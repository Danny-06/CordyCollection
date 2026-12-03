using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoUnloadWhenInactive : ReloadableMonoBehaviour
{
	[Serializable]
	public class MaterialAndPropertyName
	{
		public Material material;

		public Transform parent;

		public string propertyName;
	}

	public UnityEngine.Object[] objectsToUnload;

	public MaterialAndPropertyName[] affectedMats;

	public MeshFilter[] affectedFilters;

	private bool unloaded;

	private static UnityEngine.Object[] allMaterials;

	private static int allMaterialsRefCount;

	private bool allMatsCheckOn;

	private int lastTexToMatLookupCount;

	private void OnDestroy()
	{
		if (allMatsCheckOn && --allMaterialsRefCount == 0)
		{
			allMaterials = null;
		}
	}

	private void Start()
	{
		UpdateMgr.Inst.StartSequence(null, DoStart(), SequenceType.RealTime);
	}

	private IEnumerator DoStart()
	{
		yield return null;
		if (!this || affectedMats == null)
		{
			yield break;
		}
		bool anyTexturesUnloaded = affectedMats.Length != 0;
		if (!anyTexturesUnloaded)
		{
			UnityEngine.Object[] array = objectsToUnload;
			foreach (UnityEngine.Object o in array)
			{
				if (o is Texture)
				{
					anyTexturesUnloaded = true;
					break;
				}
			}
		}
		if (!anyTexturesUnloaded)
		{
			yield break;
		}
		allMatsCheckOn = true;
		if (allMaterialsRefCount++ == 0)
		{
			allMaterials = Resources.FindObjectsOfTypeAll(typeof(Material));
		}
		string[] propertyNames = new string[1] { "_MainTex" };
		MaterialAndPropertyName[] array2 = affectedMats;
		foreach (MaterialAndPropertyName matap in array2)
		{
			ArrayHelper.AddIfUnique(ref propertyNames, matap.propertyName);
		}
		List<MaterialAndPropertyName> extraMats = null;
		UnityEngine.Object[] array3 = objectsToUnload;
		foreach (UnityEngine.Object obj in array3)
		{
			if (!(obj is Texture))
			{
				continue;
			}
			Texture tex = (Texture)obj;
			UnityEngine.Object[] array4 = allMaterials;
			for (int l = 0; l < array4.Length; l++)
			{
				Material mat = (Material)array4[l];
				if (!mat || mat.hideFlags != HideFlags.None)
				{
					continue;
				}
				string[] array5 = propertyNames;
				foreach (string propertyName in array5)
				{
					if (!mat.HasProperty(propertyName))
					{
						continue;
					}
					Texture matTex = mat.GetTexture(propertyName);
					if (!matTex || !(matTex.name == tex.name))
					{
						continue;
					}
					bool already = false;
					if (extraMats != null)
					{
						int count = extraMats.Count;
						for (int n = 0; n < count; n++)
						{
							if (extraMats[n].material == mat)
							{
								already = true;
								break;
							}
						}
					}
					if (!already)
					{
						MaterialAndPropertyName[] array6 = affectedMats;
						foreach (MaterialAndPropertyName matap2 in array6)
						{
							if (matap2.material == mat)
							{
								already = true;
								break;
							}
						}
					}
					if (!already)
					{
						if (extraMats == null)
						{
							extraMats = new List<MaterialAndPropertyName>();
						}
						extraMats.Add(new MaterialAndPropertyName
						{
							material = mat,
							propertyName = propertyName
						});
					}
				}
			}
		}
		if (extraMats != null)
		{
			ArrayHelper.AddRange(ref affectedMats, extraMats.ToArray());
		}
	}

	private void OnEnable()
	{
		Reload();
	}

	private void OnDisable()
	{
		Unload();
	}

	public void Unload(Dispatcher sender = null)
	{
		if (!this || unloaded || UpdateMgr.isQuittingOrExitingLevel)
		{
			return;
		}
		UnityEngine.Object[] array = objectsToUnload;
		foreach (UnityEngine.Object obj in array)
		{
			if ((bool)obj && !(obj is Texture))
			{
				PortCompat.UnloadAsset(obj);
			}
		}
		unloaded = true;
		MetagameHelper.Inst.onExitLevel += Reload;
	}

	public void Reload(Dispatcher sender = null)
	{
		if (!this || !unloaded)
		{
			return;
		}
		MeshFilter[] array = affectedFilters;
		foreach (MeshFilter meshFilter in array)
		{
			if ((bool)meshFilter && (bool)meshFilter.mesh)
			{
				Mesh sharedMesh = meshFilter.sharedMesh;
				meshFilter.sharedMesh = null;
				meshFilter.sharedMesh = sharedMesh;
			}
		}
		unloaded = false;
		MetagameHelper.Inst.onExitLevel -= Reload;
	}

	private void CheckBatchManager()
	{
		if (!BatchManager.Inst)
		{
			return;
		}
		Dictionary<Texture, List<Material>> texToMatLookup = BatchManager.Inst.texToMatLookup;
		if (texToMatLookup == null || texToMatLookup.Count == lastTexToMatLookupCount)
		{
			return;
		}
		lastTexToMatLookupCount = texToMatLookup.Count;
		List<MaterialAndPropertyName> list = null;
		foreach (KeyValuePair<Texture, List<Material>> item in texToMatLookup)
		{
			Texture key = item.Key;
			bool flag = false;
			UnityEngine.Object[] array = objectsToUnload;
			foreach (UnityEngine.Object obj in array)
			{
				if (obj == key)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				continue;
			}
			List<Material> value = item.Value;
			int count = value.Count;
			for (int j = 0; j < count; j++)
			{
				Material material = value[j];
				bool flag2 = false;
				if (list != null)
				{
					int count2 = list.Count;
					for (int k = 0; k < count2; k++)
					{
						if (list[k].material == material)
						{
							flag2 = true;
							break;
						}
					}
				}
				if (!flag2)
				{
					MaterialAndPropertyName[] array2 = affectedMats;
					foreach (MaterialAndPropertyName materialAndPropertyName in array2)
					{
						if (materialAndPropertyName.material == material)
						{
							flag2 = true;
							break;
						}
					}
				}
				if (!flag2)
				{
					if (list == null)
					{
						list = new List<MaterialAndPropertyName>();
					}
					list.Add(new MaterialAndPropertyName
					{
						material = material,
						propertyName = "_MainTex"
					});
				}
			}
		}
		if (list != null)
		{
			ArrayHelper.AddRange(ref affectedMats, list.ToArray());
		}
	}
}
