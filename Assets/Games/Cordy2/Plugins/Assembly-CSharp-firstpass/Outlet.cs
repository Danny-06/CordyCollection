using System;
using System.Collections;
using UnityEngine;

public class Outlet : Dispatcher, ITouchable
{
	public enum MoveType
	{
		Static = 0,
		PullCordyToThis = 1,
		PullThisToCordy = 2
	}

	[Serializable]
	public class InputSphere
	{
		public float radius = 0.5f;

		public Vector3 offset = Vector3.zero;

		public Vector3 extraOffsetForUI = Vector3.zero;
	}

	public MoveType moveType;

	public int chargeRequired;

	public int chargeRequiredInEditor;

	public InputSphere inputSphere;

	public bool mustBeAlignedWithPlaneNormal = true;

	public float maxDistFromPlane = 1f;

	public Transform plugSpinObject;

	public Transform swingThroughTarget;

	public float swingDistIfNoSwingTarget = 4.5f;

	public float swingPullSpeedFactor = 1f;

	public bool isHighPriority;

	public float priorityBoost;

	private PlaneBody mPlaneBody;

	private IThrowable mThrowable;

	private Transform mRoot;

	private Renderer mModelRenderer;

	private bool mCharged;

	private Rigidbody mParentDynamicRigidbody;

	private bool mIsOnscreen;

	public int CurrentChargeRequired
	{
		get
		{
			return (!Application.isEditor) ? chargeRequired : chargeRequiredInEditor;
		}
	}

	public Vector3 Position
	{
		get
		{
			return mRoot.TransformPoint(inputSphere.offset);
		}
	}

	public Transform Root
	{
		get
		{
			return mRoot;
		}
	}

	public IThrowable Throwable
	{
		get
		{
			return mThrowable;
		}
	}

	public bool IsCharged
	{
		get
		{
			return mCharged;
		}
	}

	public Rigidbody ParentDynamicRigidbody
	{
		get
		{
			return (!(mParentDynamicRigidbody == null) && !mParentDynamicRigidbody.isKinematic) ? mParentDynamicRigidbody : null;
		}
	}

	public event Callback onPlugged;

	public event Callback onUnplugged;

	public event Callback onCharged;

	public event Delegates.Action onIdempotentCharge;

	void ITouchable.GetTouchableInfo(out bool canBeTouched, out bool couldBeTouched, out bool shouldBeTouched, out bool highPriority, out float priorityBoost)
	{
		canBeTouched = IsTouchable();
		couldBeTouched = canBeTouched && IsOnscreen();
		shouldBeTouched = couldBeTouched && GameStatus.Inst.zapCount >= CurrentChargeRequired && !mCharged && Cordy.Inst.Throw.ActiveOutlet != this && DoesCordyHaveLineOfSightToOutlet();
		highPriority = shouldBeTouched && (isHighPriority || chargeRequired > 0);
		priorityBoost = this.priorityBoost;
	}

	Vector3 ITouchable.GetWorldPosition()
	{
		return mRoot.TransformPoint(inputSphere.offset + inputSphere.extraOffsetForUI);
	}

	MonoBehaviour ITouchable.GetMonoBehavior()
	{
		return this;
	}

	public void ChargeThisBabyUp(Dispatcher sender)
	{
		DoCharge();
	}

	private bool CalcIsOnscreen()
	{
		if ((bool)mModelRenderer)
		{
			return mModelRenderer.isVisible;
		}
		Camera main = Camera.main;
		Vector3 vector = main.WorldToViewportPoint(mRoot.position);
		return vector.x >= 0f && vector.x <= 1f && vector.y >= 0f && vector.y <= 1f && vector.z > 0f;
	}

	private bool IsOnscreen()
	{
		return mIsOnscreen;
	}

	private void Update()
	{
		bool flag = CalcIsOnscreen();
		if (mIsOnscreen != flag)
		{
			mIsOnscreen = flag;
			if (flag)
			{
				TouchableManager.Inst.NotifyDirty(this);
			}
		}
	}

	public bool OwnsCollider(Collider c)
	{
		if (c == null)
		{
			return false;
		}
		return (mPlaneBody != null && c.attachedRigidbody == mPlaneBody.Body) || c.gameObject == base.gameObject || c.transform.parent == mRoot;
	}

	public void DoPlug()
	{
		if (onPlugged != null)
		{
			onPlugged(this);
		}
	}

