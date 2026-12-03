using System;
using System.Collections.Generic;
using UnityEngine;

public class AdHocDictionary<TKey, TValue>
{
	[SerializeField]
	private List<TKey> keys;

	[SerializeField]
	private List<TValue> values;

	public object this[TKey key]
	{
		get
		{
			return values[keys.IndexOf(key)];
		}
		set
		{
			int num = keys.IndexOf(key);
			if (num == -1)
			{
				keys.Add(key);
				values.Add((TValue)value);
			}
			else
			{
				values[num] = (TValue)value;
			}
		}
	}

	public List<TKey> Keys
	{
		get
		{
			return keys;
		}
	}

	public List<TValue> Values
	{
		get
		{
			return values;
		}
	}

	public int Count
	{
		get
		{
			return keys.Count;
		}
	}

	public AdHocDictionary(List<TKey> keys, List<TValue> values)
	{
		this.keys = keys;
		this.values = values;
	}

	public AdHocDictionary()
	{
		keys = new List<TKey>();
		values = new List<TValue>();
	}

	public AdHocDictionary(AdHocDictionary<TKey, TValue> copy)
	{
		keys = new List<TKey>(copy.keys);
		values = new List<TValue>(copy.values);
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		int num = keys.IndexOf(key);
		if (num != -1)
		{
			value = values[num];
			return true;
		}
		value = default(TValue);
		return false;
	}

	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		int count = keys.Count;
		for (int i = 0; i < count; i++)
		{
			yield return new KeyValuePair<TKey, TValue>(keys[i], values[i]);
		}
	}

	public void Clear()
	{
		keys.Clear();
		values.Clear();
	}

	public bool ContainsKey(TKey key)
	{
		return keys.IndexOf(key) != -1;
	}

	public bool ContainsValue(TValue value)
	{
		return values.IndexOf(value) != -1;
	}

	public void Add(TKey key, TValue value)
	{
		if (ContainsKey(key))
		{
			throw new ArgumentException(string.Concat("An element with the same key (\"", key, "\") already exists in the AdHocDictionary."));
		}
		keys.Add(key);
		values.Add(value);
	}

	public void Remove(TKey key)
	{
		int num = keys.IndexOf(key);
		if (num != -1)
		{
			keys.RemoveAt(num);
			values.RemoveAt(num);
		}
	}
}
