using System;
using System.Collections;
using UnityEngine;

public class Opening : MonoBehaviour
{
	[Serializable]
	public class Scene
	{
		[Serializable]
		public class SceneSFX
		{
			public float time;

			public string sfxId;

			public bool played;
		}

		public GameObject[] gameObjects;

		public float duration = 3.75f;

		public bool doIris;

		public string text = string.Empty;

		public SceneSFX[] sfxPlayList;
	}

	private const int kTrackAppear = 0;

	private const int kTrackPulse = 1;

	private const int kTrackLoop = 2;

	private const int kTrackTap = 3;

	private const int kTrackRelease = 4;

	private const int kTrackVanish = 5;

	public string goToLevelAtEnd = "csky_title";

	public bool isOpening = true;

	public Scene[] scenes;

	public Iris irisPrefab;

	public Anim loadingPrefab;

	public TextField[] textFields;

	public TextField loading;

	public Anim skipPrefab;

	private bool mDoneLoading;

	private bool mDoneWaiting;

	private bool mStop;

	private IEnumerator CheckLoading(AsyncOperation op)
	{
		while (op != null && !op.isDone)
		{
			yield return null;
		}
		loading.DrawLocalizedText(Text.Inst["PRESS_TO_CONTINUE"]);
	}

	private IEnumerator DoLoading()
	{
		for (float time = 0f; time < 0.6f; time += Time.deltaTime)
		{
			yield return null;
		}
		AsyncOperation op = GameScope.LoadLevelAdditiveAsync("Prefabs");
		yield return null;
		for (float time = 0f; time < 0.5f; time += Time.deltaTime)
		{
			yield return null;
		}
		if (Options.Inst != null && !Options.Inst.showedOpeningAlready)
		{
			Options.Inst.showedOpeningAlready = true;
			yield return WaitTimer.Wait(6.5f);
			if (Options.Inst != null)
			{
				Options.Inst.Save();
			}
		}
		loading.DrawLocalizedText(string.Empty);
		if (!mStop)
		{
			Anim anim = UnityEngine.Object.Instantiate(skipPrefab) as Anim;
			anim.speed = 0f;
			anim.EnableRendering(false);
			anim["btn_skip"].KeyTextField.SetMaxWidth(120f);
			UIButtonInfo btn_skip = new UIButtonInfo(anim["btn_skip"], 3, 4, 0.5f, 0.5f, 0.1f, 0.1f);
			UIButtonInfo[] buttons = new UIButtonInfo[1] { btn_skip };
			btn_skip.onPressStarted = (Delegates.Action)Delegate.Combine(btn_skip.onPressStarted, (Delegates.Action)(() =>
			{
				Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
			}));
			btn_skip.onPressPaused = (Delegates.Action)Delegate.Combine(btn_skip.onPressPaused, (Delegates.Action)(() =>
			{
				Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
			}));
			btn_skip.onPressConfirmed = (Delegates.Action)Delegate.Combine(btn_skip.onPressConfirmed, (Delegates.Action)(() =>
			{
				Jukebox.Inst.PlaySFX("SFX_CS_ButtonBack");
			}));
			anim.PlayTrack(0, 1f, LoopType.Clamp);
			yield return null;
			anim.EnableRendering(true);
			while (!anim.AtEnd)
			{
				yield return null;
			}
			anim.PlayTrack(2, 1f, LoopType.Loop);
			yield return null;
			ChainOfCommand.Callback touchCb = UIButtonInfo.MakeTouchCallback(buttons);
			InputMgr.Inst.onTouchBegin.Subscribe(touchCb, 19985, string.Empty);
			bool introSkipped = false;
			while (!mStop)
			{
				if (ButtonMgr.Inst.skipButton.IsJustPressed)
				{
					btn_skip.clicked = true;
					yield return UpdateMgr.Inst.StartSequence(base.gameObject, btn_skip.DoFakePress(), SequenceType.RealTime);
				}
				if (btn_skip.clicked)
				{
					btn_skip.clicked = false;
					introSkipped = true;
					FlurryHelper.Inst.flurryLogEvent("FunnelBootToPlay_IntroSkippedOrNot", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.FirstTime(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.LifetimeGears(), FlurryHelper.Inst.RecordHeight(), FlurryHelper.Inst.AverageHeight(), FlurryHelper.Inst.DaysSinceFirstPlay(), FlurryHelper.Inst.DaysSinceLastPlay(), FlurryHelper.Inst.CustomParam("IntroSkipped", "True")));
					break;
				}
				yield return null;
			}
			if (!introSkipped)
			{
				FlurryHelper.Inst.flurryLogEvent("FunnelBootToPlay_IntroSkippedOrNot", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.FirstTime(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.LifetimeGears(), FlurryHelper.Inst.RecordHeight(), FlurryHelper.Inst.AverageHeight(), FlurryHelper.Inst.DaysSinceFirstPlay(), FlurryHelper.Inst.DaysSinceLastPlay(), FlurryHelper.Inst.CustomParam("IntroSkipped", "True")));
			}
			anim.PlayTrack(5, 1f, LoopType.Clamp);
			while (!anim.AtEnd)
			{
				yield return null;
			}
			anim.EnableRendering(false);
		}
		mDoneLoading = true;
		yield return WaitTimer.Wait(2f);
		while (!op.isDone)
		{
			yield return null;
		}
		mDoneWaiting = true;
	}

