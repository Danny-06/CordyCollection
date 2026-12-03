using UnityEngine;

[RequireComponent(typeof(PlaneBody))]
public class CharacterFX : MonoBehaviour
{
	public float moveSpeedEaseRatio = 0.99f;

	protected Rig mRig;

	private PlaneBody mPlaneBody;

	private float mIdleWeight = 1f;

	protected float mEasedSpeed;

	private float mRigSignOverride;

	private bool mOverrideRigSign;

	private float mTwistSign;

	protected float mNonOverrideVelocityThreshold = 0.01f;

	protected virtual void Start()
	{
		mRig = GetComponentInChildren<Rig>();
		mPlaneBody = GetComponent<PlaneBody>();
	}

	protected virtual void LateUpdate()
	{
		mRig.twist = ComputeRigTwist();
		mRig.EaseRotor();
		mRig.EaseTwist();
	}

	protected virtual float ComputeRigTwist()
	{
		if (mOverrideRigSign)
		{
			mTwistSign = mRigSignOverride;
		}
		else
		{
			float num = Vector3.Dot(mPlaneBody.Body.velocity, Vector3.Cross(mPlaneBody.GetPlane().normal, Vector3.up));
			if (num < 0f - mNonOverrideVelocityThreshold)
			{
				mTwistSign = 1f;
			}
			else if (num > mNonOverrideVelocityThreshold)
			{
				mTwistSign = -1f;
			}
		}
		return Mathf.Lerp(mTwistSign * 90f, 0f, mIdleWeight);
	}

	public void LockTurnLeft()
	{
		mOverrideRigSign = true;
		mRigSignOverride = 1f;
	}

	public void LockTurnRight()
	{
		mOverrideRigSign = true;
		mRigSignOverride = -1f;
	}

	public void LockTurnForward()
	{
		mOverrideRigSign = true;
		mRigSignOverride = 0f;
	}

	public void LockTurnAt(float value)
	{
		mOverrideRigSign = true;
		mRigSignOverride = value;
	}

	public void UnlockTurn(float threshold = 0.01f)
	{
		mOverrideRigSign = false;
		mNonOverrideVelocityThreshold = threshold;
	}

	[NotSignal]
	public void SetIdleWeight(float iw)
	{
		mIdleWeight = Mathf.Clamp01(iw);
		if (iw >= 0.99f)
		{
			mTwistSign = 0f;
		}
	}

	[NotSignal]
	public float ComputeMoveSpeed()
	{
		Vector3 vector = Vector3.zero;
		if (!mPlaneBody.Body.isKinematic)
		{
			vector = mPlaneBody.Body.velocity;
		}
		vector.y = 0f;
		mEasedSpeed = Ease.Towards(mEasedSpeed, vector.magnitude, moveSpeedEaseRatio);
		return mEasedSpeed;
	}
}
