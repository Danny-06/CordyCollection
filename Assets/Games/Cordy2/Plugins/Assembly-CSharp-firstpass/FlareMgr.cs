using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlareMgr : ReloadableMonoBehaviour
{
	public static FlareMgr Inst;

	private List<LensFlareFX> mFlares;

	private List<CoronaFX> mCoronas;

	private int mDisableRefCount = 1;

	public void RegisterFlare(LensFlareFX flare)
	{
		mFlares.Add(flare);
	}

	public void UnregisterFlare(LensFlareFX flare)
	{
		mFlares.Remove(flare);
	}

	public void RegisterFlare(CoronaFX corona)
	{
		mCoronas.Add(corona);
	}

	public void UnregisterFlare(CoronaFX corona)
	{
		mCoronas.Remove(corona);
	}

	public void SetBrightness(float brightnessMultiplier)
	{
		int count = mFlares.Count;
		for (int i = 0; i < count; i++)
		{
			mFlares[i].mFlare.brightness = mFlares[i].mBrightness * brightnessMultiplier;
		}
		EnableCoronas(brightnessMultiplier > 0.5f);
	}

	public void FadeToBrightness(float brightnessMultiplier, float fadeSeconds)
	{
		if (fadeSeconds < 0.0001f)
		{
			SetBrightness(brightnessMultiplier);
			return;
		}
		int count = mFlares.Count;
		for (int i = 0; i < count; i++)
		{
			StartCoroutine(DoFadeBrightness(mFlares[i], brightnessMultiplier, fadeSeconds));
		}
		EnableCoronas(brightnessMultiplier > 0.5f);
	}

	public void Enable(bool enable, float fadeSeconds = 0f)
	{
		if (enable)
		{
			mDisableRefCount--;
			if (mDisableRefCount == 0)
			{
				FadeToBrightness(1f, fadeSeconds);
			}
		}
		else
		{
			mDisableRefCount++;
			if (mDisableRefCount == 1)
			{
				FadeToBrightness(0f, fadeSeconds);
			}
		}
	}

	private void Awake()
	{
		Inst = this;
		mFlares = new List<LensFlareFX>();
		mCoronas = new List<CoronaFX>();
	}

	private void OnDestroy()
	{
		if (!(Inst == this))
		{
			return;
		}
		Inst = null;
		if (Camera.main != null)
		{
			Component component = Camera.main.GetComponent("FlareLayer");
			if ((bool)component)
			{
				Object.Destroy(component);
			}
		}
	}

	private IEnumerator Start()
	{
		Object[] array = Object.FindObjectsOfType(typeof(LensFlare));
		for (int i = 0; i < array.Length; i++)
		{
			LensFlare flare = (LensFlare)array[i];
			if (flare.gameObject.GetComponent<LensFlareFX>() == null)
			{
				flare.gameObject.AddComponent<LensFlareFX>();
			}
		}
		yield return null;
		yield return null;
		while (Camera.main == null)
		{
			yield return null;
		}
		Component flareLayer = Camera.main.GetComponent("FlareLayer");
		if (!flareLayer)
		{
			Camera.main.gameObject.AddComponent<FlareLayer>();
		}
	}

	private static IEnumerator DoFadeBrightness(LensFlareFX flare, float brightnessMultiplier, float duration)
	{
		float to = flare.mBrightness * brightnessMultiplier;
		float addAmount = to - flare.mFlare.brightness;
		float invDuration = 1f / duration;
		for (float t = 0f; t < duration; t += RealTime.DeltaTime)
		{
			float amt = t * addAmount * invDuration;
			flare.mFlare.brightness += amt;
			yield return null;
			flare.mFlare.brightness -= amt;
		}
		flare.mFlare.brightness += addAmount;
	}

	private void EnableCoronas(bool flag)
	{
		int count = mCoronas.Count;
		for (int i = 0; i < count; i++)
		{
			mCoronas[i].Enable(flag);
		}
	}
}
