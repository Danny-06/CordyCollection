using System;
using UnityEngine;

[Serializable]
public class GameButton
{
	internal int prevHeldCount;

	internal int heldCount;

	internal int queuedHeldCount;

	internal int unheldKeyCount;

	internal int queuedPrevHeldCount;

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

	public bool IsPressedRaw
	{
		get
		{
			KeyCode[] array = keyCodes;
			foreach (KeyCode key in array)
			{
				if (GameInput.GetKey(key))
				{
					return true;
				}
			}
			CustomKeyCode[] array2 = customKeyCodes;
			foreach (CustomKeyCode customKeyCode in array2)
			{
				if (ButtonMgr.Inst.mCustomKeysHeld[(int)customKeyCode])
				{
					return true;
				}
			}
			return false;
		}
	}

	internal GameButton(KeyCode[] keyCodes, CustomKeyCode[] customKeyCodes = null)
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
	}

	public void SimulatePress()
	{
		queuedHeldCount++;
	}

	public void SimulateRelease()
	{
		queuedHeldCount--;
	}
}
