using UnityEngine;

[AddComponentMenu("Gameplay/Event Heartbeat")]
public class Heartbeat : Dispatcher
{
	public float periodSeconds = 1f;

	public float initialElapsedSeconds;

	private float mTimer;

	public event Callback onHearbeat;

	public void Enable(Dispatcher sender)
	{
		if ((bool)this)
		{
			base.enabled = true;
		}
	}

	public void Disable(Dispatcher sender)
	{
		if ((bool)this)
		{
			base.enabled = false;
		}
	}

	private void Start()
	{
		mTimer = initialElapsedSeconds;
	}

	private void Update()
	{
		mTimer += Time.deltaTime;
		while (mTimer > periodSeconds)
		{
			mTimer -= periodSeconds;
			if (onHearbeat != null)
			{
				onHearbeat(this);
			}
			if (!base.enabled)
			{
				break;
			}
		}
	}
}
