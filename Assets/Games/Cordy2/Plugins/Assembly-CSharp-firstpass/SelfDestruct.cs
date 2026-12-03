using System;
using System.Collections;
using UnityEngine;

public class SelfDestruct : ReloadableMonoBehaviour
{
	public float timeToLive = 5f;

	[NonSerialized]
	public float timeElapsed;

	private void Start()
	{
		UpdateMgr.Inst.StartSequence(null, DoStart());
	}

	public IEnumerator DoStart()
	{
		for (timeElapsed = 0f; timeElapsed < timeToLive; timeElapsed += Time.deltaTime)
		{
			yield return null;
			if (!this)
			{
				yield break;
			}
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	public void ActivateSelfDestruct(Dispatcher sender)
	{
		if ((bool)this)
		{
			base.enabled = true;
		}
	}
}
