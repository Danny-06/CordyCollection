using UnityEngine;

public class OnTriggerEnterHelper : ReloadableMonoBehaviour
{
	public event Delegates.Action<Collider> onTriggerEnter;

	private void OnTriggerEnter(Collider c)
	{
		if (onTriggerEnter != null)
		{
			onTriggerEnter(c);
		}
	}
}
