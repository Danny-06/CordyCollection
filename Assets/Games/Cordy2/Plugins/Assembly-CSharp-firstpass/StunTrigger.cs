using UnityEngine;

public class StunTrigger : Dispatcher
{
	public string stunName = "light";

	private CordyStunned mCordyStunned;

	private Transform root;

	private void Start()
	{
		mCordyStunned = Cordy.Inst.GetController<CordyStunned>();
		if (stunName.Length == 0)
		{
			stunName = "light";
		}
		root = base.transform;
	}

	public void StunCordy(Dispatcher sender)
	{
		if (base.gameObject.activeInHierarchy)
		{
			mCordyStunned.Stun(stunName, root);
		}
	}

	public void StunCordyLite(Dispatcher sender)
	{
		if (base.gameObject.activeInHierarchy)
		{
			mCordyStunned.Stun(stunName, root);
		}
	}
}
