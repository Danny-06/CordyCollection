using System.Collections;
using UnityEngine;

public class SelectionFX : ReloadableMonoBehaviour
{
	public enum State
	{
		Gone = 0,
		Moving = 1,
		Idle = 2
	}

	private const int kTrackAppear = 0;

	private const int kTrackPulse = 1;

	private const int kTrackLoop = 2;

	private const int kTrackVanish = 3;

	private Anim mAnim;

	private Transform mMover;

	public Delegates.Action<SelectableButtonInfo> onMove;

	private State mState;

	private Vector3 mMoverTarget;

	private Vector3 mScaleTarget;

	private Vector3 mMoverCurrent;

	private Vector3 mScaleCurrent;

	private Sprite mSpriteTarget;

	private Vector3 mSpriteTargetSizeAdjust;

	private SpriteBatch mSpriteTargetBatch;

	private Vector3 mCanvasTarget;

	private Vector3 mCanvasCurrent;

	private AnimLayer mCursor;

	private Sprite bracketdownright;

	private Sprite bracketdownleft;

	private Sprite bracketupright;

	private Sprite bracketupleft;

	private CoroutineHandle appearSequence;

	private CoroutineHandle disappearSequence;

	private CoroutineHandle movingSequence;

	private bool mAllowLoop = true;

	internal bool isForMenuNavigation;

	public bool DBG_IsSlideOpen = true;

	private CoroutineHandle mActiveMenuSequence;

	private SelectableButtonInfo[] curInfos;

	private SelectableButtonInfo mRequestedNextTargetInfo;

	private SelectableButtonInfo activeInfo;

	private int mTempDisableCount;

	private bool mWasVisible;

	public State state
	{
		get
		{
			return mState;
		}
	}

