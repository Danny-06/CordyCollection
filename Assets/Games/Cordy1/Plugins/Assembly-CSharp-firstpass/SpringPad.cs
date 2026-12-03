using System.Collections;
using UnityEngine;

[AddComponentMenu("Gameplay/SpringPad")]
public class SpringPad : Dispatcher
{
	public float power = 10f;

	public bool stopBeforeLaunch;

	public float extendDistance = 1f;

	public float extendTime = 0.2f;

	public float retractDelay;

	public float retractTime = 0.5f;

	public Transform thingToExtend;

	private bool mAnimating;

	private bool mRestartAnimation;

	private Transform mPlungerTransform;

	private Rigidbody mParentRigidbody;

	private SharedSoundFX sfx;

	public event Callback onSproing;

	private void Start()
	{
		Transform transform = base.transform;
		mPlungerTransform = thingToExtend;
		if (mPlungerTransform == null)
		{
			mPlungerTransform = transform;
		}
		sfx = base.gameObject.GetComponent<SharedSoundFX>();
		if (transform.parent != null)
		{
			mParentRigidbody = transform.parent.GetComponent<Rigidbody>();
		}
	}

	private void OnTriggerEnter(Collider c)
	{
		if (c.isTrigger)
		{
			return;
		}
		Rigidbody attachedRigidbody = c.attachedRigidbody;
		if ((bool)attachedRigidbody && !attachedRigidbody.isKinematic)
		{
			if (mParentRigidbody != null && !mParentRigidbody.isKinematic)
			{
				Launch(attachedRigidbody, power);
				Launch(mParentRigidbody, power * -0.5f);
			}
			else
			{
				Launch(attachedRigidbody, power);
			}
		}
		else if (mParentRigidbody != null && !mParentRigidbody.isKinematic)
		{
			Launch(mParentRigidbody, 0f - power);
		}
	}

	private void Launch(Rigidbody launchee, float factor)
	{
		if ((bool)sfx)
		{
			sfx.Play(1f);
		}
		Vector3 up = mPlungerTransform.up;
		if (stopBeforeLaunch)
		{
			launchee.velocity = up * factor;
		}
		else
		{
			Vector3 velocity = launchee.velocity;
			if (up.y > 0.25f && velocity.y < 0f)
			{
				velocity.y = 0f;
			}
			else if (up.y < -0.25f && velocity.y > 0f)
			{
				velocity.y = 0f;
			}
			velocity += up * (factor - Vector3.Dot(velocity, mPlungerTransform.up));
			launchee.velocity = velocity;
		}
		if (onSproing != null)
		{
			onSproing(this);
		}
		if (launchee == Cordy.Inst.Body && (!Cordy.Inst.IsGrounded || launchee.velocity.y > 0.01f) && !(Cordy.Inst.CurrentController is CordySwing))
		{
			Cordy.Inst.GetController<CordyJump>().SuperJump(false, 1f, true);
		}
		if (!mAnimating)
		{
			StartCoroutine(AnimateSpring());
		}
		else
		{
			mRestartAnimation = true;
		}
	}

	private IEnumerator AnimateSpring()
	{
		mAnimating = true;
		do
		{
			mRestartAnimation = false;
			if (thingToExtend != null)
			{
				Vector3 initialPosition = thingToExtend.localPosition;
				Vector3 finalPosition = initialPosition + thingToExtend.localRotation * Vector3.up * extendDistance;
				float invExtendTime = 1f / extendTime;
				for (float t = Time.deltaTime; t < extendTime; t += Time.deltaTime)
				{
					if (mRestartAnimation)
					{
						break;
					}
					thingToExtend.localPosition = Vector3.Lerp(initialPosition, finalPosition, t * invExtendTime);
					yield return null;
				}
				thingToExtend.localPosition = finalPosition;
				if (retractDelay > 0f && !mRestartAnimation)
				{
					yield return new WaitForSeconds(retractDelay);
				}
				float invRetractTime = 1f / retractTime;
				for (float t2 = 0f; t2 < retractTime; t2 += Time.deltaTime)
				{
					if (mRestartAnimation)
					{
						break;
					}
					thingToExtend.localPosition = Vector3.Lerp(finalPosition, initialPosition, t2 * invRetractTime);
					yield return null;
				}
				thingToExtend.localPosition = initialPosition;
			}
			else
			{
				yield return new WaitForSeconds(extendTime + retractDelay + retractTime);
			}
		}
		while (mRestartAnimation);
		mAnimating = false;
	}
}
