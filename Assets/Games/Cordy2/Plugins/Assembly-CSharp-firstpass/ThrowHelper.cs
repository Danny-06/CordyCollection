using System;
using UnityEngine;

public class ThrowHelper : IDisposable
{
	private IThrowable mThrowable;

	private PlaneBody mBody;

	private float mAmount;

	private Vector3 mInitialOffset;

	private Quaternion mInitialRotation;

	private Vector3 mTargetOffset;

	private float mColliderHeightExtension;

	private Vector3 mColliderThrowStartPosHack;

	private float mStraightUpFactor;

	public ThrowHelper(IThrowable throwable)
	{
		mThrowable = throwable;
		mColliderHeightExtension = PhysicsHelper.GetColliderBounds(mThrowable.GetColliderGroup()).size.y;
		mBody = mThrowable.AsPlaneBody();
		mBody.DisablePlaneToggle(null);
		Transform transform = mThrowable.GetColliderGroup().transform;
		mColliderThrowStartPosHack = transform.position;
		transform.position += new Vector3(100f, -1000f, 100f);
		Cordy.Inst.GetComponent<MoveWithPlatforms>().OnColliderBecameInvalid(transform);
		if (!mBody.Body.isKinematic)
		{
			mBody.ClearVelocity();
			mBody.Body.isKinematic = true;
		}
		PhysicsHelper.DisableCollisionsBetweenObjects(mBody.gameObject, Cordy.Inst.gameObject, true);
	}

	public void OnBeganPull()
	{
		mThrowable.GetColliderGroup().transform.position = mColliderThrowStartPosHack;
		mThrowable.GetColliderGroup().SetActive(false);
	}

	private void ChangeCordyColliderHeight(float change)
	{
	}

	public bool OnLift(float targetOffset)
	{
		mInitialOffset = mBody.Root.position - Cordy.Inst.Rig.BetweenHands;
		mColliderHeightExtension *= 0.9f;
		int layerMask = -268441861;
		Ray ray = new Ray(Cordy.Inst.Root.TransformPoint(Vector3.zero), Vector3.up);
		RaycastHit hitInfo;
		if (PhysicsHelper.Raycast(ref ray, out hitInfo, mColliderHeightExtension + 0.5f + 0.01f, layerMask))
		{
			BackToNormal();
			return false;
		}
		mTargetOffset = new Vector3(0f, targetOffset, 0f);
		mInitialRotation = mBody.Root.rotation;
		Cordy.Inst.Rig.onEasedRotor += OnEasedRotor;
		Cordy.Inst.onTurn += OnCordyTurn;
		mBody.SetPlane(Cordy.Inst.GetPlane());
		ChangeCordyColliderHeight(mColliderHeightExtension);
		return true;
	}

	public void OnThrow()
	{
		Vector3 position = mBody.Root.position;
		Vector3 position2 = Cordy.Inst.Root.position;
		position.x = position2.x;
		position.z = position2.z;
		mBody.Body.position = position;
		BackToNormal();
		ChangeCordyColliderHeight(0f - mColliderHeightExtension);
	}

	private void BackToNormal()
	{
		mBody.SetPlane(Cordy.Inst.GetPlane(), true);
		mBody.Body.isKinematic = false;
		mBody.Body.WakeUp();
		mBody.ApplyConstraint();
		mBody.EnablePlaneToggle(null);
		GameObject colliderGroup = mThrowable.GetColliderGroup();
		colliderGroup.SetActive(true);
		PhysicsHelper.DisableCollisionsBetweenObjects(mBody.gameObject, Cordy.Inst.gameObject, false);
	}

	public void Dispose()
	{
		if ((bool)Cordy.Inst)
		{
			Cordy.Inst.Rig.onEasedRotor -= OnEasedRotor;
			Cordy.Inst.onTurn -= OnCordyTurn;
		}
	}

	private void OnCordyTurn(Dispatcher d)
	{
		mBody.SetPlane(Cordy.Inst.GetPlane());
	}

	private void OnEasedRotor(Rig rig)
	{
		float num = 0.333f;
		mAmount = Mathf.Clamp01(mAmount + Time.deltaTime / num);
		Vector3 vector = mTargetOffset;
		Quaternion rotation = Cordy.Inst.Rig.chestJoint.rotation;
		bool flag = Cordy.Inst.IsGrounded && Cordy.Inst.GroundNormal.y > 0.5f;
		mStraightUpFactor = Ease.Towards(mStraightUpFactor, (!flag) ? 0f : 1f, 0.95f);
		if (mStraightUpFactor < 0.99f)
		{
			vector = ((!(mStraightUpFactor < 0.01f)) ? Vector3.Slerp(rotation * vector, vector, mStraightUpFactor) : (rotation * vector));
		}
		if (mAmount < 1f)
		{
			mBody.Root.position = Cordy.Inst.Rig.BetweenHands + Vector3.Slerp(mInitialOffset, vector, mAmount);
		}
		else
		{
			mBody.Root.position = Cordy.Inst.Rig.BetweenHands + vector;
		}
		if (mAmount < 1f)
		{
			mBody.Root.rotation = Quaternion.Slerp(mInitialRotation, rotation, mAmount);
		}
		else
		{
			mBody.Root.rotation = rotation;
		}
	}
}
