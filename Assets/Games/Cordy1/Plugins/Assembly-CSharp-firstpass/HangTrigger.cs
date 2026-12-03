public class HangTrigger : Trigger<CordyHang>
{
	private void Start()
	{
		tagFilter = "Player";
		doExit = false;
	}

	protected override void OnEnter(CordyHang cordy)
	{
		cordy.Hang(this);
	}
}
