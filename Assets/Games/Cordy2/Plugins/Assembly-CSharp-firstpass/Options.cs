using UnityEngine;

public class Options : IStorable
{
	public const string kSaveKey = "Options";

	public bool soundOn = true;

	public bool musicOn = true;

	public bool purchaseEnabled = true;

	public bool controlsVisible = true;

	public ControlScheme mControlScheme = ControlScheme.Undecided;

	public Sensitivity sensitivity = Sensitivity.Medium;

	public bool analogSticksOn;

	public bool tutorialOn = true;

	private Difficulty mDifficulty = Difficulty.Hard;

	public GraphicSetting mGraphicSetting = GraphicSetting.NotSet;

	public GraphicSettingOverride mGraphicSettingOverride;

	private bool mInfiniteMode;

	public bool unlockedVoltInStoryMode;

	public int gaveRiggedBonus;

	public bool showedFirstFallCutscene;

	public bool showedFirstLoadingTip;

	public bool showedOpeningAlready;

	public bool showedFirstCutscene;

	public bool unlockAllCode;

	public static Options Inst;

	public ControlScheme controlScheme
	{
		get
		{
			return mControlScheme;
		}
		set
		{
			if (mControlScheme != value)
			{
				mControlScheme = value;
				ApplyNewControlSetting();
			}
		}
	}

	public Difficulty difficulty
	{
		get
		{
			return mDifficulty;
		}
		set
		{
			if (mDifficulty != value)
			{
				mDifficulty = value;
				if (onDifficultyChanged != null)
				{
					onDifficultyChanged();
				}
			}
		}
	}

	public GraphicSetting graphicSetting
	{
		get
		{
			return GetOverriddenGraphicSetting();
		}
		set
		{
			if (mGraphicSetting != value)
			{
				mGraphicSetting = value;
				ApplyNewGraphicsSetting();
			}
		}
	}

	public GraphicSettingOverride graphicSettingOverride
	{
		get
		{
			return mGraphicSettingOverride;
		}
		set
		{
			if (mGraphicSettingOverride != value)
			{
				mGraphicSettingOverride = value;
				ApplyNewGraphicsSetting();
			}
		}
	}

	public bool infiniteMode
	{
		get
		{
			return mInfiniteMode;
		}
		set
		{
			mInfiniteMode = value;
		}
	}

	public event Delegates.Action onControlSchemeChanged;

	public event Delegates.Action onDifficultyChanged;

	public object Clone()
	{
		return MemberwiseClone();
	}

	public bool Set(Options copy)
	{
		if (copy == null)
		{
			return false;
		}
		soundOn = copy.soundOn;
		musicOn = copy.musicOn;
		controlScheme = copy.controlScheme;
		sensitivity = copy.sensitivity;
		analogSticksOn = copy.analogSticksOn;
		tutorialOn = copy.tutorialOn;
		graphicSetting = copy.mGraphicSetting;
		graphicSettingOverride = copy.graphicSettingOverride;
		controlsVisible = copy.controlsVisible;
		purchaseEnabled = copy.purchaseEnabled;
		gaveRiggedBonus = copy.gaveRiggedBonus;
		showedFirstFallCutscene = copy.showedFirstFallCutscene;
		showedFirstLoadingTip = copy.showedFirstLoadingTip;
		showedOpeningAlready = copy.showedOpeningAlready;
		showedFirstCutscene = copy.showedFirstCutscene;
		unlockAllCode = copy.unlockAllCode;
		unlockedVoltInStoryMode = copy.unlockedVoltInStoryMode;
		return true;
	}

	public static void StaticInitialize()
	{
		if (Inst == null)
		{
			Inst = new Options();
			if (!Inst.Load())
			{
				Inst.graphicSetting = ((!DeviceInfo.IsDecent) ? GraphicSetting.Low : GraphicSetting.High);
				Inst.controlsVisible = !DeviceInfo.IsTV;
			}
		}
	}

	public bool Load()
	{
		GamePrefs.Load();
		bool result = Set(GamePrefs.Get<Options>("Options", null));
		if (controlScheme == ControlScheme.Undecided)
		{
			controlScheme = ControlScheme.VirtualGamePad;
		}
		return result;
	}

	public void Save()
	{
		if (controlScheme != ControlScheme.Undecided)
		{
			GamePrefs.Set("Options", this);
			AutoSaver.SaveNow();
		}
	}

	public void Clear()
	{
		int num = gaveRiggedBonus;
		Set(new Options());
		gaveRiggedBonus = num;
	}

	public void ClearStory()
	{
		tutorialOn = true;
		showedFirstCutscene = false;
		showedFirstFallCutscene = false;
	}

	private GraphicSetting GetOverriddenGraphicSetting()
	{
		GraphicSetting graphicSetting = mGraphicSetting;
		if (mGraphicSettingOverride == GraphicSettingOverride.Low)
		{
			graphicSetting = GraphicSetting.Low;
		}
		else if (mGraphicSettingOverride == GraphicSettingOverride.High)
		{
			graphicSetting = GraphicSetting.High;
		}
		else if (graphicSetting == GraphicSetting.High && SystemInfo.processorCount <= 2 && (PortScreen.width > 1024 || PortScreen.height > 1024))
		{
			graphicSetting = GraphicSetting.NoOutline;
		}
		return graphicSetting;
	}

	private void ApplyNewGraphicsSetting()
	{
		GraphicSetting overriddenGraphicSetting = GetOverriddenGraphicSetting();
		string text = ((overriddenGraphicSetting != GraphicSetting.Low) ? "Simple" : "Fast");
		string[] names = GameScope.QualityNames;
		for (int i = 0; i < names.Length; i++)
		{
			if (names[i] == text)
			{
				QualitySettings.SetQualityLevel(i, true);
				break;
			}
		}
		switch (overriddenGraphicSetting)
		{
		case GraphicSetting.Low:
		case GraphicSetting.NoOutline2:
			Shader.globalMaximumLOD = 42;
			break;
		case GraphicSetting.NoOutline:
			Shader.globalMaximumLOD = 44;
			break;
		default:
			Shader.globalMaximumLOD = 100;
			break;
		}
		QualitySettings.antiAliasing = 0;
		ApplySettingsToCamera();
		VignetteFX.RedrawScreenshot();
	}

	public void ApplySettingsToCamera(Camera cam = null)
	{
		if (cam == null)
		{
			cam = WorldMapSequence.GetMainLevelCamera();
		}
		if (cam != null)
		{
			GraphicSetting overriddenGraphicSetting = GetOverriddenGraphicSetting();
			if (overriddenGraphicSetting == GraphicSetting.Low || overriddenGraphicSetting == GraphicSetting.NoDeco)
			{
				cam.cullingMask &= -524289;
			}
			else
			{
				cam.cullingMask |= 524288;
			}
		}
	}

	private void ApplyNewControlSetting()
	{
		if (onControlSchemeChanged != null)
		{
			onControlSchemeChanged();
		}
		ApplySettingsToScreen();
	}

	public void ApplySettingsToScreen()
	{
		int num = ((mControlScheme == ControlScheme.Accelerometer) ? (((!PauseManager.InstExists || !PauseManager.Inst.IsPaused()) && (!(CordyInput.Inst != null) || CordyInput.Inst.enabled)) ? (-1) : (-2)) : (-2));
		if (Screen.sleepTimeout != num)
		{
			Screen.sleepTimeout = num;
		}
	}
}
