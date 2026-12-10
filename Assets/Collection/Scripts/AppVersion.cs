using System;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;

namespace CordyCollection
{
	// The one place the app's version lives. CollectionBuild writes it into the player settings (Android's
	// versionName and versionCode, Windows' file version); the selection screen and the window title show it.
	// A release: raise Name (and AndroidCode by one, or phones will not take the new APK as an update), build,
	// and publish it as GitHub release v<Name> with notes on what changed.
	public static class AppVersion
	{
		public const string Name = "1.1";
		public const int AndroidCode = 2;

		public static string Label
		{
			get { return "v" + Name; }
		}

		// Windows: "Cordy Collection v1.1" in the window's title bar. Unity names the window after the product
		// name only, and changing the product name would also move where Unity keeps its own data, so the title
		// is set on the window itself once it exists.
		public static void ApplyWindowTitle()
		{
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
			try
			{
				sTitle = Application.productName + " " + Label;
				sPid = (uint)System.Diagnostics.Process.GetCurrentProcess().Id;
				EnumWindows(SetTitleIfOurs, IntPtr.Zero);
			}
			catch (Exception e)
			{
				Debug.LogWarning("[Collection] window title not set: " + e.Message);
			}
#endif
		}

#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
		private static string sTitle;
		private static uint sPid;

		private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

		[AOT.MonoPInvokeCallback(typeof(EnumWindowsProc))]
		private static bool SetTitleIfOurs(IntPtr hWnd, IntPtr lParam)
		{
			uint pid;
			GetWindowThreadProcessId(hWnd, out pid);
			if (pid == sPid)
			{
				StringBuilder cls = new StringBuilder(64);
				GetClassName(hWnd, cls, cls.Capacity);
				if (cls.ToString() == "UnityWndClass")
				{
					SetWindowTextW(hWnd, sTitle);
				}
			}
			return true;
		}

		[DllImport("user32.dll")]
		private static extern bool EnumWindows(EnumWindowsProc callback, IntPtr lParam);

		[DllImport("user32.dll")]
		private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);

		[DllImport("user32.dll", CharSet = CharSet.Unicode)]
		private static extern int GetClassName(IntPtr hWnd, StringBuilder className, int maxCount);

		[DllImport("user32.dll", CharSet = CharSet.Unicode)]
		private static extern bool SetWindowTextW(IntPtr hWnd, string text);
#endif
	}
}
