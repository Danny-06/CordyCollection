using System;
using System.Collections;
using UnityEngine;

public class CordyFX : CharacterFX
{
	[Serializable]
	public class FacialExpressions
	{
		public Texture2D walk;

		public Texture2D run;

		public Texture2D pullUp;

		public Texture2D falling;
	}

	public FacialExpressions faces;

	public float maxGroundDistanceForMoveAnimation = 0.1f;

	public float landingAnimationDistance = 0.8f;

	public LightningController lightningPrefab;

	[NonSerialized]
	public bool disableWalkFX;

	private Cordy mCordy;

	private CordyWalk mWalk;

	private CordyHang mHang;

	private CordyJump mJump;

	private CordyGather mGather;

	private CordyThrow mThrow;

	private CordyEnterDoor mEnterDoor;

	private AnimationPlayer mPlayer;

	private MoveState mMoveState;

	private MoveState mPushMove;

	private MoveState mPullMove;

	private AimState mShootAim;

	private AimState mChargeAim;

	private AimState mRetractAim;

	private AnimationState mIdleState;

	private IAnimationState mJumpState;

	private IAnimationState mHangState;

	private IAnimationState mClimbState;

	private IAnimationState mFallState;

	private IAnimationState mLandState;

	private IAnimationState mSkidState;

	private IAnimationState mPullSkid;

	private IAnimationState mPushSkid;

	private IAnimationState mPush;

	private IAnimationState mSuperJump;

	private IAnimationState mUltraJump;

	private IAnimationState mLongJump;

	private IAnimationState mBalance;

	private IAnimationState mSpin;

	private IAnimationState mSwing1;

	private IAnimationState mSlideL;

	private IAnimationState mSlideR;

	private IAnimationState mLaunched;

	private ClipState mGetAppState;

	private Cordy.InputDirection mLastInputDirection;

	private bool mIsShowingLifting;

	private void OnCordyStarted(Cordy c)
	{
		mCordy = c;
		mWalk = mCordy.GetController<CordyWalk>();
		mHang = mCordy.GetController<CordyHang>();
		mJump = mCordy.GetController<CordyJump>();
		mGather = mCordy.GetController<CordyGather>();
		mEnterDoor = mCordy.GetController<CordyEnterDoor>();
		mThrow = mCordy.Throw;
		mPlayer = GetComponentInChildren<AnimationPlayer>();
		mIdleState = mPlayer.GetComponent<Animation>()["idle"];
		mMoveState = mPlayer.GetAnimation<MoveState>("Move");
		mPushMove = mPlayer.GetAnimation<MoveState>("PushMove");
		mPullMove = mPlayer.GetAnimation<MoveState>("PullMove");
		mJumpState = mPlayer.GetAnimation<IAnimationState>("Jump");
		mHangState = mPlayer.GetAnimation<IAnimationState>("hang");
		mClimbState = mPlayer.GetAnimation<IAnimationState>("climb");
		mFallState = mPlayer.GetAnimation<IAnimationState>("fall");
		mLandState = mPlayer.GetAnimation<IAnimationState>("land");
		mShootAim = mPlayer.GetAnimation<AimState>("aimShoot");
		mChargeAim = mPlayer.GetAnimation<AimState>("aimCharge");
		mRetractAim = mPlayer.GetAnimation<AimState>("aimRetract");
		mSkidState = mPlayer.GetAnimation<IAnimationState>("Skid");
		mPullSkid = mPlayer.GetAnimation<IAnimationState>("PullSkid");
		mPushSkid = mPlayer.GetAnimation<IAnimationState>("PushSkid");
		mGetAppState = mPlayer.GetAnimation<ClipState>("getApp");
		mPush = mPlayer.GetAnimation<IAnimationState>("push");
		mSuperJump = mPlayer.GetAnimation<IAnimationState>("superJump");
		mUltraJump = mPlayer.GetAnimation<IAnimationState>("ultraJump");
		mLongJump = mPlayer.GetAnimation<IAnimationState>("longJump");
		mBalance = mPlayer.GetAnimation<IAnimationState>("balance");
		mSpin = mPlayer.GetAnimation<IAnimationState>("spin");
		mSwing1 = mPlayer.GetAnimation<IAnimationState>("swingIdle1");
		mSlideL = mPlayer.GetAnimation<IAnimationState>("slideL");
		mSlideR = mPlayer.GetAnimation<IAnimationState>("slideR");
		mLaunched = mPlayer.GetAnimation<IAnimationState>("launch");
		mCordy.onControllerDidChange += OnControllerDidChange;
		mHang.onDidMakeChoice += OnHangChoice;
		if ((bool)mThrow)
		{
			mThrow.onBeginSwing += OnBeginSwing;
			mThrow.onBeginCharge += OnBeginCharge;
		}
	}

