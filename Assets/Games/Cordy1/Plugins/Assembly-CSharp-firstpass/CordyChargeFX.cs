using System.Collections;
using UnityEngine;

public class CordyChargeFX : MonoBehaviour
{
	public LightningController vaporTrailPrefab;

	public float flashSpeed = 1f;

	public Color breakableIndicatorColor = new Color(1f, 1f, 1f, 1f);

	public float breakableIndicatorThickness = 3.35f;

	public float breakableIndicatorThicknessThin = 1f;

	public float breakableindicatorFadeOutFactor = 0.96f;

	public float breakableOutlineOpacity = 1f;

	private Cordy mCordy;

	private BreakerHook mBreaker;

	private bool mIsActive;

	private LightningController[] mInst;

	private Color mFlash = Color.black;

	private bool mFlashing;

	private Material mBodyMaterial;

	private Material mOrigBodyMaterial;

	private bool mCurHasCustomOutlineColor;

	private Color mOrigOutlineColor;

	private float mOrigOutlineThickness;

	private float mOrigOutlineOpacity;

	private Color mCurOrigOutlineColor;

	private float mCurOrigOutlineThickness;

	private float mCurOrigOutlineOpacity;

	private float mBreakableIndicatorCurrent;

	public Shader liteModeCordyShader;

	private ZapFX mZapFX;

	private void InitCordyBeforeFirstMaterialChange(Cordy c)
	{
		if (!(mCordy != null))
		{
			mCordy = c;
			mCordy.Rig.screen.sharedMaterial.SetColor("_Emissive", Color.black);
			if (mCordy.Rig.body.sharedMaterial.HasProperty("_OutlineColor"))
			{
				mOrigOutlineColor = mCordy.Rig.body.sharedMaterial.GetColor("_OutlineColor");
				mCurHasCustomOutlineColor = false;
			}
			if (mCordy.Rig.body.sharedMaterial.HasProperty("_OutlineOpacity"))
			{
				mOrigOutlineOpacity = mCordy.Rig.body.sharedMaterial.GetFloat("_OutlineOpacity");
			}
			if (mCordy.Rig.body.sharedMaterial.HasProperty("_OutlineThickness"))
			{
				mOrigOutlineThickness = mCordy.Rig.body.sharedMaterial.GetFloat("_OutlineThickness");
			}
			OnGotNewMaterial(true);
			mOrigBodyMaterial = mCordy.Rig.OrigBodyMaterial ?? mBodyMaterial;
		}
	}

	private void OnCordyStarted(Cordy c)
	{
		InitCordyBeforeFirstMaterialChange(c);
		mBreaker = GetComponent<BreakerHook>();
		mInst = new LightningController[2];
		mZapFX = GetComponentInChildren<ZapFX>();
		c.Status.onCharge += OnCharge;
		c.GetController<CordyGather>().onBeforeGather += OnBeforeGather;
		c.Throw.onBeginCharge += OnBeforeGather;
		mFlash.a = 0f;
		mBreakableIndicatorCurrent = 0f;
		for (int i = 0; i < mInst.Length; i++)
		{
			mInst[i] = SceneHelper.Duplicate(vaporTrailPrefab);
		}
		mInst[0].Root.parent = mCordy.Rig.leftHandJoint;
		mInst[1].Root.parent = mCordy.Rig.rightHandJoint;
		for (int j = 0; j < mInst.Length; j++)
		{
			mInst[j].Root.localPosition = Vector3.zero;
			mInst[j].Root.localRotation = Quaternion.identity;
			mInst[j].gameObject.SetActiveRecursively(false);
		}
	}

