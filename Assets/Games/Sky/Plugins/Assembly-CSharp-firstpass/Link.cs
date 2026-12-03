using UnityEngine;

public class Link
{
	public static void GoToGames()
	{
		PortCompat.OpenURL("market://search?q=pub:SilverTree+Media");
	}

	public static void GoToFAQ()
	{
		Analytics.Inst.GlobalEvent("WentToFAQ");
		PortCompat.OpenURL("http://silvertreemedia.com/sleepy-jack-faq-android");
	}

	public static void GoToTwitter()
	{
		Analytics.Inst.GlobalEvent("WentToSilverTreeTwitter");
		PortCompat.OpenURL("https://twitter.com/intent/user?screen_name=silvertreemedia");
	}

	public static void GoToFacebook()
	{
		Analytics.Inst.GlobalEvent("WentToCordyFacebook");
		PortCompat.OpenURL("http://www.facebook.com/TheMeedj");
	}

	public static void GoToCordy()
	{
		Analytics.Inst.GlobalEvent("WentToCordyLink");
		if (Application.isEditor)
		{
			PortCompat.OpenURL("http://market.android.com/details?id=com.silvertree.cordy");
		}
		else
		{
			PortCompat.OpenURL("market://details?id=com.silvertree.cordy");
		}
	}

	public static void GoToSleepyJack()
	{
		Analytics.Inst.GlobalEvent("WentToSleepyJackLink");
		if (Application.isEditor)
		{
			PortCompat.OpenURL("http://market.android.com/details?id=com.silvertree.sleepyjack");
		}
		else
		{
			PortCompat.OpenURL("market://details?id=com.silvertree.sleepyjack");
		}
	}

	public static void GoToCordy2()
	{
		Analytics.Inst.GlobalEvent("WentToCordy2Link");
		if (Application.isEditor)
		{
			PortCompat.OpenURL("http://market.android.com/details?id=com.silvertree.cordy2");
		}
		else
		{
			PortCompat.OpenURL("market://details?id=com.silvertree.cordy2");
		}
	}

	public static void GoToMarket()
	{
		Analytics.Inst.GlobalEvent("WentToSleepyMarketPage");
		if (Application.isEditor)
		{
			PortCompat.OpenURL("http://market.android.com/details?id=com.silvertree.sleepyjack");
		}
		else
		{
			PortCompat.OpenURL("market://details?id=com.silvertree.sleepyjack");
		}
	}
}
