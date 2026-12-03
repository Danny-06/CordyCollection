using UnityEngine;

public class CordyStunned : Dispatcher, ICordyController
{
	public float stunDuration = 2f;

	public float stunInterval = 3f;

	public int hitCount = 1;

	private Cordy mCordy;

	private float mTick;

	public MonoBehaviour AsBehaviour
	{
		get
		{
			return this;
		}
	}

	public event Callback onStunned;

	public void Stun(Dispatcher dispatcher)
	{
		mCordy.RequestController<CordyStunned>();
	}

	public void InitializeController(Cordy cordy)
	{
		mCordy = cordy;
	}

	public bool CanEnterController(ICordyController previousController)
	{
		return false;
	}

	public bool CanLeaveController(ICordyController nextController)
	{
		return true;
	}

	public void EnterController(ICordyController previousController)
	{
		if (onStunned != null)
		{
			onStunned(this);
		}
		mTick = 0f;
		mCordy.EnableInert(true);
	}

	public void FixedUpdateController()
	{
		mTick += Time.deltaTime;
		if (mTick >= stunDuration)
		{
			mCordy.RequestController<CordyFreefall>();
		}
	}

	public void LeaveController(ICordyController nextController)
	{
		mCordy.EnableInert(false);
	}
}
