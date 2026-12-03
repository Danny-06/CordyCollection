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
		if (target != null)
		{
			Object.Destroy(target);
		}
	}

	public void DeactivateTarget(Dispatcher d)
	{
		if (target != null)
		{
			target.SetActiveRecursively(false);
		}
	}

	private void OnDrawGizmos()
	{
		Gizmos.DrawIcon(base.transform.position, "bomb.png");
	}
}
