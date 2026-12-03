using UnityEngine;

public class PushButtonPlug : ReloadableMonoBehaviour
{
	public IPressable pushButton;

	private Transform mTransform;

	private void Awake()
	{
		mTransform = base.transform;
	}

	private void OnCollisionEnter(Collision c)
	{
		if (pushButton == null || !pushButton.CanPress(c))
		{
			return;
		}
		Vector3 up = mTransform.up;
		if (Vector3.Dot(c.relativeVelocity, up) <= 0.01f && c.rigidbody != null && c.rigidbody.mass >= 0.02f && (c.contacts.Length == 0 || (Vector3.Dot(c.contacts[0].normal, up) < -0.25f && Vector3.Dot(c.contacts[0].normal, c.relativeVelocity) > 0.25f)))
		{
			pushButton.Press();
			if (pushButton.ShouldDisableOnPress())
			{
				base.enabled = false;
			}
		}
	}
}
