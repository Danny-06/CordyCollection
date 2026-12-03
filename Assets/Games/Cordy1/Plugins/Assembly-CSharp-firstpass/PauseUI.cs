using System;
using System.Collections;
using UnityEngine;

public class PauseUI : MonoBehaviour
{
	public AudioSource transitionIn;

	public AudioSource transitionOut;

	public AudioSource pauseMenuSound;

	public AudioClip mapMusic;

	public string settingChanging = "CHANGING...";

	public IntroMovie moviePrefab;

	public Anim levelChooserPrefab;

	public Anim settingsPrefab;

	private string mFaceBook;

	private string mTwitter;

	private string mSilvertree = string.Empty;

	private float mMarketVersion;

	private Func<IEnumerator> mStatus;

	private Func<IEnumerator> mQueued;

	private bool mPausing;

	private bool mQuitting;

	private bool mChoseLevel;

	private bool mIsRestoringPurchase;

	private IntroMovie mIntroMovie;

	private static PauseUI sInst;

	private bool mMenuComplete;

	private LevelSelectView mView;

	private static bool mComingFromSettings;

	public static string restartConfirmed = string.Empty;

	public static PauseUI Inst
	{
		get
		{
			return sInst;
		}
	}

	public bool ChoseLevel
	{
		get
		{
			return mChoseLevel;
		}
	}

	public bool ShowFacebook
	{
		get
		{
			return mFaceBook.Length > 0;
		}
	}

	public bool ShowSilverTree
	{
		get
		{
			return mSilvertree.Length > 0;
		}
	}

	public bool ShowTwitter
	{
		get
		{
			return mTwitter.Length > 0;
		}
	}

	public bool ShowCommunity
	{
		get
		{
			return ShowFacebook || ShowSilverTree || ShowTwitter;
		}
	}

	public bool AreNewLevelsAvailable
	{
		get
		{
			return mMarketVersion > 1.512f;
		}
	}

	public bool IsActive
	{
		get
		{
			return mStatus != null;
		}
	}

	public bool IsTransitioningOut
	{
		get
		{
			return mQuitting && VignetteFX.IsShowingEffects;
		}
	}

	public void ToggleShowMenu(Dispatcher sender)
	{
		if (!IsTransitioningOut && (!MetagameHelper.Inst || MetagameHelper.Inst.Status == MetagameHelper.FlowStatus.Gameplay))
		{
			if (mStatus == new Func<IEnumerator>(DoSubMenuLevelSelector))
			{
				SetStatus(DoKill);
			}
			else
			{
				SetStatus(DoSubMenuLevelSelector);
			}
		}
	}

	public void OnBackButton()
	{
		if (!IsTransitioningOut && MetagameHelper.Inst.Status != MetagameHelper.FlowStatus.CustomOutro && !InventoryUI.IsShowing)
		{
			ToggleShowMenu(null);
			if (mView != null)
			{
				mView.uibtn_continue.clicked = true;
			}
		}
	}

	public void OnMenuButton()
	{
		if (!IsTransitioningOut && MetagameHelper.Inst.Status != MetagameHelper.FlowStatus.CustomOutro && !InventoryUI.IsShowing)
		{
			ToggleShowMenu(null);
			if (mView != null)
			{
				mView.uibtn_setting.clicked = true;
			}
		}
	}

	public void Hide()
	{
		if (mStatus != null && !(mStatus == new Func<IEnumerator>(DoKill)) && !(mStatus == new Func<IEnumerator>(DoFinalKill)))
		{
			SetStatus(DoKill);
		}
	}

	public void ForceShowMenu()
	{
		SetStatus(DoSubMenuLevelSelector);
	}

	private void SetStatus(Func<IEnumerator> next)
	{
		if (mStatus == null)
		{
			if (!mPausing)
			{
				mQuitting = false;
				VignetteFX.Enable(true);
				mPausing = true;
			}
			mStatus = next;
			StartCoroutine(mStatus());
		}
		else if (mStatus != next)
		{
			mQueued = next;
		}
	}

