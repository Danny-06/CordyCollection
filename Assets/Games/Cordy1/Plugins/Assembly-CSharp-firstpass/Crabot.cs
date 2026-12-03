using UnityEngine;

[RequireComponent(typeof(Outlet))]
public class Crabot : CharacterBody, IThrowable, IGravitySocketPullee
{
	public enum Status
	{
		Moving = 0,
		Stunned = 1,
		FlippedOver = 2
	}

	public Status status;

	public bool canBeStunned = true;

	public bool flipOnStun;

	public bool isStatic;

	public float movingSpeed = 1f;

	public float playerTrampolineFactor = 1f;

	public float stunTimeout = 5f;

	public float movingForceLimit = 5f;

	private Collider mCollider;

	private Sensor mSensor;

	private CrabotRig mRig;

	private Outlet mOutlet;

	private float mStunTimer;

	private float mTimeFromLastThrow;

	private float mMovingDirectionSign = 1f;

	private float mFlipCoolDown = -1f;

	private Plug mPlug;

	private Vector3 mPlugOffset;

	private ThrowHelper mThrowHelper;

	private bool mThrown;

	private bool isFrozen;

	private Vector3 mThrowDirection;

	private CrabotFX mFX;

	public CrabotRig Rig
	{
		get
		{
			return mRig;
		}
	}

	public float MovementDirectionSign
	{
		get
		{
			return mMovingDirectionSign;
		}
	}

	public Collider Collider
	{
		get
		{
			return mCollider;
		}
	}

	public Sensor Sensor
	{
		get
		{
			return mSensor;
		}
	}

	public new bool IsGrounded
	{
		get
		{
			return mGrounded || isFrozen;
		}
	}

	public event Callback onStunned;

	public event Callback onFlipped;

	public event Callback onUnflipped;

	public event Callback onUnstunned;

	public event Callback onTurnAround;

	void IGravitySocketPullee.AddForce(Vector3 force)
	{
		mBody.AddForce(force, ForceMode.Acceleration);
	}

	void IGravitySocketPullee.Freeze(Vector3 position, bool disablePlaneConstraints)
	{
		if (!mBody.isKinematic)
		{
			mBody.isKinematic = true;
		}
		isFrozen = true;
		mBody.position = position;
	}

	Vector3 IGravitySocketPullee.GetPosition()
	{
		return mBody.position;
	}

	bool IGravitySocketPullee.IsPullable()
	{
		if (!mBody || !mOutlet.enabled)
		{
			return false;
		}
		return true;
	}

	PlaneBody IThrowable.AsPlaneBody()
	{
		return this;
	}

	GameObject IThrowable.GetColliderGroup()
	{
		return mCollider.gameObject;
	}

	bool IThrowable.CanPull()
	{
		return status == Status.FlippedOver;
	}

	void IThrowable.BeginPull(Plug plug)
	{
		isFrozen = false;
		mThrowHelper = new ThrowHelper(this);
		mPlug = plug;
		mPlugOffset = mRoot.position - mPlug.Position;
		mRig.EnableRotor(false);
	}

	void IThrowable.BeganPull()
	{
		mThrowHelper.OnBeganPull();
	}

	bool IThrowable.BeginLift()
	{
		if (mThrowHelper.OnLift(-0.2f))
		{
			mPlug = null;
			PhysicsHelper.DisableCollisionsBetweenObjects(base.gameObject, Cordy.Inst.gameObject, true);
			return true;
		}
		return false;
	}

	void IThrowable.Throw(Vector3 direction)
	{
		mTimeFromLastThrow = 0f;
		mThrown = true;
		mThrowDirection = direction;
		mRig.EnableRotor(true);
		PhysicsHelper.DisableCollisionsBetweenObjects(base.gameObject, Cordy.Inst.gameObject, false);
	}

	public void ReverseDirection(Dispatcher sender)
	{
		mMovingDirectionSign = 0f - mMovingDirectionSign;
		if (onTurnAround != null)
		{
			onTurnAround(this);
		}
	}

	public void ToggleCanBeStunned(Dispatcher sender)
	{
		canBeStunned = !canBeStunned;
	}

	public void Stun(Dispatcher sender)
	{
		if (canBeStunned && status != Status.Stunned)
		{
			status = Status.Stunned;
			mStunTimer = stunTimeout;
			if (onStunned != null)
			{
				onStunned(this);
			}
		}
	}

	public void Unstun(Dispatcher sender)
	{
		if (status == Status.Stunned)
		{
			status = Status.Moving;
			mBody.isKinematic = isStatic || isFrozen;
			mStunTimer = 0f;
			if (onUnstunned != null)
			{
				onUnstunned(this);
			}
		}
	}

