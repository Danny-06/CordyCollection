using UnityEngine;

public class DebugLockPosition : MonoBehaviour
{
	public enum XLockType
	{
		None = 0,
		ScreenLeft = 1,
		ScreenRight = 2,
		ScreenCenter = 3
	}

	public enum YLockType
	{
		None = 0,
		ScreenBottom = 1,
		ScreenTop = 2,
		ScreenCenter = 3
	}

	public XLockType xlock;

	public YLockType ylock;
}
