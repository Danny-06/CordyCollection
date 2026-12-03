using System;
using System.Collections;
using UnityEngine;

public class WebViewObject : MonoBehaviour
{
	private Action<string> callback;

	private AndroidJavaObject webView;

	private Vector2 offset;

	private AndroidJavaClass webViewClass;

	public void Init(Action<string> cb = null)
	{
		// Port: the web view is a Java plugin of the original Android APK.
		if (!PortCompat.HasAndroidBridge)
		{
			return;
		}
		callback = cb;
		offset = new Vector2(0f, 0f);
		webView = new AndroidJavaObject("net.gree.unitywebview.WebViewPlugin");
		webView.Call("Init", base.name);
	}

	public void InitFullscreen(string url, string script, Action<string> cb)
	{
		// Port: the web view is a Java plugin of the original Android APK.
		if (!PortCompat.HasAndroidBridge)
		{
			return;
		}
		callback = cb;
		offset = new Vector2(0f, 0f);
		webViewClass = new AndroidJavaClass("net.gree.unitywebview.WebViewPlugin");
		webViewClass.CallStatic("InitFullscreen", url, script, base.name);
		StartCoroutine(DoInitializeActivity(cb));
	}

	private IEnumerator DoInitializeActivity(Action<string> cb)
	{
		string res = webViewClass.CallStatic<string>("IsFullDone", new object[0]);
		while (res == string.Empty)
		{
			yield return null;
			Debug.Log("masaki not ready");
			res = webViewClass.CallStatic<string>("IsFullDone", new object[0]);
		}
		Debug.Log("masaki ready!!!");
		if (cb != null)
		{
			cb(res);
		}
	}

	private void OnDestroy()
	{
		Destroy();
	}

	public void Destroy()
	{
		// Port: the web view is a Java plugin of the original Android APK.
		if (!PortCompat.HasAndroidBridge)
		{
			return;
		}
		if (webView != null)
		{
			webView.Call("Destroy");
			webView = null;
		}
	}

	public void SetMargins(int left, int top, int right, int bottom)
	{
		// Port: the web view is a Java plugin of the original Android APK.
		if (!PortCompat.HasAndroidBridge)
		{
			return;
		}
		if (webView != null)
		{
			offset = new Vector2(left, top);
			webView.Call("SetMargins", left, top, right, bottom);
		}
	}

	public void SetVisibility(bool v)
	{
		// Port: the web view is a Java plugin of the original Android APK.
		if (!PortCompat.HasAndroidBridge)
		{
			return;
		}
		if (webView != null)
		{
			webView.Call("SetVisibility", v);
		}
	}

	public void LoadURL(string url)
	{
		// Port: the web view is a Java plugin of the original Android APK.
		if (!PortCompat.HasAndroidBridge)
		{
			return;
		}
		if (webView != null)
		{
			webView.Call("LoadURL", url);
		}
	}

	public void EvaluateJS(string js)
	{
		// Port: the web view is a Java plugin of the original Android APK.
		if (!PortCompat.HasAndroidBridge)
		{
			return;
		}
		if (webView != null)
		{
			webView.Call("LoadURL", "javascript:" + js);
		}
	}

	public void CallFromJS(string message)
	{
		if (callback != null)
		{
			callback(message);
		}
	}

	public static string GetStreamingDir()
	{
		return "file:///android_asset/www/";
	}
}