	private bool NextStatusQueued()
	{
		return mQueued != null;
	}

	private void NotifyStatusComplete()
	{
		if (mQueued != null)
		{
			mStatus = null;
			Func<IEnumerator> status = mQueued;
			mQueued = null;
			SetStatus(status);
			return;
		}
		mQuitting = true;
		if (mStatus == new Func<IEnumerator>(DoFinalKill))
		{
			mStatus = null;
			return;
		}
		mStatus = null;
		if (mPausing)
		{
			VignetteFX.Enable(false);
			mPausing = false;
		}
	}

	private void Awake()
	{
		sInst = this;
	}

	private void Start()
	{
		AndroidSystemCallHandler androidSystemCallHandler = AndroidSystemCallHandler.FindInst();
		if ((bool)androidSystemCallHandler)
		{
			androidSystemCallHandler.onBackButton = (Action)Delegate.Combine(androidSystemCallHandler.onBackButton, new Action(OnBackButton));
			androidSystemCallHandler.onMenuButton = (Action)Delegate.Combine(androidSystemCallHandler.onMenuButton, new Action(OnMenuButton));
		}
		mMarketVersion = 1.512f;
		if ((bool)WWWConfig.Inst && WWWConfig.Inst.data != null)
		{
			Hashtable data = WWWConfig.Inst.data;
			mFaceBook = (string)data["FaceBook"];
			mTwitter = (string)data["Twitter"];
			mSilvertree = (string)data["Silvertree"];
			if (data.ContainsKey("MarketVersion"))
			{
				mMarketVersion = (float)(double)data["MarketVersion"];
			}
		}
	}

	private void OnDestroy()
	{
		sInst = null;
	}

	private void IPhoneSetting(AnimLayer ui)
	{
		ui.FindTextField("txt_InAppOnActive").EnableRendering(false);
		ui.FindSprite("InAppOnActiveBkg").visible = false;
		ui.FindTextField("txt_InAppOffNotActive").EnableRendering(false);
		ui.FindSprite("InAppOffNotActiveBkg").visible = false;
		ui.FindTextField("txt_InAppOnNotActive").EnableRendering(false);
		ui.FindSprite("InAppOnNotActiveBkg").visible = false;
		ui.FindTextField("txt_InAppOffActive").DrawText("RESTORE");
		ui.FindTextField("txt_InAppOffActive").EnableRendering(true);
		ui.FindSprite("InAppOffActiveBkg").visible = true;
		ui.FindTextField("txt_inAppPurchases").DrawText("RESTORE PURCHASES");
	}

	private void NoInappPurchase(AnimLayer ui)
	{
		ui.FindTextField("txt_inAppPurchases").EnableRendering(false);
		ui.FindTextField("txt_InAppOnActive").EnableRendering(false);
		ui.FindSprite("InAppOnActiveBkg").visible = false;
		ui.FindTextField("txt_InAppOffNotActive").EnableRendering(false);
		ui.FindSprite("InAppOffNotActiveBkg").visible = false;
		ui.FindTextField("txt_InAppOnNotActive").EnableRendering(false);
		ui.FindSprite("InAppOnNotActiveBkg").visible = false;
		ui.FindTextField("txt_InAppOffActive").EnableRendering(false);
		ui.FindSprite("InAppOffActiveBkg").visible = false;
	}

	private void ReflectSettingsMode(AnimLayer ui, RenderMode mode)
	{
		if (mode == RenderMode.HD)
		{
			ui.FindTextField("txt_HDActive").EnableRendering(true);
			ui.FindSprite("HDActiveBkg").visible = true;
			ui.FindTextField("txt_SimpleNotActive").EnableRendering(true);
			ui.FindSprite("SimpleNotActiveBkg").visible = true;
			ui.FindTextField("txt_SimpleActive").EnableRendering(false);
			ui.FindSprite("SimpleActiveBkg").visible = false;
			ui.FindTextField("txt_HDNotActive").EnableRendering(false);
			ui.FindSprite("HDNotActiveBkg").visible = false;
		}
		else
		{
			ui.FindTextField("txt_HDActive").EnableRendering(false);
			ui.FindSprite("HDActiveBkg").visible = false;
			ui.FindTextField("txt_SimpleNotActive").EnableRendering(false);
			ui.FindSprite("SimpleNotActiveBkg").visible = false;
			ui.FindTextField("txt_SimpleActive").EnableRendering(true);
			ui.FindSprite("SimpleActiveBkg").visible = true;
			ui.FindTextField("txt_HDNotActive").EnableRendering(true);
			ui.FindSprite("HDNotActiveBkg").visible = true;
		}
	}

