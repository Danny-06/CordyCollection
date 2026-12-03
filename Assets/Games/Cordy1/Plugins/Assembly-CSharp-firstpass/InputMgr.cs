using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputMgr : MonoBehaviour
{
	public ChainOfCommand onTouchBegin;

	private Touch[] mTouches;

	private static InputMgr cInst;

	private Dictionary<int, Touch> mTouchDict;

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
		onTouchBegin = new ChainOfCommand();
		mTouchDict = new Dictionary<int, Touch>();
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
		InputMgr inputMgr = SceneHelper.Find<InputMgr>();
		if (inputMgr == null)
		{
			return new GameObject("InputMgr", typeof(InputMgr)).GetComponent<InputMgr>();
		}
		return inputMgr;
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
		}
		while (touchRef.active && t.phase != TouchPhase.Ended && t.phase != TouchPhase.Canceled);
		touchRef.Release();
		mTouchDict.Remove(t.fingerId);
	}
}
