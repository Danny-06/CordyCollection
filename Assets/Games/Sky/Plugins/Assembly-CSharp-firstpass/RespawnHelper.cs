using System;
using UnityEngine;

public class RespawnHelper : MonoBehaviour
{
	private Transform mOrigTransform;

	private void OnRestart(bool firstTime = true)
	{
		if (base.transform.GetComponent<Rigidbody>() != null)
		{
			base.transform.GetComponent<Rigidbody>().angularVelocity = Vector3.zero;
			base.transform.rotation = Quaternion.identity;
		}
	}

	private void Start()
	{
		if (base.transform.parent != null && base.transform.parent.GetComponent<Spawnable>() != null)
		{
			Spawnable spawnable = SceneHelper.SearchUpwardsFor<Spawnable>(base.transform);
			if (!(spawnable != null))
			{
				return;
			}
			while (true)
			{
				Spawnable spawnable2 = SceneHelper.SearchUpwardsFor<Spawnable>(spawnable.transform.parent);
				if (spawnable2 != null)
				{
					spawnable = spawnable2;
					continue;
				}
				break;
			}
			Spawnable spawnable3 = spawnable;
			spawnable3.onAfterWake = (Delegates.Action<bool>)Delegate.Combine(spawnable3.onAfterWake, new Delegates.Action<bool>(OnRestart));
		}
		else
		{
			Spawnable spawnable = GetComponent<Spawnable>();
			Spawnable spawnable4 = spawnable;
			spawnable4.onAfterWake = (Delegates.Action<bool>)Delegate.Combine(spawnable4.onAfterWake, new Delegates.Action<bool>(OnRestart));
		}
	}
}
