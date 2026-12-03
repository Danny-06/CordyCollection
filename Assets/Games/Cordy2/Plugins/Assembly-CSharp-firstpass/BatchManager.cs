using System.Collections.Generic;
using UnityEngine;

public class BatchManager : MonoBehaviour
{
	public static BatchManager Inst;

	public bool enableMaterialBatching = true;

	public Dictionary<KeyValuePair<Material, int>, Material> mutableMaterialLookup;

	public Dictionary<Texture, List<Material>> texToMatLookup;

	private void Awake()
	{
		if (Inst == null)
		{
			Inst = this;
		}
		mutableMaterialLookup = new Dictionary<KeyValuePair<Material, int>, Material>();
		texToMatLookup = new Dictionary<Texture, List<Material>>();
	}

	private void OnDestroy()
	{
		if (Inst == this)
		{
			Inst = null;
		}
	}

	public Material GetOrCreateMutableMaterial(Material sharedMaterial, MutableType type = MutableType.Default)
	{
		if (!enableMaterialBatching)
		{
			return new Material(sharedMaterial);
		}
		KeyValuePair<Material, int> key = new KeyValuePair<Material, int>(sharedMaterial, (int)type);
		Material value;
		if (!mutableMaterialLookup.TryGetValue(key, out value))
		{
			value = new Material(sharedMaterial);
			mutableMaterialLookup[key] = value;
			if (value.HasProperty("_MainTex"))
			{
				Texture mainTexture = value.mainTexture;
				List<Material> value2;
				if (!texToMatLookup.TryGetValue(mainTexture, out value2))
				{
					value2 = new List<Material>();
					texToMatLookup[mainTexture] = value2;
				}
				value2.Add(value);
			}
		}
		return value;
	}
}
