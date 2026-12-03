using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CordyNpcAI : EnemyBody
{
	[Serializable]
	public class SlopeBoostParams
	{
		public float maxSpeed = 3f;

		public float multifier = 3f;

		public float liftingMultifier = 6f;
	}

	private enum ControllerState
	{
		OnGround = 0,
		InAir = 1
	}

	public const float ultraJumpForce = 23f;

	public Transform aiTarget;

	public float aiTargetRadius = 3f;

	public bool chaseCordy;

	public bool magnetOn;

	public float jumpiness = 0.5f;

	public float forceXAccelerate = 5f;

	public float forceXDecelerateSlow = 5f;

	public float forceXDecelerateFast = 30f;

	public float forceXDecelerateTurning = 30f;

	public float naturalMaxSpeed = 11f;

	public float slopeMaxSpeed = 14f;

	public SlopeBoostParams slopeBoostUp;

	public SlopeBoostParams slopeBoostDown;

	public float boostBlendTime = 2f / 3f;

	public float fallAirControl = 20f;

	public float fallAirControlMaxSpeed = 6f;

	public float fallAirControlDragFactor = 0.0625f;

	public float airControl = 28f;

	public float airControlMaxSpeed = 8f;

	public float airControlDragStartTime = 0.0625f;

	public float airControlDragFactor = 1f / 32f;

	public float airControlStopFactor = 0.0625f;

	public float jumpForce = 12.5f;

	public float superJumpForce = 16f;

	public float minimumJumpDuration = 0.25f;

	public Transform[] doubleJumpParticles;

	public Transform[] jumpAssistParticles;

	[NonSerialized]
	public int forceJumpCount;

	[NonSerialized]
	public int forceMoveCount;

	[NonSerialized]
	public int forceStopCount;

	[NonSerialized]
	public int forceInstantBoost;

	private CordyRig mRig;

	private StunTrigger[] stunTriggers;

	private Collider mCollider;

	private Vector3 mRelativeVelocityFromGround = Vector3.zero;

	private Vector3 mStartingPosition = Vector3.zero;

	private bool mSnapToPlane = true;

	private Sensor mSensor;

	private MoveWithPlatforms mMoveWithPlatforms;

	private bool mFreeze;

	private float mBoostTimer;

	private Cordy.InputDirection mInputDirection;

	private List<Transform> allWaypoints;

	private AnimationPlayer mPlayer;

	private MoveState mMoveState;

	private IAnimationState mJumpState;

	private IAnimationState mSuperJump;

	private IAnimationState mLongJump;

	private IAnimationState mFallState;

	private CharacterFX fx;

	private Anim faceFlash;

	private int surpriseTrack;

	private int happyTrack;

	private bool mPlayedHappyTrack;

	private float mTick;

	private bool mWantsSuperJump;

	private bool mIsSuperJump;

	private bool mLastJumpWasSuperJump;

	private bool mIsUltraJump;

	private bool mIsLongJump;

	private bool mSkipJumpForce;

	private float mSuperFactor = 1f;

	private int mDoubleJumps;

	private int mJumpAssists;

	private float mPendingExtraVelocity;

	private ControllerState controllerState;

	private ControllerState prevControllerState;

	public bool IsUltra
	{
		get
		{
			return mIsUltraJump;
		}
	}

	public bool IsSuper
	{
		get
		{
			return mIsSuperJump;
		}
	}

	public bool IsLong
	{
		get
		{
			return mIsLongJump;
		}
	}

	public int DoubleJumps
	{
		get
		{
			return mDoubleJumps;
		}
		set
		{
			mDoubleJumps = value;
		}
	}

	public int JumpAssists
	{
		get
		{
			return mJumpAssists;
		}
		set
		{
			mJumpAssists = value;
		}
	}

	public bool RecentlyDoubleJumped
	{
		get
		{
			return mTick < 0f;
		}
	}

	public bool HasPendingAssist
	{
		get
		{
			return mPendingExtraVelocity > 0f;
		}
		set
		{
			if (!value)
			{
				mPendingExtraVelocity = 0f;
			}
		}
	}

	public Cordy.InputDirection inputDirection
	{
		get
		{
			return mInputDirection;
		}
		set
		{
			mInputDirection = value;
		}
	}

	public Sensor Sensor
	{
		get
		{
			return mSensor;
		}
	}

	public CordyRig Rig
	{
		get
		{
			return mRig;
		}
	}

	public Collider Collider
	{
		get
		{
			return mCollider;
		}
	}

	public Vector3 RelativeVelocity
	{
		get
		{
			return mRelativeVelocityFromGround;
		}
	}

	public Vector3 InputVector
	{
		get
		{
			switch (inputDirection)
			{
			case Cordy.InputDirection.Left:
				return mRoot.right;
			case Cordy.InputDirection.Right:
				return -mRoot.right;
			default:
				return Vector3.zero;
			}
		}
	}

	public event Delegates.Action onJump;

	public event Delegates.Action onDoubleJump;

	public event Delegates.Action onJumpAssist;

	public void RunToTheRight(Dispatcher sender)
	{
		inputDirection = Cordy.InputDirection.Right;
	}

	public void RunToTheLeft(Dispatcher sender)
	{
		inputDirection = Cordy.InputDirection.Left;
	}

	public void StopRunning(Dispatcher sender)
	{
		inputDirection = Cordy.InputDirection.None;
	}

	public void TeleportToStartPosition(Dispatcher sender)
	{
		if ((bool)this && base.gameObject.activeInHierarchy && mStartingPosition != Vector3.zero)
		{
			StartCoroutine(TeleportToStartPositionHelper());
		}
	}

	private IEnumerator TeleportToStartPositionHelper()
	{
		GlobalEmitters.Inst.EmitAt(GlobalEmitters.Inst.sparkBurstDark, mBody.position);
		mBody.position = mStartingPosition;
		ClearVelocity();
		yield break;
	}

	public void EnableFreezePosition(bool flag)
	{
		if (mFreeze != flag)
		{
			mFreeze = flag;
			if (mFreeze)
			{
				EnableCollision(false);
				mBody.isKinematic = true;
			}
			else
			{
				EnableCollision(true);
				mBody.isKinematic = false;
			}
		}
	}

	public void EnableSnapToPlane(bool enable)
	{
		mSnapToPlane = enable;
	}

	public void EnableCollision(bool enable)
	{
		Collider[] components = GetComponents<Collider>();
		Collider[] array = components;
		foreach (Collider collider in array)
		{
			collider.isTrigger = !enable;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		mRig = SceneHelper.FastGetComponentInChildren<CordyRig>(this);
		mCollider = SceneHelper.FastGetComponentInChildren<CapsuleCollider>(this);
		mSensor = SceneHelper.FastGetComponentInChildren<Sensor>(this);
		allWaypoints = new List<Transform>();
	}

	private void Start()
	{
		allWaypoints.Clear();
		GameObject[] array = GameObject.FindGameObjectsWithTag("Waypoint");
		foreach (GameObject gameObject in array)
		{
			allWaypoints.Add(gameObject.transform);
		}
		mPlayer = SceneHelper.FastGetComponentInChildren<AnimationPlayer>(this);
		mMoveState = mPlayer.GetAnimation<MoveState>("Move");
		mJumpState = mPlayer.GetAnimation<IAnimationState>("Jump");
		mSuperJump = mPlayer.GetAnimation<IAnimationState>("superJump");
		mLongJump = mPlayer.GetAnimation<IAnimationState>("longJump");
		mFallState = mPlayer.GetAnimation<IAnimationState>("fall");
		fx = SceneHelper.FastGetComponentInChildren<CharacterFX>(this);
		stunTriggers = mRoot.GetComponentsInChildren<StunTrigger>();
		WeakPoint weakPoint = SceneHelper.FastGetComponentInChildren<WeakPoint>(mRoot);
		if ((bool)weakPoint)
		{
			weakPoint.onWeakPointDestroyed += WeakPointDestroyed;
		}
		mMoveWithPlatforms = GetComponent<MoveWithPlatforms>();
		fx.SetIdleWeight(0f);
		faceFlash = GetComponentInChildren<Anim>();
		if ((bool)faceFlash)
		{
			surpriseTrack = faceFlash.FindTrackIndex("surprise");
			happyTrack = faceFlash.FindTrackIndex("happy");
			if (surpriseTrack != -1)
			{
				faceFlash.PlayTrack(surpriseTrack, 1f, LoopType.Loop);
			}
		}
		mStartingPosition = mBody.position;
	}

	protected override void FixedUpdate()
	{
		UpdateGrounded();
		bool flag = false;
		if (mRotatedGroundDistance > 0.05f && mRotatedGroundDistance < 0.3f && mGroundDistanceFromRoot > 0.05f && mGroundDistanceFromRoot < 1.5f && controllerState == ControllerState.OnGround)
		{
			float num = mPrevTimeSinceAirborne + Time.deltaTime;
			if (num > 0.5f)
			{
				flag = true;
				mGrounded = true;
				mOppositeGroundNormalOrDownIfNotGrounded = -mGroundNormal;
				mTimeSinceGrounded = 0f;
				mTimeSinceAirborne = num;
			}
		}
		if (flag)
		{
			Vector3 position = mBody.position;
			float num2 = 0f - mGroundDistanceFromRoot;
			num2 += 0.05f;
			position += num2 * base.GroundNormal;
			mBody.MovePosition(position);
		}
		base.FixedUpdate();
		if (mSnapToPlane)
		{
			Snap();
		}
		CapSpeed();
		ChooseAITarget();
		FixedUpdateController();
	}

	private void ChangeControllerState(ControllerState newState)
	{
		if (newState == controllerState)
		{
			return;
		}
		if (controllerState == ControllerState.OnGround)
		{
			if (mMoveWithPlatforms != null)
			{
				mMoveWithPlatforms.Disable();
			}
			base.Body.drag = 1f;
		}
		if (newState == ControllerState.OnGround)
		{
			if (mMoveWithPlatforms != null)
			{
				mMoveWithPlatforms.Enable();
			}
			base.Body.drag = 0f;
			AddLandBoost();
		}
		if (newState == ControllerState.InAir)
		{
			Rig.ResetRotorTarget();
		}
		mTick = 0f;
		mRig.tipsy = newState == ControllerState.InAir;
		base.Body.useGravity = newState != ControllerState.OnGround;
		prevControllerState = controllerState;
		controllerState = newState;
	}

	private void AddLandBoost()
	{
		if (!IsSuper)
		{
			return;
		}
		Vector3 velocity = mBody.velocity;
		Vector3 inputVector = InputVector;
		float num = Vector3.Dot(velocity, inputVector);
		if (num < 0f)
		{
			velocity -= num * inputVector;
			mBody.velocity = velocity;
		}
		else if (num < 20f)
		{
			if (num < 5f)
			{
				num = 5f;
			}
			if (num + num > 20f)
			{
				num = 20f - num;
			}
			velocity += num * inputVector;
			mBody.velocity = velocity;
		}
		mIsSuperJump = false;
	}

	public void Jump(bool forceAlreadyApplied = false)
	{
		mWantsSuperJump = false;
		if (!base.IsGrounded)
		{
			Vector3 velocity = base.Body.velocity;
			bool flag = velocity.y < 0f && base.GroundDistance < 0.6f;
			bool flag2 = (mLastJumpWasSuperJump && velocity.y > 3f) || flag;
			if ((flag || ((!flag2) ? mDoubleJumps : mJumpAssists) > 0) && mTick > ((!flag2) ? (minimumJumpDuration * 0.5f) : 0f))
			{
				if (!flag || !mLastJumpWasSuperJump)
				{
					if (flag2)
					{
						mJumpAssists--;
					}
					else
					{
						mDoubleJumps--;
						mJumpAssists = 1;
						mTick = -0.35f;
					}
				}
				if (((!flag2) ? mDoubleJumps : mJumpAssists) >= 0 && !flag)
				{
					mPendingExtraVelocity += 1.7142857f * MathUtil.Clamp(3f - velocity.y, -1.5f, 6f);
					if (velocity.y < -3f)
					{
						mPendingExtraVelocity += MathUtil.Min(10f, (velocity.y + 3f) * (velocity.y + 3f) * 0.125f);
					}
					velocity.y += 10.285714f + mPendingExtraVelocity;
					float num = 12f;
					if (velocity.y < num)
					{
						velocity.y = num;
					}
					mPendingExtraVelocity = 0f;
					base.Body.velocity = velocity;
					SuperJump(1f, true);
				}
				else
				{
					mPendingExtraVelocity = 8.642857f;
				}
				PlaySuperJumpAnim(flag2, false);
				Transform[] array = ((!flag2) ? doubleJumpParticles : jumpAssistParticles);
				foreach (Transform prefab in array)
				{
					SceneHelper.Duplicate(prefab, base.Body.position).parent = base.Root;
				}
				if (flag2)
				{
					if (onJumpAssist != null)
					{
						onJumpAssist();
					}
				}
				else if (onDoubleJump != null)
				{
					onDoubleJump();
				}
			}
			else
			{
				mLastJumpWasSuperJump = false;
			}
			return;
		}
		mLastJumpWasSuperJump = false;
		mSkipJumpForce = forceAlreadyApplied;
		if (controllerState == ControllerState.InAir && !mSkipJumpForce)
		{
			OnJumpBegin();
			Transform[] array2 = jumpAssistParticles;
			foreach (Transform prefab2 in array2)
			{
				SceneHelper.Duplicate(prefab2, base.Body.position + new Vector3(0f, 0.25f, 0f)).parent = base.Root;
			}
		}
		else
		{
			ChangeControllerState(ControllerState.InAir);
			OnJumpBegin();
		}
		if (GlobalEmitters.Inst != null)
		{
			GlobalEmitters.Inst.EmitAt(GlobalEmitters.Inst.jump, base.GroundPosition);
		}
		if (onJump != null)
		{
			onJump();
		}
	}

	public void SuperJump(float superFactor = 1f, bool forceAlreadyApplied = false, int animRequest = 0)
	{
		mWantsSuperJump = true;
		mLastJumpWasSuperJump = true;
		mSuperFactor = superFactor;
		mSkipJumpForce = forceAlreadyApplied;
		Jump(forceAlreadyApplied);
		if (animRequest != 0)
		{
			PlaySuperJumpAnim(animRequest == 2, false);
		}
	}

	private void OnJumpBegin()
	{
		if (!mWantsSuperJump)
		{
			mDoubleJumps = 1;
			mJumpAssists = 1;
			mPendingExtraVelocity = 0f;
		}
		bool flag = mWantsSuperJump;
		mIsSuperJump = mWantsSuperJump;
		mIsUltraJump = false;
		mWantsSuperJump = false;
		mIsLongJump = false;
		float num = ((!mIsSuperJump) ? jumpForce : (superJumpForce * mSuperFactor));
		mSuperFactor = 1f;
		Vector3 groundNormal = base.GroundNormal;
		Vector3 velocity = base.Body.velocity;
		float sqrMagnitude = velocity.sqrMagnitude;
		if (sqrMagnitude < 4f || flag || prevControllerState == ControllerState.InAir || Mathf.Abs(velocity.y) < 2f)
		{
			groundNormal.y = num - velocity.y;
		}
		else
		{
			if (velocity.x > 0f != groundNormal.x > 0f)
			{
				groundNormal.x *= 0.5f;
			}
			if (velocity.z > 0f != groundNormal.z > 0f)
			{
				groundNormal.z *= 0.5f;
			}
			if (sqrMagnitude > 100f && groundNormal.y < 1f)
			{
				groundNormal.y = 1f;
				mIsLongJump = true;
			}
			groundNormal *= num;
		}
		groundNormal.y += mPendingExtraVelocity;
		if (velocity.y + groundNormal.y >= superJumpForce)
		{
			mIsLongJump = false;
			mIsSuperJump = true;
			if (velocity.y + groundNormal.y >= 23f)
			{
				mIsUltraJump = true;
			}
		}
		if (!flag && velocity.y + groundNormal.y >= maxVelocityY)
		{
			groundNormal.y = maxVelocityY - velocity.y;
		}
		if (mPendingExtraVelocity != 0f)
		{
			if (mSkipJumpForce)
			{
				base.Body.AddForce(new Vector3(0f, mPendingExtraVelocity, 0f), ForceMode.VelocityChange);
			}
			mJumpAssists--;
			mPendingExtraVelocity = 0f;
		}
		if (mSkipJumpForce)
		{
			mSkipJumpForce = false;
		}
		else
		{
			base.Body.AddForce(groundNormal, ForceMode.VelocityChange);
		}
		if (mTick > 0f)
		{
			mTick = 0f;
		}
		Rig.SetRotorBlend(0.9f);
	}

	public void PlaySuperJumpAnim(bool extraFlourishes, bool robotAttached)
	{
		bool flag = mInputDirection != Cordy.InputDirection.None;
		int num = UnityEngine.Random.Range(robotAttached ? 2 : 0, extraFlourishes ? 11 : ((!flag) ? 2 : 3));
		if (num == 0)
		{
			mPlayer.BlendTo("superJump");
		}
		if (num == 1)
		{
			mPlayer.BlendTo("jumpSpin4");
		}
		if (num == 2)
		{
			mPlayer.BlendTo((!flag) ? "spin" : ((mInputDirection != Cordy.InputDirection.Left) ? "jumpSpin7L" : "jumpSpin7R"));
		}
		if (num == 3)
		{
			mPlayer.BlendTo("jumpSpin5");
		}
		if (num == 4)
		{
			mPlayer.BlendTo("jumpSpin6");
		}
		if (num == 5)
		{
			mPlayer.BlendTo("ultraJump");
		}
		if (num == 6 || num == 7 || num == 8 || num == 9)
		{
			mPlayer.BlendTo("spin");
		}
	}

	private void FixedUpdateController()
	{
		Vector3 velocity = mBody.velocity;
		if (mGrounded)
		{
			mPlayer.BlendTo(mMoveState);
			mMoveState.speed = fx.ComputeMoveSpeed();
		}
		else if (velocity.y > 0f)
		{
			AnimationPlayer animationPlayer = mPlayer;
			IAnimationState nextAnimation;
			if (IsSuper)
			{
				IAnimationState animationState = mSuperJump;
				nextAnimation = animationState;
			}
			else if (IsLong)
			{
				IAnimationState animationState = mLongJump;
				nextAnimation = animationState;
			}
			else
			{
				nextAnimation = mJumpState;
			}
			animationPlayer.BlendTo(nextAnimation);
		}
		else
		{
			mPlayer.BlendTo(mFallState);
		}
		if (controllerState == ControllerState.OnGround)
		{
			if (!base.IsGrounded)
			{
				ChangeControllerState(ControllerState.InAir);
			}
		}
		else if (base.IsGrounded && mTick > minimumJumpDuration)
		{
			ChangeControllerState(ControllerState.OnGround);
		}
		if (forceJumpCount > 0 || (controllerState == ControllerState.OnGround && velocity.sqrMagnitude < airControlMaxSpeed * airControlMaxSpeed * jumpiness && (bool)aiTarget && forceStopCount == 0 && forceJumpCount >= 0 && forceInstantBoost == 0))
		{
			Jump();
		}
		if (forceMoveCount + ((controllerState == ControllerState.OnGround || velocity.y > 0f) ? forceInstantBoost : 0) != 0 && forceStopCount == 0)
		{
			mInputDirection = ((forceMoveCount + forceInstantBoost <= 0) ? Cordy.InputDirection.Left : Cordy.InputDirection.Right);
		}
		else if ((bool)aiTarget && forceStopCount == 0)
		{
			Vector3 position = base.Root.position;
			mInputDirection = ((!((aiTarget.position - position).x > 0f)) ? Cordy.InputDirection.Left : Cordy.InputDirection.Right);
		}
		else
		{
			mInputDirection = Cordy.InputDirection.None;
		}
		if (controllerState == ControllerState.OnGround)
		{
			bool flag = false;
			mBoostTimer = Math.Min(mBoostTimer + Time.deltaTime, boostBlendTime);
			Vector3 forward;
			if (mIgnorePlaneCount != 0)
			{
				Vector3 rhs = Vector3.Cross(base.GroundNormal, base.Root.forward);
				forward = Vector3.Cross(base.GroundNormal, rhs);
				if (MathUtil.NearZero(forward.sqrMagnitude))
				{
					forward = Vector3.up;
				}
			}
			else
			{
				forward = -base.Root.forward;
			}
			Quaternion quaternion = Quaternion.LookRotation(forward, base.GroundNormal);
			bool flag2 = false;
			float num = 0f;
			bool flag3 = false;
			if (inputDirection != Cordy.InputDirection.None)
			{
				flag3 = Vector3.Dot(velocity, quaternion * InputVector) < 0f && velocity.sqrMagnitude > 0.5f;
			}
			if (inputDirection == Cordy.InputDirection.Right)
			{
				num = ((!flag3) ? (0f - forceXAccelerate) : (0f - forceXDecelerateTurning));
				flag2 = flag3;
			}
			else if (inputDirection == Cordy.InputDirection.Left)
			{
				num = ((!flag3) ? forceXAccelerate : forceXDecelerateTurning);
				flag2 = flag3;
			}
			else
			{
				bool flag4 = Vector3.Dot(velocity, quaternion * base.Root.right) < 0f;
				float num2 = Mathf.Lerp(forceXDecelerateSlow, forceXDecelerateFast, Mathf.InverseLerp(0f, naturalMaxSpeed, velocity.magnitude));
				num = ((!flag4) ? (0f - num2) : num2);
				flag2 = true;
			}
			if (flag2 && (!flag3 || velocity.sqrMagnitude > 25f))
			{
				mBoostTimer = 0f;
			}
			Vector3 vector = Vector3.Cross(base.GroundNormal, base.Root.forward);
			Vector3 vector2 = num * vector;
			vector *= Mathf.Sign(num);
			vector2.x *= 2f;
			vector2 *= Time.deltaTime;
			if (flag2 && mIgnorePlaneCount != 0)
			{
				vector2.z -= velocity.z;
			}
			Vector3 vector3 = velocity;
			vector3.y = 0f;
			float sqrMagnitude = vector3.sqrMagnitude;
			Vector3 vector4 = vector3 + vector2;
			vector4.y = 0f;
			float sqrMagnitude2 = vector4.sqrMagnitude;
			if (sqrMagnitude2 > sqrMagnitude && sqrMagnitude2 > naturalMaxSpeed * naturalMaxSpeed)
			{
				if (sqrMagnitude <= naturalMaxSpeed * naturalMaxSpeed)
				{
					Vector3 vector5 = vector3.normalized * naturalMaxSpeed - vector3;
					vector2.x = vector5.x;
					vector2.z = vector5.z;
				}
				else
				{
					vector2.x = 0f;
					vector2.z = 0f;
				}
			}
			if (!magnetOn)
			{
				float num3 = Mathf.Clamp01(Mathf.InverseLerp(-0.5f, 0.5f, vector.y));
				float num4 = Mathf.Lerp(slopeBoostDown.maxSpeed, slopeBoostUp.maxSpeed, num3);
				float sqrMagnitude3 = velocity.sqrMagnitude;
				num4 = slopeBoostUp.maxSpeed;
				if (sqrMagnitude3 < num4 * num4)
				{
					float num5 = Vector3.Dot(base.GroundNormal, Vector3.up);
					float to = ((!(num3 < 0.5f)) ? Mathf.Lerp(1f, slopeBoostUp.multifier, (num3 - 0.5f) * 2f) : Mathf.Lerp(slopeBoostDown.multifier, 1f, num3 * 2f));
					float t = mBoostTimer / boostBlendTime;
					vector2 = vector2 * (num5 * num5) * Mathf.Lerp(1f, to, t);
				}
			}
			Vector3 vector6 = vector3 + vector2;
			vector6.y = 0f;
			float sqrMagnitude4 = vector6.sqrMagnitude;
			if (sqrMagnitude4 > sqrMagnitude && sqrMagnitude4 > slopeMaxSpeed * slopeMaxSpeed)
			{
				if (sqrMagnitude <= slopeMaxSpeed * slopeMaxSpeed)
				{
					Vector3 vector7 = vector3.normalized * slopeMaxSpeed - vector3;
					vector2.x = vector7.x;
					vector2.z = vector7.z;
				}
				else
				{
					vector2.x = 0f;
					vector2.z = 0f;
				}
			}
			if (flag2 && Vector3.Dot(velocity, velocity + vector2) <= 0.01f)
			{
				vector2 = -velocity;
				flag = true;
			}
			if (forceInstantBoost != 0 && !flag2)
			{
				float magnitude = velocity.magnitude;
				if (magnitude < 20f)
				{
					vector2 = velocity * (20f / magnitude - 1f);
				}
			}
			if (base.IsGrounded)
			{
				if (magnetOn)
				{
					Vector3 force = -base.GroundNormal * Physics.gravity.magnitude;
					base.Body.AddForce(force, ForceMode.Force);
				}
				else
				{
					float t2 = (magnetOn ? 1f : ((!flag2) ? 0.1f : 0f));
					Vector3 gravity = Physics.gravity;
					Vector3 to2 = Quaternion.FromToRotation(Vector3.up, base.GroundNormal) * Physics.gravity;
					Vector3 force2 = MathUtil.Lerp(gravity, to2, t2);
					base.Body.AddForce(force2, ForceMode.Force);
					Vector3 normalized = force2.normalized;
					vector2 -= normalized * Vector3.Dot(vector2, normalized);
				}
				vector2 -= base.GroundNormal * Vector3.Dot(velocity, base.GroundNormal);
			}
			base.Body.AddForce(vector2, ForceMode.VelocityChange);
			if (!magnetOn && base.GroundNormal.y <= 0.48f && (base.GroundNormal.y <= -0.0001f || base.Body.velocity.y < 0f))
			{
				ChangeControllerState(ControllerState.InAir);
				base.GroundNormal = Vector3.up;
				if (MathUtil.Abs(num) > 0.01f)
				{
					Vector3 vector8 = Vector3.Cross(Vector3.up, base.Root.forward);
					Vector3 to3 = vector8 * (base.Body.velocity.magnitude * Mathf.Sign(num));
					base.Body.velocity = Vector3.Slerp(base.Body.velocity, to3, 0.6f);
				}
			}
			if ((!flag || base.Body.isKinematic) && !flag && base.Body.isKinematic)
			{
				base.Body.isKinematic = false;
				base.Body.WakeUp();
			}
			if (mMoveState.speed >= 0.5f || base.GroundNormal.y < 0.93f)
			{
				Rig.SetRotorTarget(Vector3.zero, Quaternion.Inverse(quaternion));
			}
			else
			{
				Rig.ResetRotorTarget();
			}
			FaceInputFacing();
			return;
		}
		bool flag5 = velocity.y > 0f;
		float deltaTime = Time.deltaTime;
		mTick += deltaTime;
		if (inputDirection != Cordy.InputDirection.None)
		{
			Vector3 vector9 = ((!flag5) ? fallAirControl : airControl) * InputVector;
			vector9 *= deltaTime;
			Vector3 velocity2 = base.Body.velocity;
			float y = velocity2.y;
			velocity2.y = 0f;
			if (mTick > airControlDragStartTime && flag5)
			{
				Vector3 vector10 = velocity2 * Ease.AdjustRate(airControlDragFactor, deltaTime);
				vector9 -= vector10;
			}
			float num6 = ((!flag5) ? fallAirControlMaxSpeed : airControlMaxSpeed);
			if (mIsLongJump && flag5)
			{
				num6 *= MathUtil.RescaleClamped(y, -8f, 8f, 2.8f, 1.5f);
			}
			float sqrMagnitude5 = velocity2.sqrMagnitude;
			float sqrMagnitude6 = (velocity2 + vector9).sqrMagnitude;
			if (sqrMagnitude6 > sqrMagnitude5 && sqrMagnitude6 > num6 * num6)
			{
				vector9 = ((!(sqrMagnitude5 <= num6 * num6)) ? Vector3.zero : (velocity2.normalized * num6 - velocity2));
			}
			base.Body.AddForce(vector9, ForceMode.VelocityChange);
		}
		else
		{
			Vector3 force3 = airControl * InputVector;
			force3 *= deltaTime;
			Vector3 velocity3 = base.Body.velocity;
			velocity3.y = 0f;
			force3 -= velocity3 * Ease.AdjustRate((!flag5) ? fallAirControlDragFactor : airControlStopFactor, deltaTime);
			base.Body.AddForce(force3, ForceMode.VelocityChange);
			if (base.TimeSinceGrounded > 0.25f)
			{
				TryEdgeSticking();
			}
		}
		FaceInputFacing();
	}

	private void FaceInputFacing()
	{
		if (inputDirection == Cordy.InputDirection.Right)
		{
			fx.LockTurnAt(-1f);
		}
		else if (inputDirection == Cordy.InputDirection.Left)
		{
			fx.LockTurnAt(1f);
		}
		else
		{
			fx.LockTurnAt(0f);
		}
	}

	private void ChooseAITarget()
	{
		Vector3 position = base.Root.position;
		if ((bool)aiTarget)
		{
			if ((position - aiTarget.position).sqrMagnitude > aiTargetRadius * aiTargetRadius)
			{
				return;
			}
			allWaypoints.Remove(aiTarget);
			aiTarget = null;
		}
		int num = -1;
		float num2 = float.MaxValue;
		int count = allWaypoints.Count;
		for (int i = 0; i < count; i++)
		{
			Transform transform = allWaypoints[i];
			float sqrMagnitude = (position - transform.position).sqrMagnitude;
			if (sqrMagnitude < num2)
			{
				num2 = sqrMagnitude;
				num = i;
			}
		}
		if (num >= 0)
		{
			aiTarget = allWaypoints[num];
		}
		else if (chaseCordy)
		{
			aiTarget = Cordy.Inst.Root;
		}
		else if (!mPlayedHappyTrack)
		{
			mPlayedHappyTrack = true;
			if ((bool)faceFlash && happyTrack != -1)
			{
				faceFlash.PlayTrack(happyTrack, 1f, LoopType.Loop);
			}
			fx.SetIdleWeight(1f);
		}
	}

	private void OnTriggerEnter(Collider c)
	{
		if (c.CompareTag("Kill"))
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	public void Hide(Dispatcher sender = null)
	{
		Camera.main.cullingMask &= -2049;
	}

	public void Show(Dispatcher sender = null)
	{
		Camera.main.cullingMask |= 2048;
	}

	private void WeakPointDestroyed()
	{
		base.enabled = false;
		UpdateMgr.Inst.StartSequence(null, DoKillSequence(destroyByWeakpoint), SequenceType.Normal, true);
		StunTrigger[] array = stunTriggers;
		foreach (StunTrigger stunTrigger in array)
		{
			stunTrigger.transform.gameObject.SetActive(false);
		}
	}
}
