using UnityEngine;

[AddComponentMenu("Gameplay/Destructor")]
public class Destructor : MonoBehaviour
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
