using System.IO;
using System.Xml;
using UnityEditor.Android;
using UnityEngine;

// Adds to the generated Android manifest what saving in Documents/Cordy Collection needs (see AndroidSaves):
// - WRITE/READ_EXTERNAL_STORAGE up to Android 10 (API 29), and requestLegacyExternalStorage for Android 10;
// - MANAGE_EXTERNAL_STORAGE ("All files access", Android 11+), to read saves this install did not create;
// - unityplayer.SkipPermissionsDialog, so Unity does not ask for storage on its own at start (the shell asks).
public class CollectionAndroidManifest : IPostGenerateGradleAndroidProject
{
	private const string Android = "http://schemas.android.com/apk/res/android";
	private const string Tools = "http://schemas.android.com/tools";

	public int callbackOrder
	{
		get { return 1; }
	}

	public void OnPostGenerateGradleAndroidProject(string path)
	{
		string manifestPath = Path.Combine(path, "src", "main", "AndroidManifest.xml");
		XmlDocument doc = new XmlDocument();
		doc.Load(manifestPath);
		XmlElement manifest = doc.DocumentElement;
		if (manifest.GetAttribute("xmlns:tools") == "")
		{
			manifest.SetAttribute("xmlns:tools", Tools);
		}

		Permission(doc, manifest, "android.permission.WRITE_EXTERNAL_STORAGE", "29", false);
		Permission(doc, manifest, "android.permission.READ_EXTERNAL_STORAGE", "29", false);
		Permission(doc, manifest, "android.permission.MANAGE_EXTERNAL_STORAGE", null, true);

		XmlElement application = (XmlElement)manifest.SelectSingleNode("application");
		application.SetAttribute("requestLegacyExternalStorage", Android, "true");

		bool hasSkip = false;
		foreach (XmlNode n in application.SelectNodes("meta-data"))
		{
			XmlElement e = (XmlElement)n;
			if (e.GetAttribute("name", Android) == "unityplayer.SkipPermissionsDialog")
			{
				e.SetAttribute("value", Android, "true");
				hasSkip = true;
			}
		}
		if (!hasSkip)
		{
			XmlElement meta = doc.CreateElement("meta-data");
			meta.SetAttribute("name", Android, "unityplayer.SkipPermissionsDialog");
			meta.SetAttribute("value", Android, "true");
			application.AppendChild(meta);
		}

		doc.Save(manifestPath);
		Debug.Log("[CollectionBuild] Android manifest: storage permissions and Documents saving set up");
	}

	private static void Permission(XmlDocument doc, XmlElement manifest, string name, string maxSdk, bool ignoreScopedStorageLint)
	{
		XmlElement found = null;
		foreach (XmlNode n in manifest.SelectNodes("uses-permission"))
		{
			XmlElement e = (XmlElement)n;
			if (e.GetAttribute("name", Android) == name)
			{
				found = e;
			}
		}
		if (found == null)
		{
			found = doc.CreateElement("uses-permission");
			found.SetAttribute("name", Android, name);
			manifest.InsertBefore(found, manifest.FirstChild);
		}
		if (maxSdk != null)
		{
			found.SetAttribute("maxSdkVersion", Android, maxSdk);
			// another library asking for the same permission without a limit must not lift it
			found.SetAttribute("replace", Tools, "android:maxSdkVersion");
		}
		if (ignoreScopedStorageLint)
		{
			found.SetAttribute("ignore", Tools, "ScopedStorage");
		}
	}
}
