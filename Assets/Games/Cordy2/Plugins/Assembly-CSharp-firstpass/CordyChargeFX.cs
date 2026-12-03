using UnityEngine;

public class CordyChargeFX : ReloadableMonoBehaviour
{
	public float flashSpeed = 1f;

	public Color breakableIndicatorColor = new Color(1f, 1f, 1f, 1f);

	public float breakableIndicatorThickness = 3.35f;

	public float breakableIndicatorThicknessThin = 1f;

	public float breakableindicatorFadeOutFactor = 0.96f;

	public float breakableOutlineOpacity = 1f;

	private Cordy mCordy;

	private bool mIsActive;

	private Color mFlash = Color.black;

	private bool mFlashing;

	private bool mCurHasCustomOutlineColor;

	private Color mOrigOutlineColor;

	private float mOrigOutlineThickness;

	private float mOrigOutlineOpacity;

	private Color mCurOrigOutlineColor;

	private float mCurOrigOutlineThickness;

	private float mCurOrigOutlineOpacity;

	private float mBreakableIndicatorCurrent;

	public Shader liteModeCordyShader;

	public ParticleEmitter zapParticleEmitter;

	private GlobalEmitters.Emitter zapEmitter;

	private Transform zapEmitterTransform;

	public ParticleEmitter zapGParticleEmitter;

	private GlobalEmitters.Emitter zapGEmitter;

	private Transform zapGEmitterTransform;

	private bool mGravityEffectActive;

	public bool IsBreakerActive
	{
		get
		{
			return mIsActive;
		}
	}

	private void InitCordyBeforeFirstMaterialChange(Cordy c)
	{
		if (!(mCordy != null))
		{
			mCordy = c;
			mCordy.Rig.screen.sharedMaterial.SetColor("_Emissive", Color.black);
			OnGotNewMaterial(true);
		}
	}

	private void OnCordyStarted(Cordy c)
	{
		InitCordyBeforeFirstMaterialChange(c);
		GameStatus.Inst.onGotZap += OnCharge;
		mFlash.a = 0f;
		mBreakableIndicatorCurrent = 0f;
		if (GlobalEmitters.Inst != null)
		{
			zapEmitter = GlobalEmitters.Inst.RegisterExtraEmitter(zapParticleEmitter);
			zapGEmitter = GlobalEmitters.Inst.RegisterExtraEmitter(zapGParticleEmitter);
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
		if (mIsActive)
		{
			mIsActive = false;
			RemoveEffects();
		}
		SetGravityEffects();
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
		mFlashing = true;
	}

	private void AddEffects()
	{
		if (GlobalEmitters.Inst != null)
		{
			GlobalEmitters.Emitter emitter = zapEmitter;
			if (emitter != null)
			{
				GlobalEmitters.Inst.EmitGradually(emitter);
			}
			if (zapEmitterTransform == null)
			{
				zapEmitterTransform = zapParticleEmitter.transform;
			}
			GlobalEmitters.Inst.EmitAt(GlobalEmitters.Inst.zapBurst, zapEmitterTransform.position);
		}
		mBreakableIndicatorCurrent = 1f;
	}

	private void RemoveEffects()
	{
		if (zapParticleEmitter != null)
		{
			zapParticleEmitter.emit = false;
		}
		SetBackOriginalColors();
	}

	private void SetGravityEffects()
	{
		bool flag = mCordy.magnetOn && mCordy.IsGrounded;
		if (mGravityEffectActive == flag)
		{
			return;
		}
		mGravityEffectActive = flag;
		if (flag)
		{
			if (GlobalEmitters.Inst != null)
			{
				GlobalEmitters.Emitter emitter = zapGEmitter;
				if (emitter != null)
				{
					GlobalEmitters.Inst.EmitGradually(emitter);
				}
				if (zapGEmitterTransform == null)
				{
					zapGEmitterTransform = zapGParticleEmitter.transform;
				}
				GlobalEmitters.Inst.EmitAt(GlobalEmitters.Inst.zapBurst, zapGEmitterTransform.position);
			}
		}
		else if (zapGParticleEmitter != null)
		{
			zapGParticleEmitter.emit = false;
		}
	}

	private void SetBackOriginalColors()
	{
	}
}
