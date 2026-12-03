using UnityEngine;

public class LazyAsset : ReloadableMonoBehaviour
{
	private Object asset;

	private bool failed;

	public string resourcePath;

	public string path;

	public T GetAsset<T>(bool ignoreCache = false) where T : Object
	{
		if ((asset == null && !failed) || ignoreCache)
		{
			asset = GameResources.Load(resourcePath);
			failed = asset == null;
		}
		T val = asset as T;
		if (val == null && asset != null)
		{
			if (asset is GameObject)
			{
				val = ((GameObject)asset).GetComponent(typeof(T)) as T;
			}
			else if (asset is Component)
			{
				val = ((Component)asset).GetComponent(typeof(T)) as T;
			}
		}
		return val;
	}
}
