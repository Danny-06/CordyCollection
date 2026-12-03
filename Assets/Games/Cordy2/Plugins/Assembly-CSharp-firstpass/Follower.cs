using UnityEngine;

public class Follower : ReloadableMonoBehaviour
{
	public Transform target;

	public Vector3 offset;

	public bool doNotFollow;

	private Transform mRoot;

	private void Start()
	{
		mRoot = base.transform;
		Follow();
	}

	private void Update()
	{
		if (!doNotFollow)
		{
			Follow();
		}
	}

	private void Follow()
	{
		if (target != null)
		{
			mRoot.localPosition = target.localPosition + offset;
		}
	}

	public void Set(Vector3 localPosition)
	{
		mRoot.localPosition = localPosition + offset;
	}
}