	public void OnGotNewMaterial(bool initial = false)
	{
		if (mCordy == null)
		{
			InitCordyBeforeFirstMaterialChange(Cordy.Inst);
			if (mCordy == null)
			{
				return;
			}
			initial = true;
		}
		Color color = Color.black;
		bool flag = false;
		float value = mOrigOutlineOpacity;
		bool flag2 = false;
		float value2 = mOrigOutlineThickness;
		bool flag3 = false;
		if (mBodyMaterial != null)
		{
			color = mOrigOutlineColor;
			if (!initial)
			{
				if (mBodyMaterial.HasProperty("_OutlineColor"))
				{
					color = mBodyMaterial.GetColor("_OutlineColor");
					flag = true;
				}
				if (mBodyMaterial.HasProperty("_OutlineOpacity"))
				{
					value = mBodyMaterial.GetFloat("_OutlineOpacity");
					flag2 = true;
				}
				if (mBodyMaterial.HasProperty("_OutlineThickness"))
				{
					value2 = mBodyMaterial.GetFloat("_OutlineThickness");
					flag3 = true;
				}
			}
			else
			{
				if (mBodyMaterial.HasProperty("_OutlineColor"))
				{
					color = mBodyMaterial.GetColor("_OutlineColor");
				}
				flag = false;
			}
		}
		mBodyMaterial = mCordy.Rig.body.sharedMaterial;
		if (mBodyMaterial != null)
		{
			mCurHasCustomOutlineColor = mBodyMaterial.HasProperty("_OutlineColor") && mBodyMaterial.GetColor("_OutlineColor") != mOrigOutlineColor && mBodyMaterial != mOrigBodyMaterial;
			if (mBodyMaterial.HasProperty("_OutlineColor"))
			{
				mCurOrigOutlineColor = mBodyMaterial.GetColor("_OutlineColor");
			}
			else
			{
				mCurOrigOutlineColor = color;
			}
			if (mBodyMaterial.HasProperty("_OutlineOpacity"))
			{
				mCurOrigOutlineThickness = mBodyMaterial.GetFloat("_OutlineOpacity");
			}
			else
			{
				mCurOrigOutlineThickness = value;
			}
			if (mBodyMaterial.HasProperty("_OutlineThickness"))
			{
				mCurOrigOutlineOpacity = mBodyMaterial.GetFloat("_OutlineThickness");
			}
			else
			{
				mCurOrigOutlineOpacity = value2;
			}
			if (!mCurHasCustomOutlineColor || mIsActive)
			{
				if (flag && mBodyMaterial.HasProperty("_OutlineColor"))
				{
					mBodyMaterial.SetColor("_OutlineColor", color);
				}
				if (flag2 && mBodyMaterial.HasProperty("_OutlineOpacity"))
				{
					mBodyMaterial.SetFloat("_OutlineOpacity", value);
				}
				if (flag3 && mBodyMaterial.HasProperty("_OutlineThickness"))
				{
					mBodyMaterial.SetFloat("_OutlineThickness", value2);
				}
			}
		}
		mOrigBodyMaterial = mCordy.Rig.OrigBodyMaterial ?? mBodyMaterial;
		if (mIsActive)
		{
			AddEffects();
		}
		else
		{
			RemoveEffects();
		}
	}

	private void OnDestroy()
	{
		SetBackOriginalColors();
	}

