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
		// Port: the bundle's assets are in Assets/Resources/Bootstrap and are loaded one by one by
		// AssetResource, so there is no bundle file to open any more.
		return null;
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
		if (loader == null)
		{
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