	private IEnumerator Start()
	{
		RateMe.Initialize();
		mStop = false;
		mDoneLoading = false;
		mDoneWaiting = false;
		if (isOpening)
		{
			UpdateMgr.Inst.StartSequence(null, DoLoading(), SequenceType.RealTime);
			GamePrefs.Load();
		}
		Screen.sleepTimeout = -1;
		Iris irisIn = UnityEngine.Object.Instantiate(irisPrefab) as Iris;
		irisIn.type = IrisType.TransitionIn;
		irisIn.waitBeforeFrames = 3f;
		irisIn.wait = true;
		ShowOnlyScene(scenes[0]);
		Time.timeScale = 0f;
		while (!Text.Inst.isReady)
		{
			yield return null;
		}
		yield return null;
		TextField[] array = textFields;
		foreach (TextField textField in array)
		{
			textField.DrawLocalizedText(string.Empty);
		}
		if (FlurryHelper.Inst.savedData.dateFirstPlayed == 0.0)
		{
			FlurryHelper.Inst.savedData.dateFirstPlayed = DateTime.Now.ToOADate();
		}
		if (FlurryHelper.Inst.savedData.dateLastPlayed == 0.0)
		{
			FlurryHelper.Inst.savedData.dateLastPlayed = DateTime.Now.ToOADate();
		}
		FlurryHelper.Inst.flurryLogEvent("FunnelBootToPlay_Intro", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.FirstTime(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.LifetimeGears(), FlurryHelper.Inst.RecordHeight(), FlurryHelper.Inst.AverageHeight(), FlurryHelper.Inst.DaysSinceFirstPlay(), FlurryHelper.Inst.DaysSinceLastPlay(), FlurryHelper.Inst.PossibleDataLoss()), true);
		Time.timeScale = 1f;
		irisIn.wait = false;
		Jukebox.Inst.PlayMusic("BGM_CS_Puzzle1");
		if (!isOpening)
		{
			Achievement.Inst.PausePop(false);
		}
		int index = 0;
		bool end = false;
		Scene[] array2 = scenes;
		foreach (Scene scene in array2)
		{
			ShowScene(scene);
			TextField[] array3 = textFields;
			foreach (TextField textField2 in array3)
			{
				textField2.DrawLocalizedText(string.Empty);
			}
			float time = 0f;
			while (time < 0.5f && !end)
			{
				yield return null;
				time += Time.deltaTime;
				if (mDoneLoading)
				{
					end = true;
				}
			}
			ShowOnlyScene(scene);
			TextField[] array4 = textFields;
			foreach (TextField textField3 in array4)
			{
				textField3.DrawLocalizedText(Text.Inst[scene.text]);
			}
			if (!isOpening && index == 2)
			{
				Achievement.Inst.Unlock("TheGreatEscape");
			}
			index++;
			time = 0f;
			while (time < scene.duration - 0.5f && !end)
			{
				yield return null;
				time += Time.deltaTime;
				for (int m = 0; m < scene.sfxPlayList.Length; m++)
				{
					if (!scene.sfxPlayList[m].played && scene.sfxPlayList[m].time < time)
					{
						Jukebox.Inst.PlaySFX(scene.sfxPlayList[m].sfxId);
						scene.sfxPlayList[m].played = true;
					}
				}
				if (mDoneLoading)
				{
					end = true;
				}
			}
			if (end)
			{
				break;
			}
		}
		if (!isOpening)
		{
			Achievement.Inst.PausePop(true);
		}
		mStop = true;
		Jukebox.Inst.PlayNoMusic(0.5f);
		Iris irisOut = UnityEngine.Object.Instantiate(irisPrefab) as Iris;
		irisOut.type = IrisType.TransitionOut;
		irisOut.waitAfterFrames = 4f;
		irisOut.destroyOnComplete = false;
		while (!irisOut.done)
		{
			yield return null;
		}
		Anim loadingAnim = UnityEngine.Object.Instantiate(loadingPrefab) as Anim;
		LoadingUI.Inst.InitializeAnim(loadingAnim, true);
		loadingAnim.PlayTrack(0, 1f, LoopType.Clamp);
		FlurryHelper.Inst.flurryLogEvent("FunnelBootToPlay_Loading", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.FirstTime(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.LifetimeGears(), FlurryHelper.Inst.RecordHeight(), FlurryHelper.Inst.AverageHeight(), FlurryHelper.Inst.DaysSinceFirstPlay(), FlurryHelper.Inst.DaysSinceLastPlay()), true);
		while (!loadingAnim.AtEnd)
		{
			yield return null;
		}
		loadingAnim.PlayTrack(1, 1f, LoopType.Clamp);
		while (!loadingAnim.AtEnd)
		{
			yield return null;
		}
		if (isOpening)
		{
			while (!mDoneLoading)
			{
				yield return null;
			}
		}
		loadingAnim.PlayTrack(1, 1f, LoopType.Loop);
		if (isOpening)
		{
			while (!mDoneWaiting)
			{
				yield return null;
			}
			loadingAnim.speed = 0f;
			loadingAnim.time = loadingAnim.length;
			yield return null;
		}
		if (goToLevelAtEnd != null && goToLevelAtEnd.Length != 0)
		{
			if (!isOpening && ResumeData.Inst != null)
			{
				ResumeData.Inst.resume = false;
			}
			Flurry.Inst.endTimedEvent("FunnelBootToPlay_Intro");
			GameScope.LoadLevel(goToLevelAtEnd);
		}
	}

	private void ShowOnlyScene(Scene scene)
	{
		Scene[] array = scenes;
		foreach (Scene scene2 in array)
		{
			GameObject[] gameObjects = scene2.gameObjects;
			foreach (GameObject go in gameObjects)
			{
				SceneHelper.EnableRenderersRecursively(go, false);
			}
		}
		ShowScene(scene);
	}

	private void ShowScene(Scene scene)
	{
		GameObject[] gameObjects = scene.gameObjects;
		foreach (GameObject go in gameObjects)
		{
			SceneHelper.EnableRenderersRecursively(go, true);
		}
	}

	private void IrisOutThenIn(float duration)
	{
		Iris iris = UnityEngine.Object.Instantiate(irisPrefab) as Iris;
		iris.type = IrisType.TransitionIn;
		iris.duration = duration - 0.25f;
		iris.waitBefore = 0.25f;
	}

	private bool IsTypeInHierarchy<T>(GameObject go) where T : Component
	{
		if (go.GetComponentsInChildren<T>().Length != 0 || SceneHelper.SearchUpwardsFor<T>(go.transform) != null)
		{
			return true;
		}
		return false;
	}
}
