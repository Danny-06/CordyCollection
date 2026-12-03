using System;
using System.Collections;
using UnityEngine;

public class CordyFX : CharacterFX
{
	private class WeightedAnimSegmentInfo
	{
		public float duration;

		public IAnimationState anim;

		public float weight;
	}

	public const float landingAnimationDistance = 1.2f;

	public SpringyJointsFX springy;

	public float maxGroundDistanceForMoveAnimation = 0.1f;

	public LightningController lightningPrefab;

	[NonSerialized]
	public bool disableWalkFX;

	[NonSerialized]
	public bool disableAllFX;

	[NonSerialized]
	public bool bigLandQueued;

	[NonSerialized]
	public bool landPostponeQueued;

	private Cordy mCordy;

	private CordyWalk mWalk;

	private CordyJump mJump;

	private CordyThrow mThrow;

	private CordyStunned mStunned;

	private AnimationPlayer mPlayer;

	private MoveState mMoveState;

	private AimState mShootAim;

	private AimState mChargeAim;

	private AimState mRetractAim;

	private AnimationState mIdleState;

	private IAnimationState mJumpState;

	private IAnimationState mFallState;

	private IAnimationState mLandState;

	private IAnimationState mBigLandState;

	private IAnimationState mStomp;

	private IAnimationState mPush;

	private IAnimationState mSuperJump;

	private IAnimationState mUltraJump;

	private IAnimationState mLongJump;

	private IAnimationState mBalance;

	private IAnimationState mSwing1;

	private IAnimationState mSlideL;

	private IAnimationState mSlideR;

	private IAnimationState mLaunched;

	private Cordy.InputDirection mLastInputDirection;

	private bool mIsShowingLifting;

	private bool mWasPushingOrShooting;

	private int landPostponed;

	private float mLastLandTime;

	public float moveSpeed
	{
		get
		{
			return mMoveState.speed;
		}
		set
		{
			mMoveState.speed = value;
		}
	}

	private void OnCordyStarted(Cordy c)
	{
		mCordy = c;
		mWalk = mCordy.GetController<CordyWalk>();
		mJump = mCordy.GetController<CordyJump>();
		mThrow = mCordy.Throw;
		mStunned = mCordy.GetController<CordyStunned>();
		mPlayer = SceneHelper.FastGetComponentInChildren<AnimationPlayer>(this);
		mIdleState = mPlayer.GetComponent<Animation>()["idle"];
		mMoveState = mPlayer.GetAnimation<MoveState>("Move");
		mJumpState = mPlayer.GetAnimation<IAnimationState>("Jump");
		mFallState = mPlayer.GetAnimation<IAnimationState>("fall");
		mLandState = mPlayer.GetAnimation<IAnimationState>("land");
		mBigLandState = mPlayer.GetAnimation<IAnimationState>("landFromHighFall");
		mStomp = mPlayer.GetAnimation<IAnimationState>("stomp3");
		mShootAim = mPlayer.GetAnimation<AimState>("aimShoot");
		mChargeAim = mPlayer.GetAnimation<AimState>("aimCharge");
		mRetractAim = mPlayer.GetAnimation<AimState>("aimRetract");
		mPush = mPlayer.GetAnimation<IAnimationState>("push");
		mSuperJump = mPlayer.GetAnimation<IAnimationState>("superJump");
		mUltraJump = mPlayer.GetAnimation<IAnimationState>("ultraJump");
		mLongJump = mPlayer.GetAnimation<IAnimationState>("longJump");
		mBalance = mPlayer.GetAnimation<IAnimationState>("balance");
		mSwing1 = mPlayer.GetAnimation<IAnimationState>("swingIdle1");
		mSlideL = mPlayer.GetAnimation<IAnimationState>("slideL");
		mSlideR = mPlayer.GetAnimation<IAnimationState>("slideR");
		mLaunched = mPlayer.GetAnimation<IAnimationState>("launch");
		mCordy.onControllerDidChange += OnControllerDidChange;
		if ((bool)mThrow)
		{
			mThrow.onBeginSwing += OnBeginSwing;
			mThrow.onBeginCharge += OnBeginCharge;
		}
		mPlayer.onAnimEnd += OnAnimEnded;
		if (!MetagameHelper.Inst || !MetagameHelper.Inst.skipIrisIn)
		{
			StartCoroutine(PlayStartupAnim());
		}
	}

