using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputMgr : ReloadableMonoBehaviour
{
	public ChainOfCommand onTouchBegin;

	private Touch[] mTouches;

	private static InputMgr cInst;

	private Dictionary<int, Touch> mTouchDict;

	private int mKickInNewSubscriber;

	private List<ChainOfCommand.Callback> mKickSubs;

	public static bool InstEnabled
	{
		get
		{
			return cInst;
		}
	}

	public static InputMgr Inst
	{
		get
		{
			return cInst ? cInst : (cInst = Initialize());
		}
	}

	private void Awake()
	{
		if (cInst == null)
		{
			cInst = this;
		}
		onTouchBegin = new ChainOfCommand();
		mTouchDict = new Dictionary<int, Touch>();
		mKickSubs = new List<ChainOfCommand.Callback>();
	}

	private void Start()
	{
		StartCoroutine(DoTouches());
	}

	private void OnDestroy()
	{
		if (onTouchBegin != null)
		{
			onTouchBegin.UnsubscribeAll();
		}
		if (cInst == this)
		{
			cInst = null;
		}
	}

	private static InputMgr Initialize()
	{
		return new GameObject("InputMgr", typeof(InputMgr)).GetComponent<InputMgr>();
	}

	private Vector2 AdjustRawTouchPos(Vector2 pos)
	{
		return PortScreen.FromWindow(pos);
	}

	private void FindFinger(ref Touch t)
	{
		int touchCount = PortTouch.touchCount;
		for (int i = 0; i < touchCount; i++)
		{
			Touch touch = PortTouch.GetTouch(i);
			if (touch.fingerId == t.fingerId)
			{
				t = touch;
				break;
			}
		}
	}

	private IEnumerator DoTouches()
	{
		while (true)
		{
			int nTouches = PortTouch.touchCount;
			for (int i = 0; i < nTouches; i++)
			{
				Touch t = PortTouch.GetTouch(i);
				if (t.phase == TouchPhase.Began && !mTouchDict.ContainsKey(t.fingerId))
				{
					mTouchDict[t.fingerId] = t;
					StartCoroutine(DoTouch(t));
				}
			}
			yield return null;
		}
	}

	private IEnumerator DoTouch(Touch t)
	{
		TouchRef touchRef = new TouchRef(AdjustRawTouchPos(t.position));
		onTouchBegin.ExecuteCommand(touchRef);
		do
		{
			touchRef.MoveTo(AdjustRawTouchPos(t.position));
			yield return null;
			FindFinger(ref t);
			if (mKickInNewSubscriber != 0)
			{
				HandleKickIn(touchRef);
			}
		}
		while (touchRef.active && t.phase != TouchPhase.Ended && t.phase != TouchPhase.Canceled);
		touchRef.Release();
		mTouchDict.Remove(t.fingerId);
	}

	public void KickInSubscriber(ChainOfCommand.Callback subscriber)
	{
		UpdateMgr.Inst.StartSequence(null, DoKickIn(subscriber), SequenceType.RealTime, true);
	}

	private IEnumerator DoKickIn(ChainOfCommand.Callback subscriber)
	{
		mKickInNewSubscriber++;
		mKickSubs.Add(subscriber);
		yield return null;
		mKickSubs.Remove(subscriber);
		mKickInNewSubscriber--;
	}

	private void HandleKickIn(TouchRef touch)
	{
		int count = mKickSubs.Count;
		for (int i = 0; i < count; i++)
		{
			mKickSubs[i](touch);
		}
	}
}
