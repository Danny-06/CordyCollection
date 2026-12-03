using System.Collections.Generic;
using UnityEngine;

public class StandTargetTrigger : MonoBehaviour
{
	public Transform floor;

	private List<StandTargetTriggerHelper> helpers;

	private void Start()
	{
		helpers = new List<StandTargetTriggerHelper>();
		if (floor != null)
		{
			Rigidbody componentInChildren = floor.GetComponentInChildren<Rigidbody>();
			if (componentInChildren != null)
			{
				floor = componentInChildren.transform;
			}
		}
	}

	private void OnTriggerEnter(Collider c)
	{
		if (!c.isTrigger)
		{
			MoveWithPlatforms moveWithPlatforms = SceneHelper.SearchUpwardsFor<MoveWithPlatforms>(c.transform);
			if (!(moveWithPlatforms == null))
			{
				StandTargetTriggerHelper standTargetTriggerHelper = base.gameObject.AddComponent<StandTargetTriggerHelper>();
				standTargetTriggerHelper.mwp = moveWithPlatforms;
				standTargetTriggerHelper.floor = floor;
				helpers.Add(standTargetTriggerHelper);
			}
		}
	}

	private void OnTriggerExit(Collider c)
	{
		if (c.isTrigger)
		{
			return;
		}
		MoveWithPlatforms moveWithPlatforms = SceneHelper.SearchUpwardsFor<MoveWithPlatforms>(c.transform);
		if (moveWithPlatforms == null)
		{
			return;
		}
		int count = helpers.Count;
		for (int i = 0; i < count; i++)
		{
			StandTargetTriggerHelper standTargetTriggerHelper = helpers[i];
			if (standTargetTriggerHelper.mwp == moveWithPlatforms)
			{
				if (moveWithPlatforms.GetFloor() == floor)
				{
					moveWithPlatforms.SetFloor(null);
				}
				helpers.RemoveAt(i);
				Object.Destroy(standTargetTriggerHelper);
				break;
			}
		}
	}
}
