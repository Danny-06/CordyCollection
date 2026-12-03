using System.Collections;
using UnityEngine;

public class SettingsMgr : MonoBehaviour
{
	private const string RENDER_SETTINGS_KEY = "RenderMode";

	private const string SOUNDS_SETTINGS_KEY = "SoundsMode";

	private const string PURCHASE_SETTINGS_STRING = "PurchasesMode";

	private const float mCamToCordyBaseAdjustment = -7f;

	private static SettingsMgr sInst;

	private RenderMode mMode = RenderMode.HD;

	private RenderMode mLastAppliedMode = RenderMode.Uninitialized;

	internal bool isRecommendingLite;

	private SoundsMode mSoundsMode;

	private SoundsMode mLastAppliedSoundsMode = SoundsMode.Uninitialized;

	private PurchasesMode mPurchasesMode;

	private PurchasesMode mLastAppliedPurchasesMode = PurchasesMode.Uninitialized;

	private ControlsMode mControlsMode;

	private ControlUI mControlUI;

	private bool mInLevel;

	private GameObject[] mDecos;

	private Material mSkybox;

	private Color mFogColor;

	private float mCamDistance;

	private QualityLevel mCurrQual = QualityLevel.Good;

	private Transform mCamTransform;

	private LiteModeSettings liteSettings;

	public static RenderMode LiteRenderMode
	{
		get
		{
			return RenderMode.Lite;
		}
	}

	public static SettingsMgr Inst
	{
		get
		{
			if (sInst == null)
			{
				sInst = SceneHelper.Find<SettingsMgr>();
				if (sInst == null)
				{
					sInst = new GameObject("SettingsMgr", typeof(SettingsMgr)).GetComponent<SettingsMgr>();
				}
			}
			return sInst;
		}
	}

	public RenderMode Mode
	{
		get
		{
			return mMode;
		}
	}

	public SoundsMode SoundMode
	{
		get
		{
			return mSoundsMode;
		}
	}

	public ControlsMode ControlMode
	{
		get
		{
			return ((bool)mControlUI && mControlUI.AreControlsHidden) ? ControlsMode.Hide : mControlsMode;
		}
	}

	public PurchasesMode PurchaseMode
	{
		get
		{
			return mPurchasesMode;
		}
	}

	private bool IsDeviceHD()
	{
		if (JavaHelper.PhoneModel.ToLower().Contains("htc desire") || JavaHelper.PhoneModel.ToLower().Contains("pc36100") || JavaHelper.PhoneModel.ToLower().Contains("bnrv100") || JavaHelper.PhoneModel.ToLower().Contains("bnrz100") || JavaHelper.PhoneModel.ToLower().Contains("bnrv200") || JavaHelper.PhoneModel.ToLower().Contains("bnrz200"))
		{
			return false;
		}
		return SystemInfo.graphicsMemorySize >= 128 || SystemInfo.systemMemorySize >= 395 || SystemInfo.graphicsDeviceName.ToLower().Contains("tegra") || SystemInfo.processorCount > 1;
	}

	private void Awake()
	{
		Object.DontDestroyOnLoad(base.gameObject);
		if (ScopedPrefs.HasKey("RenderMode"))
		{
			mMode = (RenderMode)ScopedPrefs.GetInt("RenderMode");
		}
		else
		{
			mMode = (IsDeviceHD() ? RenderMode.HD : RenderMode.Lite);
			ScopedPrefs.SetInt("RenderMode", (int)mMode);
			isRecommendingLite = mMode == RenderMode.Lite;
		}
		if (ScopedPrefs.HasKey("SoundsMode"))
		{
			mSoundsMode = (SoundsMode)ScopedPrefs.GetInt("SoundsMode");
		}
		else
		{
			mSoundsMode = SoundsMode.SoundAndMusic;
			ScopedPrefs.SetInt("SoundsMode", (int)mSoundsMode);
		}
		if (ScopedPrefs.HasKey("PurchasesMode"))
		{
			mPurchasesMode = (PurchasesMode)ScopedPrefs.GetInt("PurchasesMode");
		}
		else
		{
			mPurchasesMode = PurchasesMode.Allow;
			ScopedPrefs.SetInt("PurchasesMode", (int)mPurchasesMode);
		}
		ScopedPrefs.Save();
		mCurrQual = QualitySettings.currentLevel;
		mLastAppliedMode = RenderMode.Uninitialized;
		ApplyRenderMode();
		mLastAppliedSoundsMode = SoundsMode.Uninitialized;
		ApplySoundsMode(true);
		mLastAppliedPurchasesMode = PurchasesMode.Uninitialized;
		ApplyPurchasesMode();
	}

