using UnityEngine;

[AddComponentMenu("Gameplay/Activator")]
public class Activator : MonoBehaviour
{
	public GameObject target;

	public bool setRecursively = true;

	private void SetTargetActive(bool active)
	{
		GameObject gameObject = ((!(target != null)) ? base.gameObject : target);
		if (setRecursively)
		{
			gameObject.SetActiveRecursively(active);
		}
		else
		{
			gameObject.active = active;
		}
	}

	public void ActivateTarget(Dispatcher d)
	{
		SetTargetActive(true);
	}

	public void DeactivateTarget(Dispatcher d)
	{
		SetTargetActive(false);
	}

	private void OnDrawGizmos()
	{
		Gizmos.DrawIcon(base.transform.position, "activate.png");
	}
}
