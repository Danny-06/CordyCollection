using System;
using UnityEngine;

public class Bullet : ReloadableMonoBehaviour
{
	private const float minDistBeforeCollision = 0.5f;

	public float initialSpeed = 5f;

	public Vector3 velocity;

	public float duration = 3f;

	public bool passThroughWalls;

	[NonSerialized]
	public Transform root;

	private float time;

	[NonSerialized]
	public GameObject lastOwner;

	private void Awake()
	{
		root = base.transform;
		if (!passThroughWalls)
		{
			Rigidbody orAddComponent = SceneHelper.GetOrAddComponent<Rigidbody>(base.gameObject);
			orAddComponent.isKinematic = true;
			orAddComponent.useGravity = false;
			orAddComponent.angularDrag = 0f;
		}
	}

	private void Update()
	{
		float deltaTime = Time.deltaTime;
		root.localPosition += velocity * deltaTime;
		time += deltaTime;
		if (time >= duration)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	private void OnTriggerEnter(Collider c)
	{
		if (passThroughWalls || time * initialSpeed < 0.5f)
		{
			return;
		}
		if (c.isTrigger)
		{
			AutoPusher component = c.GetComponent<AutoPusher>();
			if ((bool)component)
			{
				component.OnBulletEnter(base.GetComponent<Collider>());
				if ((bool)lastOwner)
				{
					PhysicsHelper.DisableCollisionsBetweenObjects(base.gameObject, lastOwner, false);
					lastOwner = null;
				}
			}
		}
		else
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	public void IgnoreCollisionWith(GameObject owner)
	{
		PhysicsHelper.DisableCollisionsBetweenObjects(base.gameObject, owner, true);
		lastOwner = owner;
	}
}