	private IEnumerator Start()
	{
		while (Jukebox.Inst == null)
		{
			yield return null;
		}
		ApplySoundsMode(true);
	}

	public void SetRenderMode(RenderMode mode)
	{
		if (mMode != mode)
		{
			mMode = mode;
			ScopedPrefs.SetInt("RenderMode", (int)mMode);
			ScopedPrefs.Save();
			ApplyRenderMode();
		}
	}

	private void ApplyRenderMode()
	{
		if (mMode == mLastAppliedMode || mMode == RenderMode.Uninitialized)
		{
			return;
		}
		liteSettings = null;
		liteSettings = SceneHelper.Find<LiteModeSettings>();
		if (liteSettings == null)
		{
			liteSettings = new GameObject("LiteModeSettings", typeof(LiteModeSettings)).GetComponent<LiteModeSettings>();
		}
		if (mMode == RenderMode.Lite)
		{
			if (mCurrQual != QualityLevel.Simple)
			{
				QualitySettings.currentLevel = QualityLevel.Simple;
				mCurrQual = QualityLevel.Simple;
			}
			Shader.globalMaximumLOD = liteSettings.liteShaderLOD;
		}
		else
		{
			if (mCurrQual != QualityLevel.Good)
			{
				QualitySettings.currentLevel = QualityLevel.Good;
				mCurrQual = QualityLevel.Good;
			}
			Shader.globalMaximumLOD = 100;
		}
		if (mInLevel)
		{
			if (liteSettings.hideDecorations)
			{
				if (mDecos == null)
				{
					mDecos = GameObject.FindGameObjectsWithTag("Decoration");
				}
				if (mDecos != null)
				{
					GameObject[] array = mDecos;
					foreach (GameObject gameObject in array)
					{
						if (gameObject != null)
						{
							gameObject.SetActiveRecursively(mMode == RenderMode.HD);
						}
					}
				}
			}
			Camera main = Camera.main;
			if (mMode == RenderMode.HD)
			{
				if (liteSettings.hideSkybox)
				{
					Skybox skybox = main.gameObject.AddComponent<Skybox>();
					skybox.material = mSkybox;
				}
				if (liteSettings.overrideFog || !liteSettings.allowFogIfNotOverriden)
				{
					RenderSettings.fogColor = mFogColor;
					RenderSettings.fogMode = FogMode.Exponential;
					RenderSettings.fog = true;
				}
				main.farClipPlane = mCamDistance;
			}
			else
			{
				if (liteSettings.hideSkybox)
				{
					Skybox component = main.GetComponent<Skybox>();
					if ((bool)component)
					{
						Object.Destroy(component);
					}
				}
				if (liteSettings.overrideFog)
				{
					RenderSettings.fogColor = liteSettings.fogColor;
					RenderSettings.fog = true;
					main.backgroundColor = RenderSettings.fogColor;
					RenderSettings.fogMode = FogMode.Linear;
					RenderSettings.fogStartDistance = ConvertCamDistToCordyDist(liteSettings.fogStartDist);
					RenderSettings.fogEndDistance = ConvertCamDistToCordyDist(liteSettings.fogEndDist);
				}
				else
				{
					if (liteSettings.allowFogIfNotOverriden)
					{
					}
					RenderSettings.fog = liteSettings.allowFogIfNotOverriden;
				}
				if (liteSettings.setClipPlane)
				{
					main.farClipPlane = ConvertCamDistToCordyDist(liteSettings.farClipPlane);
				}
				else
				{
					main.farClipPlane = mCamDistance;
				}
			}
			UpdateLayerCullDistances();
		}
		mLastAppliedMode = mMode;
	}

