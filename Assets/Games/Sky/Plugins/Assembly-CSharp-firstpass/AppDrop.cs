using System.Collections;
using UnityEngine;

public class AppDrop : Dispatcher
{
	public bool activated = true;

	public bool doNotCollectIfAlreadyFullCharge;

	public float degreesPerSecond = 180f;

	public string analyticsData = string.Empty;

	public LevelSection section;

	public Transform collectionEffectPrefab;

	public ParticleEmitter collectionEffectContinuousPrefab;

	private SharedSoundFX mSfx;

	private ParticleEmitter mEmitter;

	private Transform mRotor;

	private AutoActivatorOnVisibility activator;

	private bool scaleCoroActive;

	private float scaleToU;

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
		mEmitter = GetComponentInChildren<ParticleEmitter>();
		mSfx = GetComponent<SharedSoundFX>();
		mRotor = base.transform.Find("m_prop_energySeed");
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
		if (!activated || !c0.CompareTag("Player"))
		{
			return;
		}
		bool flag = Cordy.Inst.Status.chargeCount < 6;
		if (flag)
		{
			Cordy.Inst.Status.Charge(1);
		}
		if (flag || !doNotCollectIfAlreadyFullCharge)
		{
			if (analyticsData != string.Empty)
			{
				Analytics.Inst.DoEvent("LevelPenetration", analyticsData);
			}
			if ((bool)mSfx)
			{
				mSfx.Play(1f);
			}
			if (onCollected != null)
			{
				onCollected(this);
			}
			if (collectionEffectPrefab != null)
			{
				Transform transform = SceneHelper.Duplicate(collectionEffectPrefab, mRotor.position, mRotor.rotation);
				transform.parent = mRotor;
			}
			activated = false;
			StartCoroutine(DoDriftTo(Cordy.Inst.Rig.rightHandJoint));
			ResultsSequence resultsSequence = SceneHelper.SearchUpwardsFor<ResultsSequence>(base.transform);
			if (resultsSequence != null)
			{
				resultsSequence.Trigger(null);
			}
		}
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
		ParticleEmitter emitter = null;
		ParticleRenderer pRenderer = null;
		if (collectionEffectContinuousPrefab != null)
		{
			emitter = SceneHelper.Duplicate(collectionEffectContinuousPrefab, mRotor.position, mRotor.rotation);
			emitter.transform.parent = mRotor;
			pRenderer = emitter.GetComponent<ParticleRenderer>();
		}
		StartCoroutine(DoScaleTo(0.25f));
		for (float time = 0f; time < 1f; time += Time.deltaTime)
		{
			if (pRenderer != null)
			{
				pRenderer.lengthScale = 4f * mRotor.localScale.x;
				pRenderer.velocityScale = 1f * mRotor.localScale.x;
				pRenderer.maxParticleSize = 0.07f * mRotor.localScale.x;
			}
			yield return null;
		}
		float duration = 1f;
		for (float time2 = 0f; time2 < duration; time2 += Time.deltaTime)
		{
			if (pRenderer != null)
			{
				pRenderer.lengthScale = 4f * mRotor.localScale.x;
				pRenderer.velocityScale = 1f * mRotor.localScale.x;
				pRenderer.maxParticleSize = 0.07f * mRotor.localScale.x;
			}
			Vector3 destPos = t.position;
			destPos.x *= 2f;
			mRotor.position = Ease.Towards(mRotor.position, destPos, 0.999f);
			yield return null;
		}
		duration = 2f;
		t = Cordy.Inst.Rig.leftHandJoint;
		for (float time3 = 0f; time3 < duration; time3 += Time.deltaTime)
		{
			Vector3 destPos2 = t.position;
			destPos2.x *= 2f;
			mRotor.position = Ease.Towards(mRotor.position, destPos2, 0.999f);
			yield return null;
		}
		StartCoroutine(DoScaleTo(0.01f));
		if (emitter != null)
		{
			emitter.emit = false;
			while (emitter.particleCount > 0)
			{
				yield return null;
			}
		}
		for (float time4 = 0f; time4 < 1f; time4 += Time.deltaTime)
		{
			yield return null;
		}
		EnableFX(false);
		if (activator != null)
		{
			activator.ReAllowDeactivation();
		}
		for (float time5 = 0f; time5 < 1f; time5 += Time.deltaTime)
		{
			yield return null;
		}
		Object.Destroy(base.gameObject);
	}
}