	private void OnBeginSwing()
	{
	}

	private void OnBeginCharge()
	{
		mPlayer.BlendTo(mChargeAim);
		StartCoroutine(DoLightningAlongPlug());
	}

	private IEnumerator DoLightningAlongPlug()
	{
		Plug plug = mThrow.ActivePlug;
		LightningController container = SceneHelper.Duplicate(lightningPrefab, mCordy.Rig.BetweenHands, plug.Root.rotation);
		yield return null;
		LightningFX[] lightningEffects = container.Effects;
		Transform lfx = container.Root;
		for (float t = 0f; t < 0.666f * mThrow.chargeDelay; t += RealTime.DeltaTime)
		{
			Vector3 p0 = mCordy.Rig.BetweenHands;
			lfx.position = Vector3.Lerp(p0, plug.Position, -0.5f + 1.5f * t / mThrow.chargeDelay);
			for (int i = 0; i < lightningEffects.Length; i++)
			{
				lightningEffects[i].UniformlySpaceAnchorsOverLine(p0, lfx.position);
			}
			yield return null;
		}
		lfx.position = plug.Position;
		container.DampAndDestroy();
	}

	private void OnHangChoice(CordyHang.Choice choice)
	{
		if (choice == CordyHang.Choice.ClimbUp)
		{
			mPlayer.BlendTo(mClimbState);
		}
	}

	protected override float ComputeRigTwist()
	{
		if (mCordy.CurrentController is CordyEnterDoor)
		{
			Vector3 enteringDirection = mEnterDoor.EnteringDirection;
			enteringDirection.y = 0f;
			enteringDirection.Normalize();
			enteringDirection = mRig.Root.parent.InverseTransformDirection(enteringDirection);
			return Mathf.Atan2(enteringDirection.x, enteringDirection.z) * 57.29578f;
		}
		return base.ComputeRigTwist();
	}

	private void OnControllerDidChange(ICordyController prev, ICordyController next)
	{
		if (prev is CordyFreezed)
		{
			mPlayer.Unpause();
		}
		else if ((prev is CordyWalk || prev is CordyPull || prev is CordySwing || prev is CordyFreefall) && !(next is CordyWalk) && !(next is CordyFreefall) && !(next is CordyJump) && !(next is CordySwing))
		{
			UnlockTurn();
		}
		if (next is CordyWalk)
		{
			mPlayer.BlendTo(mMoveState);
		}
		else if (next is CordyJump)
		{
			if (mJump.IsUltra)
			{
				mPlayer.BlendTo(mUltraJump);
			}
			else if (mJump.IsSuper)
			{
				mPlayer.BlendTo(mSuperJump);
			}
			else if (mJump.IsLong)
			{
				mPlayer.BlendTo(mLongJump);
			}
			else
			{
				mPlayer.BlendTo(mJumpState);
			}
			if (mCordy.Body.velocity.sqrMagnitude < 1f && (!(mThrow != null) || !mThrow.IsLifting))
			{
				LockTurnForward();
			}
		}
		else if (next is CordyHang)
		{
			mPlayer.BlendTo(mHangState);
			if (mHang.IsTriggerFacingRight)
			{
				LockTurnRight();
			}
			else
			{
				LockTurnLeft();
			}
		}
		else if (next is CordyFreefall)
		{
			if (prev != mJump || !mJump.IsSuper)
			{
				mPlayer.BlendTo(mFallState);
			}
		}
		else if (next is CordyFreezed)
		{
			mPlayer.Pause();
		}
		else if (next is CordyGather)
		{
			mPlayer.BlendTo(mGetAppState);
		}
		else if (next is CordySwing)
		{
			UnlockTurn();
		}
		else if (next is CordyPull)
		{
			mPlayer.BlendTo(mPushMove);
		}
		else if (next is CordyEnterDoor)
		{
			mPlayer.BlendTo(mMoveState);
			mMoveState.speed = 5f;
		}
		CordyRig cordyRig = mRig as CordyRig;
		if (next is CordyFreefall)
		{
			cordyRig.SetBaseScreenImage(faces.falling);
		}
		else if (next is CordyHang)
		{
			cordyRig.SetBaseScreenImage(faces.pullUp);
		}
		else if (!(next is CordyWalk))
		{
			cordyRig.SetBaseScreenImage(cordyRig.defaultScreenImage);
		}
	}

