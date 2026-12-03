using UnityEngine;

public class StatusBarDimmer : MonoBehaviour
{
	private void Start()
	{
		Dim();
	}

	private void OnApplicationFocus(bool focus)
	{
		if (focus)
		{
			Dim();
		}
	}

	private void Dim()
	{
		if (!PortCompat.HasAndroidBridge || JavaHelper.Version < ANDROID_VERSION.HONEYCOMB)
		{
			return;
		}
		using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
		{
			using (AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity"))
			{
				androidJavaObject.Call("runOnUiThread", new AndroidJavaRunnable(DimOnUIThread));
			}
		}
	}

	public static void DimOnUIThread()
	{
		using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
		{
			using (AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity"))
			{
				using (AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("getWindow", new object[0]))
				{
					using (AndroidJavaObject androidJavaObject3 = androidJavaObject2.Call<AndroidJavaObject>("getDecorView", new object[0]))
					{
						androidJavaObject3.Call("setSystemUiVisibility", 1);
					}
				}
			}
		}
	}
}
