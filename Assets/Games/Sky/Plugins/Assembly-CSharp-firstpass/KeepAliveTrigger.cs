using System.Collections;
using UnityEngine;

[AddComponentMenu("Gameplay/KeepAlive Trigger")]
public class KeepAliveTrigger : TagTrigger
{
	public Transform[] objectsToKeepAlive;

	public bool visibilityBased;

	private int enteredCount;

	private bool wasOwnDespawnAlreadyDisabled;

	protected override void OnTagEnter(Collider c)
	{
		if (++enteredCount == 1)
		{
			Transform[] array = objectsToKeepAlive;
			foreach (Transform t in array)
			{
				PlanarStream.DisableAutomaticDespawn(t);
			}
			if (!visibilityBased)
			{
				wasOwnDespawnAlreadyDisabled = PlanarStream.DisableAutomaticDespawn(Root);
			}
		}
	}

	protected override void OnTagExit(Collider c)
	{
		if (enteredCount-- == 1)
		{
			Transform[] array = objectsToKeepAlive;
			foreach (Transform t in array)
			{
				PlanarStream.ReEnableAutomaticDespawn(t);
			}
			if (!visibilityBased && !wasOwnDespawnAlreadyDisabled)
			{
				PlanarStream.ReEnableAutomaticDespawn(Root);
			}
		}
	}

	protected new void Awake()
	{
		base.Awake();
		doEnter = true;
		doExit = true;
		if (visibilityBased)
		{
			tagFilter = "Nothing";
		}
	}

	private IEnumerator Start()
	{
		if (Time.time < 2f)
		{
			yield return new WaitForSeconds(2f - Time.time);
		}
		Transform[] array = objectsToKeepAlive;
		foreach (Transform t in array)
		{
			PlanarStream.CacheStreamObjectLookup(t);
		}
	}

	protected new void OnEnable()
	{
		base.OnEnable();
		if (visibilityBased)
		{
			OnTagEnter(null);
		}
	}

	protected new void OnDisable()
	{
		base.OnDisable();
		if (visibilityBased)
		{
			OnTagExit(null);
		}
	}
}
