using System.Collections;
using Appboy;
using UnityEngine;

public class Feedback : MonoBehaviour
{
	public string Url;

	private WebViewObject webViewObject;

	private void Start()
	{
		webViewObject = GetComponent<WebViewObject>();
	}

	public IEnumerator Show()
	{
		Application.runInBackground = true;
		string message = string.Empty;
		string url = WebViewObject.GetStreamingDir() + Url;
		string email = string.Empty;
		if (AppboyMgr.Inst != null)
		{
			email = AppboyMgr.Inst.email;
		}
		string script = "window.replayEMail = '" + email + "';";
		bool ended = false;
		webViewObject.InitFullscreen(url, script, (string msg) =>
		{
			msg = WWW.UnEscapeURL(msg);
			Debug.Log(string.Format("CallFromJS[{0}]", msg));
			webViewObject.Destroy();
			if (msg != "cancel")
			{
				Hashtable hashtable = JSON.JsonDecode(msg) as Hashtable;
				email = hashtable["email"] as string;
				message = hashtable["msg"] as string;
			}
			ended = true;
		});
		while (!ended)
		{
			yield return null;
		}
		Debug.Log(email + " => " + message);
		if (AppboyMgr.Inst != null)
		{
			AppboyMgr.Inst.email = email;
		}
		if (message != string.Empty)
		{
			AppboyBinding.SubmitFeedback(email, message, false);
		}
	}
}
