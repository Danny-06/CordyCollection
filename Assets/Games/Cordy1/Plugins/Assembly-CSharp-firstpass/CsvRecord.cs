using System;
using System.Collections.Generic;

[Serializable]
public sealed class CsvRecord
{
	public readonly List<string> Fields = new List<string>();

	public int FieldCount
	{
		get
		{
			return Fields.Count;
		}
	}
}
