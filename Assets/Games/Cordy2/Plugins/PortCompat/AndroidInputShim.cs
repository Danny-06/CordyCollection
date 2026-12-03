#if !UNITY_ANDROID
using UnityEngine;

// UnityEngine.AndroidInput (secondary touchpad, Xperia Play) only exists in Android players.
// On every other platform this stand-in reports "no secondary touchpad" so the game code compiles unchanged.
public static class AndroidInput
{
	public static bool secondaryTouchEnabled
	{
		get { return false; }
	}

	public static int touchCountSecondary
	{
		get { return 0; }
	}

	public static int secondaryTouchWidth
	{
		get { return 0; }
	}

	public static int secondaryTouchHeight
	{
		get { return 0; }
	}

	public static Touch GetSecondaryTouch(int index)
	{
		return default(Touch);
	}
}
#endif
