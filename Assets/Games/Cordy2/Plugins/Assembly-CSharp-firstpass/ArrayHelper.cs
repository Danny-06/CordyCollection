using System;

public static class ArrayHelper
{
	public static T[] Create<T>(int length)
	{
		return new T[length];
	}

	public static void Add<T>(ref T[] array, T newElement)
	{
		T[] array2 = Create<T>(array.Length + 1);
		Array.Copy(array, 0, array2, 0, array.Length);
		array2[array2.Length - 1] = newElement;
		array = array2;
	}

	public static void Remove<T>(ref T[] array, T element)
	{
		int num = Array.IndexOf(array, element);
		if (num != -1)
		{
			RemoveAt(ref array, num);
		}
	}

	public static void Insert<T>(ref T[] array, int index, T newElement)
	{
		T[] array2 = Create<T>(array.Length + 1);
		Array.Copy(array, 0, array2, 0, index);
		array2[index] = newElement;
		Array.Copy(array, index, array2, index + 1, array.Length - index);
		array = array2;
	}

	public static void RemoveAt<T>(ref T[] array, int index)
	{
		int length = array.Length - 1;
		T[] array2 = Create<T>(length);
		Array.Copy(array, 0, array2, 0, index);
		Array.Copy(array, index + 1, array2, index, array2.Length - index);
		array = array2;
	}

	public static void AddRange<T>(ref T[] array, T[] newElements)
	{
		if (newElements.Length != 0)
		{
			T[] array2 = Create<T>(array.Length + newElements.Length);
			Array.Copy(array, 0, array2, 0, array.Length);
			Array.Copy(newElements, 0, array2, array.Length, newElements.Length);
			array = array2;
		}
	}

	public static bool Contains<T>(T[] array, T element) where T : class
	{
		foreach (T val in array)
		{
			if (val == element)
			{
				return true;
			}
		}
		return false;
	}

	public static void AddIfUnique<T>(ref T[] array, T newElement) where T : class
	{
		if (!Contains(array, newElement))
		{
			Add(ref array, newElement);
		}
	}

	public static T[] Add2<T>(T[] array, T newElement)
	{
		T[] array2 = Create<T>(array.Length + 1);
		Array.Copy(array, 0, array2, 0, array.Length);
		array2[array2.Length - 1] = newElement;
		return array2;
	}

	public static T[] Remove2<T>(T[] array, T element)
	{
		int num = Array.IndexOf(array, element);
		if (num != -1)
		{
			return RemoveAt2(array, num);
		}
		return array;
	}

	public static T[] Insert2<T>(T[] array, int index, T newElement)
	{
		T[] array2 = Create<T>(array.Length + 1);
		Array.Copy(array, 0, array2, 0, index);
		array2[index] = newElement;
		Array.Copy(array, index, array2, index + 1, array.Length - index);
		return array2;
	}

	public static T[] RemoveAt2<T>(T[] array, int index)
	{
		int length = array.Length - 1;
		T[] array2 = Create<T>(length);
		Array.Copy(array, 0, array2, 0, index);
		Array.Copy(array, index + 1, array2, index, array2.Length - index);
		return array2;
	}

	public static T[] AddRange2<T>(T[] array, T[] newElements)
	{
		if (newElements.Length != 0)
		{
			T[] array2 = Create<T>(array.Length + newElements.Length);
			Array.Copy(array, 0, array2, 0, array.Length);
			Array.Copy(newElements, 0, array2, array.Length, newElements.Length);
			return array2;
		}
		return array;
	}
}
