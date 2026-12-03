using System.Collections.Generic;
using UnityEngine;

public class Sensor : MonoBehaviour
{
	public bool collectContents;

	private Collider mCollider;

	private List<Collider> mContents;

	private int mTriggerCount;

	private int mColliderCount;

	private Transform mRoot;

	public Collider Collider
	{
		get
		{
			return mCollider;
		}
	}

	public int TriggerCount
	{
		get
		{
			return mTriggerCount;
		}
	}

	public int ColliderCount
	{
		get
		{
			return mColliderCount;
		}
	}

	public int ContentCount
	{
		get
		{
			return mTriggerCount + mColliderCount;
		}
	}

	public List<Collider> Contents
	{
		get
		{
			return mContents;
		}
	}

	public event Delegates.Action<Collider> onEnter;

	public event Delegates.Action<Collider> onExit;

	public void Reset()
	{
		mTriggerCount = 0;
		mColliderCount = 0;
	}

	private void Awake()
	{
		mCollider = base.GetComponent<Collider>();
		if (collectContents)
		{
			mContents = new List<Collider>();
		}
	}

	private void OnTriggerEnter(Collider c0)
	{
		if (collectContents)
		{
			mContents.Add(c0);
		}
		if (c0.isTrigger)
		{
			mTriggerCount++;
		}
		else
		{
			mColliderCount++;
		}
		if (onEnter != null)
		{
			onEnter(c0);
		}
	}

	private void OnTriggerExit(Collider c0)
	{
		if (collectContents)
		{
			mContents.Remove(c0);
		}
		if (c0.isTrigger)
		{
			mTriggerCount--;
			if (mTriggerCount < 0)
			{
				mTriggerCount = 0;
			}
		}
		else
		{
			mColliderCount--;
			if (mColliderCount < 0)
			{
				mColliderCount = 0;
			}
		}
		if (onExit != null)
		{
			onExit(c0);
		}
	}
}