	private void ReflectSettingsMode(AnimLayer ui, SoundsMode mode)
	{
		if (mode == SoundsMode.SoundAndMusic)
		{
			ui.FindTextField("txt_OnActive").EnableRendering(true);
			ui.FindSprite("OnActiveBkg").visible = true;
			ui.FindTextField("txt_OffNotActive").EnableRendering(true);
			ui.FindSprite("OffNotActiveBkg").visible = true;
			ui.FindTextField("txt_OffActive").EnableRendering(false);
			ui.FindSprite("OffActiveBkg").visible = false;
			ui.FindTextField("txt_OnNotActive").EnableRendering(false);
			ui.FindSprite("OnNotActiveBkg").visible = false;
		}
		else
		{
			ui.FindTextField("txt_OnActive").EnableRendering(false);
			ui.FindSprite("OnActiveBkg").visible = false;
			ui.FindTextField("txt_OffNotActive").EnableRendering(false);
			ui.FindSprite("OffNotActiveBkg").visible = false;
			ui.FindTextField("txt_OffActive").EnableRendering(true);
			ui.FindSprite("OffActiveBkg").visible = true;
			ui.FindTextField("txt_OnNotActive").EnableRendering(true);
			ui.FindSprite("OnNotActiveBkg").visible = true;
		}
	}

	private void ReflectSettingsMode(AnimLayer ui, ControlsMode mode)
	{
		if (mode == ControlsMode.Show)
		{
			ui.FindTextField("txt_ShowActive").EnableRendering(true);
			ui.FindSprite("ShowActiveBkg").visible = true;
			ui.FindTextField("txt_HideNotActive").EnableRendering(true);
			ui.FindSprite("HideNotActiveBkg").visible = true;
			ui.FindTextField("txt_HideActive").EnableRendering(false);
			ui.FindSprite("HideActiveBkg").visible = false;
			ui.FindTextField("txt_ShowNotActive").EnableRendering(false);
			ui.FindSprite("ShowNotActiveBkg").visible = false;
		}
		else
		{
			ui.FindTextField("txt_ShowActive").EnableRendering(false);
			ui.FindSprite("ShowActiveBkg").visible = false;
			ui.FindTextField("txt_HideNotActive").EnableRendering(false);
			ui.FindSprite("HideNotActiveBkg").visible = false;
			ui.FindTextField("txt_HideActive").EnableRendering(true);
			ui.FindSprite("HideActiveBkg").visible = true;
			ui.FindTextField("txt_ShowNotActive").EnableRendering(true);
			ui.FindSprite("ShowNotActiveBkg").visible = true;
		}
	}

