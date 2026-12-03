using UnityEngine;

public class DontGoThroughSeams : MonoBehaviour
{
	private Rigidbody mBody;

	private PlaneBody mPlaneBody;

	private int consecutiveEnterCount;

	private Vector3 lastCollisionNormal;

	private Vector3 mLastEnterVel;

	private void Awake()
	{
		mBody = base.GetComponent<Rigidbody>();
		mPlaneBody = GetComponent<PlaneBody>();
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (collision.contacts.Length <= 0)
		{
			return;
		}
		consecutiveEnterCount++;
		Vector3 normal = collision.contacts[0].normal;
		if (consecutiveEnterCount > 1)
		{
			float num = Vector3.Dot(lastCollisionNormal, normal);
			if (num < -0.95f && mLastEnterVel.sqrMagnitude > 0.010000001f)
			{
				mBody.position -= mLastEnterVel * Time.fixedDeltaTime * 3f;
				if ((bool)mPlaneBody)
				{
					mPlaneBody.ClearVelocity();
				}
				else
				{
					mBody.velocity = Vector3.zero;
				}
			}
		}
		lastCollisionNormal = normal;
		mLastEnterVel = mBody.velocity;
	}

	private void OnCollisionExit(Collision collision)
	{
		consecutiveEnterCount = 0;
	}
}
