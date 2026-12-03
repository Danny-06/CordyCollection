using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Cordy))]
public class CordyEnterDoor : MonoBehaviour, ICordyController
{
	public float speed = 5f;

	private Door mFocus;

	private Vector3 mEnteringDirection;

	private IEnumerator mEnterDoorTask;

	private Vector3 mInitialVelocity;

	private bool mHasLeft;

	private bool mIsReverse;

	public bool HasFocus
	{
		get
		{
			return mFocus != null && mFocus.IsFullyOpen;
		}
	}

	public Vector3 EnteringDirection
	{
		get
		{
			return mEnteringDirection;
		}
	}

	public MonoBehaviour AsBehaviour
	{
		get
		{
			return this;
		}
	}

	public void Focus(Door door)
	{
		mFocus = door;
		mHasLeft = false;
	}

	public void Unfocus(Door door)
	{
		if (door == mFocus)
		{
			if ((bool)Cordy.Inst && Cordy.Inst.CurrentController == this)
			{
				mHasLeft = true;
			}
			else
			{
				mFocus = null;
			}
		}
	}

	public void TryEnterDoor(Dispatcher sender)
	{
		if (HasFocus)
		{
			Cordy.Inst.RequestController(this, true);
		}
	}

	public void InitializeController(Cordy cordy)
	{
	}

	public bool CanEnterController(ICordyController previousController)
	{
		return HasFocus;
	}

	public void EnterController(ICordyController previousController)
	{
		Cordy inst = Cordy.Inst;
		inst.IgnorePlane(null);
		mInitialVelocity = inst.Body.velocity;
		inst.Body.isKinematic = true;
		Vector3 position = mFocus.Root.position;
		if (new Plane(mFocus.EnteringDirection, mFocus.Root.position).GetDistanceToPoint(inst.Root.position) > 0f)
		{
			mEnteringDirection = -mFocus.EnteringDirection;
			mIsReverse = true;
		}
		else
		{
			mEnteringDirection = mFocus.EnteringDirection;
			mIsReverse = false;
		}
		if (Mathf.Abs(Vector3.Dot(mEnteringDirection, inst.GetPlane().normal)) < 0.05f)
		{
			position = inst.Root.position;
		}
		else
		{
			float enter;
			inst.GetPlane().Raycast(new Ray(position, mEnteringDirection), out enter);
			position += enter * mEnteringDirection;
		}
		RaycastHit hitInfo;
		if (inst.GroundRaycast(position, Vector3.down, out hitInfo))
		{
			mEnterDoorTask = DoEnterDoor(hitInfo.point);
		}
		else
		{
			mEnterDoorTask = DoEnterDoor(position);
		}
	}

	public void FixedUpdateController()
	{
		if (!mEnterDoorTask.MoveNext())
		{
			Cordy.Inst.RequestController<CordyWalk>();
		}
	}

	private Vector3 IgnoreY(Vector3 u)
	{
		u.y = 0f;
		return u;
	}

	private IEnumerator DoEnterDoor(Vector3 alignPosition)
	{
		Vector3 pNormal = mEnteringDirection.normalized;
		float pNormalDot = Vector3.Dot(pNormal, pNormal);
		if (pNormalDot > 0.01f)
		{
			float alignDist = new Plane(pNormal, Cordy.Inst.Root.position).GetDistanceToPoint(alignPosition);
			float coef = alignDist / pNormalDot;
			Vector3 temp = pNormal * coef;
			alignPosition -= temp;
		}
		Rigidbody b = Cordy.Inst.Body;
		float delta = speed * Time.fixedDeltaTime;
		Vector3 p = b.position;
		Vector3 toAlignUnit = (alignPosition - p).normalized;
		float g = Physics.gravity.y * Time.deltaTime;
		while (IgnoreY(p - alignPosition).sqrMagnitude > delta * delta)
		{
			if (p.y > alignPosition.y)
			{
				mInitialVelocity.y += g;
				p.y = Mathf.Max(p.y + mInitialVelocity.y * Time.deltaTime, alignPosition.y);
			}
			p += delta * toAlignUnit;
			b.position = p;
			yield return null;
		}
		float oldY = p.y;
		p = alignPosition;
		p.y = oldY;
		while (p.y > alignPosition.y)
		{
			mInitialVelocity.y += g;
			p.y = Mathf.Max(p.y + mInitialVelocity.y * Time.deltaTime, alignPosition.y);
			b.position = p;
			yield return null;
		}
		p = (b.position = alignPosition);
		Vector3 exitPos = mFocus.ExitTrigger.Root.position;
		if (mIsReverse)
		{
			if (mFocus.enterDoorTrigger != null)
			{
				exitPos = mFocus.enterDoorTrigger.transform.position;
			}
			else
			{
				Vector3 diff = exitPos - mFocus.Root.position;
				exitPos = diff * -1.5f + mFocus.Root.position;
			}
		}
		exitPos.y = p.y;
		while (Vector3.Dot(mEnteringDirection, exitPos - (p + mEnteringDirection * delta)) > 0f)
		{
			p += mEnteringDirection * delta;
			b.position = p;
			yield return null;
		}
		b.position = exitPos;
	}

	public bool CanLeaveController(ICordyController nextController)
	{
		return true;
	}

	public void LeaveController(ICordyController nextController)
	{
		if (mHasLeft)
		{
			mFocus = null;
			mHasLeft = false;
		}
		mEnterDoorTask = null;
		Cordy.Inst.Body.isKinematic = false;
		Cordy.Inst.RestorePlane(null);
	}
}
