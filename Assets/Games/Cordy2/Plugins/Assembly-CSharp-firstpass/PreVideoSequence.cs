using System;
using System.Collections;
using UnityEngine;

public class PreVideoSequence : ReloadableMonoBehaviour
{
	private const int kTrackAppear = 0;

	private const int kTrackLoop = 1;

	private const int kTrackPress = 2;

	private const int kTrackRelease = 3;

	private const int kTrackVanish = 4;

	public static PreVideoSequence Inst;

	[NonSerialized]
	public bool videoRunning;

	public static string loadSceneNameOverride;

	public string loadSceneName = "DemoVideoTest";

	public Anim anim;

	public Camera bgCamera;

	public Camera modalCamera;

	public Sprite videoCoverPanel;

	private bool hideVideoHackOn;

	private int hideVideoHackOldMask;

	public void OnVideoLoaded(Dispatcher sender)
	{
		videoRunning = true;
		UpdateMgr.Inst.StartSequence(null, DoFadeVideoCoverPanel(), SequenceType.RealTime, true);
	}

	private void Start()
	{
		if ((bool)Jukebox.Inst)
		{
			Jukebox.Inst.MuteSFXOnly();
			Jukebox.Inst.PlayMusic("Music_Light");
		}
		if ((bool)anim)
		{
			anim.gameObject.SetActive(true);
			UpdateMgr.Inst.StartSequence(null, DoCheckButtons(), SequenceType.RealTime, true);
		}
		LoadLevel();
	}

	private void Awake()
	{
		if (Inst == null)
		{
			Inst = this;
		}
	}

	private void OnDestroy()
	{
		if (Inst == this)
		{
			Inst = null;
		}
		if ((bool)Jukebox.Inst)
		{
			Jukebox.Inst.MuteSFXOnly(false);
		}
	}

	private IEnumerator DoFadeVideoCoverPanel()
	{
		for (float t = 0f; t < 0.5f; t += RealTime.DeltaTime)
		{
			Color c = videoCoverPanel.modColor;
			c.a = 1f - t * 2f;
			videoCoverPanel.modColor = c;
			videoCoverPanel.dirty = true;
			yield return null;
		}
		videoCoverPanel.visible = false;
		videoCoverPanel.dirty = true;
	}

	public void SetCamFlagsOnSwitch()
	{
		Camera main = Camera.main;
		if ((bool)main && !hideVideoHackOn)
		{
			int num = -8193;
			if ((main.cullingMask & 1) != 0 && (main.cullingMask & 0x800) == 0)
			{
				num &= -2049;
			}
			if (main.cullingMask != num)
			{
				main.cullingMask = num;
			}
		}
	}

	private void Update()
	{
		Camera main = Camera.main;
		if (!main)
		{
			return;
		}
		if (!hideVideoHackOn)
		{
			if (hideVideoHackOldMask == main.cullingMask)
			{
				HideVideoHack(false);
			}
			int num = -8193;
			if ((main.cullingMask & 1) != 0 && (main.cullingMask & 0x800) == 0)
			{
				num &= -2049;
			}
			if (main.cullingMask != num)
			{
				main.cullingMask = num;
			}
		}
		if ((bool)videoCoverPanel)
		{
			bool visible = videoCoverPanel.visible;
			videoCoverPanel.visible = true;
			Vector3 topLeft = videoCoverPanel.TopLeft;
			topLeft.x /= 1214f;
			topLeft.y /= 768f;
			topLeft.y += 0.0035f;
			Vector3 bottomRight = videoCoverPanel.BottomRight;
			bottomRight.x /= 1214f;
			bottomRight.y /= 768f;
			videoCoverPanel.visible = visible;
			Rect rect = main.rect;
			if (MathUtil.Dist(rect.xMin, topLeft.x) > 0.001f || MathUtil.Dist(rect.yMin, 0f - topLeft.y) > 0.001f || MathUtil.Dist(rect.xMax, bottomRight.x) > 0.001f || MathUtil.Dist(rect.yMax, 0f - bottomRight.y) > 0.001f)
			{
				rect.xMin = topLeft.x;
				rect.yMin = 0f - topLeft.y;
				rect.xMax = bottomRight.x;
				rect.yMax = 0f - bottomRight.y;
				main.rect = rect;
			}
		}
	}

