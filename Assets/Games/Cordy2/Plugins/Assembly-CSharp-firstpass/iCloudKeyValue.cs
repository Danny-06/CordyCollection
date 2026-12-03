using UnityEngine;

public class iCloudKeyValue
{
	public static bool Synchronize()
	{
		return false;
	}

	public static void SetBool(string key, bool value)
	{
		ScopedPrefs.SetInt(key + "icloudt", value ? 1 : 0);
	}

	public static void SetInt(string key, int value)
	{
		ScopedPrefs.SetInt(key + "icloudt", value);
	}

	public static void SetFloat(string key, float value)
	{
		ScopedPrefs.SetFloat(key + "icloudt", value);
	}

	public static void SetString(string key, string value)
	{
		ScopedPrefs.SetString(key + "icloudt", value);
	}

	public static bool GetBool(string key)
	{
		return ScopedPrefs.GetInt(key + "icloudt", 0) == 1;
	}

	public static int GetInt(string key)
	{
		return ScopedPrefs.GetInt(key + "icloudt", 0);
	}

	public static float GetFloat(string key)
	{
		return ScopedPrefs.GetFloat(key + "icloudt", 0f);
	}

	public static string GetString(string key)
	{
		return ScopedPrefs.GetString(key + "icloudt", string.Empty);
	}
}
