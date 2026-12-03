using System;
using UnityEngine;

[Serializable]
public class GameButton
{
	internal int prevHeldCount;

	internal int heldCount;

	internal int queuedHeldCount;

	internal int unheldKeyCount;

	public bool maybeDoubleTapStarted;

	public bool doubleTapSucceded;

	public bool doubleTapFailed;

	internal float lastTapDownTime;

	internal bool doubleTapCheckingEnabled;

	internal float lastTapUpTime;

	internal KeyCode[] keyCodes;

	internal CustomKeyCode[] customKeyCodes;

	public bool IsPressed
	{
		get
		{
			return heldCount + queuedHeldCount > 0;
		}
	}

	public bool IsJustPressed
	{
		get
		{
			return heldCount > prevHeldCount;
		}
	}

	public bool IsJustReleased
	{
		get
		{
			return heldCount < prevHeldCount;
		}
	}

	internal GameButton(KeyCode[] keyCodes, CustomKeyCode[] customKeyCodes = null, bool checkDoubleTap = false)
	{
		if (keyCodes == null)
		{
			keyCodes = new KeyCode[0];
		}
		if (customKeyCodes == null)
		{
			customKeyCodes = new CustomKeyCode[0];
		}
		this.keyCodes = keyCodes;
		this.customKeyCodes = customKeyCodes;
		prevHeldCount = 0;
		heldCount = 0;
		queuedHeldCount = 0;
		unheldKeyCount = keyCodes.Length + customKeyCodes.Length;
		doubleTapCheckingEnabled = checkDoubleTap;
	}

	public void SimulatePress()
	{
		queuedHeldCount++;
	}

	public void SimulateRelease()
	{
		queuedHeldCount--;
	}

	internal void UpdateDoubleTap()
	{
		doubleTapSucceded = false;
		doubleTapFailed = false;
		if (IsPressed)
		{
			float deltaTime = RealTime.DeltaTime;
			if (IsJustPressed)
			{
				lastTapDownTime = deltaTime;
			}
			else if (maybeDoubleTapStarted && deltaTime - lastTapDownTime > 0.125f && lastTapDownTime - lastTapUpTime < 0.2f && lastTapDownTime - lastTapUpTime > 0.02f)
			{
				maybeDoubleTapStarted = false;
				doubleTapSucceded = true;
				doubleTapFailed = false;
			}
		}
		else if (IsJustReleased)
		{
			float deltaTime2 = RealTime.DeltaTime;
			float num = lastTapDownTime;
			float num2 = lastTapUpTime;
			bool flag = false;
			if (!maybeDoubleTapStarted || deltaTime2 - num < 0.175f)
			{
				if (maybeDoubleTapStarted)
				{
					if (num - num2 < 0.175f && deltaTime2 - num < 0.15f)
					{
						maybeDoubleTapStarted = false;
						doubleTapSucceded = true;
						doubleTapFailed = false;
					}
					else
					{
						maybeDoubleTapStarted = false;
						doubleTapSucceded = false;
						doubleTapFailed = true;
					}
				}
				else
				{
					maybeDoubleTapStarted = true;
					doubleTapSucceded = false;
					doubleTapFailed = false;
				}
			}
			else if (maybeDoubleTapStarted)
			{
				maybeDoubleTapStarted = false;
				doubleTapSucceded = false;
				doubleTapFailed = true;
			}
			lastTapUpTime = deltaTime2;
		}
		else if (maybeDoubleTapStarted)
		{
			float deltaTime3 = RealTime.DeltaTime;
			if (deltaTime3 >= 0.2f)
			{
				maybeDoubleTapStarted = false;
				doubleTapSucceded = false;
				doubleTapFailed = true;
			}
		}
	}
}
