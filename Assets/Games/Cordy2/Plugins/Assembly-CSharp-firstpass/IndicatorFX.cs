using System;
using System.Collections;
using UnityEngine;

public class IndicatorFX : ReloadableMonoBehaviour
{
	public enum State
	{
		Gone = 0,
		Moving = 1,
		Idle = 2
	}

	private Anim mAnim;

	private Transform mMover;

	public Delegates.Action<IndicatorTarget> onMove;

	private State mState;

	private Vector3 mMoverTarget;

	private Vector3 mMoverCurrent;

	private int curTrack;

	[NonSerialized]
	public float preTrackingDelay;

	private CoroutineHandle appearSequence;

	private CoroutineHandle disappearSequence;

	private CoroutineHandle movingSequence;

	private bool mAllowLoop = true;

	internal bool hideRequested;

	private CoroutineHandle mActiveMenuSequence;

	private IndicatorTarget mRequestedNextTargetInfo;

	private IndicatorTarget activeInfo;

	private bool cancelIndicate;

	private int mTempDisableCount;

	private bool mWasVisible;

	public State state
	{
		get
		{
			return mState;
		}
	}

	public static IndicatorFX Create(Transform parent, Anim prefab, int trackIndex)
	{
		Anim anim = SceneHelper.Duplicate(prefab);
		Transform transform = anim.transform;
		transform.parent = parent;
		transform.localPosition = Vector3.zero;
		transform.localRotation = Quaternion.identity;
		transform.localScale = Vector3.one;
		GameObject gameObject = new GameObject("mover");
		Transform transform2 = gameObject.transform;
		foreach (Transform item in transform)
		{
			item.parent = transform2;
		}
		transform2.parent = transform;
		transform2.localPosition = Vector3.zero;
		transform2.localRotation = Quaternion.identity;
		transform2.localScale = Vector3.one;
		IndicatorFX indicatorFX = anim.gameObject.AddComponent<IndicatorFX>();
		indicatorFX.Initialize(transform2, anim, trackIndex);
		return indicatorFX;
	}

	public void Initialize(Transform mover, Anim anim, int trackIndex)
	{
		mMover = mover;
		mAnim = anim;
		mState = State.Gone;
		anim.EnableRendering(false);
		mMoverCurrent = mMover.localPosition;
		curTrack = trackIndex;
	}

	public void MoveTo(IndicatorTarget target)
	{
		if (IsIndicatable(target))
		{
			Vector3 pos = target.GetPos();
			pos.z = 0f;
			MoveTo(pos);
		}
		else
		{
			Hide();
		}
	}

	public void MoveTo(Vector3 position)
	{
		mMoverTarget = position;
		if (mState == State.Gone)
		{
			mMoverCurrent = mMoverTarget;
		}
		else if ((mMoverCurrent - mMoverTarget).sqrMagnitude < 0.1f)
		{
			return;
		}
		ChangeState(State.Moving);
	}

	public void Hide()
	{
		ChangeState(State.Gone);
	}

	public void Show()
	{
		ChangeState(State.Idle);
	}

	public void InstantForceHide()
	{
		mState = State.Gone;
		cancelIndicate = true;
		if (UpdateMgr.Inst != null)
		{
			if (disappearSequence != null)
			{
				UpdateMgr.Inst.StopSequence(disappearSequence);
				disappearSequence = null;
			}
			if (appearSequence != null)
			{
				UpdateMgr.Inst.StopSequence(appearSequence);
				appearSequence = null;
			}
			if (movingSequence != null)
			{
				UpdateMgr.Inst.StopSequence(movingSequence);
				movingSequence = null;
			}
		}
		if ((bool)mAnim)
		{
			mAnim.SetTrackIndex(-1);
			mAnim.EnableRendering(false);
		}
	}

	public void SetAllowLoop(bool allow)
	{
		mAllowLoop = allow;
	}

	public void TrackIndicator(IndicatorTarget target, float duration = float.PositiveInfinity, float holdTime = 0f)
	{
		UnTrackIndicator();
		if (!NewDialog.IsShowing)
		{
			UpdateMgr.Inst.StartSequence(ref mActiveMenuSequence, null, DoIndicate(target, duration, holdTime), SequenceType.RealTime);
		}
	}

	public void UnTrackIndicator(IndicatorTarget clicked = null)
	{
		cancelIndicate = true;
		Hide();
	}

	public void SetTarget(IndicatorTarget next)
	{
		mRequestedNextTargetInfo = next;
	}

	public IndicatorTarget GetCurrentActiveButton()
	{
		return activeInfo;
	}

