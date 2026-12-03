using System.Collections;
using UnityEngine;

public class AppDrop : Dispatcher
{
	public bool activated = true;

	public bool doNotCollectIfAlreadyFullCharge;

	public float degreesPerSecond = 180f;

	public string analyticsData = string.Empty;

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
			mEmitter.emit = SettingsMgr.Inst.Mode != RenderMode.Lite;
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

	private void OnTriggerEnter(Collider c)
	{
		if (!activated || !c.CompareTag("Player"))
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
				Analytics.Inst.LevelPenetrationEvent(analyticsData);
			}
			if ((bool)mSfx)
			{
				mSfx.Play(1f);
			}
			if (onCollected != null)
			{
				onCollected(this);
			}
			EnableFX(false);
			activated = false;
			StartCoroutine(DoDriftTo(Cordy.Inst.Rig.headJoint));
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
			mEmitter.emit = SettingsMgr.Inst.Mode != RenderMode.Lite;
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
}
