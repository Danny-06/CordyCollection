using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class VelocityLimiter : Dispatcher
{
	public float maxSpeed = 20f;

	private Rigidbody body;

	private new void Awake()
	{
		base.Awake();
		body = GetComponentInChildren<Rigidbody>();
	}

	public void FixedUpdate()
	{
		Vector3 velocity = body.velocity;
		float sqrMagnitude = velocity.sqrMagnitude;
		if (sqrMagnitude > maxSpeed * maxSpeed)
		{
			body.velocity = velocity * (maxSpeed / Mathf.Sqrt(sqrMagnitude));
		}
	}
}
