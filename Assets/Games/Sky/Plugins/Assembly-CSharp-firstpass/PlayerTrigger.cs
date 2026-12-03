using UnityEngine;

[AddComponentMenu("Gameplay/Player Trigger")]
public class PlayerTrigger : TagTrigger
{
	public bool activeByDefault = true;

	public void Activate(Dispatcher sender)
	{
		base.gameObject.active = true;
	}

	public void Deactivate(Dispatcher sender)
	{
		base.gameObject.active = false;
	}

	private void Start()
	{
		doEnter = true;
		doExit = true;
		tagFilter = "Player";
		if (!activeByDefault)
		{
			base.gameObject.active = false;
		}
	}
}
