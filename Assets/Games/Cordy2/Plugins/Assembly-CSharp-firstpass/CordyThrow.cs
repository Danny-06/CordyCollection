using System.Collections;
using UnityEngine;

public class CordyThrow : ReloadableMonoBehaviour
{
	public Plug plugPrefab;

	public float plugSpeed = 1f;

	public float chargeDelay = 0.5f;

	public bool allowChargeZoom = true;

	private Cordy mCordy;

	private Outlet mTarget;

	private Plug mPlug;

	private IEnumerator mRoutine;

	private bool mIsRetracting;

	private bool mIsShooting;

	private bool mIsDischarging;

	private bool mIsSwinging;

	private bool mIsPulling;

	private bool mRetractNotCancelled = true;

	private Outlet mLifted;

	public bool IsShooting
	{
		get
		{
			return mIsShooting && (bool)mTarget;
		}
	}

	public bool IsRetracting
	{
		get
		{
			return mIsRetracting;
		}
	}

	public bool IsDischarging
	{
		get
		{
			return mIsDischarging;
		}
	}

	public bool IsLifting
	{
		get
		{
			return mLifted != null;
		}
	}

	public bool IsSwinging
	{
		get
		{
			return mIsSwinging;
		}
	}

	public Plug ActivePlug
	{
		get
		{
			return mPlug;
		}
	}

	public Outlet ActiveOutlet
	{
		get
		{
			return mTarget;
		}
	}

	public MonoBehaviour AsBehaviour
	{
		get
		{
			return this;
		}
	}

	public event Delegates.Action onPlugBlocked;

	public event Delegates.Action onPlugConnect;

	public event Delegates.Action onBeginSwing;

	public event Delegates.Action onBeginCharge;

	public event Delegates.Action onChargeBlocked;

	public event Delegates.Action onThrow;

	public event Delegates.Action onShoot;

	public event Delegates.Action<Outlet> onOutletPulled;

	public void ThrowTo(Outlet outlet)
	{
		if (!(mLifted != null) && !mIsDischarging && !mIsShooting && !mIsPulling && !mCordy.Body.isKinematic)
		{
			if (mTarget == null)
			{
				mTarget = outlet;
				ThrowCord();
			}
			else if ((bool)mPlug && (!(mTarget == outlet) || !(mCordy.CurrentController is CordySwing)))
			{
				Vector3 velocity = mCordy.Body.velocity;
				velocity.y = MathUtil.Clamp(16f, velocity.y, velocity.y + 16f);
				mCordy.Body.velocity = velocity;
				mTarget = outlet;
				mRoutine = DoShoot(GetOrigin());
				mIsRetracting = false;
				mIsSwinging = false;
				mIsPulling = false;
				mPlug.Reset();
			}
		}
	}

	public Vector3 GetOrigin()
	{
		return mCordy.Root.position + new Vector3(0f, 0.4f, 0f);
	}

	public Vector3 GetVisibleDirection()
	{
		return (mTarget.Root.position - ((!mPlug.Connected) ? mCordy.Rig.CordAttachPosition : GetOrigin())).normalized;
	}

	public void CancelNextRetract()
	{
		mRetractNotCancelled = false;
	}

	public void ThrowHeldObject()
	{
		if (IsLifting)
		{
			if (onThrow != null)
			{
				onThrow();
			}
			mLifted.Throwable.Throw((!(mCordy.Rig.twist > 0f)) ? (-mCordy.Root.right) : mCordy.Root.right);
			mLifted.DoUnplug();
			mLifted.enabled = true;
			mLifted = null;
		}
	}

	public void DropHeldObject()
	{
		if (IsLifting)
		{
			if (onThrow != null)
			{
				onThrow();
			}
			mLifted.Throwable.Throw(Vector3.zero);
			mLifted.DoUnplug();
			mLifted.enabled = true;
			mLifted = null;
		}
	}

	public void TossHeldObject()
	{
		if (IsLifting)
		{
			if (onThrow != null)
			{
				onThrow();
			}
			mLifted.Throwable.Throw((!(mCordy.Rig.twist < 0f)) ? (-mCordy.Root.right) : mCordy.Root.right);
			mLifted.DoUnplug();
			mLifted.enabled = true;
			mLifted = null;
		}
	}

	private void Start()
	{
		mCordy = Cordy.Inst;
	}

	public void ThrowCord()
	{
		if (mTarget == null)
		{
			Leave();
			return;
		}
		Vector3 origin = GetOrigin();
		mPlug = SceneHelper.Duplicate(plugPrefab, origin, Quaternion.LookRotation(mTarget.Root.position - origin));
		mRoutine = DoShoot(origin);
		mIsRetracting = false;
		mIsSwinging = false;
		mIsPulling = false;
	}

