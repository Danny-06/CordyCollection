using UnityEngine;

public class AssetResource<T> : Resource where T : Object
{
	private T mAsset;

	private bool mIsInternal;

	private int mPriority;

	private BundleResource bundleResource;

	public T Asset
	{
		get
		{
			return mAsset;
		}
	}

	public AssetResource(string id, T asset)
		: base(id)
	{
		mAsset = asset;
		mIsInternal = true;
	}

	public AssetResource(string id, BundleResource bundleResource)
		: base(id)
	{
		mPriority = 0;
		this.bundleResource = bundleResource;
		AddDependency(bundleResource);
	}

	public void SetPriority(int p)
	{
		mPriority = p;
	}

	protected override object DoCreateLoader()
	{
		if (mIsInternal)
		{
			return null;
		}
		if (bundleResource == null || bundleResource.assetBundle == null || !bundleResource.assetBundle.Contains(id))
		{
			return null;
		}
		AssetBundleRequest assetBundleRequest = bundleResource.assetBundle.LoadAssetAsync(id, typeof(T));
		if (assetBundleRequest == null)
		{
			return null;
		}
		assetBundleRequest.priority = mPriority;
		return assetBundleRequest;
	}

	protected override void DoLoad(object loader)
	{
		if (mIsInternal)
		{
			return;
		}
		if (loader == null)
		{
			error = "Asset not found in AssetBundle";
			return;
		}
		AssetBundleRequest assetBundleRequest = (AssetBundleRequest)loader;
		if (assetBundleRequest.asset == null)
		{
			error = "Asset not found in AssetBundle";
		}
		else
		{
			mAsset = (T)assetBundleRequest.asset;
		}
	}

	protected override void DoUnload()
	{
		if (!mIsInternal && mAsset != null)
		{
			Object.Destroy(mAsset);
			mAsset = (T)null;
		}
	}
}
