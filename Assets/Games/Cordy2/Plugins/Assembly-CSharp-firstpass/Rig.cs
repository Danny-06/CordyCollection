using UnityEngine;

[RequireComponent(typeof(AnimationPlayer))]
[RequireComponent(typeof(Animation))]
public class Rig : ReloadableMonoBehaviour
{
	private const float defaultRotorBlend = 0.99999f;

	[HideInInspector]
	public float twist;

	[HideInInspector]
	public bool tipsy;

	private Transform mRoot;

	private Transform mRotor;

	private Animation mAnim;

	private AnimationPlayer mPlayer;

	private Vector3 mPrevPosition;

	private Quaternion mPrevRotation;

	private Vector3 mTargetPosition = Vector3.zero;

	private Quaternion mTargetRotation = Quaternion.identity;

	private int mEasePauseCount;

	private Vector3 mBaseRigOffset = Vector3.zero;

	private float mRotationBlend;

	public Transform Root
	{
		get
		{
			return mRoot;
		}
	}

	public Transform Rotor
	{
		get
		{
			return mRotor;
		}
	}

	public bool IsUnderRotor
	{
		get
		{
			return mRoot.parent == mRotor;
		}
	}

	public AnimationPlayer Player
	{
		get
		{
			return mPlayer;
		}
	}

	public Animation Anim
	{
		get
		{
			return mAnim;
		}
	}

	public event Delegates.Action<Rig> onEasedRotor;

	public void EaseTwist()
	{
		if (tipsy)
		{
			mRoot.localRotation = Ease.Towards(mRoot.localRotation, Quaternion.AngleAxis((0f - twist) * 0.3f, Vector3.forward) * Quaternion.AngleAxis(twist * 0.7f, Vector3.up), 0.999f, 1f * Time.deltaTime);
		}
		else
		{
			mRoot.localRotation = Ease.Towards(mRoot.localRotation, Quaternion.AngleAxis(twist, Vector3.up), 0.9f, 10f * Time.deltaTime);
		}
	}

	public void EnableRotor(bool flag)
	{
		if (!flag)
		{
			mEasePauseCount++;
		}
		else if (mEasePauseCount > 0)
		{
			mEasePauseCount--;
			if (mEasePauseCount == 0)
			{
				SaveRotor();
			}
		}
	}

	public void Snap()
	{
		mRotor.localPosition = Vector3.zero;
		mRotor.localRotation = Quaternion.identity;
	}

	public void SnapToTarget()
	{
		mRotor.localPosition = mTargetPosition;
		mRotor.localRotation = mTargetRotation;
	}

	public void SetRotorTarget(Vector3 position, Quaternion rotation)
	{
		mTargetPosition = position;
		mTargetRotation = rotation;
	}

	public void ResetRotorTarget()
	{
		mTargetPosition = Vector3.zero;
		mTargetRotation = Quaternion.identity;
	}

	public void SetRotorBlend(float blend)
	{
		mRotationBlend = blend;
	}

	public void ResetRotorBlend()
	{
		mRotationBlend = 0.99999f;
	}

	public void SaveRotor()
	{
		if ((bool)mRotor)
		{
			mPrevPosition = mRotor.position;
			mPrevRotation = mRotor.rotation;
		}
	}

	public void RestoreRotor()
	{
		if ((bool)mRotor)
		{
			mRotor.position = mPrevPosition;
			mRotor.rotation = mPrevRotation;
		}
	}

	public Quaternion GetRotorTargetRotation()
	{
		return mTargetRotation;
	}

	public void Unparent(Transform toNode)
	{
		mRoot.parent = toNode;
	}

	public void Reparent()
	{
		if ((bool)mRotor)
		{
			mRotor.position = mRoot.position - mBaseRigOffset;
		}
		mRoot.parent = mRotor;
		SaveRotor();
	}

	public void EaseRotor()
	{
		if (mEasePauseCount == 0)
		{
			RestoreRotor();
			if ((bool)mRotor)
			{
				mRotor.localPosition = mTargetPosition;
				mRotor.localRotation = Ease.SlerpTowards(mRotor.localRotation, mTargetRotation, mRotationBlend);
			}
			SaveRotor();
		}
		if (onEasedRotor != null)
		{
			onEasedRotor(this);
		}
	}

	protected virtual void Awake()
	{
		mRoot = base.transform;
		mRotor = mRoot.parent;
		if ((bool)mRotor)
		{
			mBaseRigOffset = mRoot.position - mRotor.position;
		}
		mAnim = base.GetComponent<Animation>();
		mPlayer = GetComponent<AnimationPlayer>();
		ResetRotorBlend();
		SaveRotor();
	}
}
