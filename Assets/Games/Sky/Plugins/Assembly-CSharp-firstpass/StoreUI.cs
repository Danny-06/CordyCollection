using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StoreUI : MonoBehaviour
{
	private enum State
	{
		Category = 0,
		PowerUps = 1,
		Costumes = 2,
		Colors = 3,
		Gears = 4
	}

	private const int kTrackAppear = 0;

	private const int kTrackTap = 1;

	private const int kTrackRelease = 2;

	private const int kFirstLevelTap = 0;

	private const int kFirstLevelRelease = 1;

	private const int kFirstLevelTrackLoop = 2;

	private const int kBannersTrackExpand = 0;

	private const int kBannersTrackPress = 1;

	private const int kBannersTrackRelease = 2;

	private const float TOP_BANNER = 162f;

	private const float BOTTOM_BANNER = 134f;

	private const float BAR = 132f;

	public const float SLOT_HEIGHT = 125f;

	private const float CANVAS_HEIGHT = 1214f;

	public const float ADJUST_SPEED = 925.9259f;

	public Anim categoryPrefab;

	public Anim shopPrefab;

	public Anim barnaerPrefab;

	public Iris irisPrefab;

	private bool mVisible;

	private bool mHideRequested;

	private float irisOutDuration = 0.5f;

	[NonSerialized]
	public int expandedSlot = -1;

	[NonSerialized]
	public int wantsBuyMoreGears;

	[NonSerialized]
	public bool backedOut;

	private Stack<State> mPrevState = new Stack<State>();

	private bool mNeedsToShowHud;

	private bool mIsGeneratingText;

	private bool mAdjustPositionUp;

	private bool mAdjustPositionDown;

	private float mAdjustPositionTarget;

	private StoreItem[] mItems;

	private float mScreenHeight;

	private Transform mSlider;

	private StoreSlider mStoreSlider;

	private Transform mScaler;

	private int mDisplayedGear;

	private static StoreUI sInst;

	[NonSerialized]
	public bool waitForStoreItem;

	public float ScreenHeight
	{
		get
		{
			return mScreenHeight;
		}
	}

	public static StoreUI Inst
	{
		get
		{
			return sInst;
		}
	}

	public bool IsActive
	{
		get
		{
			return mVisible;
		}
	}

	public CoroutineHandle Show(Dispatcher sender = null)
	{
		if (!mVisible)
		{
			return UpdateMgr.Inst.StartSequence(null, DoShow(), SequenceType.RealTime, true);
		}
		return null;
	}

	public void Hide(Dispatcher sender = null)
	{
		mHideRequested = true;
	}

	public void ToggleShowMenu(Dispatcher sender = null)
	{
		if (mVisible)
		{
			Hide(sender);
		}
		else
		{
			Show(sender);
		}
	}

	private void Awake()
	{
		sInst = this;
	}

	private void Start()
	{
	}

	private void OnDestroy()
	{
		if (sInst == this)
		{
			sInst = null;
		}
	}

	private IEnumerator DoShow()
	{
		MetagameHelper.Inst.Menu = MetagameHelper.MenuStatus.StoreMenu;
		backedOut = false;
		Iris irisOut = UnityEngine.Object.Instantiate(irisPrefab) as Iris;
		irisOut.type = IrisType.TransitionOut;
		irisOut.duration = irisOutDuration;
		irisOut.waitAfterFrames = 4f;
		Analytics.Inst.Track1stRun("funnel_1st_prizes");
		while (!irisOut.done)
		{
			yield return null;
		}
		Iris irisIn = UnityEngine.Object.Instantiate(irisPrefab) as Iris;
		irisIn.type = IrisType.TransitionIn;
		irisIn.duration = irisOutDuration;
		irisIn.waitAfterFrames = 4f;
		irisIn.wait = true;
		VignetteFX.Enable(true);
		VignetteFX.EnableRender(false);
		Camera cam = Camera.main;
		Color savedBackgroundColor = cam.backgroundColor;
		CameraClearFlags savedClearFlags = cam.clearFlags;
		cam.backgroundColor = new Color32(0, 38, 58, byte.MaxValue);
		cam.clearFlags = CameraClearFlags.Color;
		Anim anim = UnityEngine.Object.Instantiate(categoryPrefab) as Anim;
		Anim animB = UnityEngine.Object.Instantiate(barnaerPrefab) as Anim;
		if (Text.Inst.currentLanguage == Language.Korean)
		{
			animB["btn_getMoreGears"].KeyTextField.transform.localPosition += new Vector3(0f, 22f, 0f);
		}
		else if (Text.Inst.currentLanguage == Language.French)
		{
			animB["btn_getMoreGears"].KeyTextField.transform.localPosition += new Vector3(-12f, 22f, 0f);
		}
		else if (Text.Inst.currentLanguage == Language.German)
		{
			animB["btn_getMoreGears"].KeyTextField.transform.localPosition += new Vector3(0f, 22f, 0f);
		}
		else if (Text.Inst.currentLanguage == Language.Italian)
		{
			animB["btn_getMoreGears"].KeyTextField.transform.localPosition += new Vector3(-12f, 22f, 0f);
		}
		else if (Text.Inst.currentLanguage == Language.Spanish)
		{
			anim["btn_powerups"].KeyTextField.transform.localPosition += new Vector3(0f, 10f, 0f);
			anim["btn_powerups"].KeyTextField.maxWidth = 360f;
			anim["btn_powerups"].KeyTextField.DrawLocalizedText(null);
			anim["btn_powerups"].KeyTextField.DrawLocalizedText(Text.Inst["POWERUPS"]);
			anim["btn_costumes"].KeyTextField.transform.localPosition += new Vector3(0f, 6f, 0f);
			anim["btn_costumes"].KeyTextField.maxWidth = 360f;
			anim["btn_costumes"].KeyTextField.DrawLocalizedText(null);
			anim["btn_costumes"].KeyTextField.DrawLocalizedText(Text.Inst["COSTUMES"]);
			animB["btn_getMoreGears"].KeyTextField.transform.localPosition += new Vector3(0f, 16f, 0f);
			animB["btn_getMoreGears"].KeyTextField.fontSize = 32;
			animB["btn_getMoreGears"].KeyTextField.DrawLocalizedText(null);
		}
		else if (Text.Inst.currentLanguage == Language.Russian)
		{
			anim["btn_powerups"].KeyTextField.transform.localPosition += new Vector3(0f, 2f, 0f);
			anim["btn_powerups"].KeyTextField.maxWidth = 340f;
			anim["btn_powerups"].KeyTextField.DrawLocalizedText(null);
			anim["btn_powerups"].KeyTextField.DrawLocalizedText(Text.Inst["POWERUPS"]);
			animB["btn_getMoreGears"].KeyTextField.transform.localPosition += new Vector3(0f, 12f, 0f);
			animB["btn_getMoreGears"].KeyTextField.fontSize = 28;
			animB["btn_getMoreGears"].KeyTextField.DrawLocalizedText(null);
		}
		animB["btn_playAgain"].KeyTextField.DrawLocalizedText(Text.Inst["PLAY_AGAIN"]);
		animB["btn_getMoreGears"].KeyTextField.DrawLocalizedText(Text.Inst["GET_MORE_GEARS"]);
		anim.speed = 0f;
		anim.EnableRendering(false);
		anim.gameObject.layer = 13;
		TextField[] fields = anim.GetComponentsInChildren<TextField>();
		for (int i = 0; i < fields.Length; i++)
		{
			fields[i].gameObject.layer = 13;
		}
		animB.EnableRendering(false);
		animB.gameObject.layer = 13;
		TextField[] fieldsB = animB.GetComponentsInChildren<TextField>();
		for (int j = 0; j < fieldsB.Length; j++)
		{
			fieldsB[j].gameObject.layer = 13;
		}
		mVisible = true;
		mHideRequested = false;
		PauseManager.Inst.Pause();
		if (!mNeedsToShowHud && HUD.Inst.IsVisible)
		{
			HUD.Inst.Hide();
			mNeedsToShowHud = true;
		}
		mDisplayedGear = Purchase.Inst.gearCount;
		animB["txt_gearNum"].KeyTextField.DrawLocalizedText(mDisplayedGear.ToString());
		animB["btn_getMoreGears"].EnableRendering(true);
		animB["storeBanner_up"].KeyTextField.DrawLocalizedText(Text.Inst["STORE"]);
		animB.Batch.MarkDirty();
		UIButtonInfo btn_powerups = new UIButtonInfo(anim["btn_powerups"], 0, 1, 0.1f, 0.3f, 0.2f, 0.4f);
		UIButtonInfo btn_costumes = new UIButtonInfo(anim["btn_costumes"], 0, 1, 0.1f, 0.3f, 0.2f, 0.4f);
		UIButtonInfo btn_colors = new UIButtonInfo(anim["btn_colors"], 0, 1, 0.1f, 0.3f, 0.2f, 0.4f);
		UIButtonInfo btn_getMoreGears = new UIButtonInfo(animB["btn_getMoreGears"], 1, 2, 0.5f, 0.5f, 0.5f, 0.5f);
		UIButtonInfo btn_playAgain = new UIButtonInfo(animB["btn_playAgain"], 1, 2, 0.5f, 0.5f, 0.5f, 0.5f);
		UIButtonInfo[] buttons = new UIButtonInfo[5] { btn_powerups, btn_costumes, btn_colors, btn_getMoreGears, btn_playAgain };
		SelectableButtonInfo select_btn_powerups = btn_powerups.CreateSelectableInfo();
		SelectableButtonInfo select_btn_costumes = btn_costumes.CreateSelectableInfo();
		SelectableButtonInfo select_btn_colors = btn_colors.CreateSelectableInfo();
		SelectableButtonInfo select_btn_getMoreGears = btn_getMoreGears.CreateSelectableInfo();
		SelectableButtonInfo select_btn_playAgain = btn_playAgain.CreateSelectableInfo();
		select_btn_powerups.sizeAdjust = new Vector3(-20f, -20f, 0f);
		select_btn_powerups.down = select_btn_costumes;
		select_btn_costumes.sizeAdjust = new Vector3(-20f, -20f, 0f);
		select_btn_costumes.up = select_btn_powerups;
		select_btn_costumes.down = select_btn_colors;
		select_btn_colors.sizeAdjust = new Vector3(-20f, -20f, 0f);
		select_btn_colors.up = select_btn_costumes;
		select_btn_colors.down = select_btn_getMoreGears;
		select_btn_getMoreGears.sizeAdjust = new Vector3(-24f, -20f, 0f);
		select_btn_getMoreGears.up = select_btn_colors;
		select_btn_getMoreGears.left = select_btn_playAgain;
		select_btn_playAgain.sizeAdjust = new Vector3(-24f, -20f, 0f);
		select_btn_playAgain.up = select_btn_colors;
		select_btn_playAgain.right = select_btn_getMoreGears;
		SelectableButtonInfo[] selectInfos = new SelectableButtonInfo[5] { select_btn_powerups, select_btn_costumes, select_btn_colors, select_btn_getMoreGears, select_btn_playAgain };
		btn_powerups.onPressStarted = (Delegates.Action)Delegate.Combine(btn_powerups.onPressStarted, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
		}));
		btn_powerups.onPressPaused = (Delegates.Action)Delegate.Combine(btn_powerups.onPressPaused, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
		}));
		btn_powerups.onPressConfirmed = (Delegates.Action)Delegate.Combine(btn_powerups.onPressConfirmed, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonConfirm");
		}));
		btn_costumes.onPressStarted = (Delegates.Action)Delegate.Combine(btn_costumes.onPressStarted, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
		}));
		btn_costumes.onPressPaused = (Delegates.Action)Delegate.Combine(btn_costumes.onPressPaused, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
		}));
		btn_costumes.onPressConfirmed = (Delegates.Action)Delegate.Combine(btn_costumes.onPressConfirmed, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonConfirm");
		}));
		btn_colors.onPressStarted = (Delegates.Action)Delegate.Combine(btn_colors.onPressStarted, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
		}));
		btn_colors.onPressPaused = (Delegates.Action)Delegate.Combine(btn_colors.onPressPaused, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
		}));
		btn_colors.onPressConfirmed = (Delegates.Action)Delegate.Combine(btn_colors.onPressConfirmed, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonConfirm");
		}));
		btn_getMoreGears.onPressStarted = (Delegates.Action)Delegate.Combine(btn_getMoreGears.onPressStarted, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
		}));
		btn_getMoreGears.onPressPaused = (Delegates.Action)Delegate.Combine(btn_getMoreGears.onPressPaused, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
		}));
		btn_getMoreGears.onPressConfirmed = (Delegates.Action)Delegate.Combine(btn_getMoreGears.onPressConfirmed, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonConfirm");
		}));
		btn_playAgain.onPressStarted = (Delegates.Action)Delegate.Combine(btn_playAgain.onPressStarted, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
		}));
		btn_playAgain.onPressPaused = (Delegates.Action)Delegate.Combine(btn_playAgain.onPressPaused, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
		}));
		btn_playAgain.onPressConfirmed = (Delegates.Action)Delegate.Combine(btn_playAgain.onPressConfirmed, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonConfirm");
		}));
		anim.PlayTrack(2, 1f, LoopType.Loop);
		yield return null;
		anim.EnableRendering(true);
		animB.EnableRendering(true);
		animB["btn_back"].EnableRendering(false);
		animB["txt_back"].EnableRendering(false);
		irisIn.wait = false;
		while (!irisIn.done)
		{
			yield return null;
		}
		SelectableButtonInfo first_select_btn = select_btn_powerups;
		bool directToMagneticTouch1 = false;
		SelectableButtonInfo[] arrowSelectInfos = null;
		if (Purchase.Inst.CanBuyMagneticTouchLevel1())
		{
			directToMagneticTouch1 = true;
			SelectableButtonInfo arrow_btn_powerups = btn_powerups.CreateSelectableInfo();
			arrow_btn_powerups.pressOverlayTrack = -1;
			arrow_btn_powerups.releaseOverlayTrack = -1;
			arrow_btn_powerups.sizeAdjust = new Vector3(-32f, 32f, 0f);
			arrowSelectInfos = new SelectableButtonInfo[1] { arrow_btn_powerups };
			SelectionUI.Inst[SelectionUI.Index.Arrow].ActivateMenuSelection(arrowSelectInfos);
			first_select_btn = select_btn_powerups;
		}
		SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, first_select_btn);
		ChainOfCommand.Callback touchCb = UIButtonInfo.MakeTouchCallback(buttons);
		InputMgr.Inst.onTouchBegin.Subscribe(touchCb, 20032, string.Empty);
		while (!mHideRequested)
		{
			if (ButtonMgr.Inst.cancelButton.IsJustPressed)
			{
				btn_playAgain.clicked = true;
				backedOut = true;
			}
			if (btn_playAgain.clicked)
			{
				if (mPrevState.Count == 0)
				{
				}
				yield return null;
				btn_playAgain.clicked = false;
				FlurryHelper.Inst.flurryLogEvent("Prizes_Play", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.DrivenFrom(), FlurryHelper.Inst.StoreSubMenu(), FlurryHelper.Inst.ConsumablesPurchased(), FlurryHelper.Inst.TotalPowerUps(), FlurryHelper.Inst.CostumesPurchased(), FlurryHelper.Inst.ColorsPurchased(), FlurryHelper.Inst.GearPacksPurchased()));
				FlurryHelper.Inst.storeSubMenu = "Store";
				Jukebox.Inst.PlayMusic("BGM_CS_GreenArena");
				MetagameHelper.Inst.Menu = MetagameHelper.MenuStatus.NotInMenu;
				break;
			}
			if (btn_powerups.clicked)
			{
				FlurryHelper.Inst.flurryLogEvent("Prizes_PowerUps", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.DrivenFrom()));
				FlurryHelper.Inst.storeSubMenu = "PowerUps";
				mPrevState.Push(State.Category);
				for (float delay = 0f; delay < 0.2f; delay += RealTime.DeltaTime)
				{
					yield return null;
				}
				anim.EnableRendering(false);
				animB["btn_back"].EnableRendering(true);
				animB["txt_back"].EnableRendering(true);
				animB["btn_playAgain"].EnableRendering(false);
				animB.Batch.MarkDirty();
				yield return UpdateMgr.Inst.StartSequence(base.gameObject, DoStore(State.PowerUps, animB), SequenceType.RealTime);
				animB["btn_back"].EnableRendering(false);
				animB["txt_back"].EnableRendering(false);
				animB["btn_playAgain"].EnableRendering(true);
				animB.Batch.MarkDirty();
				anim.PlayTrack(2, 1f, LoopType.Loop);
				anim.EnableRendering(true);
				SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_powerups);
				if (directToMagneticTouch1 && !Purchase.Inst.CanBuyMagneticTouchLevel1())
				{
					directToMagneticTouch1 = false;
				}
				if (directToMagneticTouch1)
				{
					SelectionUI.Inst[SelectionUI.Index.Arrow].ActivateMenuSelection(arrowSelectInfos);
				}
				btn_powerups.clicked = false;
			}
			if (btn_costumes.clicked)
			{
				FlurryHelper.Inst.flurryLogEvent("Prizes_Costumes", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.DrivenFrom()));
				FlurryHelper.Inst.storeSubMenu = "Costumes";
				mPrevState.Push(State.Category);
				for (float delay2 = 0f; delay2 < 0.2f; delay2 += RealTime.DeltaTime)
				{
					yield return null;
				}
				anim.EnableRendering(false);
				animB["btn_back"].EnableRendering(true);
				animB["txt_back"].EnableRendering(true);
				animB["btn_playAgain"].EnableRendering(false);
				animB.Batch.MarkDirty();
				yield return UpdateMgr.Inst.StartSequence(base.gameObject, DoStore(State.Costumes, animB), SequenceType.RealTime);
				animB["btn_back"].EnableRendering(false);
				animB["txt_back"].EnableRendering(false);
				animB["btn_playAgain"].EnableRendering(true);
				animB.Batch.MarkDirty();
				anim.PlayTrack(2, 1f, LoopType.Loop);
				anim.EnableRendering(true);
				SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_costumes);
				if (directToMagneticTouch1)
				{
					SelectionUI.Inst[SelectionUI.Index.Arrow].ActivateMenuSelection(arrowSelectInfos);
				}
				btn_costumes.clicked = false;
			}
			if (btn_colors.clicked)
			{
				FlurryHelper.Inst.flurryLogEvent("Prizes_Colors", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.DrivenFrom()));
				FlurryHelper.Inst.storeSubMenu = "Colors";
				mPrevState.Push(State.Category);
				for (float delay3 = 0f; delay3 < 0.2f; delay3 += RealTime.DeltaTime)
				{
					yield return null;
				}
				anim.EnableRendering(false);
				animB["btn_back"].EnableRendering(true);
				animB["txt_back"].EnableRendering(true);
				animB["btn_playAgain"].EnableRendering(false);
				animB.Batch.MarkDirty();
				yield return UpdateMgr.Inst.StartSequence(base.gameObject, DoStore(State.Colors, animB), SequenceType.RealTime);
				animB["btn_back"].EnableRendering(false);
				animB["txt_back"].EnableRendering(false);
				animB["btn_playAgain"].EnableRendering(true);
				animB.Batch.MarkDirty();
				anim.PlayTrack(2, 1f, LoopType.Loop);
				anim.EnableRendering(true);
				SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_colors);
				if (directToMagneticTouch1)
				{
					SelectionUI.Inst[SelectionUI.Index.Arrow].ActivateMenuSelection(arrowSelectInfos);
				}
				btn_colors.clicked = false;
			}
			if (btn_getMoreGears.clicked)
			{
				FlurryHelper.Inst.flurryLogEvent("Prizes_GetMoreGears", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.DrivenFrom(), FlurryHelper.Inst.StoreSubMenu(), FlurryHelper.Inst.ConsumablesPurchased(), FlurryHelper.Inst.TotalPowerUps(), FlurryHelper.Inst.CostumesPurchased(), FlurryHelper.Inst.ColorsPurchased(), FlurryHelper.Inst.GearPacksPurchased()));
				StoreItem.SetSpecificReferral("getGearsReferral", "prizesCategory_getGears");
				mPrevState.Push(State.Category);
				for (float delay4 = 0f; delay4 < 0.2f; delay4 += RealTime.DeltaTime)
				{
					yield return null;
				}
				anim.EnableRendering(false);
				animB["btn_back"].EnableRendering(true);
				animB["txt_back"].EnableRendering(true);
				animB["btn_playAgain"].EnableRendering(false);
				animB.Batch.MarkDirty();
				yield return UpdateMgr.Inst.StartSequence(base.gameObject, DoStore(State.Gears, animB), SequenceType.RealTime);
				animB["btn_back"].EnableRendering(false);
				animB["txt_back"].EnableRendering(false);
				animB["btn_playAgain"].EnableRendering(true);
				animB.Batch.MarkDirty();
				anim.PlayTrack(2, 1f, LoopType.Loop);
				anim.EnableRendering(true);
				SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_getMoreGears);
				if (directToMagneticTouch1)
				{
					SelectionUI.Inst[SelectionUI.Index.Arrow].ActivateMenuSelection(arrowSelectInfos);
				}
				btn_getMoreGears.clicked = false;
			}
			yield return null;
		}
		InputMgr.Inst.onTouchBegin.Unsubscribe(touchCb);
		SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
		irisOut = UnityEngine.Object.Instantiate(irisPrefab) as Iris;
		irisOut.type = IrisType.TransitionOut;
		irisOut.duration = irisOutDuration;
		irisOut.waitAfterFrames = 4f;
		while (!irisOut.done)
		{
			yield return null;
		}
		irisIn = UnityEngine.Object.Instantiate(irisPrefab) as Iris;
		irisIn.type = IrisType.TransitionIn;
		irisIn.duration = irisOutDuration;
		irisIn.waitAfterFrames = 4f;
		irisIn.wait = true;
		if (anim.IsRenderingEnabled())
		{
			if (mPrevState.Count == 0)
			{
			}
			anim.EnableRendering(false);
		}
		if (mNeedsToShowHud)
		{
			HUD.Inst.Show();
			mNeedsToShowHud = false;
		}
		PauseManager.Inst.Unpause();
		mVisible = false;
		animB.Dispose();
		anim.Dispose();
		yield return null;
		cam.backgroundColor = savedBackgroundColor;
		cam.clearFlags = savedClearFlags;
		VignetteFX.Enable(false);
		VignetteFX.EnableRender(true);
		irisIn.wait = false;
		while (!irisIn.done)
		{
			yield return null;
		}
	}

	private IEnumerator GenerateText(StoreItem[] items)
	{
		mIsGeneratingText = true;
		for (int i = 0; i < items.Length; i++)
		{
			items[i].GenerateText();
			if (i > 9)
			{
				yield return null;
			}
		}
		mIsGeneratingText = false;
	}

	private void OnSelectionMove(SelectableButtonInfo info)
	{
		if (info.layer.gameObject.name == "btn_back" || info.layer.gameObject.name == "btn_getMoreGears")
		{
			return;
		}
		float num = 0f - info.collisionSprite.Center.y;
		if (num > mScreenHeight - 200f)
		{
			mAdjustPositionUp = true;
			mAdjustPositionDown = false;
			mAdjustPositionTarget = mSlider.localPosition.y + (num - (mScreenHeight - 250f));
			float num2 = CalculateSliderPosMax();
			if (mAdjustPositionTarget > num2)
			{
				mAdjustPositionTarget = num2;
			}
		}
		if (num < 250f)
		{
			mAdjustPositionUp = false;
			mAdjustPositionDown = true;
			mAdjustPositionTarget = mSlider.localPosition.y + (num - 300f);
			float num3 = CalculateSliderPosMax();
			if (mAdjustPositionTarget > num3)
			{
				mAdjustPositionTarget = num3;
			}
			if (mAdjustPositionTarget < 0f)
			{
				mAdjustPositionTarget = 0f;
			}
		}
	}

	private IEnumerator DoStore(State state, Anim animB, int numGearsRequested = 0)
	{
		MetagameHelper.Inst.Menu = MetagameHelper.MenuStatus.StoreMenu;
		wantsBuyMoreGears = 0;
		expandedSlot = -1;
		mAdjustPositionUp = false;
		mAdjustPositionDown = true;
		mAdjustPositionTarget = 0f;
		Anim anim = UnityEngine.Object.Instantiate(shopPrefab) as Anim;
		anim.EnableRendering(false);
		yield return null;
		anim.speed = 0f;
		anim.gameObject.layer = 13;
		TextField[] fields = anim.GetComponentsInChildren<TextField>();
		for (int i = 0; i < fields.Length; i++)
		{
			fields[i].gameObject.layer = 13;
		}
		mDisplayedGear = Purchase.Inst.gearCount;
		animB["txt_gearNum"].KeyTextField.DrawLocalizedText(mDisplayedGear.ToString());
		switch (state)
		{
		case State.PowerUps:
			animB["storeBanner_up"].KeyTextField.DrawLocalizedText(Text.Inst["POWERUPS"]);
			animB["btn_getMoreGears"].EnableRendering(true);
			break;
		case State.Costumes:
			animB["storeBanner_up"].KeyTextField.DrawLocalizedText(Text.Inst["COSTUMES"]);
			animB["btn_getMoreGears"].EnableRendering(true);
			break;
		case State.Colors:
			animB["storeBanner_up"].KeyTextField.DrawLocalizedText(Text.Inst["COLORS"]);
			animB["btn_getMoreGears"].EnableRendering(true);
			break;
		case State.Gears:
			animB["storeBanner_up"].KeyTextField.DrawLocalizedText(Text.Inst["GET_MORE_GEARS"]);
			animB["btn_getMoreGears"].EnableRendering(false);
			break;
		}
		animB.Batch.MarkDirty();
		UIButtonInfo btn_getMoreGears = new UIButtonInfo(animB["btn_getMoreGears"], 1, 2);
		UIButtonInfo btn_back = new UIButtonInfo(animB["btn_back"], 1, 2, 0.5f, 0.5f, 0.5f, 0.5f);
		Purchase.ItemData[] itemData = null;
		switch (state)
		{
		case State.PowerUps:
			itemData = Purchase.Inst.GetItemsForCategory(Purchase.ItemCategory.PowerUps);
			break;
		case State.Costumes:
			itemData = Purchase.Inst.GetItemsForCategory(Purchase.ItemCategory.Outfits, Purchase.ItemSubCategory.Hat);
			break;
		case State.Colors:
			itemData = Purchase.Inst.GetItemsForCategory(Purchase.ItemCategory.Outfits, Purchase.ItemSubCategory.Color);
			break;
		case State.Gears:
			itemData = Purchase.Inst.GetItemsForCategory(Purchase.ItemCategory.Gear);
			break;
		default:
			Debug.LogError("should not happen: " + state);
			break;
		}
		mStoreSlider = anim.GetComponentInChildren<StoreSlider>();
		StoreItem baseItem = anim.GetComponentInChildren<StoreItem>();
		GameObject goMSlider = new GameObject("slider");
		mSlider = goMSlider.GetComponent<Transform>();
		mScaler = baseItem.root.parent;
		mSlider.parent = mScaler;
		mSlider.localPosition = new Vector3(0f, 0f, 0f);
		mSlider.localRotation = Quaternion.identity;
		mSlider.localScale = Vector3.one;
		int count = itemData.Length;
		mItems = new StoreItem[count];
		for (int j = 0; j < count; j++)
		{
			StoreItem next = null;
			next = ((j != 0) ? SceneHelper.Duplicate(baseItem.root).GetComponent<StoreItem>() : baseItem);
			next.gameObject.name = "Slot" + j;
			next.storeUI = this;
			next.index = j;
			next.item = itemData[j];
			next.batch = anim.Batch;
			next.root.parent = mSlider;
			next.root.localPosition = new Vector3(0f, -125f * (float)(j - 1), 0f);
			next.root.localRotation = Quaternion.identity;
			next.root.localScale = Vector3.one;
			next.AfterCreated();
			mItems[j] = next;
		}
		yield return null;
		anim.Batch.Reinitialize();
		anim.Batch.UpdateMesh(true);
		anim.Batch.MarkDirty();
		for (int k = 0; k < 4; k++)
		{
			yield return null;
		}
		anim.EnableRendering(true);
		if (mStoreSlider.sprite.visible)
		{
			mStoreSlider.sprite.Hide(true);
		}
		UIButtonInfo[] buttons = new UIButtonInfo[2] { btn_getMoreGears, btn_back };
		SelectableButtonInfo select_btn_getMoreGears = btn_getMoreGears.CreateSelectableInfo();
		SelectableButtonInfo select_btn_back = btn_back.CreateSelectableInfo();
		select_btn_getMoreGears.sizeAdjust = new Vector3(-60f, 0f, 0f);
		select_btn_getMoreGears.left = select_btn_back;
		select_btn_back.right = select_btn_getMoreGears;
		SelectableButtonInfo[] selectInfos = new SelectableButtonInfo[2 * count + 2];
		for (int l = 0; l < count; l++)
		{
			if (l == 0)
			{
				if (count > 1)
				{
					mItems[l].select_icon.down = mItems[l + 1].select_icon;
					mItems[l].select_icon.left = select_btn_back;
					mItems[l].select_action.down = mItems[l + 1].select_icon;
				}
			}
			else if (l == count - 1)
			{
				if (count > 1)
				{
					mItems[l].select_icon.up = mItems[l - 1].select_icon;
					mItems[l].select_icon.left = select_btn_back;
					mItems[l].select_action.up = mItems[l - 1].select_icon;
				}
			}
			else
			{
				mItems[l].select_icon.up = mItems[l - 1].select_icon;
				mItems[l].select_icon.down = mItems[l + 1].select_icon;
				mItems[l].select_icon.left = select_btn_back;
				mItems[l].select_action.up = mItems[l - 1].select_icon;
				mItems[l].select_action.down = mItems[l + 1].select_icon;
			}
			selectInfos[2 * l] = mItems[l].select_icon;
			selectInfos[2 * l + 1] = mItems[l].select_action;
		}
		if (count > 0)
		{
			select_btn_getMoreGears.up = mItems[count - 1].select_icon;
			select_btn_back.up = mItems[count - 1].select_icon;
			if (state == State.Gears)
			{
				mItems[count - 1].select_icon.down = select_btn_back;
				mItems[count - 1].select_action.down = select_btn_back;
			}
			else
			{
				mItems[count - 1].select_icon.down = select_btn_getMoreGears;
				mItems[count - 1].select_action.down = select_btn_getMoreGears;
			}
		}
		selectInfos[2 * count] = select_btn_getMoreGears;
		selectInfos[2 * count + 1] = select_btn_back;
		btn_getMoreGears.onPressStarted = (Delegates.Action)Delegate.Combine(btn_getMoreGears.onPressStarted, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
		}));
		btn_getMoreGears.onPressPaused = (Delegates.Action)Delegate.Combine(btn_getMoreGears.onPressPaused, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
		}));
		btn_getMoreGears.onPressConfirmed = (Delegates.Action)Delegate.Combine(btn_getMoreGears.onPressConfirmed, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonConfirm");
		}));
		btn_back.onPressStarted = (Delegates.Action)Delegate.Combine(btn_back.onPressStarted, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
		}));
		btn_back.onPressPaused = (Delegates.Action)Delegate.Combine(btn_back.onPressPaused, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
		}));
		btn_back.onPressConfirmed = (Delegates.Action)Delegate.Combine(btn_back.onPressConfirmed, (Delegates.Action)(() =>
		{
			Jukebox.Inst.PlaySFX("SFX_CS_ButtonConfirm");
		}));
		UpdateMgr.Inst.StartSequence(base.gameObject, GenerateText(mItems), SequenceType.RealTime);
		yield return null;
		yield return null;
		yield return null;
		mSlider.localPosition = new Vector3(0f, 0f, 0f);
		anim.Batch.MarkDirty();
		float slidePos = 0f;
		mScreenHeight = 1f / mScaler.localScale.y * 1214f;
		float slideCurrentSpeed = 0f;
		expandedSlot = -1;
		bool exit = true;
		CoroutineHandle waitBeforeExit = null;
		SelectableButtonInfo first_select_btn = selectInfos[0];
		bool directToMagneticTouch1 = false;
		bool directToMagneticTouch1Action = false;
		SelectableButtonInfo[] arrowSelectInfos = null;
		SelectableButtonInfo arrow_btn_magneticTouch1_icon = null;
		SelectableButtonInfo arrow_btn_magneticTouch1_action = null;
		UIButtonInfo btn_magneticTouch1_action = null;
		StoreItem itm_magneticTouch1 = mItems[0];
		if (Purchase.Inst.CanBuyMagneticTouchLevel1() && state == State.PowerUps)
		{
			directToMagneticTouch1 = true;
			UIButtonInfo btn_magneticTouch1_icon = itm_magneticTouch1.btnIcon;
			btn_magneticTouch1_action = itm_magneticTouch1.btnAction;
			SelectableButtonInfo select_btn_magneticTouch1_icon = itm_magneticTouch1.select_icon;
			arrow_btn_magneticTouch1_icon = btn_magneticTouch1_icon.CreateSelectableInfo();
			arrow_btn_magneticTouch1_action = btn_magneticTouch1_action.CreateSelectableInfo();
			arrow_btn_magneticTouch1_icon.pressOverlayTrack = -1;
			arrow_btn_magneticTouch1_icon.releaseOverlayTrack = -1;
			arrow_btn_magneticTouch1_icon.sizeAdjust = new Vector3(32f, 64f, 0f);
			arrow_btn_magneticTouch1_action.pressOverlayTrack = -1;
			arrow_btn_magneticTouch1_action.releaseOverlayTrack = -1;
			arrow_btn_magneticTouch1_action.sizeAdjust = new Vector3(40f, 80f, 0f);
			arrowSelectInfos = new SelectableButtonInfo[2] { arrow_btn_magneticTouch1_icon, arrow_btn_magneticTouch1_action };
			SelectionUI.Inst[SelectionUI.Index.Arrow].ActivateMenuSelection(arrowSelectInfos, arrow_btn_magneticTouch1_icon);
			first_select_btn = select_btn_magneticTouch1_icon;
			btn_magneticTouch1_action.extraX += 0.5f;
			btn_magneticTouch1_action.extraY += 0.667f;
		}
		SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, first_select_btn);
		SelectionFX selectionFX = SelectionUI.Inst[SelectionUI.Index.Menu];
		selectionFX.onMove = (Delegates.Action<SelectableButtonInfo>)Delegate.Combine(selectionFX.onMove, new Delegates.Action<SelectableButtonInfo>(OnSelectionMove));
		float slideSpeed = 0f;
		mAdjustPositionDown = false;
		if (state == State.Gears && numGearsRequested > 0)
		{
			for (int i2 = 0; i2 < count; i2++)
			{
				StoreItem item = mItems[i2];
				Purchase.ItemData data = item.item;
				if (data.Amount >= numGearsRequested)
				{
					Expand(i2, 9999f);
					yield return null;
					break;
				}
			}
		}
		ChainOfCommand.Callback touchCb = UIButtonInfo.MakeTouchCallback(buttons);
		ChainOfCommand.Callback customTouchCb = (TouchRef touchRef) =>
		{
			Vector2 normalizedPosition = touchRef.NormalizedPosition;
			float slidePrevY = normalizedPosition.y;
			float pressedY = normalizedPosition.y;
			float num = mScreenHeight - normalizedPosition.y / mScaler.localScale.y * 1214f;
			if (num >= 162f && num <= mScreenHeight - 134f)
			{
				touchRef.onMove += (TouchRef touchRef2) =>
				{
					Vector2 normalizedPosition2 = touchRef2.NormalizedPosition;
					float num2 = normalizedPosition2.y - slidePrevY;
					slidePrevY = normalizedPosition2.y;
					slideSpeed = num2 * anim.Batch.canvasHeight / RealTime.DeltaTime;
					mAdjustPositionDown = false;
				};
				touchRef.onRelease += (TouchRef touchRef2) =>
				{
					Vector2 normalizedPosition2 = touchRef2.NormalizedPosition;
					float num2 = MathUtil.Abs(normalizedPosition2.y - pressedY);
					if (num2 < 0.01f)
					{
						float num3 = mScreenHeight - normalizedPosition2.y / mScaler.localScale.y * 1214f;
						float num4 = num3 + mSlider.localPosition.y - 162f;
						int num5 = (int)(num4 / 125f);
						if (expandedSlot != -1 && num5 > expandedSlot)
						{
							num5--;
						}
						if (num5 > count - 1)
						{
							num5 = count - 1;
						}
						if (waitBeforeExit == null)
						{
							Expand(num5, num3);
						}
					}
				};
				return false;
			}
			return true;
		};
		InputMgr.Inst.onTouchBegin.Subscribe(touchCb, 20040, string.Empty);
		InputMgr.Inst.onTouchBegin.Subscribe(customTouchCb, 20038, string.Empty);
		while (!mHideRequested)
		{
			while (waitForStoreItem)
			{
				yield return null;
			}
			if (mDisplayedGear != Purchase.Inst.gearCount)
			{
				mDisplayedGear = CountUp(Purchase.Inst.gearCount, mDisplayedGear);
				animB["txt_gearNum"].KeyTextField.DrawLocalizedText(mDisplayedGear.ToString());
			}
			if (directToMagneticTouch1)
			{
				if (itm_magneticTouch1.GetItemLevel() == 0)
				{
					bool expanded = itm_magneticTouch1.expanded;
					if (directToMagneticTouch1Action != expanded)
					{
						directToMagneticTouch1Action = expanded;
						SelectionUI.Inst[SelectionUI.Index.Arrow].ActivateMenuSelection(arrowSelectInfos, (!directToMagneticTouch1Action) ? arrow_btn_magneticTouch1_icon : arrow_btn_magneticTouch1_action);
					}
				}
				else
				{
					SelectionUI.Inst[SelectionUI.Index.Arrow].DeactivateMenuSelection();
					directToMagneticTouch1 = false;
					btn_magneticTouch1_action.extraX -= 0.5f;
					btn_magneticTouch1_action.extraY -= 0.667f;
				}
			}
			slideSpeed = 0f;
			yield return null;
			if (ButtonMgr.Inst.cancelButton.IsJustPressed)
			{
				yield return UpdateMgr.Inst.StartSequence(null, btn_back.DoFakePress(), SequenceType.RealTime, true);
				btn_back.clicked = true;
			}
			if (btn_back.clicked)
			{
				btn_back.clicked = false;
				FlurryHelper.Inst.drivenFromNotEnoughGears = string.Empty;
				FlurryHelper.Inst.storeSubMenu = "Store";
				break;
			}
			if (btn_getMoreGears.clicked)
			{
				switch (state)
				{
				case State.PowerUps:
					StoreItem.SetSpecificReferral("getGearsReferral", "prizesPowerups_getGears");
					break;
				case State.Costumes:
					StoreItem.SetSpecificReferral("getGearsReferral", "prizesCostumes_getGears");
					break;
				case State.Colors:
					StoreItem.SetSpecificReferral("getGearsReferral", "prizesColors_getGears");
					break;
				}
				FlurryHelper.Inst.flurryLogEvent("Prizes_GetMoreGears", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.DrivenFrom(), FlurryHelper.Inst.StoreSubMenu(), FlurryHelper.Inst.ConsumablesPurchased(), FlurryHelper.Inst.TotalPowerUps(), FlurryHelper.Inst.CostumesPurchased(), FlurryHelper.Inst.ColorsPurchased(), FlurryHelper.Inst.GearPacksPurchased()));
			}
			if (btn_getMoreGears.clicked || wantsBuyMoreGears != 0)
			{
				exit = false;
				mPrevState.Push(state);
				for (int i3 = 0; i3 < count; i3++)
				{
					mItems[i3].Deactivate();
				}
				waitBeforeExit = UpdateMgr.Inst.StartSequence(base.gameObject, DoStore(State.Gears, animB, wantsBuyMoreGears), SequenceType.RealTime);
				wantsBuyMoreGears = 0;
				yield return null;
				yield return null;
				yield return null;
				anim.EnableRendering(false);
				btn_getMoreGears.clicked = false;
				break;
			}
			float currentSlidePosMax = CalculateSliderPosMax();
			if (currentSlidePosMax <= 0f)
			{
				if (mStoreSlider.sprite.visible)
				{
					mStoreSlider.sprite.Hide(true);
				}
			}
			else if (!mStoreSlider.sprite.visible)
			{
				mStoreSlider.sprite.Hide(false);
			}
			if (mAdjustPositionDown)
			{
				if (slidePos > mAdjustPositionTarget)
				{
					slideSpeed = -925.9259f;
				}
				else
				{
					mAdjustPositionDown = false;
					slideCurrentSpeed = 0f;
					slideSpeed = 0f;
				}
			}
			else if (mAdjustPositionUp)
			{
				if (slidePos < mAdjustPositionTarget)
				{
					slideSpeed = 925.9259f;
				}
				else
				{
					mAdjustPositionUp = false;
					slideCurrentSpeed = 0f;
					slideSpeed = 0f;
				}
			}
			slideCurrentSpeed = Ease.Towards(slideCurrentSpeed, slideSpeed * 2f, 0.9f, RealTime.DeltaTime);
			if (slideCurrentSpeed < 0f && slidePos < 125f)
			{
				slideCurrentSpeed *= 0.98f;
			}
			if (slideCurrentSpeed > 0f && slidePos > currentSlidePosMax - 125f)
			{
				slideCurrentSpeed *= 0.98f;
			}
			slidePos += slideCurrentSpeed * RealTime.DeltaTime;
			if (!mAdjustPositionUp && !mAdjustPositionDown)
			{
				if (slidePos < 0f)
				{
					slidePos = 0f;
				}
				if (slidePos > currentSlidePosMax)
				{
					slidePos = currentSlidePosMax;
				}
			}
			if (currentSlidePosMax > 0.01f)
			{
				float visPos = (mScreenHeight - 162f - 134f - 132f + 10f) * slidePos / currentSlidePosMax;
				mStoreSlider.Root.localPosition = new Vector3(0f, 0f - visPos, 0f);
				float speedRatio = MathUtil.Clamp01(MathUtil.Abs(slideCurrentSpeed) / 400f);
				mStoreSlider.sprite.modColor = new Color(1f, 1f, 1f, speedRatio);
			}
			if (MathUtil.Abs(mSlider.localPosition.y - slidePos) > 0.001f || MathUtil.Abs(slideCurrentSpeed) > 0.0001f)
			{
				mSlider.localPosition = new Vector3(0f, slidePos, 0f);
				anim.Batch.MarkDirty();
			}
		}
		InputMgr.Inst.onTouchBegin.Unsubscribe(customTouchCb);
		InputMgr.Inst.onTouchBegin.Unsubscribe(touchCb);
		SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
		SelectionFX selectionFX2 = SelectionUI.Inst[SelectionUI.Index.Menu];
		selectionFX2.onMove = (Delegates.Action<SelectableButtonInfo>)Delegate.Remove(selectionFX2.onMove, new Delegates.Action<SelectableButtonInfo>(OnSelectionMove));
		if (state == State.Gears)
		{
			StoreItem.ClearSpecificReferral();
		}
		while (mIsGeneratingText)
		{
			yield return null;
		}
		if (anim.IsRenderingEnabled())
		{
			for (int i4 = 0; i4 < count; i4++)
			{
				mItems[i4].Deactivate();
			}
		}
		if (exit)
		{
			if (mPrevState.Count > 0)
			{
				if (state == State.Gears)
				{
					AnimLayer layer = animB["btn_getMoreGears"];
					layer.EnableRendering(true);
					animB.Batch.MarkDirty();
				}
				State prev = mPrevState.Pop();
				if (prev != State.Category)
				{
					waitBeforeExit = UpdateMgr.Inst.StartSequence(base.gameObject, DoStore(prev, animB), SequenceType.RealTime);
				}
			}
			else
			{
				Debug.LogError("cannot find the previous state");
			}
		}
		yield return null;
		yield return null;
		yield return null;
		anim.EnableRendering(false);
		anim.Dispose();
		yield return waitBeforeExit;
	}

	private int CountUp(int target, int current)
	{
		float curr = current;
		float num = target;
		float num2 = Ease.Towards(curr, num, 0.99f, RealTime.DeltaTime);
		if (target > current)
		{
			num2 += 10f;
			if (num2 > num)
			{
				num2 = num;
			}
		}
		else
		{
			num2 -= 10f;
			if (num2 < num)
			{
				num2 = num;
			}
		}
		return (int)num2;
	}

	public void Expand(int slot, float pixelPosY)
	{
		if (waitForStoreItem)
		{
			return;
		}
		if (slot != expandedSlot)
		{
			if (expandedSlot != -1)
			{
				mItems[expandedSlot].Expand(false);
			}
			mItems[slot].Expand(true);
			if (pixelPosY >= mScreenHeight - 250f - 134f + 18f && !mAdjustPositionDown)
			{
				mAdjustPositionUp = true;
				mAdjustPositionTarget = 162f + 125f * (float)(slot + 1) - (mScreenHeight - 134f - 250f) - 18f;
				float num = CalculateSliderPosMax(true);
				if (mAdjustPositionTarget > num)
				{
					mAdjustPositionTarget = num;
				}
			}
			if (pixelPosY <= 287f && !mAdjustPositionUp)
			{
				mAdjustPositionDown = true;
				mAdjustPositionTarget = (float)MathUtil.Max(0, slot - 1) * 125f;
			}
			expandedSlot = slot;
		}
		else
		{
			mItems[slot].Expand(false);
			expandedSlot = -1;
			float num2 = CalculateSliderPosMax();
			if (mSlider.localPosition.y > num2)
			{
				mAdjustPositionDown = true;
				mAdjustPositionUp = false;
				mAdjustPositionTarget = num2;
			}
		}
	}

	private float CalculateSliderPosMax(bool forceAddExpansion = false)
	{
		float num = mScaler.localScale.y * ((float)Screen.height / 1214f);
		float num2 = (125f * (float)mItems.Length * num - ((float)Screen.height - 276f * num)) / num;
		if (expandedSlot != -1 || forceAddExpansion)
		{
			num2 += 125f;
		}
		if ((double)num2 < 0.001)
		{
			num2 = 0f;
		}
		return num2;
	}
}
