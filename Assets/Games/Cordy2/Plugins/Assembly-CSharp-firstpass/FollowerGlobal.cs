using UnityEngine;

public class FollowerGlobal : ReloadableMonoBehaviour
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
			mRoot.position = target.position + offset;
		}
	}

	public void Set(Vector3 position)
	{
		mRoot.position = position + offset;
	}
}
