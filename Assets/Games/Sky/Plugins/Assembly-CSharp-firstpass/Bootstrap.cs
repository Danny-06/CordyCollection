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
		loadingText.DrawLocalizedText(string.Empty);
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
					ScopedPrefs.SetFloat("NewGameVersion", marketVersion);
					PortCompat.OpenURL(marketURL);
				}
			}
			int newsVersion = ((!DeviceInfo.IsTablet) ? ((int)(double)data["NewsVersion_Phone"]) : ((int)(double)data["NewsVersion_Tablet"]));
			string newsHeader = ((!DeviceInfo.IsTablet) ? ((string)data["NewsTitle_Phone"]) : ((string)data["NewsTitle_Tablet"]));
			string newsMessage = ((!DeviceInfo.IsTablet) ? ((string)data["NewsMessage_Phone"]) : ((string)data["NewsMessage_Tablet"]));
			float readNewsVersion = GamePrefs.Get("readNewsVersion", 0f);
			if (readNewsVersion < (float)newsVersion && newsHeader != null && newsMessage != null)
			{
				yield return Dialog.Alert(newsHeader, newsMessage, Text.Inst["ok"]);
				GamePrefs.Set("readNewsVersion", readNewsVersion);
			}
		}
		if (PortCompat.HasAndroidBridge && DeviceInfo.TotalMemory < 44040192)
		{
			yield return Dialog.Alert(Text.Inst["atLowMemory"], Text.Inst["amLowMemory"], Text.Inst["continue"]);
		}
		yield return new WaitForSeconds(0.1f);
		if (doNewStuff && newStuffPrefab != null)
		{
			Anim ui = UnityEngine.Object.Instantiate(newStuffPrefab) as Anim;
			TouchRef touch = null;
			ChainOfCommand.Callback touchCb = (TouchRef touchRef) =>
			{
				touch = touchRef;
				return false;
			};
			InputMgr.Inst.onTouchBegin.Subscribe(touchCb, 20000, string.Empty);
			while (touch == null && !ButtonMgr.Inst.confirmButton.IsJustPressed)
			{
				yield return null;
			}
			ui["btn_activeHD"].KeySprite.modColor = Dialog.kTintPress;
			InputMgr.Inst.onTouchBegin.Unsubscribe(touchCb);
			ui.speed = -1f;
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
			loadingText.DrawLocalizedText(Text.Inst["LOADING"]);
		}
		for (int i = 0; i < preloads.Length; i++)
		{
			GameObject go = SceneHelper.Duplicate(preloads[i]);
			UnityEngine.Object.Destroy(go);
			yield return null;
		}
		loadingText.DrawLocalizedText(string.Empty);
		if (intro != null)
		{
			ScopedPrefs.SetInt(introKey, 1);
		}
		else
		{
			UnityEngine.Object.Destroy(anim.gameObject);
		}
		GC.Collect();
		MetagameHelper.LoadLevel("csky_000_500meters_b");
	}
}