	private void FixedUpdate()
	{
		if (mRoutine == null)
		{
			return;
		}
		mRoutine.MoveNext();
		if (mRoutine == null)
		{
			if (mPlug != null)
			{
				Object.Destroy(mPlug.gameObject);
			}
			mPlug = null;
			Leave();
		}
	}

	private void Leave()
	{
		mCordy.Rig.ResetRotorTarget();
		mTarget = null;
		mRoutine = null;
		mIsRetracting = false;
		mIsSwinging = false;
		mIsPulling = false;
		if ((bool)mPlug)
		{
			Object.Destroy(mPlug.gameObject);
			mPlug = null;
		}
	}

	private IEnumerator DoShoot(Vector3 originalOrigin)
	{
		if (mTarget == null)
		{
			Leave();
			yield break;
		}
		mIsShooting = true;
		Vector3 origin = originalOrigin;
		Vector3 currentPosition = origin;
		Vector3 target = mTarget.Position;
		if (onShoot != null)
		{
			onShoot();
		}
		float invTotalDist = 1f / (target - origin).magnitude;
		float sentDist = 0f;
		Vector3 diff = target - origin;
		float len = diff.magnitude;
		RaycastHit result;
		mCordy.Collider.Raycast(new Ray(target, -diff), out result, 2f * len);
		float u = Mathf.InverseLerp(0f, diff.magnitude, len - result.distance);
		int countUntilRaycast = 3;
		while (true)
		{
			float dist = plugSpeed * Time.deltaTime;
			sentDist += dist;
			u = sentDist * invTotalDist;
			currentPosition = Vector3.Lerp(origin, target, u);
			mPlug.SetPosition(origin, currentPosition);
			Vector3 offset = target - currentPosition;
			int layerMask = -268572933;
			Ray ray = new Ray(originalOrigin, target - origin);
			Ray ray2 = new Ray(origin, currentPosition - origin);
			countUntilRaycast--;
			if (countUntilRaycast == 0 && PhysicsHelper.Raycast(ref ray, out result, (currentPosition - originalOrigin).magnitude, layerMask) && !result.collider.isTrigger && PhysicsHelper.Raycast(ref ray2, out result, (currentPosition - origin).magnitude, layerMask) && !result.collider.isTrigger)
			{
				if (mTarget.OwnsCollider(result.collider))
				{
					mPlug.SetPosition(origin, result.point);
					break;
				}
				if (onPlugBlocked != null)
				{
					onPlugBlocked();
				}
				IEnumerator subRoutine = DoRetract();
				while (subRoutine.MoveNext())
				{
					yield return null;
				}
				mIsShooting = false;
				mIsSwinging = false;
				mIsPulling = false;
				yield break;
			}
			if (offset.sqrMagnitude < dist * dist)
			{
				mPlug.SetPosition(origin, target);
				break;
			}
			if (countUntilRaycast == 0)
			{
				countUntilRaycast = 3;
			}
			yield return null;
			origin = GetOrigin();
			target = mTarget.Position;
		}
		Outlet.MoveType moveType = mTarget.moveType;
		if (moveType == Outlet.MoveType.PullThisToCordy)
		{
			mTarget.DoPlug();
			if (mTarget.Throwable == null || !mTarget.Throwable.CanPull())
			{
				if (onPlugBlocked != null)
				{
					onPlugBlocked();
				}
				mRoutine = DoRetract();
				mIsShooting = false;
				mIsSwinging = false;
				mIsPulling = false;
				yield break;
			}
		}
		if (onPlugConnect != null)
		{
			onPlugConnect();
		}
		mPlug.OnConnectTo(mTarget);
		mIsShooting = false;
		mIsSwinging = false;
		mIsPulling = false;
		switch (mTarget.moveType)
		{
		case Outlet.MoveType.Static:
			if (GameStatus.Inst.zapCount >= mTarget.CurrentChargeRequired)
			{
				if (onBeginCharge != null)
				{
					onBeginCharge();
				}
				yield return StartCoroutine(WaitForCharge());
			}
			else
			{
				mTarget.DoBlockCharge();
				if (onChargeBlocked != null)
				{
					onChargeBlocked();
				}
			}
			mRoutine = DoRetract();
			break;
		case Outlet.MoveType.PullCordyToThis:
			mRoutine = DoPullCordy();
			mRoutine.MoveNext();
			break;
		case Outlet.MoveType.PullThisToCordy:
			mRoutine = DoPullOutlet();
			mRoutine.MoveNext();
			break;
		}
	}