	private void ReflectSettingsMode(AnimLayer ui, PurchasesMode mode)
	{
		if (PortCompat.GameUnlocked)
		{
			// Port: there is nothing to buy, so the in-app purchases switch is not shown.
			string[] names = new string[4] { "InAppOnActive", "InAppOffActive", "InAppOnNotActive", "InAppOffNotActive" };
			foreach (string name in names)
			{
				TextField label = ui.FindTextField("txt_" + name);
				if (label != null)
				{
					label.EnableRendering(false);
				}
				var background = ui.FindSprite(name + "Bkg");
				if (background != null)
				{
					background.visible = false;
				}
			}
			TextField title = ui.FindTextField("txt_inAppPurchases");
			if (title != null)
			{
				title.EnableRendering(false);
			}
			return;
		}
		if (mode == PurchasesMode.Allow)
		{
			ui.FindTextField("txt_InAppOnActive").EnableRendering(true);
			ui.FindSprite("InAppOnActiveBkg").visible = true;
			ui.FindTextField("txt_InAppOffNotActive").EnableRendering(true);
			ui.FindSprite("InAppOffNotActiveBkg").visible = true;
			ui.FindTextField("txt_InAppOffActive").EnableRendering(false);
			ui.FindSprite("InAppOffActiveBkg").visible = false;
			ui.FindTextField("txt_InAppOnNotActive").EnableRendering(false);
			ui.FindSprite("InAppOnNotActiveBkg").visible = false;
		}
		else
		{
			ui.FindTextField("txt_InAppOnActive").EnableRendering(false);
			ui.FindSprite("InAppOnActiveBkg").visible = false;
			ui.FindTextField("txt_InAppOffNotActive").EnableRendering(false);
			ui.FindSprite("InAppOffNotActiveBkg").visible = false;
			ui.FindTextField("txt_InAppOffActive").EnableRendering(true);
			ui.FindSprite("InAppOffActiveBkg").visible = true;
			ui.FindTextField("txt_InAppOnNotActive").EnableRendering(true);
			ui.FindSprite("InAppOnNotActiveBkg").visible = true;
		}
	}

	private string PreChangeSetting(Anim settings)
	{
		TextField textField = settings.Batch.GetTextField("title");
		string text = textField.text;
		textField.DrawText(settingChanging.ToUpper());
		settings["btn_continue"].KeyTextField.EnableRendering(false);
		settings["btn_continue"].KeySprite.visible = false;
		return text;
	}

	private void PostChangeSetting(Anim settings, string original)
	{
		TextField textField = settings.Batch.GetTextField("title");
		textField.DrawText(original);
		settings["btn_continue"].KeyTextField.EnableRendering(true);
		settings["btn_continue"].KeySprite.visible = true;
	}