	private void Update()
	{
		if (mBreaker.Break(null))
		{
			if (!mIsActive)
			{
				mIsActive = true;
				AddEffects();
			}
		}
		else if (mIsActive)
		{
			mIsActive = false;
			RemoveEffects();
		}
		if (mFlashing)
		{
			if (mFlash.r < 1f)
			{
				mFlash.r = Mathf.Clamp01(mFlash.r + flashSpeed * Time.deltaTime);
				mFlash.g = mFlash.r;
				mFlash.b = mFlash.r;
				mCordy.Rig.screen.sharedMaterial.SetColor("_Emissive", mFlash);
			}
			else
			{
				mFlashing = false;
			}
		}
		else if (mFlash.r > 0f)
		{
			mFlash.r = Mathf.Clamp01(mFlash.r - flashSpeed * Time.deltaTime);
			mFlash.g = mFlash.r;
			mFlash.b = mFlash.r;
			mCordy.Rig.screen.sharedMaterial.SetColor("_Emissive", mFlash);
		}
		if (mBreakableIndicatorCurrent > 0f)
		{
			if (!mIsActive)
			{
				mBreakableIndicatorCurrent = 0f;
			}
			mBreakableIndicatorCurrent = Ease.Towards(mBreakableIndicatorCurrent, 0f, breakableindicatorFadeOutFactor, Time.deltaTime);
			if (!mIsActive && mBodyMaterial.HasProperty("_OutlineColor"))
			{
				mBodyMaterial.SetColor("_OutlineColor", Color.Lerp((!mCurHasCustomOutlineColor) ? Color.black : mCurOrigOutlineColor, breakableIndicatorColor, mBreakableIndicatorCurrent));
			}
			if (mBodyMaterial.HasProperty("_OutlineThickness"))
			{
				mBodyMaterial.SetFloat("_OutlineThickness", Mathf.Lerp((!mIsActive) ? mOrigOutlineThickness : breakableIndicatorThicknessThin, breakableIndicatorThickness, mBreakableIndicatorCurrent));
			}
			if (mBreakableIndicatorCurrent < 0.001f)
			{
				mBreakableIndicatorCurrent = 0f;
			}
		}
	}

	private void OnBeforeGather()
	{
		OnCharge(0);
	}

	private void OnCharge(int c)
	{
		if (SettingsMgr.Inst.Mode != RenderMode.Lite)
		{
			mZapFX.Zap(null);
		}
		mFlashing = true;
	}

	private void AddEffects()
	{
		for (int i = 0; i < mInst.Length; i++)
		{
			mInst[i].Initialize();
		}
		mBreakableIndicatorCurrent = 1f;
		if (mBodyMaterial.HasProperty("_OutlineColor"))
		{
			mBodyMaterial.SetColor("_OutlineColor", breakableIndicatorColor);
		}
		if (mBodyMaterial.HasProperty("_OutlineThickness"))
		{
			mBodyMaterial.SetFloat("_OutlineThickness", breakableIndicatorThickness);
		}
		if (mBodyMaterial.HasProperty("_OutlineOpacity"))
		{
			mBodyMaterial.SetFloat("_OutlineOpacity", breakableOutlineOpacity);
		}
	}

	private void RemoveEffects()
	{
		if (mInst != null)
		{
			for (int i = 0; i < mInst.Length; i++)
			{
				mInst[i].Damp();
			}
		}
		SetBackOriginalColors();
	}

	private void SetBackOriginalColors()
	{
		if (!mCurHasCustomOutlineColor)
		{
			if (mBodyMaterial.HasProperty("_OutlineColor"))
			{
				mBodyMaterial.SetColor("_OutlineColor", Color.black);
			}
			if (mBodyMaterial.HasProperty("_OutlineOpacity"))
			{
				mBodyMaterial.SetFloat("_OutlineOpacity", mOrigOutlineOpacity);
			}
			if (mBodyMaterial.HasProperty("_OutlineThickness"))
			{
				mBodyMaterial.SetFloat("_OutlineThickness", mOrigOutlineThickness);
			}
		}
		else
		{
			if (mBodyMaterial.HasProperty("_OutlineColor"))
			{
				mBodyMaterial.SetColor("_OutlineColor", mCurOrigOutlineColor);
			}
			if (mBodyMaterial.HasProperty("_OutlineOpacity"))
			{
				mBodyMaterial.SetFloat("_OutlineOpacity", mCurOrigOutlineOpacity);
			}
			if (mBodyMaterial.HasProperty("_OutlineThickness"))
			{
				mBodyMaterial.SetFloat("_OutlineThickness", mCurOrigOutlineThickness);
			}
		}
	}

	private IEnumerator WaitAndKill(ParticleEmitter emitter)
	{
		emitter.emit = false;
		for (float t = 0f; t < 0.5f; t += Time.deltaTime)
		{
			yield return null;
		}
		Object.Destroy(emitter.gameObject);
	}
}
