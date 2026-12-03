using System;
using UnityEngine;

[RequireComponent(typeof(LensFlare))]
public class LensFlareFX : ReloadableMonoBehaviour
{
	[NonSerialized]
	public LensFlare mFlare;

	[NonSerialized]
	public float mBrightness;

	private void Awake()
	{
		mFlare = GetComponent<LensFlare>();
		mBrightness = mFlare.brightness;
		mFlare.brightness = 0f;
	}

	private void Start()
	{
		FlareMgr.Inst.RegisterFlare(this);
	}

	private void OnDestroy()
	{
		if (FlareMgr.Inst != null)
		{
			FlareMgr.Inst.UnregisterFlare(this);
		}
	}
}
