using UnityEngine;

public class AndroidFile
{
	private static AndroidJavaClass sFileIO;

	private static AndroidJavaClass GetFileIO()
	{
		if (sFileIO == null)
		{
			sFileIO = new AndroidJavaClass("com.silvertree.framework.FileIO");
		}
		return sFileIO;
	}

	public static string GetAssetRootDirName()
	{
		return "cordy_asset_data";
	}

	public static string GetSaveDataRoot()
	{
		if (PortCompat.HasAndroidBridge)
		{
			return GetFileIO().CallStatic<string>("GetFileRootDir", new object[0]);
		}
		return string.Empty;
	}

	public static byte[] LoadAsset(string path, bool decrypt = true)
	{
		if (PortCompat.HasAndroidBridge)
		{
			int num = path.IndexOf("/cordy_asset_data/");
			if (num >= 0)
			{
				path = path.Substring(num + "/cordy_asset_data/".Length);
				Debug.Log("relative: " + path);
			}
			return GetFileIO().CallStatic<byte[]>("LoadAsset", new object[2] { path, decrypt });
		}
		Debug.LogError("this is android only function!!!");
		return null;
	}

	public static void SaveGameData(string fileName, byte[] data)
	{
		if (PortCompat.HasAndroidBridge)
		{
			GetFileIO().CallStatic("SaveGameData", fileName, data);
		}
		else
		{
			Debug.LogError("this is android only function!!!");
		}
	}

	public static byte[] LoadGameData(string fileName)
	{
		if (PortCompat.HasAndroidBridge)
		{
			return GetFileIO().CallStatic<byte[]>("LoadGameData", new object[1] { fileName });
		}
		Debug.LogError("this is android only function!!!");
		return null;
	}

	public static byte[] LoadLiteGameData(string fileName)
	{
		if (PortCompat.HasAndroidBridge)
		{
			return GetFileIO().CallStatic<byte[]>("LoadLiteGameData", new object[1] { fileName });
		}
		Debug.LogError("this is android only function!!!");
		return null;
	}

	public static bool DoesGameDataExist(string fileName)
	{
		if (PortCompat.HasAndroidBridge)
		{
			return GetFileIO().CallStatic<bool>("DoesGameDataExist", new object[1] { fileName });
		}
		Debug.LogError("this is android only function!!!");
		return false;
	}

	public static bool DoesLiteGameDataExist(string fileName)
	{
		if (PortCompat.HasAndroidBridge)
		{
			return GetFileIO().CallStatic<bool>("DoesLiteGameDataExist", new object[1] { fileName });
		}
		Debug.LogError("this is android only function!!!");
		return false;
	}
}
