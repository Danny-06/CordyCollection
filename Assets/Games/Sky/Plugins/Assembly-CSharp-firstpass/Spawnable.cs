using System;
using UnityEngine;

public class Spawnable : MonoBehaviour
{
	[NonSerialized]
	public Delegates.ActionWithReturn<bool> onBeforeSleep;

	[NonSerialized]
	public Delegates.Action onAfterSleep;

	[NonSerialized]
	public Delegates.Action<bool> onBeforeWake;

	[NonSerialized]
	public Delegates.Action<bool> onAfterWake;

	[NonSerialized]
	public Transform Root;

	private ManualRender mManual;

	public bool useManualRender;

	public bool usePooling;

	[NonSerialized]
	internal PlacementStream stream;

	[NonSerialized]
	internal object streamToken;

	public Color trackerColor = new Color(1f, 1f, 0.5f);

	public bool forceRespawn;

	public float extraDespawnDistance;

	public float extraSpawnDistance;

	[NonSerialized]
	internal Spawnable next;

	[NonSerialized]
	internal bool sleeping = true;

	[NonSerialized]
	internal int sleepCount;

	[NonSerialized]
	private GameObject[] mJoints;

	public bool IsAlive
	{
		get
		{
			return !sleeping;
		}
	}

	protected virtual void OnSleep()
	{
	}

	protected virtual void OnWake(bool firstTime)
	{
	}

	private void Awake()
	{
		Root = base.transform;
	}

	private void Awake2()
	{
		Transform[] componentsInChildren = GetComponentsInChildren<Transform>();
		mJoints = new GameObject[componentsInChildren.Length];
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			mJoints[i] = componentsInChildren[i].gameObject;
		}
		mManual = new ManualRender();
	}

	private void Start()
	{
		if (sleeping)
		{
			if (onBeforeWake != null)
			{
				onBeforeWake(true);
			}
			if (onAfterWake != null)
			{
				onAfterWake(true);
			}
		}
	}

	public void DisablePlacementStreamDespawn()
	{
		if (streamToken != null)
		{
			stream.OnManuallyUnspawned(streamToken);
			streamToken = null;
		}
	}

	internal void Create()
	{
		Awake2();
		if (onBeforeWake != null)
		{
			onBeforeWake(true);
		}
		sleeping = false;
		CreateOrWake(true);
		if (!forceRespawn)
		{
			return;
		}
		for (int i = 0; i < mJoints.Length; i++)
		{
			if (mJoints[i] != null)
			{
				mJoints[i].active = false;
			}
		}
		for (int j = 0; j < mJoints.Length; j++)
		{
			if (mJoints[j] != null)
			{
				mJoints[j].active = true;
			}
		}
	}

	internal bool PreSleep()
	{
		if (onBeforeSleep != null)
		{
			return onBeforeSleep();
		}
		return true;
	}

	internal void Sleep()
	{
		sleeping = true;
		sleepCount++;
		OnSleep();
		if (usePooling)
		{
			for (int i = 0; i < mJoints.Length; i++)
			{
				if (mJoints[i] != null)
				{
					mJoints[i].active = false;
				}
			}
			if (onAfterSleep != null)
			{
				onAfterSleep();
			}
		}
		if (useManualRender)
		{
			mManual.Stop();
		}
		if (!usePooling)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	internal void WakeUp()
	{
		if (onBeforeWake != null)
		{
			onBeforeWake(false);
		}
		for (int i = 0; i < mJoints.Length; i++)
		{
			if (mJoints[i] != null)
			{
				mJoints[i].active = true;
			}
		}
		sleeping = false;
		CreateOrWake(false);
	}

	internal void CreateOrWake(bool isCreate)
	{
		OnWake(isCreate);
		if (onAfterWake != null)
		{
			onAfterWake(isCreate);
		}
		if (useManualRender)
		{
			mManual.Start(Root);
		}
	}

	internal void OnPreAllocated()
	{
		sleeping = true;
		sleepCount = -1;
		for (int i = 0; i < mJoints.Length; i++)
		{
			mJoints[i].active = false;
		}
	}

	public static Spawnable RegisterCallbacks(MonoBehaviour caller, Delegates.Action<bool> beforeWake, Delegates.Action<bool> afterWake = null, Delegates.ActionWithReturn<bool> beforeSleep = null, Delegates.Action afterSleep = null)
	{
		Spawnable spawnable = SceneHelper.SearchUpwardsForHighest<Spawnable>(caller.transform);
		if (spawnable != null)
		{
			if (beforeWake != null)
			{
				spawnable.onBeforeWake = (Delegates.Action<bool>)Delegate.Combine(spawnable.onBeforeWake, beforeWake);
			}
			if (afterWake != null)
			{
				spawnable.onAfterWake = (Delegates.Action<bool>)Delegate.Combine(spawnable.onAfterWake, afterWake);
			}
			if (beforeSleep != null)
			{
				spawnable.onBeforeSleep = (Delegates.ActionWithReturn<bool>)Delegate.Combine(spawnable.onBeforeSleep, beforeSleep);
			}
			if (afterSleep != null)
			{
				spawnable.onAfterSleep = (Delegates.Action)Delegate.Combine(spawnable.onAfterSleep, afterSleep);
			}
		}
		else
		{
			if (beforeWake != null)
			{
				beforeWake(true);
			}
			if (afterWake != null)
			{
				afterWake(true);
			}
		}
		return spawnable;
	}
}
