using System.Collections.Generic;
using UnityEngine;

public class TouchableManager : Dispatcher
{
	public class TouchableInfo
	{
		public ITouchable mTouchable;

		public float nextUpdateTime;

		public bool canBeTouched;

		public bool couldBeTouched;

		public bool shouldBeTouched;

		public bool highPriority;

		public float priorityBoost;

		public MonoBehaviour mBehavior;

		public TouchableUI.ExtraInfo mUIInfo = new TouchableUI.ExtraInfo();
	}

	public const float updatePeriodInSeconds = 0.25f;

	private static TouchableManager inst;

	private List<TouchableInfo> mTouchables = new List<TouchableInfo>();

	private List<ITouchable> mTempList = new List<ITouchable>();

	public static TouchableManager Inst
	{
		get
		{
			return inst;
		}
	}

	public List<TouchableInfo> Touchables
	{
		get
		{
			return mTouchables;
		}
	}

	public void NotifyDirty(ITouchable touchable, bool andImmediatelyUpdate = false)
	{
		for (int i = 0; i < mTouchables.Count; i++)
		{
			TouchableInfo touchableInfo = mTouchables[i];
			if (touchableInfo.mTouchable == touchable || touchable == null)
			{
				touchableInfo.nextUpdateTime = Time.time - Random.Range(0f, 0.25f);
			}
		}
		if (andImmediatelyUpdate)
		{
			Update();
		}
	}

	public void RegisterTouchable(ITouchable touchable)
	{
		if (!IsTouchableRegistered(touchable))
		{
			TouchableInfo touchableInfo = new TouchableInfo();
			touchableInfo.mTouchable = touchable;
			touchableInfo.nextUpdateTime = Time.time + Random.Range(0f, 0.25f);
			touchableInfo.mBehavior = touchable.GetMonoBehavior();
			if ((bool)TouchableUI.Inst)
			{
				TouchableUI.Inst.PrepareUIInfo(touchableInfo);
			}
			mTouchables.Add(touchableInfo);
		}
	}

	public void UnregisterTouchable(ITouchable touchable)
	{
		for (int i = 0; i < mTouchables.Count; i++)
		{
			TouchableInfo touchableInfo = mTouchables[i];
			if (touchableInfo.mTouchable == touchable)
			{
				TouchableUI.ExtraInfo mUIInfo = touchableInfo.mUIInfo;
				if (mUIInfo != null && (bool)mUIInfo.mAnim)
				{
					mUIInfo.mAnim.speed = 0f;
					mUIInfo.mAnim.EnableRendering(false);
					mUIInfo.mAnim.gameObject.SetActive(false);
				}
			}
		}
		mTouchables.RemoveAll((TouchableInfo touchInfo) => touchInfo.mTouchable == touchable);
	}

	public bool IsTouchableRegistered(ITouchable touchable)
	{
		for (int i = 0; i < mTouchables.Count; i++)
		{
			TouchableInfo touchableInfo = mTouchables[i];
			if (touchableInfo.mTouchable == touchable)
			{
				return true;
			}
		}
		return false;
	}

	private void Start()
	{
		int count = mTempList.Count;
		for (int i = 0; i < count; i++)
		{
			RegisterTouchable(mTempList[i]);
		}
		mTempList.Clear();
		mTempList = null;
		if (inst == null)
		{
			inst = this;
		}
	}

	private void Update()
	{
		float time = Time.time;
		for (int i = 0; i < mTouchables.Count; i++)
		{
			TouchableInfo touchableInfo = mTouchables[i];
			if (time >= touchableInfo.nextUpdateTime)
			{
				touchableInfo.nextUpdateTime += 0.25f * (1f + Mathf.Floor((time - touchableInfo.nextUpdateTime) / 0.25f));
				if ((bool)touchableInfo.mBehavior && touchableInfo.mBehavior.enabled)
				{
					touchableInfo.mTouchable.GetTouchableInfo(out touchableInfo.canBeTouched, out touchableInfo.couldBeTouched, out touchableInfo.shouldBeTouched, out touchableInfo.highPriority, out touchableInfo.priorityBoost);
					continue;
				}
				touchableInfo.canBeTouched = false;
				touchableInfo.couldBeTouched = false;
				touchableInfo.shouldBeTouched = false;
				touchableInfo.highPriority = false;
				touchableInfo.priorityBoost = 0f;
			}
		}
	}

	protected override void Awake()
	{
		if ((bool)inst)
		{
			Object.Destroy(base.gameObject);
		}
		base.Awake();
		foreach (ITouchable item in InterfaceHelper.ScanAllFor<ITouchable>())
		{
			mTempList.Add(item);
		}
	}

	private void OnDestroy()
	{
		if (inst == this)
		{
			inst = null;
		}
	}
}