	private void Update()
	{
		bool useDefaultIdleWeight = true;
		if (!(mThrow != null) || !mThrow.IsShooting)
		{
			if (mCordy.CurrentController is CordyWalk)
			{
				UpdateWalkAnimation();
			}
			else if (mCordy.CurrentController is CordyFreefall)
			{
				UpdateFallAnimation();
			}
			else if (mCordy.CurrentController is CordyJump)
			{
				UpdateJumpAnimation();
			}
			else if (mCordy.CurrentController is CordyGather)
			{
				UpdateGatherAnimation();
				SetIdleWeight(1f);
				useDefaultIdleWeight = false;
			}
			else if (mCordy.CurrentController is CordyPull)
			{
				UpdatePullAnimation();
			}
			else if (mCordy.CurrentController is CordySwing)
			{
				UpdateSwingAnimation(ref useDefaultIdleWeight);
			}
		}
		else
		{
			UpdateThrowAnimation();
			useDefaultIdleWeight = false;
		}
		if (mThrow != null)
		{
			if (mThrow.IsLifting)
			{
				if (!mIsShowingLifting)
				{
					mIsShowingLifting = true;
					mPlayer.BlendTo(mPlayer.GetAnimation<ClipState>("lift"), AnimationPlayer.Layer.Overlay);
				}
			}
			else if (mIsShowingLifting)
			{
				mIsShowingLifting = false;
				mPlayer.BlendTo(mPlayer.GetAnimation<ClipState>("throw"), AnimationPlayer.Layer.Overlay);
			}
		}
		if (mPlayer.HasOverlay)
		{
			SetIdleWeight(0f);
			useDefaultIdleWeight = false;
		}
		if (useDefaultIdleWeight)
		{
			SetIdleWeight(mIdleState.weight);
		}
		mLastInputDirection = mCordy.inputDirection;
	}

	private void UpdatePullAnimation()
	{
		CordyPull cordyPull = mCordy.CurrentController as CordyPull;
		if (cordyPull.IsCordyFacingToLeft)
		{
			LockTurnLeft();
		}
		else
		{
			LockTurnRight();
		}
		if (!(mCordy.GroundDistance < maxGroundDistanceForMoveAnimation))
		{
			return;
		}
		if (cordyPull.CurrentState == CordyPull.State.Idle)
		{
			if (cordyPull.IsDragged)
			{
				mPlayer.BlendTo(mPullSkid);
			}
			else
			{
				mPlayer.BlendTo(mPushSkid);
			}
		}
		else if (cordyPull.CurrentState == CordyPull.State.Pushing)
		{
			mPlayer.BlendTo(mPushMove);
			mPushMove.speed = ComputeMoveSpeed();
		}
		else
		{
			mPlayer.BlendTo(mPullMove);
			mPullMove.speed = ComputeMoveSpeed();
		}
		CordyRig cordyRig = mRig as CordyRig;
		if (mMoveState.GetHighId() >= 3)
		{
			cordyRig.SetBaseScreenImage(faces.run);
		}
		else
		{
			cordyRig.SetBaseScreenImage(faces.walk);
		}
	}

	private void UpdateSwingAnimation(ref bool useDefaultIdleWeight)
	{
		if (mCordy.GroundDistance < maxGroundDistanceForMoveAnimation)
		{
			float num = Vector3.Dot(mCordy.Body.velocity, Vector3.Cross(mCordy.GetPlane().normal, Vector3.up));
			if (num < 0f - mNonOverrideVelocityThreshold)
			{
				mPlayer.BlendTo(mSlideL);
				LockTurnLeft();
			}
			else if (num > mNonOverrideVelocityThreshold)
			{
				mPlayer.BlendTo(mSlideR);
				LockTurnRight();
			}
			else if (mLastInputDirection == Cordy.InputDirection.Left)
			{
				mPlayer.BlendTo(mSlideL);
				LockTurnLeft();
			}
			else if (mLastInputDirection == Cordy.InputDirection.Right)
			{
				mPlayer.BlendTo(mSlideR);
				LockTurnRight();
			}
		}
		else
		{
			mPlayer.BlendTo(mSwing1);
			if (mLastInputDirection == Cordy.InputDirection.Left)
			{
				LockTurnLeft();
				return;
			}
			if (mLastInputDirection == Cordy.InputDirection.Right)
			{
				LockTurnRight();
				return;
			}
			float idleWeight = Mathf.Clamp01(1f - Mathf.Abs(mCordy.Body.velocity.sqrMagnitude) * 0.125f);
			UnlockTurn();
			SetIdleWeight(idleWeight);
			useDefaultIdleWeight = false;
		}
	}

