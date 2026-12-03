using System.Collections;

public class CordyLeaveRest : Dispatcher
{
	public event Callback onCordyLeaveRest;

	private IEnumerator Start()
	{
		yield return null;
		while (Cordy.Inst.inputDirection == Cordy.InputDirection.None)
		{
			yield return null;
		}
		if (onCordyLeaveRest != null)
		{
			onCordyLeaveRest(this);
		}
	}
}