	private IEnumerator DoIndicate(IndicatorTarget target, float duration, float holdTime)
	{
		bool shown = true;
		activeInfo = target;
		cancelIndicate = false;
		float prevAnimTime = mAnim.time;
		float holdTimeRemaining = holdTime;
		for (float f = 0f; f < preTrackingDelay; f += RealTime.DeltaTime)
		{
			if (cancelIndicate)
			{
				break;
			}
			yield return null;
		}
		preTrackingDelay = 0f;
		for (float f2 = 0f; f2 < duration; f2 += RealTime.DeltaTime)
		{
			if (cancelIndicate)
			{
				break;
			}
			if (mRequestedNextTargetInfo != null)
			{
				activeInfo = mRequestedNextTargetInfo;
				mRequestedNextTargetInfo = null;
			}
			bool showNow = !hideRequested;
			if (showNow != shown)
			{
				if (showNow)
				{
					Show();
				}
				else
				{
					Hide();
				}
				shown = showNow;
			}
			if (holdTimeRemaining > 0f)
			{
				float animTime = mAnim.time;
				holdTimeRemaining -= RealTime.DeltaTime;
				if (holdTimeRemaining <= 0f)
				{
					holdTimeRemaining = holdTime;
					mAnim.speed = 1f;
				}
				else
				{
					if (prevAnimTime < 11f / 30f && animTime >= 11f / 30f)
					{
						mAnim.speed = 0f;
					}
					if (mAnim.speed == 0f)
					{
						duration += RealTime.DeltaTime;
					}
				}
				prevAnimTime = animTime;
			}
			if (showNow)
			{
				MoveTo(activeInfo);
			}
			yield return null;
		}
		if (shown)
		{
			Hide();
		}
	}

	private bool IsIndicatable(IndicatorTarget info)
	{
		return info != null && info.HasTarget();
	}

	private void ChangeState(State to)
	{
		State state = mState;
		if (state == to)
		{
			return;
		}
		mState = to;
		if (state == State.Gone)
		{
			if (disappearSequence != null)
			{
				UpdateMgr.Inst.StopSequence(disappearSequence);
				disappearSequence = null;
			}
			if (appearSequence == null || appearSequence.IsDone)
			{
				appearSequence = UpdateMgr.Inst.StartSequence(null, DoAppear(), SequenceType.RealTime, true);
			}
		}
		if (to == State.Gone)
		{
			if (appearSequence != null)
			{
				UpdateMgr.Inst.StopSequence(appearSequence);
				appearSequence = null;
			}
			if (disappearSequence == null || disappearSequence.IsDone)
			{
				disappearSequence = UpdateMgr.Inst.StartSequence(null, DoDisappear(), SequenceType.RealTime, true);
			}
		}
		if (to == State.Moving && (movingSequence == null || movingSequence.IsDone))
		{
			movingSequence = UpdateMgr.Inst.StartSequence(null, DoMoving(), SequenceType.RealTime, true);
		}
	}

	public void Refresh()
	{
		if (mState == State.Idle && activeInfo != null)
		{
			ChangeState(State.Moving);
		}
	}

	private IEnumerator DoMoving()
	{
		do
		{
			mMoverCurrent = Ease.Towards(dt: RealTime.DeltaTime, curr: mMoverCurrent, target: mMoverTarget, rate: 0.99999f);
			mMover.localPosition = mMoverCurrent;
			yield return null;
			MoveTo(activeInfo);
		}
		while (!((mMoverCurrent - mMoverTarget).sqrMagnitude < 0.1f));
		if (mState == State.Moving)
		{
			ChangeState(State.Idle);
		}
	}

	private IEnumerator DoAppear()
	{
		mAnim.EnableRendering(true);
		if (activeInfo == null || activeInfo.textId == null || activeInfo.textId.Length == 0)
		{
			AnimLayer[] layers = mAnim.Layers;
			foreach (AnimLayer layer in layers)
			{
				TextField[] texts = layer.Texts;
				foreach (TextField textField in texts)
				{
					textField.EnableRendering(false);
				}
			}
		}
		else
		{
			AnimLayer[] layers2 = mAnim.Layers;
			foreach (AnimLayer layer2 in layers2)
			{
				TextField[] texts2 = layer2.Texts;
				foreach (TextField textField2 in texts2)
				{
					textField2.EnableRendering(true);
					textField2.DrawNonLocalizedText(activeInfo.textId);
				}
			}
		}
		mAnim.PlayTrack(curTrack, 1f, LoopType.Clamp);
		while (!mAnim.AtEnd)
		{
			yield return null;
		}
		if (mAllowLoop)
		{
			mAnim.PlayTrack(curTrack, 1f, LoopType.Loop);
		}
	}

	private IEnumerator DoDisappear()
	{
		float time = mAnim.time;
		if (time < mAnim.length - 1E-30f && time > 1E-30f)
		{
			mAnim.PlayTrack(curTrack, 4f, LoopType.Clamp);
			mAnim.time = time;
			while (!mAnim.AtEnd)
			{
				yield return null;
			}
		}
		mAnim.EnableRendering(false);
		if (movingSequence != null)
		{
			UpdateMgr.Inst.StopSequence(movingSequence);
			movingSequence = null;
		}
	}

	public void TempEnableRendering(bool enable)
	{
		if (!enable)
		{
			mTempDisableCount++;
			if (mTempDisableCount == 1)
			{
				mWasVisible = mAnim.IsRenderingEnabled();
				mAnim.EnableRendering(false);
			}
		}
		else
		{
			mTempDisableCount--;
			if (mTempDisableCount == 0 && !mAnim.IsRenderingEnabled())
			{
				mAnim.EnableRendering(mWasVisible);
			}
		}
	}
}