	private IEnumerator PlayStartupAnim()
	{
		PoiResponder poiResponder = Cordy.Inst.GetComponent<PoiResponder>();
		if ((bool)poiResponder)
		{
			poiResponder.disable = true;
		}
		for (int i = 0; i < 6; i++)
		{
			yield return null;
		}
		WeightedAnimSegmentInfo[] anims = new WeightedAnimSegmentInfo[8]
		{
			new WeightedAnimSegmentInfo
			{
				weight = 6f,
				duration = 1f
			},
			new WeightedAnimSegmentInfo
			{
				weight = 6f,
				duration = 1.5f,
				anim = mCordy.Rig.Player.GetAnimation<IAnimationState>("dance2")
			},
			new WeightedAnimSegmentInfo
			{
				weight = 3f,
				duration = 1.1f,
				anim = mCordy.Rig.Player.GetAnimation<IAnimationState>("bye")
			},
			new WeightedAnimSegmentInfo
			{
				weight = 1.5f,
				duration = 1.5f,
				anim = mCordy.Rig.Player.GetAnimation<IAnimationState>("dance1")
			},
			new WeightedAnimSegmentInfo
			{
				weight = 1f,
				duration = 1.5f,
				anim = mCordy.Rig.Player.GetAnimation<IAnimationState>("dance3")
			},
			new WeightedAnimSegmentInfo
			{
				weight = 1f,
				duration = 0.75f,
				anim = mCordy.Rig.Player.GetAnimation<IAnimationState>("amazed")
			},
			new WeightedAnimSegmentInfo
			{
				weight = 0.6f,
				duration = 1.5f,
				anim = mCordy.Rig.Player.GetAnimation<IAnimationState>("landFromHighFall")
			},
			new WeightedAnimSegmentInfo
			{
				weight = 0.4f,
				duration = 0.875f,
				anim = mCordy.Rig.Player.GetAnimation<IAnimationState>("landFromHighFall")
			}
		};
		float totalWeight = 0f;
		WeightedAnimSegmentInfo[] array = anims;
		foreach (WeightedAnimSegmentInfo ai in array)
		{
			totalWeight += ai.weight;
		}
		WeightedAnimSegmentInfo[] array2 = anims;
		foreach (WeightedAnimSegmentInfo ai2 in array2)
		{
			ai2.weight /= totalWeight;
		}
		float rand = UnityEngine.Random.value;
		totalWeight = 0f;
		WeightedAnimSegmentInfo[] array3 = anims;
		foreach (WeightedAnimSegmentInfo ai3 in array3)
		{
			totalWeight += ai3.weight;
			if (!(rand < totalWeight))
			{
				continue;
			}
			for (float t = 0f; t < ai3.duration; t += Time.deltaTime)
			{
				if (ai3.anim != null)
				{
					mCordy.Rig.Player.BlendTo(ai3.anim);
				}
				yield return null;
			}
			break;
		}
		PlayCurrentStateAnim();
		if ((bool)poiResponder)
		{
			poiResponder.disable = false;
		}
	}