	public void SetSoundsMode(SoundsMode mode)
	{
		if (mSoundsMode != mode)
		{
			mSoundsMode = mode;
			ScopedPrefs.SetInt("SoundsMode", (int)mSoundsMode);
			ScopedPrefs.Save();
			ApplySoundsMode();
		}
	}

	private void ApplySoundsMode(bool force = false)
	{
		if (!force && (mSoundsMode == mLastAppliedSoundsMode || mSoundsMode == SoundsMode.Uninitialized))
		{
			return;
		}
		switch (mSoundsMode)
		{
		case SoundsMode.SoundAndMusic:
			if ((bool)Jukebox.Inst)
			{
				Jukebox.Inst.EnableMusic();
			}
			break;
		case SoundsMode.SoundOnly:
			if ((bool)Jukebox.Inst)
			{
				Jukebox.Inst.DisableMusic();
			}
			break;
		}
		mLastAppliedSoundsMode = mSoundsMode;
	}

	public void SetPurchasesMode(PurchasesMode mode)
	{
		if (mPurchasesMode != mode)
		{
			mPurchasesMode = mode;
			ScopedPrefs.SetInt("PurchasesMode", (int)mPurchasesMode);
			ScopedPrefs.Save();
			ApplyPurchasesMode();
		}
	}

	private void ApplyPurchasesMode()
	{
		if (mPurchasesMode != mLastAppliedPurchasesMode && mPurchasesMode != PurchasesMode.Uninitialized)
		{
			mLastAppliedPurchasesMode = mPurchasesMode;
		}
	}

	public void SetControlsMode(ControlsMode mode)
	{
		if (ControlMode != mode)
		{
			mControlsMode = mode;
			if ((bool)mControlUI && mControlUI.AreControlsHidden)
			{
				mControlUI.SetControlsHiddenState(mode == ControlsMode.Hide);
			}
		}
	}

	public void InitializeLevel()
	{
		Camera main = Camera.main;
		Skybox component = main.GetComponent<Skybox>();
		mInLevel = true;
		mSkybox = component.material;
		mFogColor = RenderSettings.fogColor;
		mCamDistance = main.farClipPlane;
		mControlUI = SceneHelper.Find<ControlUI>();
		mCamTransform = main.transform;
		mLastAppliedMode = RenderMode.HD;
		ApplyRenderMode();
		UpdateLayerCullDistances();
		ApplySoundsMode();
		ApplyPurchasesMode();
	}

	public void FinalizeLevel()
	{
		mDecos = null;
		mSkybox = null;
		mInLevel = false;
		mControlUI = null;
	}

	private void UpdateLayerCullDistances()
	{
		Camera main = Camera.main;
		if (!(main.farClipPlane < 25f))
		{
			float[] array = main.layerCullDistances;
			if (array == null)
			{
				array = new float[32];
			}
			array[15] = Mathf.Min(25f, main.farClipPlane);
			array[16] = Mathf.Min(35f, main.farClipPlane);
			main.layerCullDistances = array;
		}
	}

	private float ConvertCamDistToCordyDist(float dist)
	{
		if (!mCamTransform || !Cordy.Inst)
		{
			return dist;
		}
		float num = Vector3.Dot(mCamTransform.forward, Cordy.Inst.Root.position - mCamTransform.position);
		return dist + -7f + num;
	}

	private void Update()
	{
		if (mMode == RenderMode.Lite)
		{
			if (liteSettings.overrideFog)
			{
				RenderSettings.fogStartDistance = ConvertCamDistToCordyDist(liteSettings.fogStartDist);
				RenderSettings.fogEndDistance = ConvertCamDistToCordyDist(liteSettings.fogEndDist);
			}
			if (liteSettings.setClipPlane)
			{
				Camera.main.farClipPlane = ConvertCamDistToCordyDist(liteSettings.farClipPlane);
				UpdateLayerCullDistances();
			}
		}
	}

	private void PrintOutSysInfo()
	{
	}
}
