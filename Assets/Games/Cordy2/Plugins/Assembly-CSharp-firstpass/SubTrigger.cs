using UnityEngine;

public class SubTrigger : ReloadableMonoBehaviour
{
	public TagTrigger mainTrigger;

	private void Awake()
	{
		if (mainTrigger == null)
		{
			base.enabled = false;
		}
	}

	private void OnTriggerEnter(Collider c)
	{
		mainTrigger.OnTriggerEnter(c);
	}

	private void OnTriggerExit(Collider c)
	{
		mainTrigger.OnTriggerExit(c);
	}
}
