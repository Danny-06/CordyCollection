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
		// Port: load from Assets/Resources/Bootstrap instead of Bootstrap.assetBundle.
		ResourceRequest request = GameResources.LoadAsync(PortCompat.BundledFolder + id, typeof(T));
		if (request == null)
		{
			return null;
		}
		request.priority = mPriority;
		return request;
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
		ResourceRequest request = (ResourceRequest)loader;
		if (request.asset == null)
		{
			error = "Asset not found in AssetBundle";
		}
		else
		{
			mAsset = (T)request.asset;
		}
	}

	protected override void DoUnload()
	{
		if (!mIsInternal && mAsset != null)
		{
			// Port: the original destroyed its copy from the bundle. An asset from Resources is shared
			// and must not be destroyed, so it is only let go of.
			mAsset = (T)null;
		}
	}
}
