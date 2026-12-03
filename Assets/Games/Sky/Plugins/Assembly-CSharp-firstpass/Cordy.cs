using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CordyStatus))]
public class Cordy : CharacterBody
{
	public enum InputDirection
	{
		None = 0,
		Left = 1,
		Right = 2
	}

	[Serializable]
	public class InertParams
	{
		public float groundCheck = 0.05f;
	}

	private struct ControllerRequest
	{
		public ICordyController controller;

		public bool force;
	}

	public delegate void ControllerEvent(ICordyController prev, ICordyController next);

	public InertParams inert;

	public Iris irisPrefab;

	public bool hasGrabPowerup;

	private static Cordy cInst;

	private CordyRig mRig;

	private CordyStatus mStatus;

	private Collider mCollider;

	private CordyThrow mThrow;

	private ICordyController mCurrentController;

	private ICordyController mLastRequestedController;

	private List<ControllerRequest> mNextControllers;

	private Vector3 mRelativeVelocityFromGround = Vector3.zero;

	private bool mSnapToPlane = true;

	private Sensor mSensor;

	private Vector3 mSpawnPosition;

	private Vector3 mSpawnDirection;

	private bool mInert;

	private float mInertSpeed;

	private InputDirection mInputDirection;

	private float mInputDirectionAnalog;

	private int mInputNoneCount;

	private int mRegisteredInputCount;

	private bool mInputJump;

	private int mInputNoJumpCount;

	private bool mInputAction;

	private int mInputNoActionCount;

	private bool mIsStarted;

	private float mMaxCordyY;

	[NonSerialized]
	public bool IsDying;

	[NonSerialized]
	public bool WasDying;

	private bool inPreDeathSlomo;

	public bool Boosting
	{
		get
		{
			return Volt.Inst != null && Volt.Inst.Boosting;
		}
	}

	public bool IsStarted
	{
		get
		{
			return mIsStarted;
		}
	}

	public InputDirection inputDirection
	{
		get
		{
			return mInputDirection;
		}
		set
		{
			if (value != InputDirection.None)
			{
				mInputDirection = value;
				return;
			}
			mInputNoneCount++;
			if (mInputNoneCount == mRegisteredInputCount)
			{
				mInputDirection = InputDirection.None;
			}
		}
	}

	public float inputDirectionAnalog
	{
		get
		{
			return mInputDirectionAnalog;
		}
		set
		{
			mInputDirectionAnalog = value;
		}
	}

	public bool JumpHeld
	{
		get
		{
			return mInputJump;
		}
		set
		{
			if (value)
			{
				mInputJump = value;
				return;
			}
			mInputNoJumpCount++;
			if (mInputNoJumpCount == mRegisteredInputCount)
			{
				mInputJump = false;
			}
		}
	}

	public bool ActionHeld
	{
		get
		{
			return mInputAction;
		}
		set
		{
			if (value)
			{
				mInputAction = value;
				return;
			}
			mInputNoActionCount++;
			if (mInputNoActionCount == mRegisteredInputCount)
			{
				mInputAction = false;
			}
		}
	}

