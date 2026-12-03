using UnityEngine;

public class Options : IStorable
{
	public const string kSaveKey = "Options";

	public bool soundOn = true;

	public bool musicOn = true;

	public bool purchaseEnabled = true;

	public ControlScheme mControlScheme = ControlScheme.Undecided;

	public Sensitivity sensitivity = Sensitivity.Medium;

	public bool analogSticksOn;

	public bool tutorialOn = true;

	private Difficulty mDifficulty = Difficulty.Hard;

	public GraphicSetting mGraphicSetting = GraphicSetting.NotSet;

	private bool mInfiniteMode;

	public bool unlockedVoltInStoryMode;

	public int gaveRiggedBonus;

	public bool showedFirstFallCutscene;

	public bool showedFirstLoadingTip;

	public bool showedOpeningAlready;

	public bool showedFirstCutscene;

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
			return mGraphicSetting;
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
		graphicSetting = copy.graphicSetting;
		purchaseEnabled = copy.purchaseEnabled;
		gaveRiggedBonus = copy.gaveRiggedBonus;
		showedFirstFallCutscene = copy.showedFirstFallCutscene;
		showedFirstLoadingTip = copy.showedFirstLoadingTip;
		showedOpeningAlready = copy.showedOpeningAlready;
		showedFirstCutscene = copy.showedFirstCutscene;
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
			}
		}
	}

	public bool Load()
	{
		GamePrefs.Load();
		bool result = Set(GamePrefs.Get<Options>("Options", null));
		if (controlScheme == ControlScheme.Undecided)
		{
			// Port: the starting controls are PortCompat.DefaultControlScheme (the original started with tilt).
			controlScheme = PortCompat.DefaultControlScheme;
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

	private void ApplyNewGraphicsSetting()
	{
		string text = ((mGraphicSetting != GraphicSetting.Low) ? "Simple" : "Fast");
		string[] names = GameScope.QualityNames;
		for (int i = 0; i < names.Length; i++)
		{
			if (names[i] == text)
			{
				QualitySettings.SetQualityLevel(i, true);
				break;
			}
		}
		GraphicSetting graphicSetting = mGraphicSetting;
		if (graphicSetting == GraphicSetting.High && SystemInfo.processorCount <= 2 && (PortScreen.width > 1024 || PortScreen.height > 1024))
		{
			graphicSetting = GraphicSetting.NoOutline;
		}
		switch (graphicSetting)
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
			cam = Camera.main;
		}
		if (cam != null)
		{
			if (mGraphicSetting == GraphicSetting.Low || mGraphicSetting == GraphicSetting.NoDeco)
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
