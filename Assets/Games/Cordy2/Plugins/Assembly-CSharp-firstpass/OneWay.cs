using UnityEngine;

public class OneWay : ReloadableMonoBehaviour
{
	public Collider solidCollider;

	public TagTrigger passSensor;

	public TagTrigger stopSensor;

	public float thruSpeed = 7f;

	private Transform root;

	private int passMask;

	private int stopMask;

	public void Start()
	{
		root = base.transform;
		passSensor.onTriggered2 += OnEnterPass;
		passSensor.onExited2 += OnExitPass;
		stopSensor.onTriggered2 += OnEnterStop;
		stopSensor.onExited2 += OnExitStop;
	}

	public void OnEnterPass(Collider c)
	{
		int num = 1 << c.gameObject.layer;
		passMask |= num;
		if ((stopMask & num) == 0 && solidCollider.gameObject.activeInHierarchy && c.gameObject.activeInHierarchy && solidCollider != c)
		{
			Physics.IgnoreCollision(solidCollider, c, true);
		}
	}

	public void OnExitPass(Collider c)
	{
		int num = 1 << c.gameObject.layer;
		passMask &= ~num;
		if ((stopMask & num) != 0 && solidCollider.gameObject.activeInHierarchy && c.gameObject.activeInHierarchy && solidCollider != c)
		{
			Physics.IgnoreCollision(solidCollider, c, false);
		}
	}

	public void OnEnterStop(Collider c)
	{
		int num = 1 << c.gameObject.layer;
		stopMask |= num;
		if ((passMask & num) == 0)
		{
			if (solidCollider != c)
			{
				Physics.IgnoreCollision(solidCollider, c, false);
			}
		}
		else
		{
			if (!(thruSpeed > 0f))
			{
				return;
			}
			Rigidbody attachedRigidbody = c.attachedRigidbody;
			if ((bool)attachedRigidbody)
			{
				float num2 = Vector3.Dot(attachedRigidbody.velocity, root.up);
				if (num2 < thruSpeed && !attachedRigidbody.isKinematic)
				{
					attachedRigidbody.velocity += root.up * (thruSpeed - num2);
				}
			}
		}
	}

	public void OnExitStop(Collider c)
	{
		int num = 1 << c.gameObject.layer;
		stopMask &= ~num;
		if ((passMask & num) != 0 && solidCollider.gameObject.activeInHierarchy && c.gameObject.activeInHierarchy)
		{
			Physics.IgnoreCollision(solidCollider, c, true);
		}
	}
}
