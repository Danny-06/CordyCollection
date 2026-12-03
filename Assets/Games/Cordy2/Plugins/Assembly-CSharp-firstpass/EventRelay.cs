using System;
using UnityEngine;

public class EventRelay : ReloadableMonoBehaviour
{
	public enum IndirectTarget
	{
		None = 0,
		Cordy = 1,
		CordyRig = 2
	}

	public GameObject directTarget;

	public IndirectTarget indirectTarget;

	[NonSerialized]
	public bool targetSet;

	public void SetTarget()
	{
		switch (indirectTarget)
		{
		case IndirectTarget.Cordy:
		{
			Cordy cordy2 = Cordy.Inst;
			if (!cordy2)
			{
				cordy2 = SceneHelper.Find<Cordy>();
			}
			if ((bool)cordy2)
			{
				directTarget = cordy2.gameObject;
			}
			break;
		}
		case IndirectTarget.CordyRig:
		{
			Cordy cordy = Cordy.Inst;
			if (!cordy)
			{
				cordy = SceneHelper.Find<Cordy>();
			}
			CordyRig cordyRig = null;
			if ((bool)cordy)
			{
				cordyRig = cordy.Rig;
				if (!cordyRig)
				{
					cordyRig = SceneHelper.GetComponentInChildrenIncludingDisabled<CordyRig>(cordy);
				}
			}
			if (!cordyRig)
			{
				cordyRig = SceneHelper.Find<CordyRig>();
			}
			if ((bool)cordyRig)
			{
				directTarget = cordyRig.gameObject;
			}
			break;
		}
		}
		targetSet = directTarget;
	}

	public GameObject GetTarget()
	{
		if (!targetSet || !directTarget)
		{
			SetTarget();
		}
		return directTarget;
	}
}
