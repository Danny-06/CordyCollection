using System.Collections;
using UnityEngine;

public class CollectibleOutfit : Dispatcher
{
	public bool activated = true;

	private ParticleEmitter mEmitter;

	private Transform mRotor;

	private AutoActivatorOnVisibility activator;

	private bool scaleCoroActive;

	private float scaleToU;

	public void Enable(Dispatcher d)
	{
		if (!activated)
		{
			activated = true;
			EnableFX(true);
		}
	}

	public void Disable(Dispatcher d)
	{
		if (activated)
		{
			activated = false;
			EnableFX(false);
		}
	}

	private void Start()
	{
		StartCoroutine(DoSuicideIfAlreadyCollected());
		mEmitter = GetComponentInChildren<ParticleEmitter>();
		mRotor = base.transform.Find("outfit");
		if (!activated)
		{
			EnableFX(false);
		}
		else if ((bool)mEmitter)
		{
			mEmitter.emit = Options.Inst.graphicSetting != GraphicSetting.Low;
		}
		activator = GetComponent<AutoActivatorOnVisibility>();
	}

	private void Update()
	{
		if ((bool)mEmitter && Time.timeScale == 0f)
		{
			mEmitter.Simulate(RealTime.DeltaTime);
		}
	}

	private void OnTriggerEnter(Collider c0)
	{
		EnableFX(false);
		StartCoroutine(MetagameHelper.Inst.DoInvUnlock());
	}

	private void EnableFX(bool flag)
	{
		if (!scaleCoroActive)
		{
			StopAllCoroutines();
			StartCoroutine(DoScaleTo((!flag) ? 0f : 1f));
		}
		else
		{
			scaleToU = ((!flag) ? 0f : 1f);
		}
		if (flag)
		{
			mEmitter.emit = Options.Inst.graphicSetting != GraphicSetting.Low;
		}
		else
		{
			mEmitter.emit = false;
		}
	}

	private IEnumerator DoScaleTo(float targetU)
	{
		scaleToU = targetU;
		scaleCoroActive = true;
		if (activator != null)
		{
			activator.PreventDeactivation();
		}
		base.gameObject.SetActiveRecursively(true);
		float duration = 0.333f;
		float invDuration = 1f / duration;
		float u = mRotor.localScale.x;
		if (u == scaleToU)
		{
			scaleCoroActive = false;
			yield break;
		}
		while (true)
		{
			bool before = u > scaleToU;
			u += Time.deltaTime * invDuration * ((!before) ? 1f : (-1f));
			bool after = u > scaleToU;
			if (before != after)
			{
				break;
			}
			mRotor.localScale = new Vector3(u, u, u);
			yield return null;
		}
		mRotor.localScale = new Vector3(scaleToU, scaleToU, scaleToU);
		if (scaleToU == 0f)
		{
			base.gameObject.SetActiveRecursively(false);
		}
		if (activator != null)
		{
			activator.ReAllowDeactivation();
		}
		scaleCoroActive = false;
	}

	private IEnumerator DoDriftTo(Transform t)
	{
		if (activator != null)
		{
			activator.PreventDeactivation();
		}
		float duration = 0.333f;
		for (float time = 0f; time < duration; time += Time.deltaTime)
		{
			mRotor.position = Ease.Towards(mRotor.position, t.position, 0.99f);
			yield return null;
		}
		if (activator != null)
		{
			activator.ReAllowDeactivation();
		}
	}

	private IEnumerator DoSuicideIfAlreadyCollected()
	{
		while (MetagameHelper.Inst == null || MetagameHelper.Inst.GetCurrentLevelData() == null)
		{
			yield return null;
		}
		if (MetagameHelper.Inst.IsInvAlreadyUnlocked())
		{
			Object.Destroy(base.gameObject);
		}
	}
}
