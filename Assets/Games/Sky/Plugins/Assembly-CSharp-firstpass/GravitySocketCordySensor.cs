using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public class GravitySocketCordySensor : TagTrigger
{
	private GravitySocket mSocket;

	private void Start()
	{
		mSocket = base.transform.parent.GetComponent<GravitySocket>();
	}

	protected override void OnTagEnter(Collider c)
	{
		mSocket.SetEnable(false);
	}

	protected override void OnTagExit(Collider c)
	{
		mSocket.SetEnable(true);
	}
}
