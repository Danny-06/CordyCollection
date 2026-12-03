using System;
using UnityEngine;

public class StandTargetTriggerHelper : MonoBehaviour
{
	[NonSerialized]
	public MoveWithPlatforms mwp;

	[NonSerialized]
	public Transform floor;

	private void Update()
	{
		mwp.SetFloor(floor);
	}
}
