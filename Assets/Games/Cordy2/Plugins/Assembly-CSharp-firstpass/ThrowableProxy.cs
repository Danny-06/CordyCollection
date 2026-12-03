using UnityEngine;

public class ThrowableProxy : ReloadableMonoBehaviour, IThrowable
{
	public Transform throwRoot;

	private ProxyPullHelper mThrower;

	PlaneBody IThrowable.AsPlaneBody()
	{
		return null;
	}

	GameObject IThrowable.GetColliderGroup()
	{
		return throwRoot.gameObject;
	}

	bool IThrowable.CanPull()
	{
		return true;
	}

	void IThrowable.BeginPull(Plug plug)
	{
		mThrower = new ProxyPullHelper(this, plug);
	}

	void IThrowable.BeganPull()
	{
		mThrower.OnBeganPull();
	}

	bool IThrowable.BeginLift()
	{
		mThrower.Dispose();
		return false;
	}

	void IThrowable.Throw(Vector3 direction)
	{
	}
}
