using UnityEngine;

[AddComponentMenu("Gameplay/Player Trigger")]
public class PlayerTrigger : TagTrigger
{
	public bool activeByDefault = true;

	public void Activate(Dispatcher sender)
	{
		base.gameObject.SetActive(true);
	}

	public void Deactivate(Dispatcher sender)
	{
		base.gameObject.SetActive(false);
	}

	private void Start()
	{
		doEnter = true;
		doExit = true;
		tagFilter = "Player";
		if (!activeByDefault)
		{
			base.gameObject.SetActive(false);
		}
	}
}
