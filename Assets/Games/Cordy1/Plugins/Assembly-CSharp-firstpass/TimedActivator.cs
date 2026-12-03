using System.Collections;
using UnityEngine;

public class TimedActivator : MonoBehaviour
{
	public float time = 4f;

	public GameObject target;

	public bool setRecursively = true;

	private IEnumerator SetTargetActive(bool active)
	{
		yield return new WaitForSeconds(time);
		GameObject obj = ((!(target != null)) ? base.gameObject : target);
		if (setRecursively)
		{
			obj.SetActiveRecursively(active);
		}
		else
		{
			obj.active = active;
		}
	}

	public void ActivateTarget(Dispatcher d)
	{
		StartCoroutine(SetTargetActive(true));
	}

	public void DeactivateTarget(Dispatcher d)
	{
		StartCoroutine(SetTargetActive(false));
	}

	private void OnDrawGizmos()
	{
		Gizmos.DrawIcon(base.transform.position, "activate.png");
	}
}
