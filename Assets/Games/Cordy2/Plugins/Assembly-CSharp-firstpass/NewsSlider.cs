using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewsSlider : MonoBehaviour
{
	public string Url;

	private WebViewObject webViewObject;

	private bool isShowing;

	private Queue<string> messages = new Queue<string>();

	private int blockOpen;

	private IEnumerator Start()
	{
		Application.runInBackground = true;
		webViewObject = GetComponent<WebViewObject>();
		yield return null;
	}

	private void Update()
	{
		if (blockOpen > 0)
		{
			blockOpen--;
		}
		if (isShowing || messages.Count == 0)
		{
			return;
		}
		string text = messages.Dequeue();
		webViewObject.Init((string input) =>
		{
			Debug.Log(input);
			Debug.Log(string.Format("CallFromJS[{0}]", input));
			if (input == "end")
			{
				webViewObject.Destroy();
				isShowing = false;
			}
			else if (input.Contains("open:") && blockOpen <= 0)
			{
				string url2 = input.Replace("open:", string.Empty);
				string text2 = input.Replace("https://itunes.apple.com/app/", string.Empty).Replace("https://play.google.com/store/apps/details?id=", string.Empty);
				if (text2.Length > 48)
				{
					text2 = text2.Substring(0, 48);
				}
				AppboyMgr.LogCustomEvent(text2);
				PortCompat.OpenURL(url2);
				blockOpen = 10;
			}
		});
		isShowing = true;
		string url = WebViewObject.GetStreamingDir() + Url;
		webViewObject.LoadURL(url);
		webViewObject.SetVisibility(true);
		webViewObject.EvaluateJS("window.newsMessage = '" + text + "';");
		webViewObject.SetMargins(0, 0, 0, (int)((double)PortScreen.height * 0.75));
	}

	public void ShowMessage(string message)
	{
		Debug.Log("###: " + message);
		messages.Enqueue(message);
	}
}
