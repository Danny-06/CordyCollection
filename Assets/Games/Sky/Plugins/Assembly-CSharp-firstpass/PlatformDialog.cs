using System.Collections;
using UnityEngine;

public class PlatformDialog : MonoBehaviour
{
	private static PlatformDialog sInst;

	private AndroidJavaClass mJava;

	private bool mAlertShowing;

	public static PlatformDialog Inst
	{
		get
		{
			return sInst;
		}
	}

	public static bool IsShowing
	{
		get
		{
			return (bool)sInst && sInst.mAlertShowing;
		}
	}

	public static CoroutineHandle Alert(string title, string msg, string btnLabel, Delegates.Action callback = null)
	{
		if (!sInst || sInst.mAlertShowing)
		{
			return null;
		}
		return UpdateMgr.Inst.StartSequence(null, sInst.DoAlert(title, msg, btnLabel, callback), SequenceType.RealTime, true);
	}

	public static CoroutineHandle Confirm(string title, string msg, string confirmLabel, string cancelLabel, Delegates.Action<bool> callback = null)
	{
		if (!sInst || sInst.mAlertShowing)
		{
			return null;
		}
		return UpdateMgr.Inst.StartSequence(null, sInst.DoConfirm(title, msg, confirmLabel, cancelLabel, callback), SequenceType.RealTime, true);
	}

	private void Awake()
	{
		sInst = this;
	}

	private void Start()
	{
		if (PortCompat.HasAndroidBridge)
		{
			mJava = new AndroidJavaClass("com.silvertree.framework.PlatformDialog");
		}
	}

	private void OnDestroy()
	{
		sInst = null;
	}

	private IEnumerator DoAlert(string title, string msg, string btnLabel, Delegates.Action callback)
	{
		mAlertShowing = true;
		VignetteFX.Enable(true);
		if (mJava != null)
		{
			mJava.CallStatic("Alert", title, msg, btnLabel);
		}
		int res = 0;
		while (res == 0)
		{
			yield return null;
			if (mJava != null)
			{
				res = mJava.CallStatic<int>("getResult", new object[0]);
			}
		}
		if (callback != null)
		{
			callback();
		}
		VignetteFX.Enable(false);
		if (VignetteFX.RefCount == 0)
		{
			while (VignetteFX.IsShowingEffects)
			{
				yield return null;
			}
		}
		mAlertShowing = false;
	}

	private IEnumerator DoConfirm(string title, string msg, string confirmLabel, string cancelLabel, Delegates.Action<bool> callback)
	{
		mAlertShowing = true;
		VignetteFX.Enable(true);
		if (mJava != null)
		{
			mJava.CallStatic("Confirm", title, msg, confirmLabel, cancelLabel);
		}
		int res = 0;
		while (res == 0)
		{
			yield return null;
			if (mJava != null)
			{
				res = mJava.CallStatic<int>("getResult", new object[0]);
			}
		}
		if (callback != null)
		{
			if (res == 2)
			{
				callback(true);
			}
			else
			{
				callback(false);
			}
		}
		VignetteFX.Enable(false);
		if (VignetteFX.RefCount == 0)
		{
			while (VignetteFX.IsShowingEffects)
			{
				yield return null;
			}
		}
		mAlertShowing = false;
	}
}
