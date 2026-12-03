using System;
using UnityEngine;

[Serializable]
public class MaterialChangeList : ReloadableMonoBehaviour
{
	[Serializable]
	public class MatChangeParam
	{
		public float height;

		public Material newMaterial;
	}

	[Serializable]
	public class SourceMatChangeParam
	{
		public Material sourceMaterial;

		public MatChangeParam[] newMatChangeParam;
	}

	public SourceMatChangeParam[] param;

	public static MaterialChangeList Inst;

	private void Awake()
	{
		if (Inst == null)
		{
			Inst = this;
		}
	}

	private void OnDestroy()
	{
		if (Inst == this)
		{
			Inst = null;
		}
	}
}
