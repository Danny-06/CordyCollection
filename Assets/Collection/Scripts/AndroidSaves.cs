#if UNITY_ANDROID && !UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Android;

namespace CordyCollection
{
	// Android: saves go to Documents/Cordy Collection on the phone's storage, where any file manager (and a PC
	// over USB) can reach them, and where they stay if the app is uninstalled.
	//
	// Android 10 and earlier: needs the storage permission (asked at the first start). Refused: the app's
	// private folder is used instead.
	// Android 11 and later: an app can always create and change its own files in Documents, but files it did
	// not create in this install (an earlier install's saves, saves copied in by hand) can only be read with
	// "All files access". So the first time (per install), and whenever the folder already exists but was not
	// made by this install, the player is asked whether to allow it (Settings opens). Without it:
	// - folder made by this install, or not there yet: used anyway (the app's own files work);
	// - folder from an earlier install: the private folder is used, because the old files can neither be read
	//   nor replaced. The question comes back at the next start.
	// The manifest entries (permissions, requestLegacyExternalStorage) are added by CollectionAndroidManifest.
	public static class AndroidSaves
	{
		private const string OwnedKey = "Collection.SaveFolderOwned";   // app-private, gone on uninstall
		private const string AskedKey = "Collection.AllFilesAsked";

		private static bool sFocusLost;
		private static bool sFocusBack;

		public static IEnumerator Choose(MonoBehaviour host, ConfirmDialog dialog, Action<float> setFade)
		{
			string root = null;
			int sdk = 0;
			try
			{
				sdk = new AndroidJavaClass("android.os.Build$VERSION").GetStatic<int>("SDK_INT");
				using (AndroidJavaClass env = new AndroidJavaClass("android.os.Environment"))
				{
					string docsName = env.GetStatic<string>("DIRECTORY_DOCUMENTS");
					using (AndroidJavaObject docs = env.CallStatic<AndroidJavaObject>("getExternalStoragePublicDirectory", docsName))
					{
						root = Path.Combine(docs.Call<string>("getAbsolutePath"), "Cordy Collection");
					}
				}
			}
			catch (Exception e)
			{
				Debug.LogWarning("[Collection] no Documents folder: " + e.Message);
			}

			if (root == null)
			{
				SaveStore.UseRoot(SaveStore.PrivateRoot());
				yield break;
			}

			if (sdk <= 29)
			{
				if (!Permission.HasUserAuthorizedPermission(Permission.ExternalStorageWrite))
				{
					bool answered = false;
					PermissionCallbacks callbacks = new PermissionCallbacks();
					callbacks.PermissionGranted += (string p) => answered = true;
					callbacks.PermissionDenied += (string p) => answered = true;
					callbacks.PermissionDeniedAndDontAskAgain += (string p) => answered = true;
					Permission.RequestUserPermission(Permission.ExternalStorageWrite, callbacks);
					float waited = 0f;
					while (!answered && waited < 120f)
					{
						waited += Time.unscaledDeltaTime;
						yield return null;
					}
				}
				bool granted = Permission.HasUserAuthorizedPermission(Permission.ExternalStorageWrite);
				SaveStore.UseRoot(granted && SaveStore.CanWrite(root) ? root : SaveStore.PrivateRoot());
				yield break;
			}

			bool owned = PlayerPrefs.GetInt(OwnedKey, 0) == 1;
			bool foreign = Directory.Exists(root) && !owned;
			if (!IsManager() && (foreign || PlayerPrefs.GetInt(AskedKey, 0) == 0))
			{
				PlayerPrefs.SetInt(AskedKey, 1);
				PlayerPrefs.Save();
				bool done = false;
				bool yes = false;
				setFade(0f);
				dialog.Show(Texts.SavesTitle, Texts.SavesMessage, () => { yes = true; done = true; }, () => done = true, true);
				while (!done)
				{
					yield return null;
				}
				yield return new WaitForSecondsRealtime(0.25f);
				if (yes && OpenAllFilesSettings())
				{
					// Settings opens over the game; wait until the player comes back.
					sFocusLost = false;
					sFocusBack = false;
					float waited = 0f;
					while (!(sFocusLost && sFocusBack) && waited < 600f)
					{
						waited += Time.unscaledDeltaTime;
						yield return null;
					}
				}
				setFade(1f);
			}

			bool manager = IsManager();
			if ((manager || !foreign) && SaveStore.CanWrite(root))
			{
				PlayerPrefs.SetInt(OwnedKey, 1);
				PlayerPrefs.Save();
				SaveStore.UseRoot(root);
			}
			else
			{
				Debug.LogWarning("[Collection] Documents/Cordy Collection is not usable without All files access; using the app's folder");
				SaveStore.UseRoot(SaveStore.PrivateRoot());
			}
		}

		// Called by the shell.
		public static void OnFocus(bool focus)
		{
			if (!focus)
			{
				sFocusLost = true;
			}
			else if (sFocusLost)
			{
				sFocusBack = true;
			}
		}

		private static bool IsManager()
		{
			try
			{
				using (AndroidJavaClass env = new AndroidJavaClass("android.os.Environment"))
				{
					return env.CallStatic<bool>("isExternalStorageManager");
				}
			}
			catch (Exception)
			{
				return false;
			}
		}

		private static bool OpenAllFilesSettings()
		{
			try
			{
				using (AndroidJavaClass player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
				using (AndroidJavaObject activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
				using (AndroidJavaClass uri = new AndroidJavaClass("android.net.Uri"))
				{
					string package = activity.Call<string>("getPackageName");
					AndroidJavaObject intent;
					try
					{
						intent = new AndroidJavaObject("android.content.Intent", "android.settings.MANAGE_APP_ALL_FILES_ACCESS_PERMISSION",
							uri.CallStatic<AndroidJavaObject>("parse", "package:" + package));
						activity.Call("startActivity", intent);
					}
					catch (Exception)
					{
						intent = new AndroidJavaObject("android.content.Intent", "android.settings.MANAGE_ALL_FILES_ACCESS_PERMISSION");
						activity.Call("startActivity", intent);
					}
					intent.Dispose();
				}
				return true;
			}
			catch (Exception e)
			{
				Debug.LogWarning("[Collection] could not open the All files access settings: " + e.Message);
				return false;
			}
		}
	}
}
#endif
