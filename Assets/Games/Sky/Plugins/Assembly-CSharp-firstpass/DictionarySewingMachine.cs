using System.Collections.Generic;

public class DictionarySewingMachine
{
	public static Dictionary<OutKey, OutValue> Sew<OutKey, OutValue, InKey, InValue>(List<InKey> keys, List<InValue> values, CustomTypeConverter<OutKey, InKey> keyConverter, CustomTypeConverter<OutValue, InValue> valueConverter)
	{
		if (keys == null || keys.Count == 0)
		{
			return null;
		}
		Dictionary<OutKey, OutValue> dictionary = new Dictionary<OutKey, OutValue>();
		int count = keys.Count;
		for (int i = 0; i < count; i++)
		{
			OutKey val = keyConverter(keys[i]);
			OutValue value = valueConverter(values[i]);
			if (val != null)
			{
				dictionary[val] = value;
			}
		}
		return dictionary;
	}

	public static Dictionary<Key, Value> SimpleSew<Key, Value>(Key[] keys, Value[] values)
	{
		if (keys == null)
		{
			return null;
		}
		Dictionary<Key, Value> dictionary = new Dictionary<Key, Value>();
		int num = keys.Length;
		for (int i = 0; i < num; i++)
		{
			Key val = keys[i];
			Value value = values[i];
			if (val != null)
			{
				dictionary[val] = value;
			}
		}
		return dictionary;
	}
}
