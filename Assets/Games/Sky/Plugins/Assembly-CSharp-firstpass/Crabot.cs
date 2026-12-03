using UnityEngine;

[RequireComponent(typeof(Outlet))]
public class Crabot : CharacterBody
{
	public enum Status
	{
		Moving = 0,
		Stunned = 1,
		FlippedOver = 2
	}

	public Status status;

	public bool canBeStunned = true;

	public bool flipOnStun;

	public bool isStatic;

	public float movingSpeed = 1f;

	public float playerTrampolineFactor = 1f;

	public float stunTimeout = 5f;

	public float movingForceLimit = 5f;
}
