using System;
using UnityEngine;

public class TouchableFX : MonoBehaviour
{
	public enum Status
	{
		Off = 0,
		Flashing = 1,
		Locked = 2
	}

	private const float kTwoPi = (float)Math.PI * 2f;

	public float flashesPerSecond = 4f;

	public float maxIntensity = 0.5f;

	private Status mStatus;

	private Color mColor;

	private Material mMaterial;

	private float mCurrent;

	private bool mAscending = true;

	private DialogFX mDialog;

	public void StartFlashing(Dispatcher sender)
	{
		mStatus = Status.Flashing;
		mDialog.Enable(null);
	}

	public void StopFlashing(Dispatcher sender)
	{
		mStatus = Status.Off;
		mDialog.Disable(null);
	}

	public void Lock(Dispatcher sender)
	{
		mStatus = Status.Locked;
		mDialog.Disable(null);
	}

	private void Awake()
	{
		mDialog = GetComponentInChildren<DialogFX>();
		Renderer componentInChildren = mDialog.GetComponentInChildren<Renderer>();
		mDialog.Disable(null);
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
		foreach (Renderer renderer in componentsInChildren)
		{
			if (!(renderer == componentInChildren))
			{
				if (mMaterial == null)
				{
					mMaterial = renderer.material;
					mColor = mMaterial.GetColor("_LerpColor");
				}
				else
				{
					renderer.sharedMaterial = mMaterial;
				}
			}
		}
	}

	private void Update()
	{
		switch (mStatus)
		{
		case Status.Flashing:
			if (mAscending)
			{
				mCurrent += Time.deltaTime;
				if (mCurrent > 1f)
				{
					mAscending = false;
					mCurrent -= mCurrent - 1f;
				}
			}
			else
			{
				mCurrent -= Time.deltaTime;
				if (mCurrent < 0f)
				{
					mAscending = true;
					mCurrent = 0f - mCurrent;
				}
			}
			break;
		case Status.Off:
			if (mCurrent > 0f)
			{
				mCurrent -= Time.deltaTime;
				if (mCurrent < 0f)
				{
					mCurrent = 0f;
				}
			}
			break;
		case Status.Locked:
			if (mCurrent < 1f)
			{
				mCurrent += Time.deltaTime;
				if (mCurrent > 1f)
				{
					mCurrent = 1f;
				}
			}
			break;
		}
		SetTint(mCurrent);
	}

	private void SetTint(float u)
	{
		mColor.a = maxIntensity * u;
		mMaterial.SetColor("_LerpColor", mColor);
	}
}
