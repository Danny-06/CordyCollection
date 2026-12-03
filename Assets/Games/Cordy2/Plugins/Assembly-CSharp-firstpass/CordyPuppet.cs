using UnityEngine;

public class CordyPuppet : ReloadableMonoBehaviour, ICordyController
{
	private Cordy mCordy;

	public MonoBehaviour AsBehaviour
	{
		get
		{
			return this;
		}
	}

	public void InitializeController(Cordy cordy)
	{
		mCordy = cordy;
	}

	public bool CanEnterController(ICordyController previousController)
	{
		return true;
	}

	public bool CanLeaveController(ICordyController nextController)
	{
		return true;
	}

	public void EnterController(ICordyController previousController)
	{
		mCordy.Body.useGravity = false;
	}

	public void FixedUpdateController()
	{
	}

	public void LeaveController(ICordyController nextController)
	{
		mCordy.Body.useGravity = true;
	}
}
