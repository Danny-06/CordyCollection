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

	private CharacterController mController;

	private float mColliderHeightExtension;

	private Vector3 mColliderThrowStartPosHack;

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
		AutoActivatorOnVisibility autoActivatorOnVisibility = SceneHelper.SearchUpwardsFor<AutoActivatorOnVisibility>(transform);
		if (autoActivatorOnVisibility != null)
		{
			autoActivatorOnVisibility.PreventDeactivation();
		}
	}

	public void OnBeganPull()
	{
		mThrowable.GetColliderGroup().transform.position = mColliderThrowStartPosHack;
		mThrowable.GetColliderGroup().active = false;
	}

	private void ChangeCordyColliderHeight(float change)
	{
		Cordy.Inst.Collider.height += change;
		Vector3 center = Cordy.Inst.Collider.center;
		center.y += change * 0.5f;
		Cordy.Inst.Collider.center = center;
	}

	public bool OnLift(float targetOffset)
	{
		mInitialOffset = mBody.Root.position - Cordy.Inst.Rig.BetweenHands;
		mColliderHeightExtension *= 0.9f;
		int layerMask = -2309;
		Ray ray = new Ray(Cordy.Inst.Root.TransformPoint(Cordy.Inst.Collider.center), Vector3.up);
		RaycastHit hitInfo;
		if (PhysicsHelper.Raycast(ref ray, out hitInfo, mColliderHeightExtension + Cordy.Inst.Collider.height * 0.5f + 0.01f, layerMask))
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
		colliderGroup.active = true;
		PhysicsHelper.DisableCollisionsBetweenObjects(mBody.gameObject, Cordy.Inst.gameObject, false);
		AutoActivatorOnVisibility autoActivatorOnVisibility = SceneHelper.SearchUpwardsFor<AutoActivatorOnVisibility>(colliderGroup.transform);
		if (autoActivatorOnVisibility != null)
		{
			autoActivatorOnVisibility.PreventDeactivation();
		}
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
		if (mAmount < 1f)
		{
			mBody.Root.position = Cordy.Inst.Rig.BetweenHands + Vector3.Slerp(mInitialOffset, mTargetOffset, mAmount);
		}
		else
		{
			mBody.Root.position = Cordy.Inst.Rig.BetweenHands + mTargetOffset;
		}
		if (mAmount < 1f)
		{
			mBody.Root.rotation = Quaternion.Slerp(mInitialRotation, Cordy.Inst.Rig.Root.rotation, mAmount);
		}
		else
		{
			mBody.Root.rotation = Cordy.Inst.Rig.Root.rotation;
		}
	}
}