	public static SelectionFX Create(Transform parent, Anim prefab)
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
		SelectionFX selectionFX = anim.gameObject.AddComponent<SelectionFX>();
		selectionFX.Initialize(transform2, anim);
		return selectionFX;
	}

	public void Initialize(Transform mover, Anim anim)
	{
		mMover = mover;
		mAnim = anim;
		mState = State.Gone;
		anim.EnableRendering(false);
		mCursor = anim["cursor"];
		bracketdownright = mCursor.FindSprite("bracketdownright");
		bracketdownleft = mCursor.FindSprite("bracketdownleft");
		bracketupright = mCursor.FindSprite("bracketupright");
		bracketupleft = mCursor.FindSprite("bracketupleft");
		mScaleCurrent = Vector3.one;
		mMoverCurrent = mMover.localPosition;
	}

	public void MoveTo(Sprite sprite, Vector3 sizeAdjust)
	{
		if (sprite != null && sprite.visible)
		{
			Vector3 center = sprite.Center;
			Vector3 topRight = sprite.TopRight;
			Vector3 vector = ((!mAllowLoop) ? new Vector3(20f, 20f, 0f) : new Vector3(32f, 16f, 0f));
			MoveTo(center, topRight - center + vector + sizeAdjust);
			mSpriteTarget = sprite;
			mSpriteTargetSizeAdjust = sizeAdjust;
			if (mSpriteTargetBatch != sprite.Batch)
			{
				mSpriteTargetBatch = sprite.Batch;
				mCanvasTarget = new Vector3(mSpriteTargetBatch.canvasWidth, mSpriteTargetBatch.canvasHeight, 0f);
			}
			Color32 modColor = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
			if (sprite.IsTiny)
			{
				modColor = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 0);
			}
			bracketdownright.modColor = modColor;
			bracketdownleft.modColor = modColor;
			bracketupright.modColor = modColor;
			bracketupleft.modColor = modColor;
		}
		else
		{
			Hide();
		}
	}

	public void MoveTo(Vector3 position, Vector3 size)
	{
		mScaleTarget = size;
		mMoverTarget = position;
		mSpriteTarget = null;
		if (mState == State.Gone)
		{
			mMoverCurrent = mMoverTarget;
			mScaleCurrent = Vector3.zero;
			mCanvasCurrent = mCanvasTarget;
		}
		else if ((mMoverCurrent - mMoverTarget).sqrMagnitude < 0.1f && (mScaleCurrent - mScaleTarget).sqrMagnitude < 0.1f && (mCanvasCurrent - mCanvasTarget).sqrMagnitude < 0.1f)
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

	public Sprite GetCurrentTarget()
	{
		return mSpriteTarget;
	}

	public void SetAllowLoop(bool allow)
	{
		mAllowLoop = allow;
	}

	public void ActivateMenuSelection(SelectableButtonInfo[] info, SelectableButtonInfo initial = null)
	{
		DeactivateMenuSelection();
		if (info != null && info.Length != 0)
		{
			UpdateMgr.Inst.StartSequence(ref mActiveMenuSequence, null, DoMenuSelection(info, initial), SequenceType.RealTime, true);
		}
	}

	public void DeactivateMenuSelection(SelectableButtonInfo clicked = null)
	{
		if (clicked != null)
		{
			mRequestedNextTargetInfo = clicked;
		}
		if (mRequestedNextTargetInfo != null)
		{
			if (IsSlideOpen())
			{
				MoveTo(mRequestedNextTargetInfo.collisionSprite, mRequestedNextTargetInfo.sizeAdjust);
			}
			mRequestedNextTargetInfo = null;
		}
		UpdateMgr.Inst.StopSequence(mActiveMenuSequence);
		mActiveMenuSequence = null;
		Hide();
		curInfos = null;
	}

	public void ChangeMenuSelection(SelectableButtonInfo next)
	{
		mRequestedNextTargetInfo = next;
	}

	public SelectableButtonInfo[] GetCurrentMenuSelection()
	{
		return curInfos;
	}

	public SelectableButtonInfo GetCurrentActiveButton()
	{
		return activeInfo;
	}

	private bool IsSlideOpen()
	{
		if (ButtonMgr.Inst != null && ButtonMgr.Inst.ConfirmedHasNavigationKeyboard && !DeviceInfo.IsPlaystationPhone)
		{
			return true;
		}
		return DeviceInfo.IsSlideOpen;
	}

	private IEnumerator DoMenuSelection(SelectableButtonInfo[] infos, SelectableButtonInfo initial)
	{
		curInfos = infos;
		foreach (SelectableButtonInfo info in infos)
		{
			if (info != null && info.collisionSprite == null && info.layer != null)
			{
				info.collisionSprite = info.layer.GetFirstVisibleSprite();
			}
		}
		bool slideWasOpen = true;
		activeInfo = ((initial == null) ? infos[0] : initial);
		OnBeginSelected(activeInfo);
		ButtonMgr buttonMgrInst = ButtonMgr.Inst;
		float lastXPress = 0f;
		float lastYPress = 0f;
		float hPrev = ((!buttonMgrInst.disableRealInput) ? buttonMgrInst.xAxis : buttonMgrInst.xAxisRaw);
		float vPrev = ((!buttonMgrInst.disableRealInput) ? buttonMgrInst.yAxis : buttonMgrInst.yAxisRaw);
		while (true)
		{
			SelectableButtonInfo prev = activeInfo;
			float h = ((!buttonMgrInst.disableRealInput) ? buttonMgrInst.xAxis : buttonMgrInst.xAxisRaw);
			float v = ((!buttonMgrInst.disableRealInput) ? buttonMgrInst.yAxis : buttonMgrInst.yAxisRaw);
			float time = Time.time;
			bool leftPressed = h < -0.25f && hPrev >= -0.25f && (buttonMgrInst.leftButton.IsPressed || (lastYPress < time - 0.5f && lastXPress < time - 0.275f));
			bool rightPressed = h > 0.25f && hPrev <= 0.25f && (buttonMgrInst.rightButton.IsPressed || (lastYPress < time - 0.5f && lastXPress < time - 0.275f));
			bool upPressed = v > 0.25f && vPrev <= 0.25f && (buttonMgrInst.upButton.IsPressed || (lastXPress < time - 0.5f && lastYPress < time - 0.275f));
			bool downPressed = v < -0.25f && vPrev >= -0.25f && (buttonMgrInst.downButton.IsPressed || (lastXPress < time - 0.5f && lastYPress < time - 0.275f));
			if (leftPressed || rightPressed)
			{
				lastXPress = time;
			}
			else if (h < 0.25f && h > -0.25f)
			{
				lastXPress = 0f;
			}
			if (upPressed || downPressed)
			{
				lastYPress = time;
			}
			else if (v < 0.25f && v > -0.25f)
			{
				lastYPress = 0f;
			}
			hPrev = h;
			vPrev = v;
			if (leftPressed || rightPressed || upPressed || downPressed)
			{
				foreach (SelectableButtonInfo info2 in infos)
				{
					if (info2 != null && info2.collisionSprite == null && info2.layer != null)
					{
						info2.collisionSprite = info2.layer.GetFirstVisibleSprite(info2.excludeSprite);
					}
				}
				activeInfo = FindClosestInDirection(activeInfo, leftPressed, rightPressed, upPressed, downPressed);
				if (prev != activeInfo)
				{
					OnEndSelected(prev);
					OnBeginSelected(activeInfo);
					if (onMove != null && activeInfo.collisionSprite != null && activeInfo.collisionSprite.visible)
					{
						onMove(activeInfo);
					}
				}
			}
			if (mRequestedNextTargetInfo != null)
			{
				activeInfo = mRequestedNextTargetInfo;
				if (prev != activeInfo)
				{
					OnEndSelected(prev);
					OnBeginSelected(activeInfo);
				}
				mRequestedNextTargetInfo = null;
			}
			bool slideIsOpen = !isForMenuNavigation || IsSlideOpen();
			if (slideIsOpen != slideWasOpen)
			{
				if (slideIsOpen)
				{
					Show();
					OnBeginSelected(activeInfo);
				}
				else
				{
					Hide();
					OnEndSelected(activeInfo);
				}
				slideWasOpen = slideIsOpen;
			}
			if (slideIsOpen)
			{
				MoveTo(activeInfo.collisionSprite, activeInfo.sizeAdjust);
				if ((!buttonMgrInst.disableRealInput) ? buttonMgrInst.confirmButton.IsJustPressed : buttonMgrInst.confirmButton.IsPressedRaw)
				{
					mCursor.OverlayPlay(1);
					if (activeInfo.onClicked != null)
					{
						OnEndSelected(activeInfo);
						OnBeginSelected(activeInfo);
						activeInfo.onClicked();
					}
				}
			}
			yield return null;
		}
	}

	private void OnBeginSelected(SelectableButtonInfo info)
	{
		if (info != null)
		{
			info.selected = true;
			if (info.pressOverlay == null && info.layer != null && IsSlideOpen() && info.pressOverlayTrack >= 0)
			{
				info.pressOverlay = info.layer.OverlayPlay(info.pressOverlayTrack, true);
			}
		}
	}

	private void OnEndSelected(SelectableButtonInfo info)
	{
		if (info == null)
		{
			return;
		}
		info.selected = false;
		if (info.pressOverlay != null)
		{
			info.layer.RemoveOverlay(info.pressOverlay);
			info.pressOverlay = null;
			if ((info.releaseOverlay == null || info.releaseOverlay.done) && info.releaseOverlayTrack >= 0)
			{
				info.releaseOverlay = info.layer.OverlayRewindReverse(info.releaseOverlayTrack);
			}
		}
	}

	private bool IsSelectable(SelectableButtonInfo info)
	{
		return info != null && info.layer != null && info.layer.IsRenderingenabled() && info.collisionSprite != null && info.collisionSprite.visible && !info.collisionSprite.IsTiny;
	}

	private SelectableButtonInfo FindClosestInDirection(SelectableButtonInfo from, bool left, bool right, bool up, bool down)
	{
		if (from == null)
		{
			return null;
		}
		if (left && IsSelectable(from.left))
		{
			return from.left;
		}
		if (right && IsSelectable(from.right))
		{
			return from.right;
		}
		if (up && IsSelectable(from.up))
		{
			return from.up;
		}
		if (down && IsSelectable(from.down))
		{
			return from.down;
		}
		if (left && IsSelectable(from.left2))
		{
			return from.left2;
		}
		if (right && IsSelectable(from.right2))
		{
			return from.right2;
		}
		if (up && IsSelectable(from.up2))
		{
			return from.up2;
		}
		if (down && IsSelectable(from.down2))
		{
			return from.down2;
		}
		return from;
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
		if (mState == State.Idle && mSpriteTarget != null)
		{
			ChangeState(State.Moving);
		}
	}

	private IEnumerator DoMoving()
	{
		do
		{
			float deltaTime = RealTime.DeltaTime;
			mMoverCurrent = Ease.Towards(mMoverCurrent, mMoverTarget, 0.99999f, deltaTime);
			mMoverCurrent.z = 0f;
			mScaleCurrent = Ease.Towards(mScaleCurrent, mScaleTarget, 0.99999f, deltaTime);
			mCanvasCurrent = Ease.Towards(mCanvasCurrent, mCanvasTarget, 0.99999f, deltaTime);
			Vector3 pos = mMoverCurrent;
			if (mCanvasCurrent.x > 0f)
			{
				pos.x *= mAnim.Batch.canvasWidth / mCanvasCurrent.x;
			}
			if (mCanvasCurrent.y > 0f)
			{
				pos.y *= mAnim.Batch.canvasHeight / mCanvasCurrent.y;
			}
			Vector3 scale = mScaleCurrent;
			if (scale.x < 0f)
			{
				scale.x = -8f * scale.x;
			}
			if (scale.y < 0f)
			{
				scale.y = -3f * scale.y;
			}
			if ((bool)mMover)
			{
				mMover.localPosition = pos;
			}
			bracketdownright.Root.localPosition = new Vector3(scale.x, 0f - scale.y, 0f);
			bracketdownleft.Root.localPosition = new Vector3(0f - scale.x, 0f - scale.y, 0f);
			bracketupright.Root.localPosition = new Vector3(scale.x, scale.y, 0f);
			bracketupleft.Root.localPosition = new Vector3(0f - scale.x, scale.y, 0f);
			yield return null;
			MoveTo(mSpriteTarget, mSpriteTargetSizeAdjust);
		}
		while (!((mMoverCurrent - mMoverTarget).sqrMagnitude < 0.1f) || !((mScaleCurrent - mScaleTarget).sqrMagnitude < 0.1f) || !((mCanvasCurrent - mCanvasTarget).sqrMagnitude < 0.1f));
		if (mState == State.Moving)
		{
			ChangeState(State.Idle);
		}
	}

	private IEnumerator DoAppear()
	{
		mAnim.EnableRendering(true);
		mAnim.PlayTrack(0, 1f, LoopType.Clamp);
		while (!mAnim.AtEnd)
		{
			yield return null;
		}
		if (mAllowLoop)
		{
			mAnim.PlayTrack(2, 1f, LoopType.Loop);
		}
	}

	private IEnumerator DoDisappear()
	{
		if (curInfos != null)
		{
			SelectableButtonInfo[] array = curInfos;
			foreach (SelectableButtonInfo info in array)
			{
				OnEndSelected(info);
			}
		}
		mSpriteTarget = null;
		mAnim.PlayTrack(3, 1f, LoopType.Clamp);
		while (!mAnim.AtEnd)
		{
			yield return null;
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
