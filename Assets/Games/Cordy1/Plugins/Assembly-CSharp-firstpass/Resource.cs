using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Resource
{
	public string id;

	public string error;

	private Coroutine mPendingLoad;

	private int mReferenceCount;

	private List<Resource> mDependencies;

	private List<Resource> mDependents;

	private List<Resource> mRetained;

	private bool mIsLoaded;

	public bool IsUnloaded
	{
		get
		{
			return error == null && mPendingLoad == null && !mIsLoaded;
		}
	}

	public bool IsPending
	{
		get
		{
			return mPendingLoad != null;
		}
	}

	public bool IsLoaded
	{
		get
		{
			return mIsLoaded;
		}
	}

	public bool IsFailed
	{
		get
		{
			return error != null;
		}
	}

	public Coroutine PendingLoad
	{
		get
		{
			return mPendingLoad;
		}
	}

	public Resource(string id)
	{
		this.id = id;
		mReferenceCount = 0;
	}

	public override string ToString()
	{
		if (mDependencies == null)
		{
			return id;
		}
		return id + " (#deps: " + mDependencies.Count + ")";
	}

	public void AddDependency(Resource r)
	{
		if (mDependencies == null)
		{
			mDependencies = new List<Resource>();
		}
		if (r.mDependents == null)
		{
			r.mDependents = new List<Resource>();
		}
		if (!mDependencies.Contains(r))
		{
			mDependencies.Add(r);
			r.mDependents.Add(this);
		}
	}

	public void Retain()
	{
		if (error == null)
		{
			mReferenceCount++;
			if (mReferenceCount == 1)
			{
				mPendingLoad = ResourceMgr.Inst.StartCoroutine(Load());
			}
		}
	}

	public void Release()
	{
		mReferenceCount--;
		if (mReferenceCount < 0)
		{
			mReferenceCount = 0;
		}
		else if (mReferenceCount == 0)
		{
			Cancel();
			Unload();
		}
	}

	protected virtual object DoCreateLoader()
	{
		return null;
	}

	protected virtual void DoLoad(object loader)
	{
	}

	protected virtual void DoUnload()
	{
	}

	private IEnumerator Load()
	{
		if (mDependencies != null)
		{
			foreach (Resource r in mDependencies)
			{
				if (r.IsFailed)
				{
					Fail(r.error);
					yield break;
				}
			}
			mRetained = new List<Resource>(mDependencies.Count);
			foreach (Resource r2 in mDependencies)
			{
				r2.Retain();
				mRetained.Add(r2);
				while (r2.IsPending)
				{
					yield return null;
				}
				if (r2.IsFailed)
				{
					Fail(r2.error);
					yield break;
				}
			}
		}
		object loader = DoCreateLoader();
		yield return loader;
		DoLoad(loader);
		mPendingLoad = null;
		if (error == null)
		{
			mIsLoaded = true;
			yield break;
		}
		mIsLoaded = false;
		Fail(error);
	}

	private void Cancel()
	{
		if (IsPending)
		{
			ReleaseDependencies();
			mPendingLoad = null;
		}
	}

	private void Unload()
	{
		if (IsLoaded)
		{
			DoUnload();
			ReleaseDependencies();
			mIsLoaded = false;
		}
	}

	private void Fail(string msg)
	{
		Cancel();
		error = msg;
	}

	private void ReleaseDependencies()
	{
		if (mRetained == null)
		{
			return;
		}
		foreach (Resource item in mRetained)
		{
			item.Release();
		}
		mRetained = null;
	}
}
