using System;
using System.Collections;
using UnityEngine;

public class CordyHang : MonoBehaviour, ICordyController
{
	public enum Choice
	{
		Undecided = 0,
		ClimbUp = 1,
		FallDown = 2
	}

	public float hangOffsetY = 0.1f;

	public float hangOffsetX = 0.15f;

	public float climbDurationScale = 0.9f;

	private Cordy mCordy;

	private HangTrigger mTrigger;

	private IEnumerator mSequence;

	private Choice mChoice;

	public bool IsTriggerFacingRight
	{
		get
		{
			return Vector3.Dot(mTrigger.Root.forward, mCordy.GetPlane().normal) < 0f;
		}
	}

	public MonoBehaviour AsBehaviour
	{
		get
		{
			return this;
		}
	}

	public event Action<Choice> onDidMakeChoice;

	public void MakeChoice(Choice choice)
	{
		if (base.enabled && mChoice == Choice.Undecided)
		{
			mChoice = choice;
			if (onDidMakeChoice != null)
			{
				onDidMakeChoice(mChoice);
			}
		}
	}

	public void Hang(HangTrigger trigger)
	{
		mTrigger = trigger;
		mCordy.RequestController(this, false);
	}

	public void InitializeController(Cordy cordy)
	{
		mCordy = cordy;
	}

	public bool CanEnterController(ICordyController previousController)
	{
		return mTrigger != null;
	}

	public bool CanLeaveController(ICordyController nextController)
	{
		return true;
	}

	public void EnterController(ICordyController previousController)
	{
		mCordy.Body.isKinematic = true;
		mCordy.Root.position = ComputeBodyPosition();
		mSequence = HangSequence();
		mChoice = Choice.Undecided;
		mCordy.Rig.SetRotorTarget(mCordy.Root.InverseTransformDirection(hangOffsetX * mTrigger.Root.right), Quaternion.identity);
	}

	public void FixedUpdateController()
	{
		mSequence.MoveNext();
	}

	public void LeaveController(ICordyController nextController)
	{
		mCordy.Rig.ResetRotorTarget();
		mCordy.Body.isKinematic = false;
		mSequence = null;
		mTrigger = null;
		if (nextController is CordyFreefall)
		{
			mCordy.Body.velocity = Physics.gravity * Time.deltaTime;
		}
		mCordy.Body.WakeUp();
	}

	private Vector3 ComputeBodyPosition()
	{
		Vector3 vector = -mTrigger.Root.right;
		return mTrigger.Root.position + new Vector3(0f, hangOffsetY - mCordy.Collider.height, 0f) + mCordy.Collider.radius * vector;
	}

	private Vector3 ComputeTargetPosition()
	{
		Vector3 right = mTrigger.Root.right;
		return mTrigger.Root.position + mCordy.Collider.radius * right;
	}

	private IEnumerator HangSequence()
	{
		while (mChoice == Choice.Undecided)
		{
			yield return null;
		}
		if (mChoice == Choice.FallDown)
		{
			mCordy.RequestController<CordyFreefall>();
			yield break;
		}
		Vector3 t = ComputeTargetPosition();
		Vector3 p = mCordy.Root.position;
		float duration = mCordy.Rig.GetComponent<AnimationPlayer>().GetAnimation<ClipState>("climb").clip.length;
		duration *= climbDurationScale;
		float u = 0.85f;
		float speed = (t.y - p.y) / (u * duration);
		for (float time = 0f; time < u * duration; time += Time.deltaTime)
		{
			yield return null;
			p = mCordy.Root.position;
			p.y += speed * Time.deltaTime;
			mCordy.Root.position = p;
		}
		p.y = t.y;
		Vector3 speedxz = (t - p) / ((1f - u) * duration);
		for (float time2 = 0f; time2 < (1f - u) * duration; time2 += Time.deltaTime)
		{
			yield return null;
			p = mCordy.Root.position;
			p += speedxz * Time.deltaTime;
			mCordy.Root.position = p;
		}
		mCordy.Root.position = t;
		mCordy.RequestController<CordyWalk>(true);
	}
}
