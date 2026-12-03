using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

[Serializable]
public sealed class CsvFile
{
	public readonly List<string> Headers = new List<string>();

	public readonly CsvRecords Records = new CsvRecords();

	public int HeaderCount
	{
		get
		{
			return Headers.Count;
		}
	}

	public int RecordCount
	{
		get
		{
			return Records.Count;
		}
	}

	public CsvRecord this[int recordIndex]
	{
		get
		{
			if (recordIndex > Records.Count - 1)
			{
				throw new IndexOutOfRangeException(string.Format("There is no record at index {0}.", recordIndex));
			}
			return Records[recordIndex];
		}
	}

	public string this[int recordIndex, int fieldIndex]
	{
		get
		{
			if (recordIndex > Records.Count - 1)
			{
				throw new IndexOutOfRangeException(string.Format("There is no record at index {0}.", recordIndex));
			}
			CsvRecord csvRecord = Records[recordIndex];
			if (fieldIndex > csvRecord.Fields.Count - 1)
			{
				throw new IndexOutOfRangeException(string.Format("There is no field at index {0} in record {1}.", fieldIndex, recordIndex));
			}
			return csvRecord.Fields[fieldIndex];
		}
		set
		{
			if (recordIndex > Records.Count - 1)
			{
				throw new IndexOutOfRangeException(string.Format("There is no record at index {0}.", recordIndex));
			}
			CsvRecord csvRecord = Records[recordIndex];
			if (fieldIndex > csvRecord.Fields.Count - 1)
			{
				throw new IndexOutOfRangeException(string.Format("There is no field at index {0}.", fieldIndex));
			}
			csvRecord.Fields[fieldIndex] = value;
		}
	}

	public string this[int recordIndex, string fieldName]
	{
		get
		{
			if (recordIndex > Records.Count - 1)
			{
				throw new IndexOutOfRangeException(string.Format("There is no record at index {0}.", recordIndex));
			}
			CsvRecord csvRecord = Records[recordIndex];
			int num = -1;
			for (int i = 0; i < Headers.Count; i++)
			{
				if (string.Compare(Headers[i], fieldName) == 0)
				{
					num = i;
					break;
				}
			}
			if (num == -1)
			{
				throw new ArgumentException(string.Format("There is no field header with the name '{0}'", fieldName));
			}
			if (num > csvRecord.Fields.Count - 1)
			{
				throw new IndexOutOfRangeException(string.Format("There is no field at index {0} in record {1}.", num, recordIndex));
			}
			return csvRecord.Fields[num];
		}
		set
		{
			if (recordIndex > Records.Count - 1)
			{
				throw new IndexOutOfRangeException(string.Format("There is no record at index {0}.", recordIndex));
			}
			CsvRecord csvRecord = Records[recordIndex];
			int num = -1;
			for (int i = 0; i < Headers.Count; i++)
			{
				if (string.Compare(Headers[i], fieldName) == 0)
				{
					num = i;
					break;
				}
			}
			if (num == -1)
			{
				throw new ArgumentException(string.Format("There is no field header with the name '{0}'", fieldName));
			}
			if (num > csvRecord.Fields.Count - 1)
			{
				throw new IndexOutOfRangeException(string.Format("There is no field at index {0} in record {1}.", num, recordIndex));
			}
			csvRecord.Fields[num] = value;
		}
	}

	public void Populate(string filePath, bool hasHeaderRow)
	{
		Populate(filePath, null, hasHeaderRow, false);
	}

	public void Populate(string filePath, bool hasHeaderRow, bool trimColumns)
	{
		Populate(filePath, null, hasHeaderRow, trimColumns);
	}

	public void Populate(string filePath, Encoding encoding, bool hasHeaderRow, bool trimColumns)
	{
		CsvReader csvReader = new CsvReader(filePath, encoding);
		csvReader.HasHeaderRow = hasHeaderRow;
		csvReader.TrimColumns = trimColumns;
		using (CsvReader reader = csvReader)
		{
			PopulateCsvFile(reader);
		}
	}

	public void Populate(Stream stream, bool hasHeaderRow)
	{
		Populate(stream, null, hasHeaderRow, false);
	}

	public void Populate(Stream stream, bool hasHeaderRow, bool trimColumns)
	{
		Populate(stream, null, hasHeaderRow, trimColumns);
	}

	public void Populate(Stream stream, Encoding encoding, bool hasHeaderRow, bool trimColumns)
	{
		CsvReader csvReader = new CsvReader(stream, encoding);
		csvReader.HasHeaderRow = hasHeaderRow;
		csvReader.TrimColumns = trimColumns;
		using (CsvReader reader = csvReader)
		{
			PopulateCsvFile(reader);
		}
	}

	public void Populate(bool hasHeaderRow, string csvContent)
	{
		Populate(hasHeaderRow, csvContent, null, false);
	}

	public void Populate(bool hasHeaderRow, string csvContent, bool trimColumns)
	{
		Populate(hasHeaderRow, csvContent, null, trimColumns);
	}

	public void Populate(bool hasHeaderRow, string csvContent, Encoding encoding, bool trimColumns)
	{
		CsvReader csvReader = new CsvReader(encoding, csvContent);
		csvReader.HasHeaderRow = hasHeaderRow;
		csvReader.TrimColumns = trimColumns;
		using (CsvReader reader = csvReader)
		{
			PopulateCsvFile(reader);
		}
	}

	private void PopulateCsvFile(CsvReader reader)
	{
		Headers.Clear();
		Records.Clear();
		bool flag = false;
		while (reader.ReadNextRecord())
		{
			if (reader.HasHeaderRow && !flag)
			{
				reader.Fields.ForEach((string field) =>
				{
					Headers.Add(field);
				});
				flag = true;
				continue;
			}
			CsvRecord record = new CsvRecord();
			reader.Fields.ForEach((string field) =>
			{
				record.Fields.Add(field);
			});
			Records.Add(record);
		}
	}
}
