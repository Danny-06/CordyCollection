using System.Collections;
using UnityEngine;

public class WWWConfig : Dispatcher
{
	public enum Status
	{
		Pending = 0,
		Success = 1,
		Failure = 2
	}

	public const string kMarketKey = "MarketUrl";

	public const string kFaceBookKey = "FaceBook";

	public const string kTwitterKey = "Twitter";

	private static WWWConfig sInst;

	public string url = "http://cordygame.appspot.com/etc/cordy_config.json";

	public string nookUrl = "http://cordygame.appspot.com/etc/cordy_config_nook.json";

	public string amazonUrl = "http://cordygame.appspot.com/etc/cordy_config_amazon.json";

	public Status status;

	public float MaxWaitSec = 30f;

	public Hashtable data;

	public static WWWConfig Inst
	{
		get
		{
			if (Application.isEditor && sInst == null)
			{
				GameObject gameObject = new GameObject();
				gameObject.name = "WWWConfig(clone)";
				sInst = gameObject.AddComponent<WWWConfig>();
			}
			return sInst;
		}
	}

	public bool IsComplete
	{
		get
		{
			return status == Status.Success || status == Status.Failure;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		sInst = this;
		data = new Hashtable();
		AddDefaultData();
	}

	private void AddDefaultData()
	{
		data = new Hashtable();
		data.Add("MarketNewVersion", 0.0);
		data.Add("MarketNewVersionIOS", 0.0);
		data.Add("MarketUrl", string.Empty);
		data.Add("MarketUrlIOS", string.Empty);
		data.Add("MarketTitle", Text.Inst["atNewVersion"]);
		data.Add("MarketTitleIOS", Text.Inst["atNewVersion"]);
		data.Add("MarketMessage", Text.Inst["amNewVersion"]);
		data.Add("MarketMessageIOS", Text.Inst["amNewVersion"]);
		data.Add("FaceBook", string.Empty);
		data.Add("Twitter", string.Empty);
		data.Add("Silvertree", "http://www.cordythegame.com");
		data.Add("NewsVersion_Phone", 0.0);
		data.Add("NewsTitle_Phone", "No News Phone offline");
		data.Add("NewsMessage_Phone", "No News News Phone offline");
		data.Add("NewsVersion_Tablet", 0.0);
		data.Add("NewsTitle_Tablet", "News Tablet offline");
		data.Add("NewsMessage_Tablet", "News News Tablet");
		data.Add("NewsVersion_Phone_IOS", 0.0);
		data.Add("NewsTitle_Phone_IOS", "No News Phone offline");
		data.Add("NewsMessage_Phone_IOS", "No News News Phone offline");
		data.Add("NewsVersion_Tablet_IOS", 0.0);
		data.Add("NewsTitle_Tablet_IOS", "News Tablet offline");
		data.Add("NewsMessage_Tablet_IOS", "News News Tablet");
	}

	public IEnumerator Initialize()
	{
		status = Status.Pending;
		WWW www;
		try
		{
			www = new WWW(url);
		}
		catch
		{
			status = Status.Failure;
			Debug.Log("unknown error...");
			AddDefaultData();
			yield break;
		}
		float time = 0f;
		while (!www.isDone && www.error == null)
		{
			yield return null;
			time += RealTime.DeltaTime;
			if (time > MaxWaitSec)
			{
				status = Status.Failure;
				Debug.Log("WWWConfig Timeout, Using Default Data");
				AddDefaultData();
				yield break;
			}
		}
		bool success = true;
		if (www.error != null)
		{
			Debug.Log("www error: " + www.error);
			status = Status.Failure;
			AddDefaultData();
			yield break;
		}
		try
		{
			data = (Hashtable)JSON.JsonDecode(www.text, ref success);
			if (data == null)
			{
				Debug.Log("WWWConfig decode failed: " + www.text);
				AddDefaultData();
				success = false;
			}
		}
		catch
		{
			AddDefaultData();
			success = false;
		}
		status = (success ? Status.Success : Status.Failure);
	}

	private IEnumerator Start()
	{
		Object.DontDestroyOnLoad(base.gameObject);
		if (url.Length == 0 || !PortCompat.AllowOnlineConfig)
		{
			data = new Hashtable();
			AddDefaultData();
			status = Status.Failure;
		}
		else
		{
			IEnumerator process = Initialize();
			while (process.MoveNext())
			{
				yield return null;
			}
		}
	}
}
