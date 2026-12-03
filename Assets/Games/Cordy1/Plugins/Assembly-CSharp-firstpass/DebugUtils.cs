using System.Diagnostics;
using UnityEngine;

public class DebugUtils
{
	[Conditional("UNITY_EDITOR")]
	public static void Assert(bool condition, string assertString = "")
	{
	}

	[Conditional("UNITY_EDITOR")]
	public static void AssertFail(string assertString = "")
	{
	}

	[Conditional("UNITY_EDITOR")]
	public static void AttachWarning(GameObject obj, string text = "")
	{
	}
}