	private void UpdateWalkAnimation()
	{
		if (disableWalkFX)
		{
			mMoveState.speed = 0f;
			mEasedSpeed = 0f;
			return;
		}
		if (mWalk.ComputeIsPushing(10f))
		{
			mPlayer.BlendTo(mPush);
			if (mCordy.inputDirection == Cordy.InputDirection.Left)
			{
				LockTurnLeft();
			}
			else
			{
				LockTurnRight();
			}
		}
		else
		{
			bool flag = false;
			if (!mThrow.IsLifting && mWalk.IsDecelerating())
			{
				if (mCordy.Body.velocity.sqrMagnitude > 9f)
				{
					mPlayer.BlendTo(mSkidState);
					flag = true;
				}
				else if (mCordy.TimeSinceEdgeStick < 0.125f)
				{
					mPlayer.BlendTo(mBalance);
				}
				else
				{
					mPlayer.BlendTo(mMoveState);
				}
			}
			else
			{
				mPlayer.BlendTo(mMoveState);
			}
			if (!flag)
			{
				if (mLastInputDirection == Cordy.InputDirection.Left)
				{
					LockTurnLeft();
				}
				else if (mLastInputDirection == Cordy.InputDirection.Right)
				{
					LockTurnRight();
				}
				else
				{
					UnlockTurn(5.5f);
				}
			}
		}
		if (mCordy.GroundDistance < maxGroundDistanceForMoveAnimation)
		{
			mMoveState.speed = ComputeMoveSpeed();
			CordyRig cordyRig = mRig as CordyRig;
			if (mMoveState.GetHighId() >= 3)
			{
				cordyRig.SetBaseScreenImage(faces.run);
			}
			else
			{
				cordyRig.SetBaseScreenImage(faces.walk);
			}
		}
	}

	private void FaceInputFacing()
	{
		if (mCordy.inputDirection == Cordy.InputDirection.None)
		{
			if (mCordy.TimeSinceEdgeStick < 0.125f)
			{
				mPlayer.BlendTo(mBalance);
			}
		}
		else if (mCordy.inputDirection == Cordy.InputDirection.Left)
		{
			LockTurnLeft();
		}
		else
		{
			LockTurnRight();
		}
	}

	private void UpdateFallAnimation()
	{
		CordyFreefall cordyFreefall = (CordyFreefall)mCordy.CurrentController;
		if (cordyFreefall.IsLaunched)
		{
			mPlayer.BlendTo(mLaunched);
			mMoveState.speed = 1f;
			LockTurnForward();
			return;
		}
		if (cordyFreefall.IsFluttering)
		{
			mPlayer.BlendTo(mMoveState);
			mMoveState.speed = 8f;
		}
		else if (cordyFreefall.GetTimeSinceBreak() < 0.125f)
		{
			mPlayer.BlendTo(mSpin);
		}
		else if (mCordy.GroundDistance < landingAnimationDistance)
		{
			mPlayer.BlendTo(mLandState);
		}
		else
		{
			mPlayer.BlendTo(mFallState);
		}
		FaceInputFacing();
	}

	private void UpdateJumpAnimation()
	{
		FaceInputFacing();
	}

	private void UpdateGatherAnimation()
	{
		if (mGather.status == CordyGather.Status.ChangingScreen)
		{
			mCordy.Rig.Player.BlendTo(mMoveState);
			mMoveState.speed = ComputeMoveSpeed();
		}
	}

	private void UpdateThrowAnimation()
	{
		SetIdleWeight(0f);
		if (mThrow.IsShooting)
		{
			mPlayer.BlendTo(mShootAim);
			Vector3 visibleDirection = mThrow.GetVisibleDirection();
			mRetractAim.degrees = (mChargeAim.degrees = (mShootAim.degrees = Mathf.Clamp(Mathf.Asin(visibleDirection.y) * 57.29578f, -45f, 90f)));
			if (Vector3.Dot(visibleDirection, mCordy.Root.right) > 0f)
			{
				LockTurnLeft();
			}
			else
			{
				LockTurnRight();
			}
		}
	}
}
