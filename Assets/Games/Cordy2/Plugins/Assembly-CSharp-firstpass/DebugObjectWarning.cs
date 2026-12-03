using System.Diagnostics;
using UnityEngine;

public class DebugObjectWarning : ReloadableMonoBehaviour
{
	public string text = "WARNING";

	[Conditional("UNITY_EDITOR")]
	public static void AttachWarning(GameObject obj, string text = "")
	{
	}
}
