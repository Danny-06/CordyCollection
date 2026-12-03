using System;
using System.Collections.Generic;
using UnityEngine;

// Port: the original opened the game's own APK as a zip (ICSharpCode.SharpZipLib) to read resources.csv and
// Bootstrap.assetBundle from assets/cordy_asset_data, optionally decrypting them with keys derived from the
// APK's own files. The shipped data was not encrypted. In this project those files live in
// Assets/Resources/Bootstrap, so the zip reading is gone and ReadAsset hands back the bundled copy.
public class AESFile
{
	public class Keys
	{
		public byte[] key;

		public byte[] iv;
	}

	public static Keys GenerateKeys(List<long> crcs)
	{
		if (crcs.Count < 10)
		{
			Debug.LogError("key file count should be >= 10, was " + crcs.Count);
			return null;
		}
		List<byte> list = new List<byte>();
		for (int i = 0; i < 8; i++)
		{
			byte[] bytes = BitConverter.GetBytes(crcs[i]);
			for (int j = 0; j < 4; j++)
			{
				list.Add(bytes[j]);
			}
		}
		List<byte> list2 = new List<byte>();
		for (int k = 6; k < 10; k++)
		{
			byte[] bytes2 = BitConverter.GetBytes(crcs[k]);
			for (int l = 0; l < 4; l++)
			{
				list2.Add(bytes2[l]);
			}
		}
		Keys keys = new Keys();
		keys.key = list.ToArray();
		keys.iv = list2.ToArray();
		return keys;
	}

	public static byte[] ReadAsset(string path, bool encrypted = true)
	{
		return PortCompat.ReadBundledFile(path);
	}
}
