using System;
using System.Collections.Generic;
using UnityEngine;

public class IconChart : ReloadableMonoBehaviour
{
	[Serializable]
	public class IconInfoPartial
	{
		public Texture2D texture;

		public Texture2D textureOnGoogleTV;

		public Mesh mesh;

		public Material material;

		public Vector3 offset;

		public Vector3 rotation;

		public Vector3 scale = Vector3.one;

		public IconInfoPartial[] childIcons;

		public ControlUI.ButtonName controlUIButton;

		public Texture2D Texture
		{
			get
			{
				return (!textureOnGoogleTV || !DeviceInfo.IsTV) ? texture : textureOnGoogleTV;
			}
		}
	}

	[Serializable]
	public class IconInfo : IconInfoPartial
	{
		public int spaceWidth = 4;

		public string nameOverride;
	}

	public IconInfo[] icons;

	private static IconChart sInst;

	private Dictionary<string, IconInfo> mDict = new Dictionary<string, IconInfo>();

	public static IconChart Inst
	{
		get
		{
			if (!sInst)
			{
				new GameObject("IconChart(Clone)").AddComponent<IconChart>();
				sInst.icons = new IconInfo[0];
				sInst.Awake();
			}
			return sInst;
		}
	}

	private void Awake()
	{
		if (icons == null)
		{
			icons = new IconInfo[0];
		}
		for (int i = 0; i < icons.Length; i++)
		{
			string nameOverride = icons[i].nameOverride;
			if (nameOverride.Length == 0 && (bool)icons[i].texture)
			{
				nameOverride = icons[i].texture.name;
			}
			mDict[nameOverride] = icons[i];
		}
		if (sInst == null)
		{
			sInst = this;
			return;
		}
		Debug.LogError("There are multiple IconCharts");
		base.gameObject.SetActive(false);
	}

	private void OnDestroy()
	{
		if (sInst == this)
		{
			sInst = null;
		}
	}

	public IconInfo Lookup(string name)
	{
		IconInfo value;
		mDict.TryGetValue(name, out value);
		return value;
	}

	public ICollection<string> GetNames()
	{
		return mDict.Keys;
	}
}
