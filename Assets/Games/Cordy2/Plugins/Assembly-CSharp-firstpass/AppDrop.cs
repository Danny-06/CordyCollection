using System;
using System.Collections;
using UnityEngine;

public class AppDrop : Dispatcher
{
	public bool activated = true;

	public float degreesPerSecond = 180f;

	public string analyticsData = string.Empty;

	public Transform collectionEffectPrefab;

	public Transform ghostCollectionEffectPrefab;

	public ParticleEmitter collectionEffectContinuousPrefab;

	[NonSerialized]
	public bool alreadyCollected;

	private Vector3 mInitialPosition;

	private bool mInitialPositionValid;

	private static int soundPlayIndex;

	private ParticleEmitter mEmitter;

	private Transform mRotor;

	private bool scaleCoroActive;

	private float scaleToU;

	public Vector3 initialPosition
	{
		get
		{
			return (!mInitialPositionValid) ? base.transform.position : mInitialPosition;
		}
	}

	public event Callback onCollected;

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
		Transform transform = base.transform;
		mInitialPosition = transform.position;
		mInitialPositionValid = true;
		mEmitter = SceneHelper.FastGetComponentInChildren<ParticleEmitter>(transform);
		mRotor = transform.Find("m_prop_energySeed");
		if (!activated)
		{
			EnableFX(false);
		}
		else if ((bool)mEmitter)
		{
			mEmitter.emit = Options.Inst.graphicSetting != GraphicSetting.Low;
		}
	}

	private void OnTriggerEnter(Collider c)
	{
		if (!activated || !c.CompareTag("Player"))
		{
			return;
		}
		if (!alreadyCollected)
		{
			GameStatus.Inst.EarnZap(1);
		}
		else
		{
			GameStatus.Inst.EarnGear(50);
			Purchase.Inst.EarnGears(50, false, false, false, false);
		}
		Jukebox inst = Jukebox.Inst;
		if ((bool)inst)
		{
			inst.PlaySFX("SFX_appGather", (soundPlayIndex == 0) ? 2f : ((soundPlayIndex != 1) ? 2.5f : 2.25f));
			soundPlayIndex++;
			if (soundPlayIndex >= 3)
			{
				soundPlayIndex = 0;
			}
		}
		if (onCollected != null)
		{
			onCollected(this);
		}
		alreadyCollected = true;
		if (collectionEffectPrefab != null)
		{
			SceneHelper.Duplicate(collectionEffectPrefab, mRotor.position, mRotor.rotation);
		}
		EnableFX(false);
		activated = false;
		StartCoroutine(DoDriftTo(Cordy.Inst.Rig.headJoint));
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
		if ((bool)mEmitter)
		{
			if (flag)
			{
				mEmitter.emit = Options.Inst.graphicSetting != GraphicSetting.Low;
			}
			else
			{
				mEmitter.emit = false;
			}
		}
	}

	private IEnumerator DoScaleTo(float targetU)
	{
		scaleToU = targetU;
		scaleCoroActive = true;
		base.gameObject.SetActive(true);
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
			base.gameObject.SetActive(false);
		}
		scaleCoroActive = false;
	}

	private IEnumerator DoDriftTo(Transform t)
	{
		float duration = 0.333f;
		for (float time = 0f; time < duration; time += Time.deltaTime)
		{
			mRotor.position = Ease.Towards(mRotor.position, t.position, 0.99f);
			yield return null;
		}
	}

	public void SetIsGhost()
	{
		if (alreadyCollected)
		{
			return;
		}
		alreadyCollected = true;
		GameStatus.Inst.EarnZap(1);
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>(true);
		foreach (Renderer renderer in componentsInChildren)
		{
			if (renderer is ParticleRenderer || renderer.gameObject.name.Contains("ubble"))
			{
				renderer.enabled = false;
				renderer.gameObject.SetActive(false);
			}
			else
			{
				renderer.material.shader = GameScope.FindShader("Cordy2/Zapdrop Ghost");
			}
		}
		if ((bool)ghostCollectionEffectPrefab)
		{
			collectionEffectPrefab = ghostCollectionEffectPrefab;
		}
	}
}
