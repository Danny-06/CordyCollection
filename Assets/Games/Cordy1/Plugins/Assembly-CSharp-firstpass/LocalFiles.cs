using System.Collections.Generic;
using UnityEngine;

public class LocalFiles : MonoBehaviour
{
	public LocalFile[] files;

	public MaterialFile[] materials;

	private static LocalFiles sInst;

	private Dictionary<string, LocalFile> mDict = new Dictionary<string, LocalFile>();

	private Dictionary<string, MaterialFile> mMaterialDict = new Dictionary<string, MaterialFile>();

	public static LocalFiles Inst
	{
		get
		{
			if (!sInst)
			{
				new GameObject("NoLocalFiles").AddComponent<LocalFiles>();
			}
			return sInst;
		}
	}

	public LocalFile Get(string id)
	{
		LocalFile value = null;
		if (mDict.TryGetValue(id, out value))
		{
			return value;
		}
		Debug.Log("nulll " + id);
		return null;
	}

	public MaterialFile GetMaterial(string id)
	{
		MaterialFile value = null;
		if (mMaterialDict.TryGetValue(id, out value))
		{
			return value;
		}
		return null;
	}

	private void Awake()
	{
		sInst = this;
		for (int i = 0; i < files.Length; i++)
		{
			mDict[files[i].id] = files[i];
		}
		for (int j = 0; j < materials.Length; j++)
		{
			mMaterialDict[materials[j].material.name] = materials[j];
		}
		Object.DontDestroyOnLoad(this);
	}
}
