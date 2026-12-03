using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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

	public static Cordy Inst;

	private CordyRig mRig;

	private Collider mCollider;

	private CordyThrow mThrow;

	private CordyCamera mCamera;

	private ICordyController mCurrentController;

	private ICordyController mLastRequestedController;

	private MonoBehaviour mCurrentControllerMB;

	private List<ControllerRequest> mNextControllers;

	private Vector3 mRelativeVelocityFromGround = Vector3.zero;

	private bool mSnapToPlane = true;

	private Sensor mSensor;

	private Vector3 mSpawnPosition;

	private Vector3 mSpawnDirection;

	private SpawnPoint mSpawnPoint;

	[NonSerialized]
	public bool respawning;

	[NonSerialized]
	public bool attachingRobot;

	[NonSerialized]
	public bool hitSpawnPoint;

	[NonSerialized]
	public MaterialSwitchTrigger activeMaterialSwitchTrigger;

	private bool mInert;

	private bool mFreeze;

	private InputDirection mInputDirection;

	private float mInputDirectionAnalog;

	[NonSerialized]
	private int mInputNoneCount;

	[NonSerialized]
	private int mRegisteredInputCount;

	[NonSerialized]
	private bool mIsStarted;

	[NonSerialized]
	public bool IsDying;

	[NonSerialized]
	public bool WasDying;

	private bool inPreDeathSlomo;

	[NonSerialized]
	public bool smashOn;

	[NonSerialized]
	public bool magnetOn;

	[NonSerialized]
	public bool copterOn;

	[NonSerialized]
	public Transform origParent;

	[NonSerialized]
	public Vector3 origLocalPos;

	[NonSerialized]
	public Cordy swapTarget;

	[NonSerialized]
	public CordyFreefall controller_freefall;

	[NonSerialized]
	public CordyJump controller_jump;

	[NonSerialized]
	public CordyPuppet controller_puppet;

	[NonSerialized]
	public CordyStunned controller_stunned;

	[NonSerialized]
	public CordyWalk controller_walk;

	[NonSerialized]
	public CordySwing controller_swing;

	private bool controllersCached;

	public bool hasGrabPowerup
	{
		get
		{
			return true;
		}
	}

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
			return ButtonMgr.Inst.jumpButton.IsPressed;
		}
	}

	public bool ActionHeld
	{
		get
		{
			return ButtonMgr.Inst.actionButton.IsPressed;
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

	public CordyThrow Throw
	{
		get
		{
			return mThrow;
		}
	}

	public CordyCamera cordyCamera
	{
		get
		{
			return mCamera;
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
			}
			else
			{
				mBody.isKinematic = false;
			}
		}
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

	public void RegisterInputModule()
	{
		mRegisteredInputCount++;
	}

	public T GetController<T>() where T : MonoBehaviour, ICordyController
	{
		if (controllersCached)
		{
			Type typeFromHandle = typeof(T);
			if (typeFromHandle == typeof(CordyFreefall))
			{
				return (T)(MonoBehaviour)controller_freefall;
			}
			if (typeFromHandle == typeof(CordyJump))
			{
				return (T)(MonoBehaviour)controller_jump;
			}
			if (typeFromHandle == typeof(CordyPuppet))
			{
				return (T)(MonoBehaviour)controller_puppet;
			}
			if (typeFromHandle == typeof(CordyStunned))
			{
				return (T)(MonoBehaviour)controller_stunned;
			}
			if (typeFromHandle == typeof(CordyWalk))
			{
				return (T)(MonoBehaviour)controller_walk;
			}
			if (typeFromHandle == typeof(CordySwing))
			{
				return (T)(MonoBehaviour)controller_swing;
			}
		}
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
		mSpawnPoint = null;
	}

	public void SetSpawnPoint(Dispatcher sender)
	{
		Transform transform = ((!sender) ? mRoot : sender.transform);
		mSpawnPosition = transform.position;
		mSpawnDirection = GetPlane().normal;
		SpawnPoint oldSpawnPoint = mSpawnPoint;
		mSpawnPoint = transform.GetComponent<SpawnPoint>();
		hitSpawnPoint = true;
		SpawnPoint.OnSwitchedActiveSpawnPoint(oldSpawnPoint, mSpawnPoint);
	}

	public Vector3 GetSpawnPos()
	{
		return mSpawnPosition;
	}

	public void RegisterCordySFX(bool boolean)
	{
		BroadcastMessage((!boolean) ? "OnCordySFXOff" : "OnCordySFXOn", Inst, SendMessageOptions.DontRequireReceiver);
	}

	public void Respawn()
	{
		if (!respawning)
		{
			StartCoroutine(DoRespawn());
		}
	}

	public void DetachStuff(Dispatcher sender)
	{
		DetachRobots(false, true);
	}

	public bool DetachRobots(bool skipShow = false, bool andHeldObjects = false)
	{
		bool result = false;
		if (!attachingRobot)
		{
			if ((bool)activeMaterialSwitchTrigger)
			{
				activeMaterialSwitchTrigger.DeactivateWithin(Inst.Rig.chestJoint.parent);
			}
			if (Volt.Inst != null)
			{
				Volt.Inst.DetachFromCordy(skipShow);
				result = true;
			}
			if (SmashBot.Inst != null)
			{
				SmashBot.Inst.DetachFromCordy(skipShow);
				result = true;
			}
			if (MagnetBot.Inst != null)
			{
				MagnetBot.Inst.DetachFromCordy(skipShow);
				result = true;
			}
			if (CopterBot.Inst != null)
			{
				CopterBot.Inst.DetachFromCordy(skipShow);
				result = true;
			}
		}
		if (mCurrentController is CordySwing)
		{
			((CordySwing)mCurrentController).Unswing();
		}
		if (andHeldObjects && mThrow.IsLifting)
		{
			mThrow.DropHeldObject();
			result = true;
		}
		mThrow.ThrowTo(null);
		return result;
	}

	public bool HasRobot()
	{
		if (Volt.Inst != null)
		{
			return true;
		}
		if (SmashBot.Inst != null)
		{
			return true;
		}
		if (MagnetBot.Inst != null)
		{
			return true;
		}
		if (CopterBot.Inst != null)
		{
			return true;
		}
		return false;
	}

	protected override void Awake()
	{
		if ((bool)Inst && Inst != this)
		{
			Debug.LogError("there are multiple cordy instance");
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		Inst = this;
		base.Awake();
		mRig = SceneHelper.FastGetComponentInChildren<CordyRig>(this);
		mThrow = GetComponent<CordyThrow>();
		mCamera = GetComponent<CordyCamera>();
		mCollider = SceneHelper.FastGetComponentInChildren<CapsuleCollider>(this);
		mSensor = SceneHelper.FastGetComponentInChildren<Sensor>(this);
		origParent = mRoot.parent;
		origLocalPos = mRoot.localPosition;
		mRoot.parent = null;
		MonoBehaviour[] componentsInChildren = GetComponentsInChildren<MonoBehaviour>(true);
		MonoBehaviour[] array = componentsInChildren;
		foreach (MonoBehaviour monoBehaviour in array)
		{
			if (monoBehaviour is ICordyController)
			{
				if (monoBehaviour is CordyFreefall)
				{
					controller_freefall = (CordyFreefall)monoBehaviour;
				}
				if (monoBehaviour is CordyJump)
				{
					controller_jump = (CordyJump)monoBehaviour;
				}
				if (monoBehaviour is CordyPuppet)
				{
					controller_puppet = (CordyPuppet)monoBehaviour;
				}
				if (monoBehaviour is CordyStunned)
				{
					controller_stunned = (CordyStunned)monoBehaviour;
				}
				if (monoBehaviour is CordyWalk)
				{
					controller_walk = (CordyWalk)monoBehaviour;
				}
				if (monoBehaviour is CordySwing)
				{
					controller_swing = (CordySwing)monoBehaviour;
				}
			}
		}
		controllersCached = true;
	}

	private void OnDisable()
	{
		if ((bool)mRoot && (bool)UpdateMgr.Inst)
		{
			UpdateMgr.Inst.StartSequence(null, DoReparentToOrig(), SequenceType.RealTime);
		}
	}

	private IEnumerator DoReparentToOrig()
	{
		if ((bool)this && (bool)mRoot)
		{
			mRoot.parent = origParent;
			mRoot.localPosition = origLocalPos;
		}
		yield break;
	}

	private void Start()
	{
		mSpawnPosition = mRoot.position;
		mSpawnDirection = GetPlane().normal;
		mNextControllers = new List<ControllerRequest>();
		MonoBehaviour[] componentsInChildren = GetComponentsInChildren<MonoBehaviour>(true);
		MonoBehaviour[] array = componentsInChildren;
		foreach (MonoBehaviour monoBehaviour in array)
		{
			if (monoBehaviour is ICordyController)
			{
				((ICordyController)monoBehaviour).InitializeController(this);
			}
		}
		mCurrentController = GetController<CordyFreefall>();
		mCurrentControllerMB = mCurrentController.AsBehaviour;
		mCurrentController.EnterController(null);
		BroadcastMessage("OnCordyStarted", this, SendMessageOptions.DontRequireReceiver);
		if (Options.Inst != null)
		{
			RegisterCordySFX(Options.Inst.soundOn);
		}
		mIsStarted = true;
	}

	private void LateUpdate()
	{
		mInputNoneCount = 0;
	}

	protected override void FixedUpdate()
	{
		Vector3 velocity = mBody.velocity;
		UpdateGrounded();
		if (base.JustDidEdgeStick)
		{
			mCamera.TemporarilyOffsetBy(velocity * Time.deltaTime);
		}
		bool flag = false;
		if (mRotatedGroundDistance > 0.05f && mRotatedGroundDistance < 0.3f && mGroundDistanceFromRoot > 0.05f && mGroundDistanceFromRoot < 1.5f && mCurrentController is CordyWalk)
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
		if (flag || (mInert && mGroundDistanceFromRoot >= inert.groundCheck))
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
		HandleControllerChange();
		mCurrentController.FixedUpdateController();
	}

	private void OnDestroy()
	{
		if (Inst == this)
		{
			Inst = null;
		}
	}

	private IEnumerator DoRespawn()
	{
		HUD.Inst.Hide();
		respawning = true;
		Iris.shutdown = true;
		Iris irisOut = UnityEngine.Object.Instantiate(irisPrefab) as Iris;
		irisOut.type = IrisType.TransitionOut;
		irisOut.waitAfterFrames = 4f;
		while (!irisOut.done)
		{
			CordyInput.Inst.enabled = false;
			yield return null;
		}
		CordyInput.Inst.enabled = true;
		if ((bool)mSpawnPoint)
		{
			mSpawnPoint.OnRespawn();
		}
		mBody.position = mSpawnPosition;
		mBody.rotation = Quaternion.LookRotation(mSpawnDirection);
		ClearVelocity();
		SetPlaneNoSideEffects(new Plane(mSpawnDirection, mSpawnPosition));
		mCamera.ResetEasing();
		UnityEngine.Object[] array = UnityEngine.Object.FindObjectsOfType(typeof(CircleTrapRegion));
		for (int i = 0; i < array.Length; i++)
		{
			CircleTrapRegion circleTrap = (CircleTrapRegion)array[i];
			circleTrap.Clear();
		}
		UnityEngine.Object[] array2 = UnityEngine.Object.FindObjectsOfType(typeof(SelfDestruct));
		for (int j = 0; j < array2.Length; j++)
		{
			SelfDestruct sd = (SelfDestruct)array2[j];
			if (sd.gameObject.activeInHierarchy && sd.enabled)
			{
				sd.timeToLive = 0f;
			}
		}
		UnityEngine.Object[] array3 = UnityEngine.Object.FindObjectsOfType(typeof(Bullet));
		for (int k = 0; k < array3.Length; k++)
		{
			Bullet bullet = (Bullet)array3[k];
			if (bullet.gameObject.activeInHierarchy && bullet.enabled)
			{
				bullet.duration = 0f;
			}
		}
		UnityEngine.Object[] array4 = UnityEngine.Object.FindObjectsOfType(typeof(EquippableBot));
		for (int l = 0; l < array4.Length; l++)
		{
			EquippableBot bot = (EquippableBot)array4[l];
			bot.ForceSkipExistingDetach();
		}
		Iris irisIn = UnityEngine.Object.Instantiate(irisPrefab) as Iris;
		irisIn.type = IrisType.TransitionIn;
		irisIn.wait = true;
		mBody.isKinematic = true;
		yield return new WaitForSeconds(0.1f);
		mBody.isKinematic = false;
		mBody.position = mSpawnPosition;
		ClearVelocity();
		CordyCamera.Inst.ResetEasing();
		irisIn.wait = false;
		respawning = false;
		HUD.Inst.Show();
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
				mCurrentControllerMB = mCurrentController.AsBehaviour;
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

	public void Hide(Dispatcher sender = null)
	{
		Camera.main.cullingMask &= -2049;
	}

	public void Show(Dispatcher sender = null)
	{
		Camera.main.cullingMask |= 2048;
	}

	public void DisablePOI(Dispatcher sender = null)
	{
		PoiResponder component = GetComponent<PoiResponder>();
		if ((bool)component)
		{
			component.disable = true;
		}
	}

	public void EnablePOI(Dispatcher sender = null)
	{
		PoiResponder component = GetComponent<PoiResponder>();
		if ((bool)component)
		{
			component.disable = false;
		}
	}
}