	public void Flip(Dispatcher sender)
	{
		if (!(mFlipCoolDown < 0f))
		{
			return;
		}
		if (status == Status.FlippedOver)
		{
			status = Status.Moving;
			mOutlet.enabled = false;
			mBody.isKinematic = isStatic || isFrozen;
			if (onUnflipped != null)
			{
				onUnflipped(this);
			}
		}
		else if (canBeStunned)
		{
			status = Status.FlippedOver;
			mOutlet.enabled = true;
			if (onFlipped != null)
			{
				onFlipped(this);
			}
		}
		mFlipCoolDown = 0.5f;
	}

	public void SetSpeed(float speed)
	{
		movingSpeed = speed;
	}

	private void OnBecomeVisible()
	{
		if ((bool)mFX)
		{
			mFX.Hack();
		}
	}

	private void Start()
	{
		mBody.isKinematic = isStatic;
		mRig = GetComponentInChildren<CrabotRig>();
		mCollider = mRoot.Find("Body").GetComponent<Collider>();
		mSensor = GetComponentInChildren<Sensor>();
		mSensor.onEnter += OnEnterSensor;
		mOutlet = GetComponent<Outlet>();
		mOutlet.enabled = false;
		ApplyConstraint();
		BroadcastMessage("OnCrabotStarted", SendMessageOptions.DontRequireReceiver);
		mFX = GetComponentInChildren<CrabotFX>();
		AutoActivatorOnVisibility component = GetComponent<AutoActivatorOnVisibility>();
		if (component != null)
		{
			component.onBecameVisible += OnBecomeVisible;
		}
	}

	private void OnEnterSensor(Collider c)
	{
		if (!canBeStunned || !(mTimeFromLastThrow > 0.5f) || !IsGrounded)
		{
			return;
		}
		Rigidbody attachedRigidbody = c.attachedRigidbody;
		if (!(attachedRigidbody != null))
		{
			return;
		}
		Cordy component = attachedRigidbody.GetComponent<Cordy>();
		if (component != null && (component.CurrentController is CordyFreefall || component.Body.position.y > mBody.position.y + 0.3f || (component.CurrentController is CordyWalk && ((CordyWalk)component.CurrentController).IsAtBreakSpeed())))
		{
			if (flipOnStun)
			{
				Flip(null);
				component.GetController<CordyJump>().SuperJump(false, playerTrampolineFactor);
			}
			else if (status != Status.Stunned)
			{
				Stun(null);
				component.GetController<CordyJump>().SuperJump(false, playerTrampolineFactor);
			}
		}
	}

	protected override void FixedUpdate()
	{
		base.FixedUpdate();
		mTimeFromLastThrow += Time.deltaTime;
		if (!mBody.isKinematic)
		{
			Snap();
			CapSpeed();
			UpdateGrounded();
		}
		if (mThrown)
		{
			if (mThrowHelper != null)
			{
				mThrowHelper.OnThrow();
				mThrowHelper.Dispose();
				mThrowHelper = null;
			}
			mBody.velocity = 10f * Vector3.Slerp(mThrowDirection, Vector3.up, 0.5f) + Cordy.Inst.Body.velocity;
			CapSpeed();
		}
		mThrown = false;
		if (mBody.isKinematic && !IsGrounded)
		{
			mBody.position += Time.deltaTime * Physics.gravity;
		}
		switch (status)
		{
		case Status.Moving:
			if (IsGrounded && !mBody.isKinematic)
			{
				Vector3 vector = mMovingDirectionSign * movingSpeed * mGroundTangent;
				Vector3 force = vector - mBody.velocity;
				if (force.sqrMagnitude > movingForceLimit * movingForceLimit)
				{
					force.Normalize();
					force *= movingForceLimit;
				}
				mBody.AddForce(force, ForceMode.VelocityChange);
			}
			break;
		case Status.Stunned:
			UpdateStunTimer();
			break;
		case Status.FlippedOver:
			break;
		}
	}

	private void Update()
	{
		if ((bool)mPlug)
		{
			mRoot.position = mPlug.Root.position + mPlugOffset;
		}
		if (mFlipCoolDown > 0f)
		{
			mFlipCoolDown -= Time.deltaTime;
		}
	}

	private void OnDestroy()
	{
		if (mThrowHelper != null)
		{
			mThrowHelper.Dispose();
			mThrowHelper = null;
		}
	}

	private void UpdateStunTimer()
	{
		if (mStunTimer > 0f)
		{
			mStunTimer -= Time.deltaTime;
			if (mStunTimer < 0f)
			{
				Unstun(null);
			}
		}
	}
}
