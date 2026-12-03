using System;
using System.Text;

internal static class XOR
{
	public static string EncodeTo64(byte[] bytes)
	{
		return Convert.ToBase64String(bytes);
	}

	public static byte[] DecodeFrom64(string encodedData)
	{
		return Convert.FromBase64String(encodedData);
	}

	public static string Encode(string textToEncrypt, string key)
	{
		StringBuilder stringBuilder = new StringBuilder(textToEncrypt);
		byte[] array = new byte[textToEncrypt.Length];
		int length = key.Length;
		int num = 0;
		for (int i = 0; i < textToEncrypt.Length; i++)
		{
			int num2 = key[num];
			num++;
			if (num >= length)
			{
				num = 0;
			}
			int num3 = stringBuilder[i];
			array[i] = (byte)(num3 ^ num2);
		}
		return EncodeTo64(array);
	}

	public static string Decode(string textToDecrypt, string key)
	{
		byte[] array = DecodeFrom64(textToDecrypt);
		StringBuilder stringBuilder = new StringBuilder(array.Length);
		int length = key.Length;
		int num = 0;
		for (int i = 0; i < array.Length; i++)
		{
			int num2 = key[num];
			num++;
			if (num >= length)
			{
				num = 0;
			}
			char value = (char)(array[i] ^ num2);
			stringBuilder.Append(value);
		}
		return stringBuilder.ToString();
	}
}
