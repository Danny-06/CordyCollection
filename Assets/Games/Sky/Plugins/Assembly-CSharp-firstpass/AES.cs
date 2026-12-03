using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

public class AES
{
	private static void print(string msg)
	{
		Debug.Log(msg);
	}

	private static void print(byte[] data, int max = -1)
	{
		string text = "[byte]: [";
		for (int i = 0; i < data.Length && (max == -1 || i < max); i++)
		{
			text = text + (sbyte)data[i] + ", ";
		}
		text += "]";
		print(text);
	}

	private static void printLast(byte[] data, int last)
	{
		string text = "[byte last]: [";
		for (int i = data.Length - last; i < data.Length; i++)
		{
			text = text + (sbyte)data[i] + ", ";
		}
		text += "]";
		print(text);
	}

	private static byte[] Pad(byte[] data, int size)
	{
		byte[] array = new byte[size];
		for (int i = 0; i < size; i++)
		{
			array[i] = 0;
		}
		int length = ((data.Length > 32) ? size : data.Length);
		Array.Copy(data, array, length);
		return array;
	}

	private static byte[] GenKeyFromString(string data, int size)
	{
		return Pad(Encoding.UTF8.GetBytes(data), size);
	}

	private static RijndaelManaged GetAES()
	{
		RijndaelManaged rijndaelManaged = new RijndaelManaged();
		rijndaelManaged.KeySize = 128;
		rijndaelManaged.BlockSize = 128;
		rijndaelManaged.Mode = CipherMode.CBC;
		rijndaelManaged.Padding = PaddingMode.Zeros;
		return rijndaelManaged;
	}

	public static byte[] Encrypt(byte[] data, byte[] key, byte[] iv)
	{
		print(data, 32);
		printLast(data, 32);
		RijndaelManaged aES = GetAES();
		aES.Key = key;
		aES.IV = iv;
		MemoryStream memoryStream = null;
		try
		{
			ICryptoTransform transform = aES.CreateEncryptor(aES.Key, aES.IV);
			memoryStream = new MemoryStream();
			using (CryptoStream output = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write))
			{
				using (BinaryWriter binaryWriter = new BinaryWriter(output))
				{
					binaryWriter.Write(data);
				}
			}
		}
		catch (Exception ex)
		{
			print("error in encryption" + ex);
		}
		finally
		{
		}
		return memoryStream.ToArray();
	}

	public static byte[] Decrypt(byte[] data, byte[] key, byte[] iv)
	{
		RijndaelManaged aES = GetAES();
		aES.Key = key;
		aES.IV = iv;
		List<byte> list = new List<byte>();
		try
		{
			ICryptoTransform transform = aES.CreateDecryptor(aES.Key, aES.IV);
			using (MemoryStream stream = new MemoryStream(data))
			{
				using (CryptoStream cryptoStream = new CryptoStream(stream, transform, CryptoStreamMode.Read))
				{
					for (int num = cryptoStream.ReadByte(); num != -1; num = cryptoStream.ReadByte())
					{
						list.Add((byte)num);
					}
				}
			}
		}
		catch (Exception ex)
		{
			print("error in decryption" + ex);
		}
		finally
		{
		}
		return list.ToArray();
	}

	public static byte[] Decrypt(Stream data, int dataSize, byte[] key, byte[] iv)
	{
		RijndaelManaged aES = GetAES();
		aES.Key = key;
		aES.IV = iv;
		List<byte> list = new List<byte>();
		try
		{
			ICryptoTransform transform = aES.CreateDecryptor(aES.Key, aES.IV);
			using (CryptoStream cryptoStream = new CryptoStream(data, transform, CryptoStreamMode.Read))
			{
				for (int num = cryptoStream.ReadByte(); num != -1; num = cryptoStream.ReadByte())
				{
					list.Add((byte)num);
				}
			}
		}
		catch (Exception ex)
		{
			print("error in decryption" + ex);
		}
		finally
		{
		}
		byte[] array = new byte[dataSize];
		for (int i = 0; i < dataSize; i++)
		{
			array[i] = list[i];
		}
		return array;
	}

	public static void Test()
	{
		string s = "Here is some data to encrypt!";
		byte[] key = GenKeyFromString("masaki nomura", 32);
		byte[] iv = GenKeyFromString("another key3", 16);
		byte[] bytes = Encoding.UTF8.GetBytes(s);
		bytes = Encrypt(bytes, key, iv);
		print(bytes);
		bytes = Decrypt(bytes, key, iv);
		print(bytes);
		print(Encoding.UTF8.GetString(bytes));
	}

	public static void EncryptAPK()
	{
		try
		{
			string text = "Here is some data to encrypt!";
			RijndaelManaged rijndaelManaged = new RijndaelManaged();
			rijndaelManaged.KeySize = 128;
			rijndaelManaged.BlockSize = 128;
			rijndaelManaged.Mode = CipherMode.CBC;
			rijndaelManaged.Padding = PaddingMode.Zeros;
			print("key size: " + rijndaelManaged.KeySize);
			print("block size: " + rijndaelManaged.BlockSize);
			print("iv size: " + rijndaelManaged.IV.Length);
			print("pad: " + rijndaelManaged.Padding);
			rijndaelManaged.Key = GenKeyFromString("masaki nomura", 32);
			rijndaelManaged.IV = GenKeyFromString("another key3", 16);
			print(rijndaelManaged.Key);
			print(rijndaelManaged.IV);
			byte[] array = encryptStringToBytes_AES(rijndaelManaged, text);
			print(array);
			string text2 = decryptStringFromBytes_AES(rijndaelManaged, array);
			print("Original:   " + text);
			print("Round Trip: " + text2);
		}
		catch (Exception ex)
		{
			print("Error: " + ex.Message);
		}
	}

	private static byte[] encryptStringToBytes_AES(RijndaelManaged aes, string plainText)
	{
		MemoryStream memoryStream = null;
		try
		{
			ICryptoTransform transform = aes.CreateEncryptor(aes.Key, aes.IV);
			memoryStream = new MemoryStream();
			using (CryptoStream stream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write))
			{
				using (StreamWriter streamWriter = new StreamWriter(stream))
				{
					streamWriter.Write(plainText);
				}
			}
		}
		finally
		{
		}
		return memoryStream.ToArray();
	}

	private static string decryptStringFromBytes_AES(RijndaelManaged aes, byte[] cipherText)
	{
		string text = null;
		try
		{
			ICryptoTransform transform = aes.CreateDecryptor(aes.Key, aes.IV);
			using (MemoryStream stream = new MemoryStream(cipherText))
			{
				using (CryptoStream stream2 = new CryptoStream(stream, transform, CryptoStreamMode.Read))
				{
					using (StreamReader streamReader = new StreamReader(stream2))
					{
						return streamReader.ReadToEnd();
					}
				}
			}
		}
		finally
		{
		}
	}
}
