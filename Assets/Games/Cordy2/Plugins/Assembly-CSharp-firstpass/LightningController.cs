using System.Collections;
using UnityEngine;

public class LightningController : ReloadableMonoBehaviour
{
	public float coolDownTime = 1f;

	private Transform mRoot;

	private LightningFX[] mEffects;

	private Material mMat;

	public LightningFX[] Effects
	{
		get
		{
			return mEffects;
		}
	}

	public Transform Root
	{
		get
		{
			return mRoot;
		}
	}

	public Material Mat
	{
		get
		{
			return mMat;
		}
	}

	public void DampAndDestroy()
	{
		StopAllCoroutines();
		StartCoroutine(DoDamp(true));
	}

	public void Damp()
	{
		StopAllCoroutines();
		if (base.gameObject.activeInHierarchy)
		{
			StartCoroutine(DoDamp(false));
			return;
		}
		base.gameObject.SetActive(true);
		StartCoroutine(DoDamp(false));
		base.gameObject.SetActive(false);
	}

	public void Hide()
	{
		StopAllCoroutines();
		base.gameObject.SetActive(false);
	}

	public void Initialize()
	{
		StopAllCoroutines();
		base.gameObject.SetActive(true);
		mMat.color = Color.white;
		for (int i = 0; i < mEffects.Length; i++)
		{
			mEffects[i].Initialize();
		}
	}

	private void Awake()
	{
		mRoot = base.transform;
		mEffects = GetComponentsInChildren<LightningFX>();
		for (int i = 0; i < mEffects.Length; i++)
		{
			if (mMat == null)
			{
				mMat = new Material(mEffects[i].lightningMaterial);
			}
			mEffects[i].lightningMaterial = mMat;
		}
	}

	private IEnumerator DoDamp(bool andDestroy)
	{
		Color c = Color.white;
		for (float t = 0f; t < coolDownTime; t += RealTime.DeltaTime)
		{
			float damp = 1f - t / coolDownTime;
			for (int i = 0; i < Effects.Length; i++)
			{
				mEffects[i].damp = damp;
			}
			c.a = damp;
			mMat.color = c;
			yield return null;
		}
		if (andDestroy)
		{
			Object.Destroy(base.gameObject);
		}
		else
		{
			base.gameObject.SetActive(false);
		}
	}
}
