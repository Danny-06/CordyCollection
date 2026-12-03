using UnityEngine;

[AddComponentMenu("Gameplay/Destructor")]
public class Destructor : ReloadableMonoBehaviour
{
	public GameObject target;

	private void Start()
	{
		if (target == null)
		{
			target = base.gameObject;
		}
	}

	public void DestroyTarget(Dispatcher d)
	{
		Object.Destroy(target);
	}
}
