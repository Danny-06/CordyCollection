using UnityEngine;

public class BundleResource : Resource
{
	public AssetBundle assetBundle;

	public ThreadPriority priority = ThreadPriority.Normal;

	public BundleResource(string path)
		: base(path)
	{
	}

	protected override object DoCreateLoader()
	{
		WWW wWW = null;
		if (!PortCompat.HasAndroidBridge)
		{
			return new WWW(id);
		}
		byte[] binary = AndroidFile.LoadAsset(id);
		return AssetBundle.LoadFromMemoryAsync(binary);
	}

	protected override void DoLoad(object loader)
	{
		AssetBundleCreateRequest assetBundleCreateRequest = loader as AssetBundleCreateRequest;
		if (assetBundleCreateRequest != null)
		{
			if (assetBundleCreateRequest.isDone)
			{
				assetBundle = assetBundleCreateRequest.assetBundle;
			}
			else
			{
				Debug.Log("not ready");
			}
			return;
		}
		WWW wWW = (WWW)loader;
		if (wWW.error != null)
		{
			error = wWW.error;
		}
		else
		{
			assetBundle = wWW.assetBundle;
		}
	}

	protected override void DoUnload()
	{
		if (assetBundle != null)
		{
			assetBundle.Unload(true);
			assetBundle = null;
		}
	}
}