	public void PlayCurrentStateAnim()
	{
		OnControllerDidChange(mCordy.CurrentController, mCordy.CurrentController);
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

	public void CancelNearbyLandFX()
	{
		mLastLandTime = Time.time;
		Jukebox.Inst.FadeOutSFX("SFX_Land", 0f);
		if (GlobalEmitters.Inst != null)
		{
			GlobalEmitters.Inst.ClearParticles(GlobalEmitters.Inst.land);
		}
	}

	private void OnLandedFX(bool big)
	{
		float time = Time.time;
		bool flag = time - mLastLandTime < 0.25f;
		mLastLandTime = time;
		if (flag)
		{
			return;
		}
		Jukebox.Inst.PlaySFX("SFX_Land");
		if (GlobalEmitters.Inst != null)
		{
			if (big)
			{
				GlobalEmitters.Inst.EmitEx(GlobalEmitters.Inst.zapBurstBig, mCordy.GroundPosition + mCordy.GroundNormal, mCordy.GroundNormal, Vector3.zero);
			}
			Vector3 extraVelocity = new Vector3(mCordy.Body.velocity.x * 0.5f, 0f, mCordy.Body.velocity.z * 0.5f);
			GlobalEmitters.Inst.EmitEx((mCordy.underwaterness > 0) ? GlobalEmitters.Inst.wetLand : GlobalEmitters.Inst.land, mCordy.GroundPosition, mCordy.GroundNormal, extraVelocity);
			if (mCordy.underwaterness > 0)
			{
				GlobalEmitters.Inst.EmitEx(GlobalEmitters.Inst.bubbles, mCordy.GroundPosition, Vector3.up, extraVelocity);
			}
		}
	}

	private void OnControllerDidChange(ICordyController prev, ICordyController next)
	{
		if (disableAllFX)
		{
			return;
		}
		if (prev is CordyFreezed)
		{
			mPlayer.Unpause();
		}
		else if ((prev is CordyWalk || prev is CordySwing || prev is CordyFreefall) && !(next is CordyWalk) && !(next is CordyFreefall) && !(next is CordyJump) && !(next is CordySwing))
		{
			UnlockTurn();
		}
		if (prev is CordyFreefall && next is CordyWalk && (bigLandQueued || ((CordyFreefall)prev).FallTime > 0.05f))
		{
			if (!bigLandQueued || !landPostponeQueued)
			{
				OnLandedFX(bigLandQueued);
			}
			else
			{
				landPostponeQueued = false;
				landPostponed = 4;
			}
		}
		if (mCordy.Boosting && !(next is CordyJump))
		{
			if (UnityEngine.Random.value < 0.5f)
			{
				mPlayer.BlendTo("fly1");
			}
			else
			{
				mPlayer.BlendTo("fly2");
			}
		}
		else if (next is CordyWalk)
		{
			if (prev is CordyJump || prev is CordyFreefall)
			{
				if (bigLandQueued)
				{
					if (landPostponed == 0)
					{
						bigLandQueued = false;
					}
					landPostponeQueued = false;
				}
				else
				{
					mPlayer.BlendTo(mLandState);
				}
			}
			else
			{
				mPlayer.BlendTo(mMoveState);
			}
		}
		else if (next is CordyJump)
		{
			bigLandQueued = false;
			if (mJump.IsUltra)
			{
				if (UnityEngine.Random.value < 0.5f)
				{
					mPlayer.BlendTo(mUltraJump);
				}
				else
				{
					mPlayer.BlendTo("jumpSpin5");
				}
			}
			else if (mJump.IsSuper)
			{
				if (mCordy.Boosting)
				{
					mCordy.Rig.Player.BlendTo("spin");
				}
				else
				{
					int num = UnityEngine.Random.Range(0, (!(MathUtil.Abs(mCordy.inputDirectionAnalog) > 0.2f)) ? 2 : 3);
					if (num == 0)
					{
						mCordy.Rig.Player.BlendTo(mSuperJump);
					}
					if (num == 1)
					{
						mCordy.Rig.Player.BlendTo("jumpSpin4");
					}
					if (num == 2)
					{
						mCordy.Rig.Player.BlendTo((!(mCordy.inputDirectionAnalog < 0f)) ? "jumpSpin7L" : "jumpSpin7R");
					}
				}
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
		else if (next is CordyFreefall)
		{
			if (prev != mJump && !bigLandQueued)
			{
				mPlayer.BlendTo(mFallState);
			}
		}
		else if (next is CordyFreezed)
		{
			mPlayer.Pause();
		}
		else if (next is CordySwing)
		{
			UnlockTurn();
		}
		else if (next is CordyStunned && mStunned.stunnedState != null)
		{
			mPlayer.BlendTo(mStunned.stunnedState);
		}
		CordyRig cordyRig = (CordyRig)mRig;
		if (next is CordyFreefall)
		{
			cordyRig.SetFacialExpression(CordyRig.FacialExpression.Worried);
		}
		else if (!(next is CordyStunned) && !(next is CordyWalk))
		{
			cordyRig.SetFacialExpression(CordyRig.FacialExpression.Cheerful);
		}
	}

	private void OnAnimEnded(IAnimationState ended)
	{
		if (mPlayer.CurrentAnimState == ended && ended != mStomp)
		{
			OnControllerDidChange(mCordy.CurrentController, mCordy.CurrentController);
		}
	}

	private void Update()
	{
		if (disableAllFX)
		{
			return;
		}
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
			else if (mCordy.CurrentController is CordySwing)
			{
				UpdateSwingAnimation(ref useDefaultIdleWeight);
			}
			else if (mCordy.CurrentController is CordyStunned)
			{
				mRig.tipsy = !mCordy.IsGrounded;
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
		if (landPostponed > 0 && !(mCordy.CurrentController is CordyFreefall))
		{
			landPostponed--;
			if (landPostponed == 0)
			{
				OnLandedFX(bigLandQueued);
				bigLandQueued = false;
				landPostponeQueued = false;
			}
		}
		mLastInputDirection = mCordy.inputDirection;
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
			}
			else if (mLastInputDirection == Cordy.InputDirection.Right)
			{
				LockTurnRight();
			}
			else
			{
				float idleWeight = Mathf.Clamp01(1f - Mathf.Abs(mCordy.Body.velocity.sqrMagnitude) * 0.125f);
				UnlockTurn();
				SetIdleWeight(idleWeight);
				useDefaultIdleWeight = false;
			}
		}
		mRig.tipsy = false;
	}

	private void UpdateWalkAnimation()
	{
		if (disableWalkFX)
		{
			mMoveState.speed = 0f;
			mEasedSpeed = 0f;
			return;
		}
		mRig.tipsy = false;
		if (mWalk.ComputeIsPushing(10f))
		{
			mPlayer.BlendTo(mPush);
			bool controlsStartedUpsideDown = mWalk.controlsStartedUpsideDown;
			if (mCordy.inputDirection == (Cordy.InputDirection)((!controlsStartedUpsideDown) ? 1 : 2))
			{
				LockTurnLeft();
			}
			else
			{
				LockTurnRight();
			}
			mWasPushingOrShooting = true;
		}
		else
		{
			bool flag = false;
			if (mWasPushingOrShooting)
			{
				mPlayer.BlendTo(mMoveState);
				mWasPushingOrShooting = false;
			}
			bool flag2 = false;
			if (!mThrow.IsLifting && mWalk.IsDecelerating())
			{
				Vector3 velocity = mCordy.Body.velocity;
				if (velocity.sqrMagnitude > 9f)
				{
					Vector3 vector = velocity;
					Vector3 right = mCordy.Root.right;
					vector.x = right.x;
					vector.z = right.z;
					flag2 = true;
				}
				else if (mCordy.TimeSinceEdgeStick < 0.125f)
				{
					mPlayer.BlendTo(mBalance);
				}
				else
				{
					flag = true;
				}
			}
			else
			{
				flag = true;
			}
			if (flag && mCordy.inputDirection != Cordy.InputDirection.None)
			{
				IAnimationState currentAnimState = mPlayer.CurrentAnimState;
				if (currentAnimState == mBigLandState && currentAnimState.GetTime() > 0.3f)
				{
					mPlayer.BlendTo(mMoveState);
				}
			}
			if (!flag2)
			{
				bool controlsStartedUpsideDown2 = mWalk.controlsStartedUpsideDown;
				if (mLastInputDirection == (Cordy.InputDirection)((!controlsStartedUpsideDown2) ? 1 : 2))
				{
					LockTurnLeft();
				}
				else if (mLastInputDirection == (Cordy.InputDirection)(controlsStartedUpsideDown2 ? 1 : 2))
				{
					LockTurnRight();
				}
				else if (!controlsStartedUpsideDown2)
				{
					UnlockTurn(5.5f);
				}
			}
		}
		if (mCordy.GroundDistance < maxGroundDistanceForMoveAnimation)
		{
			mMoveState.speed = ComputeMoveSpeed();
			CordyRig cordyRig = (CordyRig)mRig;
			cordyRig.SetFacialExpression(CordyRig.FacialExpression.Cheerful);
		}
	}

	private void FaceInputFacing()
	{
		float num = mCordy.inputDirectionAnalog;
		if (mCordy.inputDirection == Cordy.InputDirection.Right && num > -0.01f)
		{
			num = -1f;
		}
		if (mCordy.inputDirection == Cordy.InputDirection.Left && num < 0.01f)
		{
			num = 1f;
		}
		float num2 = Mathf.Pow(Mathf.Abs(num), 0.25f);
		if (num < 0f)
		{
			num2 = 0f - num2;
		}
		LockTurnAt(num2);
	}

	private void UpdateFallAnimation()
	{
		mRig.tipsy = true;
		CordyFreefall cordyFreefall = (CordyFreefall)mCordy.CurrentController;
		if (cordyFreefall.IsLaunched)
		{
			mPlayer.BlendTo(mLaunched);
			mMoveState.speed = 1f;
			LockTurnForward();
			CordyRig cordyRig = (CordyRig)mRig;
			cordyRig.SetFacialExpression(CordyRig.FacialExpression.Cheerful);
			return;
		}
		float num = MathUtil.Max(mCordy.Body.velocity.y, 0f - mCordy.maxVelocityY) * -0.15015015f;
		if (mCordy.GroundDistance < 1.2f * num && mCordy.GroundDistance < 5f && mCordy.Body.velocity.y <= 0.5f && !bigLandQueued)
		{
			mPlayer.BlendTo(mLandState);
			mRig.tipsy = true;
		}
		FaceInputFacing();
	}

	private void UpdateJumpAnimation()
	{
		if (!mCordy.copterOn)
		{
			if (mJump.IsLong)
			{
				LockTurnAt(Mathf.Sign(0f - mCordy.Body.velocity.x));
			}
			else
			{
				FaceInputFacing();
			}
		}
		mRig.tipsy = true;
		if (mJump.landAnimHack)
		{
			mJump.landAnimHack = false;
			mPlayer.BlendTo(mLandState);
		}
	}

	private void UpdateThrowAnimation()
	{
		SetIdleWeight(0f);
		if (mThrow.IsShooting)
		{
			mWasPushingOrShooting = true;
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

	private void UpdateStunnedAnimation()
	{
		if (mStunned.stunnedState != null)
		{
			mPlayer.BlendTo(mStunned.stunnedState);
		}
	}
}
