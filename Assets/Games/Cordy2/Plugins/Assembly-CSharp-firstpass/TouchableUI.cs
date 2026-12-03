using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TouchableUI : Dispatcher
{
	public class ExtraInfo
	{
		public Anim mAnim;

		public Transform mLocator;
	}

	public Anim touchableAnim;

	private CordyInput mCordyInput;

	private bool startDone;

	private static TouchableUI inst;

	public static TouchableUI Inst
	{
		get
		{
			return inst;
		}
	}

	public void PrepareUIInfo(TouchableManager.TouchableInfo touchInfo)
	{
		ExtraInfo mUIInfo = touchInfo.mUIInfo;
		if (!mUIInfo.mAnim)
		{
			mUIInfo.mAnim = Object.Instantiate(touchableAnim, Vector3.zero, Quaternion.identity) as Anim;
			mUIInfo.mAnim.transform.parent = base.transform;
			mUIInfo.mAnim.speed = 0f;
			mUIInfo.mAnim.EnableRendering(false);
			mUIInfo.mAnim.gameObject.SetActive(false);
			mUIInfo.mLocator = mUIInfo.mAnim.transform;
		}
	}

	private void Start()
	{
		UpdateMgr.Inst.StartSequence(null, DoStart(), SequenceType.RealTime, true);
	}

	private IEnumerator DoStart()
	{
		if (inst == null)
		{
			inst = this;
		}
		while (!TouchableManager.Inst)
		{
			yield return null;
		}
		foreach (TouchableManager.TouchableInfo touchInfo in TouchableManager.Inst.Touchables)
		{
			PrepareUIInfo(touchInfo);
		}
		while (!Cordy.Inst)
		{
			yield return null;
		}
		mCordyInput = Cordy.Inst.GetComponent<CordyInput>();
		while (!mCordyInput)
		{
			mCordyInput = Cordy.Inst.GetComponent<CordyInput>();
			yield return null;
		}
		startDone = true;
	}

	private void OnDestroy()
	{
		if (inst == this)
		{
			inst = null;
		}
	}

	private void Update()
	{
		if (!startDone)
		{
			return;
		}
		List<TouchableManager.TouchableInfo> touchables = TouchableManager.Inst.Touchables;
		for (int i = 0; i < touchables.Count; i++)
		{
			TouchableManager.TouchableInfo touchableInfo = touchables[i];
			ExtraInfo mUIInfo = touchableInfo.mUIInfo;
			if (touchableInfo.shouldBeTouched && (bool)mCordyInput && mCordyInput.enabled && mCordyInput.GetBestTouchTarget() == touchableInfo.mTouchable && mUIInfo != null)
			{
				if ((bool)mUIInfo.mAnim && !mUIInfo.mAnim.IsRenderingEnabled())
				{
					mUIInfo.mAnim.PlayTrack(0, 1f, LoopType.Loop);
					mUIInfo.mAnim.EnableRendering(true);
					mUIInfo.mAnim.gameObject.SetActive(true);
				}
				Vector3 worldPosition = touchableInfo.mTouchable.GetWorldPosition();
				if ((bool)mUIInfo.mLocator)
				{
					mUIInfo.mLocator.localPosition = worldPosition;
					mUIInfo.mLocator.forward = Camera.main.transform.forward;
				}
			}
			else if (mUIInfo != null && (bool)mUIInfo.mAnim && mUIInfo.mAnim.IsRenderingEnabled())
			{
				mUIInfo.mAnim.speed = 0f;
				mUIInfo.mAnim.EnableRendering(false);
				mUIInfo.mAnim.gameObject.SetActive(false);
			}
		}
	}
}
