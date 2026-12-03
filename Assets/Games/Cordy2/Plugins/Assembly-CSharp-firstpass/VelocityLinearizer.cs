using UnityEngine;

public class VelocityLinearizer : ReloadableMonoBehaviour
{
	public float factor = -4f;

	public int bodyCount;

	private VelocityLimiter limiter;

	private Rigidbody mBody;

	private void Awake()
	{
		mBody = base.GetComponent<Rigidbody>();
		limiter = GetComponent<VelocityLimiter>();
	}

	private void Update()
	{
		if (bodyCount == 0)
		{
			return;
		}
		float x = mBody.velocity.x;
		float num = mBody.angularVelocity.z * factor;
		if (!(MathUtil.Abs(num) > MathUtil.Abs(x)) || (!(x > 1E-07f) && !(x < -1E-07f)))
		{
			return;
		}
		if (!mBody.isKinematic)
		{
			float num2 = mBody.velocity.x * (num / x);
			if (num2 > 100f)
			{
				num2 = 100f;
			}
			else if (num2 < -100f)
			{
				num2 = -100f;
			}
			mBody.velocity = new Vector3(num2, mBody.velocity.y, mBody.velocity.z);
		}
		if ((bool)limiter)
		{
			limiter.FixedUpdate();
		}
	}

	private bool FilterCollision(Collision collision)
	{
		Rigidbody rigidbody = collision.rigidbody;
		if (rigidbody != null && !rigidbody.isKinematic)
		{
			return false;
		}
		bool flag = false;
		ContactPoint[] contacts = collision.contacts;
		foreach (ContactPoint contactPoint in contacts)
		{
			if (!contactPoint.otherCollider.isTrigger)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return false;
		}
		return true;
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (FilterCollision(collision))
		{
			bodyCount++;
		}
	}

	private void OnCollisionExit(Collision collision)
	{
		if (FilterCollision(collision))
		{
			bodyCount--;
		}
	}
}
