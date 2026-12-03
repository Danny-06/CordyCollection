using System;
using System.Collections;
using UnityEngine;

public class Bootstrap : MonoBehaviour
{
	public bool doGraphicsAlert;

	public bool doNewStuff;

	public IntroMovie introMoviePrefab;

	public LevelDatabase levelDatabase;

	public GameObject loadingUiPrefab;

	public GameObject[] preloads;

	public Anim newStuffPrefab;

	public TextField loadingText;

	private IEnumerator Start()
	{
		float startTime = Time.realtimeSinceStartup;
		Time.timeScale = 1f;
		doGraphicsAlert &= Application.isEditor;
		doNewStuff &= Application.isEditor;
		WWWConfig config = SceneHelper.Find<WWWConfig>();
		Anim anim = SceneHelper.Find<Anim>();
		while (!config.IsComplete)
		{
			yield return null;
		}
		for (float diff = Time.realtimeSinceStartup - startTime; diff < 2f; diff = Time.realtimeSinceStartup - startTime)
		{
			yield return null;
		}
		loadingText.DrawText(string.Empty);
		if ((bool)WWWConfig.Inst && WWWConfig.Inst.data != null)
		{
			Hashtable data = WWWConfig.Inst.data;
			float marketVersion = (float)(double)data["MarketNewVersion"];
			string marketURL = (string)data["MarketUrl"];
			string marketTitle = (string)data["MarketTitle"];
			string marketMessage = (string)data["MarketMessage"];
			float curGameVersion = ScopedPrefs.GetFloat("NewGameVersion", 0f);
			if (marketURL != null && marketURL != string.Empty && marketVersion > curGameVersion)
			{
				bool downloadNewVersion = false;
				yield return Dialog.Confirm(marketTitle, marketMessage, Text.Inst["yes"], Text.Inst["no"], (bool aresult) =>
				{
					downloadNewVersion = aresult;
				});
				if (downloadNewVersion)
				{
					PortCompat.OpenURL(marketURL);
				}
				ScopedPrefs.SetFloat("NewGameVersion", marketVersion);
			}
			int newsVersion = ((!JavaHelper.IsTablet) ? ((int)(double)data["NewsVersion_Phone"]) : ((int)(double)data["NewsVersion_Tablet"]));
			string newsHeader = ((!JavaHelper.IsTablet) ? ((string)data["NewsTitle_Phone"]) : ((string)data["NewsTitle_Tablet"]));
			string newsMessage = ((!JavaHelper.IsTablet) ? ((string)data["NewsMessage_Phone"]) : ((string)data["NewsMessage_Tablet"]));
			if (SaveManager.Inst.data.readNewsVersion < newsVersion && newsHeader != null && newsMessage != null)
			{
				yield return Dialog.Alert(newsHeader, newsMessage, Text.Inst["ok"]);
				SaveManager.Inst.data.readNewsVersion = newsVersion;
			}
		}
		if (PortCompat.HasAndroidBridge && JavaHelper.TotalMemory < 44040192)
		{
			yield return Dialog.Alert(Text.Inst["atLowMemory"], Text.Inst["amLowMemory"], Text.Inst["continue"]);
		}
		if (doGraphicsAlert || SettingsMgr.Inst.isRecommendingLite)
		{
			yield return Dialog.Alert(Text.Inst["atGraphics"], Text.Inst["amGraphics"], Text.Inst["continue"]);
		}
		yield return new WaitForSeconds(0.1f);
		if (doNewStuff || (!PortCompat.GameUnlocked && !HasPurchasedAnyLevels()))   // port: the full game, no "BUY" panel
		{
			Anim ui = UnityEngine.Object.Instantiate(newStuffPrefab) as Anim;
			UIButtonInfo btn_continue = new UIButtonInfo(ui["btn_activeHD"], 0.25f, 0.4f);
			UIButtonInfo[] buttons = new UIButtonInfo[1] { btn_continue };
			SelectableButtonInfo select_btn_continue = btn_continue.CreateSelectableInfoFromUIInfo();
			SelectableButtonInfo[] selectInfos = new SelectableButtonInfo[1] { select_btn_continue };
			SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_continue);
			bool touchedAnywhere = false;
			ChainOfCommand.Callback touchCb = (TouchRef touchRef) =>
			{
				touchedAnywhere = true;
				UIButtonInfo.OnTouched(buttons, touchRef);
				return false;
			};
			InputMgr.Inst.onTouchBegin.Subscribe(touchCb, 20000);
			Dialog.Inst.transitionIn.Play();
			while (!btn_continue.clicked && !touchedAnywhere)
			{
				if (GameInput.GetKeyDown(KeyCode.Return) || GameInput.GetKeyDown((KeyCode)10) || GameInput.GetKeyDown(KeyCode.JoystickButton0) || GameInput.GetKeyDown(KeyCode.Alpha1) || GameInput.GetKeyDown(GameScope.BackKey) || GameInput.GetKeyDown(KeyCode.JoystickButton3) || GameInput.GetKeyDown(KeyCode.Alpha2))
				{
					btn_continue.clicked = true;
				}
				yield return null;
			}
			ui["btn_activeHD"].KeySprite.modColor = Dialog.kTintPress;
			InputMgr.Inst.onTouchBegin.Unsubscribe(touchCb);
			SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
			ui.speed = -1f;
			Dialog.Inst.transitionOut.Play();
			yield return null;
			while (!ui.AtStart)
			{
				yield return null;
			}
			UnityEngine.Object.Destroy(ui.gameObject);
		}
		IntroMovie intro = null;
		string introKey = "SeenIntro";
		if (Application.isEditor || !ScopedPrefs.HasKey(introKey))
		{
			UnityEngine.Object.Destroy(anim.gameObject);
			intro = UnityEngine.Object.Instantiate(introMoviePrefab) as IntroMovie;
		}
		else
		{
			loadingText.DrawText("Loading...");
		}
		IEnumerator processInvMgr = InventoryMgr.Inst.Load();
		while (processInvMgr.MoveNext())
		{
			yield return null;
		}
		IEnumerator processListingMgr = ListingMgr.Inst.Load();
		if (processListingMgr != null)
		{
			while (processListingMgr.MoveNext())
			{
				yield return null;
			}
		}
		IEnumerator processEquipMgr = EquipMgr.Inst.Load();
		while (processEquipMgr.MoveNext())
		{
			yield return null;
		}
		for (int i = 0; i < preloads.Length; i++)
		{
			GameObject go = SceneHelper.Duplicate(preloads[i]);
			UnityEngine.Object.Destroy(go);
			yield return null;
		}
		loadingText.DrawText(string.Empty);
		if (intro != null)
		{
			while (!intro.IsDone)
			{
				yield return null;
			}
			ScopedPrefs.SetInt(introKey, 1);
		}
		else
		{
			UnityEngine.Object.Destroy(anim.gameObject);
		}
		if (loadingUiPrefab != null)
		{
			LoadingUI loadingUI = (UnityEngine.Object.Instantiate(loadingUiPrefab) as GameObject).GetComponent<LoadingUI>();
			while (!loadingUI.IsDone)
			{
				yield return null;
			}
		}
		GC.Collect();
		IEnumerator load = MetagameHelper.LoadLevel("Title");
		while (load.MoveNext())
		{
			yield return null;
		}
	}

	private bool IsHubFullyUnlocked(HubData data)
	{
		SaveManager inst = SaveManager.Inst;
		for (int i = 0; i < data.innerLevels.Length; i++)
		{
			if (!inst.GetLevelRecord(data.innerLevels[i]).IsUnlocked())
			{
				return false;
			}
		}
		return true;
	}

	private bool HasPurchasedAnyLevels()
	{
		LevelData[] data = LevelDatabase.Inst.data;
		SaveManager inst = SaveManager.Inst;
		for (int i = 0; i < data.Length; i++)
		{
			if (data[i].isPremium && inst.GetLevelRecord(data[i].levelName).IsUnlocked())
			{
				return true;
			}
		}
		return false;
	}
}
