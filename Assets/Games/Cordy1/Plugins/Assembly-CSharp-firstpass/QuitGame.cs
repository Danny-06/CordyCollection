using System.Collections;
using UnityEngine;

public class QuitGame
{
	public static void Quit()
	{
		if (BillingMgr.Inst != null)
		{
			BillingMgr.Inst.Shutdown();
		}
		SaveManager.Inst.SaveDataSync();
		Analytics.Inst.Stop();
		IEnumerator enumerator = InventoryMgr.Inst.Save();
		while (enumerator.MoveNext())
		{
		}
		IEnumerator enumerator2 = EquipMgr.Inst.Save();
		while (enumerator2.MoveNext())
		{
		}
		PortCompat.SavedByGameOnExit = true;
		if (PortCompat.HasAndroidBridge)
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
			{
				AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
				if (androidJavaObject != null)
				{
					androidJavaObject.Call("finish");
				}
				return;
			}
		}
		GameScope.Quit();
	}
}
