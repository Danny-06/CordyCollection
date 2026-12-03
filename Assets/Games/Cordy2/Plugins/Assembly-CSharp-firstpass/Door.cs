using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
[RequireComponent(typeof(Rigidbody))]
public class Door : Dispatcher
{
	protected override void Awake()
	{
		Object.Destroy(base.gameObject);
	}
}