	private IEnumerator DoRetract()
	{
		mPlug.OnRetract();
		mIsRetracting = true;
		Vector3 position = mPlug.Position;
		while (mRetractNotCancelled)
		{
			Vector3 origin = GetOrigin();
			float dist = plugSpeed * Time.deltaTime;
			Vector3 delta = origin - position;
			float len = delta.magnitude;
			if (dist > len)
			{
				break;
			}
			position += dist / len * delta;
			mPlug.SetPosition(origin, position);
			yield return null;
		}
		mRoutine = null;
		mIsRetracting = false;
		mRetractNotCancelled = true;
	}

	private IEnumerator DoPullOutlet()
	{
		if (mCordy.CurrentController is CordySwing)
		{
			((CordySwing)mCordy.CurrentController).Unswing();
		}
		mIsPulling = true;
		Vector3 position = mPlug.Position;
		mTarget.Throwable.BeginPull(mPlug);
		float targetTime = Time.time + 0.05f;
		while (Time.time < targetTime)
		{
			yield return null;
		}
		mTarget.Throwable.BeganPull();
		while (true)
		{
			Vector3 origin = GetOrigin();
			float dist = plugSpeed * Time.deltaTime;
			Vector3 delta = origin - position;
			float len = delta.magnitude;
			RaycastHit result;
			mCordy.Collider.Raycast(new Ray(position, delta), out result, 2f * len);
			if (len - dist < len - result.distance)
			{
				break;
			}
			position += dist / len * delta;
			mPlug.SetPosition(origin, position);
			yield return null;
		}
		if (onOutletPulled != null)
		{
			onOutletPulled(mTarget);
		}
		mRoutine = null;
		mLifted = mTarget;
		if (mLifted.Throwable.BeginLift())
		{
			mLifted.enabled = false;
		}
		else
		{
			mLifted = null;
		}
		mIsPulling = false;
	}

	private IEnumerator DoPullCordy()
	{
		if (onBeginSwing != null)
		{
			onBeginSwing();
		}
		CordySwing cs = mCordy.GetController<CordySwing>();
		if (cs != null)
		{
			do
			{
				cs.SwingTo(mTarget);
				yield return null;
			}
			while (!(mCordy.CurrentController is CordySwing) && CordyInput.Inst.enabled && (bool)mTarget);
		}
		mIsSwinging = true;
		while (mCordy.CurrentController is CordySwing)
		{
			yield return null;
		}
		mIsSwinging = false;
		mRoutine = DoRetract();
	}

	private void FrameCordyAndOutlet(CordyCamera cam)
	{
		cam.PushAttribs(null);
		CordyCamera.Attribs attribs = cam.attribs.Clone();
		if ((bool)mTarget)
		{
			float num = Mathf.Max(2f, attribs.position.z - 6f);
			Vector3 vector = cam.InverseTransformDirection(mTarget.Position - mCordy.Root.position);
			if (vector.y > Mathf.Abs(vector.x))
			{
				attribs.position = attribs.position * num / attribs.position.magnitude;
				attribs.lookAt = new Vector3(attribs.lookAt.x, attribs.lookAt.y - 1f, attribs.lookAt.z);
			}
			else
			{
				float num2 = Mathf.Sqrt(vector.x * vector.x + vector.y * vector.y);
				attribs.position = new Vector3(vector.x * 0.5f, vector.y * 0.5f - 1f, num + Mathf.Max(num2 - num, 0f));
				attribs.lookAt = new Vector3(vector.x * 0.5f, vector.y * 0.5f + 1f, 0f);
			}
		}
		cam.SetAttrib(attribs);
	}

	private IEnumerator WaitForCharge()
	{
		mIsDischarging = true;
		CordyCamera cam = Cordy.Inst.GetComponent<CordyCamera>();
		if (allowChargeZoom)
		{
			FrameCordyAndOutlet(cam);
		}
		PauseManager.Inst.Pause();
		for (float t = 0f; t < chargeDelay; t += RealTime.DeltaTime)
		{
			if (!mTarget)
			{
				break;
			}
			yield return null;
		}
		if ((bool)mTarget)
		{
			mTarget.DoCharge();
		}
		for (float t2 = 0f; t2 < 0.4f; t2 += RealTime.DeltaTime)
		{
			if (!mTarget)
			{
				break;
			}
			yield return null;
		}
		if (allowChargeZoom)
		{
			cam.PopAttribs(null);
		}
		PauseManager.Inst.Unpause();
		mIsDischarging = false;
	}
}
