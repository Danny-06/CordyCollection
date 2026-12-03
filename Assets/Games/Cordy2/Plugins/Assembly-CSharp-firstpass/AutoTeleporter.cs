using System.Collections;
using UnityEngine;

public class AutoTeleporter : ReloadableMonoBehaviour
{
	public Transform teleportToTarget;

	public bool stopMoving;

	public bool stopSpinning;

	public bool forceUpright;

	private static AutoTeleporterHelper mHelper;

	private void Awake()
	{
		base.gameObject.tag = "Teleport";
	}

	private void Start()
	{
		mHelper = SceneHelper.FastGetComponentInChildren<AutoTeleporterHelper>(base.gameObject);
	}

	public static void Teleport(Transform thingToTeleport, Component teleporter)
	{
		if (mHelper != null)
		{
			mHelper.Teleport();
		}
		if (!teleporter || !thingToTeleport)
		{
			return;
		}
		AutoTeleporter autoTeleporter = SceneHelper.FastGetComponentInChildren<AutoTeleporter>(teleporter);
		if (!autoTeleporter || !autoTeleporter.teleportToTarget)
		{
			return;
		}
		thingToTeleport.position = autoTeleporter.teleportToTarget.position;
		if (autoTeleporter.forceUpright)
		{
			UpdateMgr.Inst.StartSequence(null, DoClearRotationForAFewFrames(thingToTeleport));
		}
		if (!autoTeleporter.stopMoving && !autoTeleporter.stopSpinning)
		{
			return;
		}
		Rigidbody rigidbody = SceneHelper.FastGetComponentInChildren<Rigidbody>(thingToTeleport);
		if ((bool)rigidbody)
		{
			if (autoTeleporter.stopMoving)
			{
				UpdateMgr.Inst.StartSequence(null, DoStopMovingForAFewFrames(rigidbody));
			}
			if (autoTeleporter.stopSpinning)
			{
				UpdateMgr.Inst.StartSequence(null, DoStopSpinningForAFewFrames(rigidbody));
			}
		}
	}

	private static IEnumerator DoStopSpinningForAFewFrames(Rigidbody rb)
	{
		for (int i = 0; i < 8; i++)
		{
			if ((bool)rb)
			{
				rb.angularVelocity = Vector3.zero;
			}
			yield return null;
		}
	}

	private static IEnumerator DoStopMovingForAFewFrames(Rigidbody rb)
	{
		for (int i = 0; i < 8; i++)
		{
			if ((bool)rb)
			{
				rb.velocity = Vector3.zero;
			}
			yield return null;
		}
	}

	private static IEnumerator DoClearRotationForAFewFrames(Transform t)
	{
		for (int i = 0; i < 8; i++)
		{
			if ((bool)t)
			{
				t.localRotation = Quaternion.identity;
			}
			yield return null;
		}
	}
}
