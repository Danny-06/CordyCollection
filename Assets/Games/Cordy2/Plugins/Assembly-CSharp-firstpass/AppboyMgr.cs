using System;
using System.Collections;
using Appboy;
using UnityEngine;

public class AppboyMgr : MonoBehaviour
{
	public class AppboyData : IStorable
	{
		public static string KEY = "AppboyData";

		public string id;

		public string ABTest;

		public string email;

		public object Clone()
		{
			return MemberwiseClone();
		}
	}

	private NewsSlider news;

	public static AppboyMgr Inst;

	private AppboyData data;

	public string email
	{
		get
		{
			return data.email;
		}
		set
		{
			data.email = value;
			GamePrefs.Set(AppboyData.KEY, data);
		}
	}

	private void Awake()
	{
		Inst = this;
	}

	public static void LogCustomEvent(string eventName)
	{
		AppboyBinding.LogCustomEvent(eventName);
	}

	public static void LogPurchase(string productId, string currencyCode, decimal price)
	{
		productId = productId.Replace("com.silvertree.cordy2.", string.Empty);
		AppboyBinding.LogPurchase(productId, currencyCode, price);
	}

	private IEnumerator Start()
	{
		news = GetComponent<NewsSlider>();
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		base.gameObject.name = "AppboyMgr";
		while (StoreUI2.Inst == null || !Purchase.Inst.IsReady())
		{
			yield return null;
		}
		data = GamePrefs.Get<AppboyData>(AppboyData.KEY, null);
		if (data == null)
		{
			data = new AppboyData();
			data.id = Guid.NewGuid().ToString();
			UnityEngine.Random.seed = (int)DateTime.UtcNow.Ticks;
			if (UnityEngine.Random.value < 0.5f)
			{
				data.ABTest = "A";
			}
			else
			{
				data.ABTest = "B";
			}
		}
		GamePrefs.Set(AppboyData.KEY, data);
		AppboyBinding.ChangeUser(data.id);
		if (data.email != string.Empty)
		{
			AppboyBinding.SetUserEmail(data.email);
		}
		AppboyBinding.SetCustomUserAttribute("ABTest", data.ABTest);
		AppboyBinding.SetCustomUserAttribute("Language", DeviceInfo.Language);
		AppboyBinding.SetCustomUserAttribute("Spender", Purchase.Inst.hasPurchasedAnything);
		AppboyBinding.SetCustomUserAttribute("SpentMoney", Purchase.Inst.moneySpent);
		AppboyBinding.SetCustomUserAttribute("PurchasedFullGame", Purchase.Inst.IsPreviouslyPurchased());
		AppboyBinding.SetCustomUserAttribute("PurchasedCostume", Purchase.Inst.HasPurchasedCostume());
	}

	public void OnPushNotificationReceived(string arg)
	{
		Debug.Log("masaki push notification received: " + arg);
	}

	public void OnPushNotificaitonOpened(string arg)
	{
		Debug.Log("masaki push notification opened: " + arg);
	}

	public void OnInAppMessageReceived(string arg)
	{
		Debug.Log("masaki in app message received: " + arg);
	}
}