	private void LoadLevel()
	{
		LoadLevelReference loadLevelReference = new GameObject("loadLevel").AddComponent<LoadLevelReference>();
		if (loadSceneNameOverride != null && loadSceneNameOverride.Length != 0)
		{
			loadLevelReference.levelName = loadSceneNameOverride;
			loadSceneNameOverride = null;
		}
		else
		{
			loadLevelReference.levelName = loadSceneName;
		}
		loadLevelReference.delay = 0.42f;
		loadLevelReference.additive = true;
		loadLevelReference.async = true;
		loadLevelReference.onFinishedLoading += OnVideoLoaded;
	}

	private void HideVideoHack(bool hide)
	{
		hideVideoHackOn = hide;
		Camera main = Camera.main;
		if ((bool)main)
		{
			if (hide)
			{
				hideVideoHackOldMask = main.cullingMask;
				main.cullingMask = 0;
				main.clearFlags = CameraClearFlags.Color;
				main.backgroundColor = Color.black;
			}
			else
			{
				main.cullingMask = hideVideoHackOldMask;
				main.clearFlags = CameraClearFlags.Skybox;
			}
		}
	}

	private IEnumerator DoCheckButtons()
	{
		UIButtonInfo btn_getIt = new UIButtonInfo(anim["btn_getIt"], 2, 3, 0.1f, 0.3f, 0.2f, 0.4f);
		UIButtonInfo btn_later = new UIButtonInfo(anim["btn_later"], 2, 3, 1.125f, 1.125f, 0.25f, 0.25f);
		UIButtonInfo btn_getIt2 = new UIButtonInfo(anim["icon_shoppingCart"], 2, 3, 0.1f, 0.3f, 0.2f, 0.4f);
		UIButtonInfo[] buttons = new UIButtonInfo[3] { btn_getIt, btn_later, btn_getIt2 };
		SelectableButtonInfo select_btn_getIt = btn_getIt.CreateSelectableInfo();
		SelectableButtonInfo select_btn_later = btn_later.CreateSelectableInfo();
		SelectableButtonInfo select_btn_getIt2 = btn_getIt2.CreateSelectableInfo();
		select_btn_later.right = select_btn_getIt;
		select_btn_later.down = select_btn_getIt;
		select_btn_getIt.left = select_btn_later;
		select_btn_getIt.up = select_btn_later;
		select_btn_getIt.right = select_btn_getIt2;
		select_btn_getIt2.left = select_btn_getIt;
		select_btn_getIt2.down = select_btn_getIt;
		SelectableButtonInfo[] selectInfos = new SelectableButtonInfo[3] { select_btn_getIt, select_btn_later, select_btn_getIt2 };
		UIButtonInfo[] array = buttons;
		foreach (UIButtonInfo button in array)
		{
			button.onPressStarted = (Delegates.Action)Delegate.Combine(button.onPressStarted, (Delegates.Action)(() =>
			{
				Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
			}));
			button.onPressPaused = (Delegates.Action)Delegate.Combine(button.onPressPaused, (Delegates.Action)(() =>
			{
				Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
			}));
			if (button != btn_getIt && button != btn_getIt2)
			{
				button.onPressConfirmed = (Delegates.Action)Delegate.Combine(button.onPressConfirmed, (Delegates.Action)(() =>
				{
					Jukebox.Inst.PlaySFX("SFX_CS_ButtonConfirm");
				}));
			}
			else
			{
				button.onPressConfirmed = (Delegates.Action)Delegate.Combine(button.onPressConfirmed, (Delegates.Action)(() =>
				{
					Jukebox.Inst.PlaySFX("SFX_CS_ButtonBack");
				}));
			}
		}
		while (anim.time < 0.55f && !videoRunning && !anim.AtEnd)
		{
			yield return null;
		}
		anim.speed = 0f;
		for (float t = 0f; t < 1.45f; t += RealTime.DeltaTime)
		{
			if (videoRunning)
			{
				break;
			}
			if (anim.AtEnd)
			{
				break;
			}
			yield return null;
		}
		yield return null;
		anim.speed = 1f;
		while (!anim.AtEnd)
		{
			yield return null;
		}
		anim.PlayTrack(1, 1f, LoopType.Loop);
		SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_getIt);
		ChainOfCommand.Callback touchCb = UIButtonInfo.MakeTouchCallback(buttons);
		InputMgr.Inst.onTouchBegin.Subscribe(touchCb, 19984, string.Empty);
		while (true)
		{
			yield return null;
			if (ButtonMgr.Inst.cancelButton.IsJustPressed || ButtonMgr.Inst.cancelButton.IsPressedRaw)
			{
				btn_later.clicked = true;
				yield return UpdateMgr.Inst.StartSequence(null, btn_later.DoFakePress(), SequenceType.RealTime, true);
			}
			if (btn_getIt.clicked || btn_getIt2.clicked)
			{
				VignetteFX.disableVignetteHack = true;
				bool is2 = btn_getIt2.clicked;
				btn_getIt.clicked = false;
				btn_getIt2.clicked = false;
				FlurryHelper.Inst.flurryLogEvent("FullGame_UpsellVideo_Yes", FlurryHelper.Inst.FirstTime(), FlurryHelper.Inst.DaysSinceFirstPlay(), FlurryHelper.Inst.DaysSinceLastPlay(), FlurryHelper.Inst.MaxLevelUnlocked(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.TotalStars(), FlurryHelper.Inst.LastLoadedLevelName());
				SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
				anim.PlayTrack(4, 1f, LoopType.Clamp);
				while (!anim.AtEnd)
				{
					yield return null;
				}
				anim.EnableRendering(false, false);
				HideVideoHack(true);
				bool isDone = false;
				bool purchased = Purchase.Inst.IsPreviouslyPurchased();
				Delegates.Action<bool> OnResult = (bool aresult) =>
				{
					isDone = true;
				};
				Purchase.Inst.BuyFullGame(false, OnResult);
				while (!isDone)
				{
					yield return null;
				}
				VignetteFX.disableVignetteHack = false;
				FlurryHelper.Inst.flurryLogEvent((purchased == Purchase.Inst.IsPreviouslyPurchased()) ? "FullGame_UpsellVideo_Cancel" : "FullGame_UpsellVideo_Confirm", FlurryHelper.Inst.FirstTime(), FlurryHelper.Inst.DaysSinceFirstPlay(), FlurryHelper.Inst.DaysSinceLastPlay(), FlurryHelper.Inst.MaxLevelUnlocked(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.TotalStars(), FlurryHelper.Inst.LastLoadedLevelName());
				if (Purchase.Inst.IsPreviouslyPurchased())
				{
					break;
				}
				HideVideoHack(false);
				anim.EnableRendering(true, false);
				anim.PlayTrack(4, -1f, LoopType.Clamp);
				while (!anim.AtStart)
				{
					yield return null;
				}
				anim.PlayTrack(1, 1f, LoopType.Loop);
				SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, (!is2) ? select_btn_getIt : select_btn_getIt2);
			}
			if (btn_later.clicked)
			{
				btn_later.clicked = false;
				FlurryHelper.Inst.flurryLogEvent("Video_LaterPressed", FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.ControlsBefore(), FlurryHelper.Inst.GraphicsBefore(), FlurryHelper.Inst.SoundBefore(), FlurryHelper.Inst.MusicBefore());
				SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
				anim.PlayTrack(4, 1f, LoopType.Clamp);
				while (!anim.AtEnd)
				{
					yield return null;
				}
				HideVideoHack(true);
				anim.EnableRendering(false, false);
				break;
			}
		}
		InputMgr.Inst.onTouchBegin.Unsubscribe(touchCb);
		SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
		MetagameHelper.Inst.ShowMapAtEnd();
		MetagameHelper.Inst.EndLevel();
		if ((bool)CordyCamera.Inst)
		{
			CordyCamera.Inst.PopAttribs(null);
			CordyCamera.Inst.ZoomIn();
		}
		while (MetagameHelper.Inst.Status == MetagameHelper.FlowStatus.AboutToLoadNextLevel)
		{
			yield return null;
		}
		while (MetagameHelper.Inst.Status != MetagameHelper.FlowStatus.AboutToLoadNextLevel)
		{
			yield return null;
		}
		if ((bool)Cordy.Inst)
		{
			Cordy.Inst.Root.gameObject.SetActive(false);
		}
		if ((bool)anim)
		{
			UnityEngine.Object.Destroy(anim.gameObject);
		}
		while (!WorldMapSequence.Inst || !WorldMapSequence.Inst.gameObject.activeInHierarchy)
		{
			yield return null;
		}
		if ((bool)bgCamera)
		{
			UnityEngine.Object.Destroy(bgCamera.gameObject);
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}
}
