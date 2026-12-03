using UnityEngine;

public class PoiRegion : ReloadableMonoBehaviour
{
	public Transform[] targets;

	private void Awake()
	{
		TagTrigger[] componentsInChildren = GetComponentsInChildren<TagTrigger>(true);
		foreach (TagTrigger tagTrigger in componentsInChildren)
		{
			tagTrigger.onTriggered2 += OnEnter;
			tagTrigger.onExited2 += OnExit;
		}
	}

	private void OnEnter(Collider c)
	{
		if (!c.isTrigger)
		{
			Rigidbody attachedRigidbody = c.attachedRigidbody;
			PoiResponder component = attachedRigidbody.GetComponent<PoiResponder>();
			if ((bool)component)
			{
				component.pointsOfInterest.AddRange(targets);
				component.nextTargetUpdate = 0f;
			}
		}
	}

	private void OnExit(Collider c)
	{
		if (c.isTrigger)
		{
			return;
		}
		Rigidbody attachedRigidbody = c.attachedRigidbody;
		PoiResponder component = attachedRigidbody.GetComponent<PoiResponder>();
		if ((bool)component)
		{
			Transform[] array = targets;
			foreach (Transform item in array)
			{
				component.pointsOfInterest.Remove(item);
			}
			component.nextTargetUpdate = 0f;
		}
	}
}
