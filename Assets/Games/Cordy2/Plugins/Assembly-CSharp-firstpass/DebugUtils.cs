using System.Diagnostics;
using UnityEngine;

public static class DebugUtils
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

	[Conditional("UNITY_EDITOR")]
	public static void DrawLineViewSpace(Vector3 aView, Vector3 bView, Color color)
	{
	}

	[Conditional("UNITY_EDITOR")]
	public static void DrawLineScreenSpace(Vector3 aScreen, Vector3 bScreen, Color color)
	{
	}

	[Conditional("UNITY_EDITOR")]
	public static void DrawLineWorldSpace(Vector3 a, Vector3 b, Color color)
	{
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void AddWorldText(string text, Vector3 pos, bool rightAligned)
	{
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void ClearWorldText()
	{
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public static void MoveLastWorldText(Vector3 offset)
	{
	}

	[Conditional("DEVELOPMENT_BUILD")]
	public static void Log(string msg)
	{
	}

	[Conditional("DEVELOPMENT_BUILD")]
	public static void Warning(string msg)
	{
	}

	[Conditional("DEVELOPMENT_BUILD")]
	public static void Error(string msg)
	{
	}

	[Conditional("UNITY_EDITOR")]
	public static void EditorLog(string msg)
	{
	}

	[Conditional("UNITY_EDITOR")]
	public static void EditorWarning(string msg)
	{
	}

	[Conditional("UNITY_EDITOR")]
	public static void EditorError(string msg)
	{
	}
}