	public static Cordy Inst
	{
		get
		{
			return cInst;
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

	public CordyStatus Status
	{
		get
		{
			return mStatus;
		}
	}

	public CordyThrow Throw
	{
		get
		{
			return mThrow;
		}
	}

	public ICordyController CurrentController
	{
		get
		{
			return mCurrentController;
		}
	}

	public ICordyController RequestedController
	{
		get
		{
			ICordyController result;
			if (mLastRequestedController == null)
			{
				ICordyController cordyController = mCurrentController;
				result = cordyController;
			}
			else
			{
				result = mLastRequestedController;
			}
			return result;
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
			case InputDirection.Left:
				return mRoot.right;
			case InputDirection.Right:
				return -mRoot.right;
			default:
				return Vector3.zero;
			}
		}
	}

	public event ControllerEvent onControllerDidChange;

	public event Delegates.Action onLeftTurn;

	public event Delegates.Action onRightTurn;

	public void RunToTheRight(Dispatcher sender)
	{
		inputDirection = InputDirection.Right;
	}

	public void RunToTheLeft(Dispatcher sender)
	{
		inputDirection = InputDirection.Left;
	}

	public void StopRunning(Dispatcher sender)
	{
		inputDirection = InputDirection.None;
	}

	public void EnableInert(bool flag)
	{
		if (mInert != flag)
		{
			mInert = flag;
			if (mInert)
			{
				mBody.isKinematic = true;
				EnableCollision(false);
				mInertSpeed = 0f;
			}
			else
			{
				mBody.isKinematic = false;
				EnableCollision(true);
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

	public void EnableCollisionNew(bool enable)
	{
		if (enable && base.gameObject.layer != 11)
		{
			Transform[] componentsInChildren = GetComponentsInChildren<Transform>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].gameObject.layer = 11;
			}
		}
		else if (!enable && base.gameObject.layer != 8)
		{
			Transform[] componentsInChildren2 = GetComponentsInChildren<Transform>();
			for (int j = 0; j < componentsInChildren2.Length; j++)
			{
				componentsInChildren2[j].gameObject.layer = 8;
			}
		}
	}

	public void RegisterInputModule()
	{
		mRegisteredInputCount++;
	}

	public T GetController<T>() where T : MonoBehaviour, ICordyController
	{
		return GetComponent<T>();
	}

	public void RequestController<T>() where T : MonoBehaviour, ICordyController
	{
		RequestController<T>(false);
	}

	public void RequestController<T>(bool force) where T : MonoBehaviour, ICordyController
	{
		ICordyController controller = GetController<T>();
		if (controller != null)
		{
			RequestController(controller, force);
		}
	}

	public void RequestController(ICordyController next, bool force)
	{
		if ((mLastRequestedController != null || mCurrentController != next) && next != mLastRequestedController)
		{
			mLastRequestedController = next;
			ControllerRequest item = default(ControllerRequest);
			item.controller = next;
			item.force = force;
			mNextControllers.Add(item);
		}
	}

	public void SaveSpawnPoint()
	{
		mSpawnPosition = mRoot.position;
		mSpawnDirection = GetPlane().normal;
	}

	public float GetCurrentDespawnHeight()
	{
		float previousLowestY = SceneMgr.Inst.previousLowestY;
		return MathUtil.Min(previousLowestY, MathUtil.Max(8f, mMaxCordyY + SceneMgr.Inst.GetDespawnDistByDifficulty()));
	}

	public bool CheckDeath()
	{
		WasDying = IsDying;
		IsDying = CurrentController is CordyDie;
		if (IsDying)
		{
			SetPreDeathSlomo(false);
			return true;
		}
		float y = base.Root.localPosition.y;
		if (y > 100f && mBody.velocity.y > 1f && base.HiddenVelocity.y < 1f && CordyInput.Inst.enabled && MathUtil.Abs(mBody.position.z) < 2f)
		{
			ResumeData.Inst.SaveNewResumeHeight(y);
		}
		if (y > mMaxCordyY)
		{
			mMaxCordyY = y;
		}
		float currentDespawnHeight = GetCurrentDespawnHeight();
		if (y < currentDespawnHeight)
		{
			if (mBody.velocity.y >= -0.0001f && y > 8f)
			{
				if (Volt.Inst == null || (!Volt.Inst.Charging && !Volt.Inst.Boosting))
				{
					SceneMgr.Inst.previousLowestY = MathUtil.Min(SceneMgr.Inst.previousLowestY, y - 1f);
				}
			}
			else
			{
				IsDying = true;
				float num = MathUtil.Max(8f, currentDespawnHeight - 15f);
				if (y < num)
				{
					if (!Boosting)
					{
						if (Purchase.Inst.EmergencyBoosters <= 0 || !Volt.Inst.EmergencyBoost())
						{
							RequestController<CordyDie>();
							mMaxCordyY = 0f;
							if (TitleSequence.Inst != null)
							{
								TitleSequence.Inst.OnDeathStarted();
							}
							CordyStatus.Inst.OnDeathStarted();
							Volt.Inst.ClearCoolDown();
							SceneMgr.Inst.previousLowestY = float.NegativeInfinity;
							PauseUI.Inst.disableUI = true;
							return true;
						}
						Purchase.Inst.EmergencyBoosters--;
						FlurryHelper.Inst.bubbleUsedThisSession++;
						FlurryHelper.Inst.flurryLogEvent("Gameplay_BubbleUsed", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.AverageHeight(), FlurryHelper.Inst.RecordHeight(), FlurryHelper.Inst.Boosters(), FlurryHelper.Inst.Blasters(), FlurryHelper.Inst.Bubbles(), FlurryHelper.Inst.BubbleUsedThisGame(), FlurryHelper.Inst.BubbleUsedLifetime(), FlurryHelper.Inst.LastLoadedTrackerName()));
						if (!HUD.Inst.showingEmergencyBubbleIndicator)
						{
							UpdateMgr.Inst.StartSequence(null, HUD.Inst.ShowEmergencyBubble(), SequenceType.RealTime);
						}
						SetPreDeathSlomo(false);
					}
					else
					{
						SetPreDeathSlomo(false);
					}
				}
				else
				{
					if (ResumeData.Inst.resume)
					{
						ResumeData.Inst.resume = false;
						ResumeData.Inst.Save();
					}
					SetPreDeathSlomo(Volt.Inst.CanChargeNow);
				}
			}
		}
		else
		{
			SetPreDeathSlomo(false);
		}
		return false;
	}

	private void SetPreDeathSlomo(bool on)
	{
		if (inPreDeathSlomo != on)
		{
			inPreDeathSlomo = on;
			if (inPreDeathSlomo)
			{
				Time.timeScale = 0.3f;
				HUD.Inst.ArrowFlash(0f);
			}
			else
			{
				Time.timeScale = 1f;
			}
		}
	}

	public void RegisterCordySFX(bool boolean)
	{
		BroadcastMessage((!boolean) ? "OnCordySFXOff" : "OnCordySFXOn", Inst, SendMessageOptions.DontRequireReceiver);
	}

	public static Cordy GetFromCollider(Collider c)
	{
		return c.attachedRigidbody.GetComponent<Cordy>();
	}

	protected override void Awake()
	{
		if ((bool)cInst)
		{
			Debug.LogError("there are multiple cordy instance");
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		cInst = this;
		base.Awake();
		mRig = SceneHelper.FastGetComponentInChildren<CordyRig>(this);
		mStatus = GetComponent<CordyStatus>();
		mThrow = GetComponent<CordyThrow>();
		mCollider = SceneHelper.FastGetComponentInChildren<CapsuleCollider>(this);
		mSensor = SceneHelper.FastGetComponentInChildren<Sensor>(this);
	}

	private void Start()
	{
		mSpawnPosition = mRoot.position;
		mSpawnDirection = GetPlane().normal;
		mNextControllers = new List<ControllerRequest>();
		MonoBehaviour[] components = GetComponents<MonoBehaviour>();
		foreach (MonoBehaviour monoBehaviour in components)
		{
			if (monoBehaviour is ICordyController)
			{
				ICordyController cordyController = monoBehaviour as ICordyController;
				cordyController.InitializeController(this);
			}
		}
		mCurrentController = GetController<CordyFreefall>();
		mCurrentController.EnterController(null);
		BroadcastMessage("OnCordyStarted", this, SendMessageOptions.DontRequireReceiver);
		RegisterCordySFX(Options.Inst.soundOn);
		mIsStarted = true;
	}

	private void LateUpdate()
	{
		mInputNoneCount = 0;
		mInputNoJumpCount = 0;
		mInputNoActionCount = 0;
	}

	protected override void FixedUpdate()
	{
		base.FixedUpdate();
		if (mSnapToPlane)
		{
			Snap();
		}
		CapSpeed();
		HandleControllerChange();
		mCurrentController.FixedUpdateController();
		Vector3 velocity = mBody.velocity;
		UpdateGrounded();
		if (base.JustDidEdgeStick)
		{
			CordyCamera component = GetComponent<CordyCamera>();
			component.TemporarilyOffsetBy(velocity * Time.deltaTime);
		}
		bool flag = false;
		if (((!mGrounded && mGroundDistance < 0.4f) || mGroundDistance < 0f) && mCurrentController is CordyWalk)
		{
			flag = true;
			mGrounded = true;
		}
		if ((mInert && mGroundDistance >= inert.groundCheck) || flag)
		{
			Vector3 position = mBody.position;
			mInertSpeed += Time.deltaTime * Physics.gravity.y;
			float num = 0f - mGroundDistance;
			if (mGroundDistance >= 0f)
			{
				num = Mathf.Max(num, mInertSpeed * Time.deltaTime);
			}
			position.y += num;
			mBody.MovePosition(position);
		}
		CheckDeath();
	}

	private IEnumerator HackReloadLevel()
	{
		Iris irisOut = UnityEngine.Object.Instantiate(irisPrefab) as Iris;
		irisOut.type = IrisType.TransitionOut;
		irisOut.waitAfterFrames = 4f;
		irisOut.destroyOnComplete = false;
		while (!irisOut.done)
		{
			yield return null;
		}
		MetagameHelper.LoadLevel("csky_title");
	}

	private void OnDestroy()
	{
		if (cInst == this)
		{
			cInst = null;
		}
	}

	private IEnumerator Respawn()
	{
		Iris irisOut = UnityEngine.Object.Instantiate(irisPrefab) as Iris;
		irisOut.type = IrisType.TransitionOut;
		irisOut.waitAfterFrames = 4f;
		while (!irisOut.done)
		{
			yield return null;
		}
		mBody.position = mSpawnPosition;
		mBody.rotation = Quaternion.LookRotation(mSpawnDirection);
		ClearVelocity();
		SetPlaneNoSideEffects(new Plane(mSpawnDirection, mSpawnPosition));
		CordyCamera camera = GetComponent<CordyCamera>();
		camera.ResetEasing();
		yield return new WaitForSeconds(1f);
		Iris irisIn = UnityEngine.Object.Instantiate(irisPrefab) as Iris;
		irisIn.type = IrisType.TransitionIn;
	}

	public void SetPlaneNoSideEffects(Plane plane)
	{
		base.SetPlane(plane);
	}

	public override void SetPlane(Plane plane, bool force = false)
	{
		Plane plane2 = GetPlane();
		base.SetPlane(plane, force);
		Vector3 vector = Vector3.Cross(plane2.normal, plane.normal);
		if (!(Mathf.Abs(vector.y) > 0.2f))
		{
			return;
		}
		if (vector.y > 0f)
		{
			if (onLeftTurn != null)
			{
				onLeftTurn();
			}
		}
		else if (onRightTurn != null)
		{
			onRightTurn();
		}
	}

	protected override bool CanLandOn(Collider c, Rigidbody body)
	{
		if (!base.CanLandOn(c, body))
		{
			return false;
		}
		if (c.CompareTag("NPC"))
		{
			Crabot component = c.GetComponent<Crabot>();
			if (component != null)
			{
				return component.status == Crabot.Status.Stunned;
			}
		}
		return true;
	}

	private void HandleControllerChange()
	{
		while (mNextControllers.Count != 0)
		{
			ControllerRequest controllerRequest = mNextControllers[0];
			mNextControllers.RemoveAt(0);
			ICordyController controller = controllerRequest.controller;
			if (controller != mCurrentController && controller.AsBehaviour.enabled && (controllerRequest.force || (controller.CanEnterController(mCurrentController) && mCurrentController.CanLeaveController(controller))))
			{
				ICordyController prev = mCurrentController;
				mCurrentController.LeaveController(controller);
				controller.EnterController(mCurrentController);
				mCurrentController = controller;
				if (onControllerDidChange != null)
				{
					onControllerDidChange(prev, controller);
				}
				break;
			}
		}
		if (mNextControllers.Count == 0)
		{
			mLastRequestedController = null;
		}
	}
}
