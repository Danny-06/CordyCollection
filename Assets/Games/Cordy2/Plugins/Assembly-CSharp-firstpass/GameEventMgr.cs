using System.Collections.Generic;

public class GameEventMgr : ReloadableMonoBehaviour
{
	private class CallbackInfo
	{
		public GameEventCallback callback;

		public string data;
	}

	public static GameEventMgr Inst;

	private List<CallbackInfo>[] mCallbackInfos;

	public void ListenForEvent(GameEventType type, GameEventCallback callback, string data = null)
	{
		if (callback != null && type != GameEventType.Nothing && type != GameEventType.Max)
		{
			if (data == string.Empty)
			{
				data = null;
			}
			List<CallbackInfo> list = mCallbackInfos[(int)type];
			list.Add(new CallbackInfo
			{
				callback = callback,
				data = data
			});
		}
	}

	public void Unlisten(GameEventType type, GameEventCallback callback)
	{
		List<CallbackInfo> list = mCallbackInfos[(int)type];
		list.RemoveAll((CallbackInfo entry) => entry.callback == callback);
	}

	public void TriggerEvent(GameEventType type, string data = null)
	{
		List<CallbackInfo> list = mCallbackInfos[(int)type];
		int num = list.Count;
		for (int i = 0; i < num && i < list.Count; i++)
		{
			CallbackInfo callbackInfo = list[i];
			if (callbackInfo.data == data || callbackInfo.data == null || data == null)
			{
				callbackInfo.callback(type, data);
				if (i >= list.Count || callbackInfo != list[i])
				{
					i--;
					num--;
				}
			}
		}
	}

	private void Awake()
	{
		if (Inst == null)
		{
			Inst = this;
		}
		mCallbackInfos = new List<CallbackInfo>[9];
		for (int i = 0; i < mCallbackInfos.Length; i++)
		{
			mCallbackInfos[i] = new List<CallbackInfo>();
		}
	}

	private void OnDestroy()
	{
		if (Inst == this)
		{
			Inst = null;
		}
	}
}
