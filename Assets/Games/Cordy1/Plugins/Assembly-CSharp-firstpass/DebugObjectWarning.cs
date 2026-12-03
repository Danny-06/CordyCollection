using System.Diagnostics;
using UnityEngine;

public class DebugObjectWarning : MonoBehaviour
{
	[Conditional("UNITY_EDITOR")]
	public static void AttachWarning(GameObject obj, string text = "")
	{
	}
}
