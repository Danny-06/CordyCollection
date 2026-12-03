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

	protected new void OnEnable()
	{
		base.OnEnable();
		if (visibilityBased)
		{
			UpdateMgr.Inst.StartSequence(null, DoOnTagEnter(), SequenceType.RealTime);
		}
	}

	protected new void OnDisable()
	{
		base.OnDisable();
		if (visibilityBased && (bool)UpdateMgr.Inst)
		{
			UpdateMgr.Inst.StartSequence(null, DoOnTagExit(), SequenceType.RealTime);
		}
	}

	protected new void OnDestroy()
	{
		if (!UpdateMgr.isQuittingOrExitingLevel)
		{
			base.OnDestroy();
			if (objectsToKeepAlive != null)
			{
				PlanarStream.SetDisableDespawnTag(Root);
				OnTagExit(null);
			}
		}
	}

	private IEnumerator DoOnTagEnter()
	{
		if ((bool)this)
		{
			OnTagEnter(null);
		}
		yield break;
	}

	private IEnumerator DoOnTagExit()
	{
		if ((bool)this)
		{
			OnTagExit(null);
		}
		yield break;
	}
}
