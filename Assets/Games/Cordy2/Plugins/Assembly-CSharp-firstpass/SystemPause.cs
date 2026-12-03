using UnityEngine;

public class SystemPause : MonoBehaviour
{
	public Delegates.Action<bool> onPause;

	private static SystemPause sInst;

	private bool mIsFirstTime = true;

	public static SystemPause Inst
	{
		get
		{
			if (!sInst)
			{
				new GameObject("SystemPause(Clone)", typeof(SystemPause));
			}
			return sInst;
		}
	}

	public static bool InstExists
	{
		get
		{
			return sInst != null;
		}
	}

	private void Awake()
	{
		sInst = this;
	}

	private void OnDestroy()
	{
		if (sInst == this)
		{
			sInst = null;
		}
	}

	private void OnApplicationPause(bool paused)
	{
		if (onPause != null)
		{
			onPause(paused);
		}
	}
}
