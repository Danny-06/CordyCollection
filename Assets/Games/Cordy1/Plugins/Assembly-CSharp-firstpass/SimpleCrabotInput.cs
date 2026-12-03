using UnityEngine;

public class SimpleCrabotInput : MonoBehaviour
{
	public float sensorRadius = 0.2f;

	public Vector3 sensorOffset = new Vector3(0f, 0.1f, 0f);

	private Crabot mBot;

	private Sensor mCurrent;

	private Sensor mPending;

	public void Reset()
	{
		mCurrent.Reset();
		mPending.Reset();
	}

	private void OnCrabotStarted()
	{
		mBot = GetComponent<Crabot>();
		Vector3 localPosition = mBot.Collider.transform.localPosition;
		localPosition.x -= mBot.MovementDirectionSign * mBot.Collider.bounds.size.x * 0.5f;
		localPosition += sensorOffset;
		mCurrent = CreateSensor(localPosition);
		localPosition.x *= -1f;
		mPending = CreateSensor(localPosition);
		mBot.onTurnAround += OnTurnAround;
		if (mBot.MovementDirectionSign < 0f)
		{
			OnTurnAround(null);
		}
	}

	private void FixedUpdate()
	{
		if (mCurrent.ColliderCount > 0 && mPending.ColliderCount == 0)
		{
			mBot.ReverseDirection(null);
		}
	}

	private void OnTurnAround(Dispatcher d)
	{
		Sensor sensor = mCurrent;
		mCurrent = mPending;
		mPending = sensor;
	}

	private void OnDrawGizmos()
	{
		if (Application.isPlaying)
		{
			if (mCurrent != null)
			{
				Gizmos.color = Color.yellow;
				Gizmos.DrawWireSphere(mCurrent.transform.position, sensorRadius);
			}
			if (mPending != null)
			{
				Gizmos.color = Color.gray;
				Gizmos.DrawWireSphere(mPending.transform.position, sensorRadius);
			}
		}
	}

	private Sensor CreateSensor(Vector3 localPosition)
	{
		GameObject gameObject = new GameObject("SimpleSensor");
		Transform transform = gameObject.transform;
		transform.parent = mBot.Root.Find("GroundRotor");
		if (transform.parent == null)
		{
			transform.parent = mBot.Root;
		}
		transform.localPosition = localPosition;
		transform.localRotation = Quaternion.identity;
		SphereCollider sphereCollider = gameObject.AddComponent<SphereCollider>();
		sphereCollider.isTrigger = true;
		sphereCollider.radius = sensorRadius;
		Physics.IgnoreCollision(sphereCollider, mBot.Collider);
		Physics.IgnoreCollision(sphereCollider, mBot.Sensor.Collider);
		AutoActivatorOnVisibility component = GetComponent<AutoActivatorOnVisibility>();
		if (component != null)
		{
			component.onBecameVisible += Reset;
		}
		return gameObject.AddComponent<Sensor>();
	}
}
