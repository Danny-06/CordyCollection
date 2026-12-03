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
		if (mUIInfo.mAnim != null)
		{
			return;
		}
		GameObject gameObject = new GameObject();
		gameObject.name = "Locator";
		Transform transform = gameObject.transform;
		mUIInfo.mAnim = Object.Instantiate(touchableAnim, Vector3.zero, Quaternion.identity) as Anim;
		mUIInfo.mAnim.transform.parent = base.transform;
		foreach (Transform item in mUIInfo.mAnim.transform)
		{
			item.parent = transform;
		}
		transform.parent = mUIInfo.mAnim.transform;
		mUIInfo.mAnim.speed = 0f;
		mUIInfo.mAnim.EnableRendering(false);
		mUIInfo.mLocator = transform;
	}

	private IEnumerator Start()
	{
		inst = this;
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
				if (mUIInfo.mAnim != null && !mUIInfo.mAnim.IsRenderingEnabled())
				{
					mUIInfo.mAnim.PlayTrack(0, 1f, LoopType.Loop);
					mUIInfo.mAnim.EnableRendering(true);
					Vector3 localPosition = base.transform.InverseTransformPoint(Vector3.zero);
					mUIInfo.mAnim.transform.localPosition = localPosition;
				}
				Vector3 worldPosition = touchableInfo.mTouchable.GetWorldPosition();
				Vector3 localPosition2 = Camera.main.WorldToViewportPoint(worldPosition);
				localPosition2.x *= 1280f;
				localPosition2.y = (localPosition2.y - 1f) * 752f;
				localPosition2.z = 0f;
				if (mUIInfo.mLocator != null)
				{
					mUIInfo.mLocator.localPosition = localPosition2;
				}
			}
			else if (mUIInfo != null && mUIInfo.mAnim != null && mUIInfo.mAnim.IsRenderingEnabled())
			{
				mUIInfo.mAnim.speed = 0f;
				mUIInfo.mAnim.EnableRendering(false);
			}
		}
	}
}