	private IEnumerator DoSettings()
	{
		using (Anim settings = SceneHelper.Duplicate(settingsPrefab))
		{
			AnimLayer ui = settings["UI_panel"];
			UIButtonInfo btn_continue = new UIButtonInfo(settings["btn_continue"], 0.2f, 0.1f);
			UIButtonInfo btn_graphics = new UIButtonInfo(ui.FindSprite((SettingsMgr.Inst.Mode != RenderMode.HD) ? "HDNotActiveBkg" : "SimpleNotActiveBkg"), 0.2f, 0.1f);
			UIButtonInfo btn_music = new UIButtonInfo(ui.FindSprite((SettingsMgr.Inst.SoundMode != SoundsMode.SoundAndMusic) ? "OnNotActiveBkg" : "OffNotActiveBkg"), 0.2f, 0.1f);
			UIButtonInfo btn_controls = new UIButtonInfo(ui.FindSprite((SettingsMgr.Inst.ControlMode != ControlsMode.Show) ? "ShowNotActiveBkg" : "HideNotActiveBkg"), 0.2f, 0.1f);
			UIButtonInfo btn_purchases = new UIButtonInfo(ui.FindSprite((SettingsMgr.Inst.PurchaseMode != PurchasesMode.Allow) ? "InAppOnNotActiveBkg" : "InAppOffNotActiveBkg"), 0.2f, 0.1f);
			UIButtonInfo[] buttons = new UIButtonInfo[5] { btn_continue, btn_graphics, btn_music, btn_controls, btn_purchases };
			SelectableButtonInfo select_btn_continue = btn_continue.CreateSelectableInfoFromUIInfo();
			SelectableButtonInfo select_btn_graphics = btn_graphics.CreateSelectableInfoFromUIInfo();
			SelectableButtonInfo select_btn_music = btn_music.CreateSelectableInfoFromUIInfo();
			SelectableButtonInfo select_btn_controls = btn_controls.CreateSelectableInfoFromUIInfo();
			SelectableButtonInfo select_btn_purchases = btn_purchases.CreateSelectableInfoFromUIInfo();
			select_btn_continue.down = select_btn_graphics;
			select_btn_continue.up = select_btn_purchases;
			select_btn_continue.up2 = select_btn_controls;
			select_btn_purchases.up = select_btn_controls;
			select_btn_purchases.down = select_btn_continue;
			select_btn_controls.up = select_btn_music;
			select_btn_controls.down = select_btn_purchases;
			select_btn_controls.down2 = select_btn_continue;
			select_btn_music.up = select_btn_graphics;
			select_btn_music.down = select_btn_controls;
			select_btn_graphics.up = select_btn_continue;
			select_btn_graphics.down = select_btn_music;
			if (PortCompat.GameUnlocked)
			{
				// Port: the in-app purchases switch is not shown, so the selection skips it.
				select_btn_continue.up = select_btn_controls;
				select_btn_controls.down = select_btn_continue;
			}
			SelectableButtonInfo[] selectInfos = new SelectableButtonInfo[5] { select_btn_continue, select_btn_graphics, select_btn_music, select_btn_controls, select_btn_purchases };
			ReflectSettingsMode(ui, SettingsMgr.Inst.Mode);
			ReflectSettingsMode(ui, SettingsMgr.Inst.SoundMode);
			ReflectSettingsMode(ui, SettingsMgr.Inst.ControlMode);
			ReflectSettingsMode(ui, SettingsMgr.Inst.PurchaseMode);
			transitionIn.Play();
			yield return StartCoroutine(settings.TransitionIn());
			ReflectSettingsMode(ui, SettingsMgr.Inst.PurchaseMode);
			bool wantsToggleRender = false;
			bool wantsToggleMusic = false;
			bool wantsToggleControls = false;
			bool wantsTogglePurchases = false;
			ChainOfCommand.Callback touchCb = (TouchRef touchRef) =>
			{
				if (wantsToggleRender || wantsToggleMusic || wantsToggleControls || wantsTogglePurchases || mIsRestoringPurchase)
				{
					return true;
				}
				UIButtonInfo.OnTouched(buttons, touchRef);
				return false;
			};
			InputMgr.Inst.onTouchBegin.Subscribe(touchCb, 20001);
			SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_continue);
			while (!NextStatusQueued())
			{
				yield return null;
				if (btn_continue.clicked)
				{
					btn_continue.clicked = false;
					btn_continue.layer.KeySprite.modColor = Dialog.kTintPress;
					SetStatus(DoKill);
					mComingFromSettings = false;
				}
				if (btn_graphics.clicked)
				{
					btn_graphics.clicked = false;
					wantsToggleRender = true;
				}
				if (btn_music.clicked)
				{
					btn_music.clicked = false;
					wantsToggleMusic = true;
				}
				if (btn_controls.clicked)
				{
					btn_controls.clicked = false;
					wantsToggleControls = true;
				}
				if (btn_purchases.clicked)
				{
					btn_purchases.clicked = false;
					wantsTogglePurchases = !PortCompat.GameUnlocked;
				}
				if (wantsToggleRender)
				{
					RenderMode mode = ((SettingsMgr.Inst.Mode != RenderMode.HD) ? RenderMode.HD : RenderMode.Lite);
					ReflectSettingsMode(ui, mode);
					string original = PreChangeSetting(settings);
					yield return null;
					yield return null;
					yield return null;
					SettingsMgr.Inst.SetRenderMode(mode);
					VignetteFX.RedrawScreenshot();
					PostChangeSetting(settings, original);
					wantsToggleRender = false;
				}
				if (wantsToggleMusic)
				{
					SoundsMode mode2 = ((SettingsMgr.Inst.SoundMode == SoundsMode.SoundAndMusic) ? SoundsMode.SoundOnly : SoundsMode.SoundAndMusic);
					ReflectSettingsMode(ui, mode2);
					SettingsMgr.Inst.SetSoundsMode(mode2);
					wantsToggleMusic = false;
				}
				if (wantsToggleControls)
				{
					ControlsMode mode3 = ((SettingsMgr.Inst.ControlMode == ControlsMode.Show) ? ControlsMode.Hide : ControlsMode.Show);
					ReflectSettingsMode(ui, mode3);
					SettingsMgr.Inst.SetControlsMode(mode3);
					wantsToggleControls = false;
				}
				if (wantsTogglePurchases)
				{
					PurchasesMode mode4 = ((SettingsMgr.Inst.PurchaseMode == PurchasesMode.Allow) ? PurchasesMode.Disallow : PurchasesMode.Allow);
					ReflectSettingsMode(ui, mode4);
					SettingsMgr.Inst.SetPurchasesMode(mode4);
					wantsTogglePurchases = false;
				}
				btn_graphics.nonLayer = ui.FindSprite((SettingsMgr.Inst.Mode != RenderMode.HD) ? "HDNotActiveBkg" : "SimpleNotActiveBkg");
				btn_music.nonLayer = ui.FindSprite((SettingsMgr.Inst.SoundMode != SoundsMode.SoundAndMusic) ? "OnNotActiveBkg" : "OffNotActiveBkg");
				btn_controls.nonLayer = ui.FindSprite((SettingsMgr.Inst.ControlMode != ControlsMode.Show) ? "ShowNotActiveBkg" : "HideNotActiveBkg");
				btn_purchases.nonLayer = ui.FindSprite((SettingsMgr.Inst.PurchaseMode != PurchasesMode.Allow) ? "InAppOnNotActiveBkg" : "InAppOffNotActiveBkg");
				select_btn_graphics.collisionSprite = btn_graphics.nonLayer;
				select_btn_music.collisionSprite = btn_music.nonLayer;
				select_btn_controls.collisionSprite = btn_controls.nonLayer;
				select_btn_purchases.collisionSprite = btn_purchases.nonLayer;
			}
			InputMgr.Inst.onTouchBegin.Unsubscribe(touchCb);
			SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
			transitionOut.Play();
			yield return StartCoroutine(settings.TransitionOut());
		}
		NotifyStatusComplete();
		if (MetagameHelper.Inst.Status != MetagameHelper.FlowStatus.Gameplay)
		{
			ForceShowMenu();
		}
	}

	private IEnumerator DoCostume()
	{
		CordyEquip dressUp = SceneHelper.Find<CordyEquip>();
		if ((bool)dressUp)
		{
			dressUp.EnterInventoryUI(true);
			while ((bool)SceneHelper.Find<InventoryUI>())
			{
				yield return null;
				yield return null;
				yield return null;
			}
		}
		NotifyStatusComplete();
		ForceShowMenu();
	}

	private IEnumerator DoKill()
	{
		NotifyStatusComplete();
		yield break;
	}

	private IEnumerator DoFinalKill()
	{
		NotifyStatusComplete();
		yield break;
	}

	private void ClearLevelSelectButtonClicks(LevelSelectView view)
	{
		view.uibtn_continue.clicked = false;
		view.uibtn_setting.clicked = false;
		view.uibtn_buyFullGame.clicked = false;
		view.uibtn_customize.clicked = false;
		view.uibtn_introMovie.clicked = false;
		view.uibtn_quit.clicked = false;
	}

	private IEnumerator DoSubMenuLevelSelector()
	{
		Jukebox.PlayMusic(mapMusic, 1f);
		mMenuComplete = false;
		LevelData clickedLevelData = null;
		MeshRenderer mapRenderer = null;
		using (Anim ui = SceneHelper.Duplicate(levelChooserPrefab))
		{
			LevelSelectView view = (mView = new LevelSelectView(ui));
			mapRenderer = ui.GetComponent<MeshRenderer>();
			mapRenderer.enabled = false;
			view.RefreshHub();
			StartCoroutine(ui.TransitionIn());
			yield return null;
			mapRenderer.enabled = true;
			ClearLevelSelectButtonClicks(view);
			ChainOfCommand.Callback check = (TouchRef touch) =>
			{
				if (mChoseLevel || mMenuComplete || view.uibtn_buyFullGame.clicked)
				{
					return true;
				}
				UIButtonInfo.OnTouched(view.buttons, touch);
				return true;
			};
			InputMgr.Inst.onTouchBegin.Subscribe(check, 20001);
			SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(view.selectInfos, (!mComingFromSettings) ? view.select_btn_continue : view.select_btn_setting);
			mComingFromSettings = false;
			while (!mMenuComplete)
			{
				if (!view.uibtn_buyFullGame.clicked && !mChoseLevel && !mMenuComplete && (ui.currentTrackIndex != 0 || !(ui.time < ui.length)) && (GameInput.GetKeyDown(GameScope.BackKey) || GameInput.GetKeyDown(KeyCode.JoystickButton3) || ((GameInput.GetKeyDown(KeyCode.Return) || GameInput.GetKeyDown((KeyCode)10) || GameInput.GetKeyDown(KeyCode.JoystickButton0)) && !UpdateMgr.Inst.ConfirmedHasNavigationKeyboard)))
				{
					view.uibtn_continue.clicked = true;
				}
				if (view.uibtn_continue.clicked)
				{
					ClearLevelSelectButtonClicks(view);
					clickedLevelData = null;
					view.AnimateTouchedContinue();
					if (MetagameHelper.loadedLevelName == "Title" || MetagameHelper.Inst.Status == MetagameHelper.FlowStatus.CustomOutro)
					{
						clickedLevelData = LevelDatabase.GetNextLevelData();
					}
					else
					{
						SetStatus(DoKill);
						mMenuComplete = true;
						InputMgr.Inst.onTouchBegin.Unsubscribe(check);
						SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
					}
				}
				if (clickedLevelData == null)
				{
					clickedLevelData = view.GetDataIfClickedAndSetToUnclicked();
				}
				if (view.uibtn_introMovie.clicked)
				{
					ClearLevelSelectButtonClicks(view);
					InputMgr.Inst.onTouchBegin.Unsubscribe(check);
					SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
					mIntroMovie = UnityEngine.Object.Instantiate(moviePrefab) as IntroMovie;
					for (int i = 0; i < 5; i++)
					{
						yield return null;
					}
					if (mapRenderer != null)
					{
						mapRenderer.enabled = false;
					}
				}
				if (mIntroMovie != null && mIntroMovie.IsDone)
				{
					UnityEngine.Object.Destroy(mIntroMovie.gameObject);
					InputMgr.Inst.onTouchBegin.Subscribe(check, 20001);
					SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(view.selectInfos, view.select_btn_introMovie);
					ClearLevelSelectButtonClicks(view);
					if (mapRenderer != null)
					{
						mapRenderer.enabled = true;
					}
				}
				if (view.uibtn_setting.clicked)
				{
					ClearLevelSelectButtonClicks(view);
					clickedLevelData = null;
					view.AnimateTouchedSettings();
					mComingFromSettings = true;
					SetStatus(DoSettings);
					mMenuComplete = true;
					InputMgr.Inst.onTouchBegin.Unsubscribe(check);
					SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
				}
				if (view.uibtn_customize.clicked)
				{
					ClearLevelSelectButtonClicks(view);
					clickedLevelData = null;
					view.AnimateTouchedCostume();
					SetStatus(DoCostume);
					mMenuComplete = true;
					InputMgr.Inst.onTouchBegin.Unsubscribe(check);
					SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
				}
				if (view.uibtn_quit.clicked)
				{
					view.AnimateTouchedQuit();
					SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
					yield return Dialog.Confirm(Text.Inst["atExitGame"], Text.Inst["amExitGame"], Text.Inst["yes"], Text.Inst["no"], (bool quit) =>
					{
						if (quit)
						{
							mMenuComplete = true;
						}
						else
						{
							view.uibtn_quit.clicked = false;
						}
					});
					SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(view.selectInfos, view.select_btn_quit);
				}
				if (clickedLevelData != null)
				{
					bool switchToContinue = false;
					bool switchToIgnore = false;
					if (MetagameHelper.loadedLevelName == clickedLevelData.levelName)
					{
						if (restartConfirmed != clickedLevelData.levelName)
						{
							switch (MetagameHelper.Inst.Status)
							{
							case MetagameHelper.FlowStatus.IrisOpening:
							case MetagameHelper.FlowStatus.CustomIntro:
								switchToContinue = true;
								break;
							case MetagameHelper.FlowStatus.Gameplay:
								SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
								yield return Dialog.Confirm(Text.Inst["atRestartLevel"], Text.Inst["amRestartLevel"], Text.Inst["yes"], Text.Inst["no"], (bool restart) =>
								{
									if (restart)
									{
										restartConfirmed = clickedLevelData.levelName;
									}
									else
									{
										switchToContinue = true;
									}
								});
								SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(view.selectInfos);
								break;
							}
						}
					}
					else
					{
						restartConfirmed = string.Empty;
						if (MetagameHelper.Inst.Status == MetagameHelper.FlowStatus.Gameplay && (bool)Cordy.Inst)
						{
							CordyStatus status = Cordy.Inst.GetComponent<CordyStatus>();
							if (status == null || status.chargeCount > 0 || status.gearCount > 1)
							{
								SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
								yield return Dialog.Confirm(Text.Inst["atExitLevel"], Text.Inst["amExitLevel"], Text.Inst["yes"], Text.Inst["no"], (bool exit) =>
								{
									switchToIgnore = !exit;
								});
								SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(view.selectInfos);
							}
						}
					}
					if (switchToContinue)
					{
						view.uibtn_continue.clicked = true;
						continue;
					}
					if (switchToIgnore)
					{
						clickedLevelData = null;
						continue;
					}
					ClearLevelSelectButtonClicks(view);
					SaveManager.DataV2.LevelRecord saveData = SaveManager.Inst.GetLevelRecord(clickedLevelData.levelName);
					if (!saveData.IsPurchased())
					{
						view.uibtn_buyFullGame.clicked = true;
						clickedLevelData = null;
					}
					else
					{
						SetStatus(DoFinalKill);
						mChoseLevel = true;
						mMenuComplete = true;
						InputMgr.Inst.onTouchBegin.Unsubscribe(check);
						SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
						if (MetagameHelper.Inst.Status == MetagameHelper.FlowStatus.CustomOutro && clickedLevelData != null)
						{
							MetagameHelper.Inst.JumpToLevel(clickedLevelData.levelName);
						}
					}
				}
				if (PortCompat.GameUnlocked)
				{
					// Port: the "BUY FULL GAME" button is hidden; a press where it would be does nothing.
					view.uibtn_buyFullGame.clicked = false;
				}
				if (view.uibtn_buyFullGame.clicked)
				{
					ClearLevelSelectButtonClicks(view);
					view.AnimateTouchedBuy();
					IEnumerator flow = PurchaseUI.Inst.PurchaseFullGameFlow(false, view.RefreshHub);
					while (flow.MoveNext())
					{
						yield return null;
					}
					view.uibtn_buyFullGame.clicked = false;
					view.RefreshHub();
				}
				view.Update();
				yield return null;
			}
			mMenuComplete = true;
			InputMgr.Inst.onTouchBegin.Unsubscribe(check);
			SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
			for (float t = 0f; t < 0.2f; t += RealTime.DeltaTime)
			{
				ui.Batch.alpha = 1f - 5f * t;
				yield return null;
			}
			if (view.uibtn_quit.clicked)
			{
				QuitGame.Quit();
			}
			mView = null;
		}
		Jukebox.PlayMusic(null, 1f);
		yield return null;
		NotifyStatusComplete();
		if (clickedLevelData != null)
		{
			VignetteFX.HardDisable();
			while (VignetteFX.IsShowingEffects)
			{
				yield return null;
			}
			MetagameHelper.Inst.JumpToLevel(clickedLevelData.levelName);
		}
	}
}