	public void DoUnplug()
	{
		if (onUnplugged != null)
		{
			onUnplugged(this);
		}
	}

	public void DoCharge()
	{
		if (!mCharged)
		{
			if (onCharged != null)
			{
				onCharged(this);
			}
			mCharged = true;
		}
	}

	public void DoBlockCharge()
	{
	}

	public void SetChargedNoSideEffects()
	{
		if (!mCharged)
		{
			mCharged = true;
			if (onIdempotentCharge != null)
			{
				onIdempotentCharge();
			}
		}
	}

	public bool DoesCordyHaveLineOfSightToOutlet()
	{
		Vector3 origin = Cordy.Inst.Throw.GetOrigin();
		Vector3 position = Position;
		Vector3 direction = position - origin;
		float magnitude = direction.magnitude;
		Ray ray = new Ray(origin, direction);
		int layerMask = -268572933;
		RaycastHit hitInfo;
		PhysicsHelper.Raycast(ref ray, out hitInfo, magnitude, layerMask);
		return OwnsCollider(hitInfo.collider);
	}

	public void Unswing(Dispatcher sender)
	{
		CordySwing cordySwing = Cordy.Inst.CurrentController as CordySwing;
		if (cordySwing != null && cordySwing.ActiveOutlet == this)
		{
			cordySwing.Unswing();
		}
	}

	private void Start()
	{
		UpdateMgr.Inst.StartSequence(null, DoStart(), SequenceType.RealTime, true);
	}

	private IEnumerator DoStart()
	{
		mRoot = base.transform;
		mPlaneBody = GetComponent<PlaneBody>();
		mThrowable = mPlaneBody as IThrowable;
		if (mThrowable == null)
		{
			mThrowable = InterfaceHelper.ScanFirst<IThrowable>(base.gameObject);
		}
		if (moveType == MoveType.PullThisToCordy)
		{
			if (mThrowable == null)
			{
			}
			if ((bool)mRoot.parent)
			{
				mRoot.parent = null;
			}
		}
		Transform ballTransform = base.transform.Find("ball");
		if ((bool)ballTransform)
		{
			mModelRenderer = ballTransform.GetComponent<MeshRenderer>();
		}
		else
		{
			mModelRenderer = GetComponentInChildren<MeshRenderer>();
			if (mModelRenderer == null)
			{
				mModelRenderer = GetComponentInChildren<SkinnedMeshRenderer>();
			}
		}
		while (!Cordy.Inst)
		{
			yield return null;
		}
		if (swingThroughTarget != null)
		{
			swingDistIfNoSwingTarget = (swingThroughTarget.position - mRoot.position).magnitude;
			swingThroughTarget = null;
		}
		swingDistIfNoSwingTarget -= PhysicsHelper.GetColliderBounds(base.gameObject).size.y * 0.5f;
		if (TouchableManager.Inst != null)
		{
			TouchableManager.Inst.RegisterTouchable(this);
		}
		Transform parent = mRoot.parent;
		if (parent != null)
		{
			Rigidbody rb = parent.GetComponent<Rigidbody>();
			if (rb != null && !rb.isKinematic)
			{
				mParentDynamicRigidbody = rb;
			}
		}
		mIsOnscreen = CalcIsOnscreen();
	}

	private void OnDestroy()
	{
		if (TouchableManager.Inst != null)
		{
			TouchableManager.Inst.UnregisterTouchable(this);
		}
	}

	private bool IsTouchable()
	{
		if (mCharged)
		{
			return false;
		}
		if (moveType == MoveType.PullThisToCordy && !Cordy.Inst.hasGrabPowerup)
		{
			return false;
		}
		if (mRoot == null)
		{
			return false;
		}
		Vector3 inPt = mRoot.TransformPoint(inputSphere.offset);
		Plane plane = Cordy.Inst.GetPlane();
		if ((mustBeAlignedWithPlaneNormal && MathUtil.Abs(Vector3.Dot(mRoot.forward, plane.normal)) < 0.9f) || Mathf.Abs(plane.GetDistanceToPoint(inPt)) > maxDistFromPlane)
		{
			return false;
		}
		return true;
	}

	private Vector3 ScreenToWorld(Vector3 screenPosition)
	{
		Camera main = Camera.main;
		Transform transform = main.transform;
		screenPosition.z = Vector3.Dot(transform.forward, mRoot.position - transform.position);
		return PortScreen.ScreenToWorldPoint(main, screenPosition);
	}
}
