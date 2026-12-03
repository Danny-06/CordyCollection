using System.Collections;
using System.Text;
using UnityEngine;

public class EncryptedIO<S> : IStorageIO<S> where S : IStorable
{
	private class Keys
	{
		public byte[] key;

		public byte[] iv;
	}

	private static Keys GenerateKeys()
	{
		byte[] bytes = Encoding.UTF8.GetBytes(JavaHelper.DeviceID);
		byte[] bytes2 = Encoding.UTF8.GetBytes("SilvertreeMediaCordy");
		Keys keys = new Keys();
		keys.key = new byte[32];
		keys.iv = new byte[16];
		int num = 0;
		for (int i = 0; i < keys.key.Length; i++)
		{
			keys.key[i] = bytes[num];
			num++;
			if (num >= bytes.Length)
			{
				num = 0;
			}
		}
		num = 0;
		for (int j = 0; j < keys.iv.Length; j++)
		{
			keys.iv[j] = bytes2[num];
			num++;
			if (num >= bytes2.Length)
			{
				num = 0;
			}
		}
		return keys;
	}

	public override bool DoesFileExist(string path)
	{
		path = CleanUpPath(path);
		if (PortCompat.HasAndroidBridge)
		{
			return AndroidFile.DoesGameDataExist(path);
		}
		return ScopedPrefs.HasKey(path + "_json");
	}

	private string CleanUpPath(string path)
	{
		return path.Replace("/", "_");
	}

	public override IEnumerator Read(string path, S data)
	{
		if (!DoesFileExist(path))
		{
			mHandle._SetResult(StorageHandle.Result.ERROR);
			yield break;
		}
		path = CleanUpPath(path);
		string json = string.Empty;
		if (PortCompat.HasAndroidBridge)
		{
			byte[] bData = AndroidFile.LoadGameData(path);
			json = Encoding.UTF8.GetString(bData);
		}
		else
		{
			json = ScopedPrefs.GetString(path + "_json");
		}
		if (DecodeFromJson(json, data))
		{
			mHandle._SetResult(StorageHandle.Result.ERROR);
			yield break;
		}
		yield return null;
		mHandle._SetResult(StorageHandle.Result.OK);
	}

	public override IEnumerator Write(string path, S data)
	{
		path = CleanUpPath(path);
		string json = EncodeToJson(data);
		yield return null;
		if (json == string.Empty)
		{
			mHandle._SetResult(StorageHandle.Result.ERROR);
			yield break;
		}
		if (PortCompat.HasAndroidBridge)
		{
			AndroidFile.SaveGameData(path, Encoding.UTF8.GetBytes(json));
		}
		else
		{
			ScopedPrefs.SetString(path + "_json", json);
			ScopedPrefs.Save();
		}
		mHandle._SetResult(StorageHandle.Result.OK);
	}
}
