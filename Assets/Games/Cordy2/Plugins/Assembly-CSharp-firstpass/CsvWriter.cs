using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

public sealed class CsvWriter : IDisposable
{
	private StreamWriter _streamWriter;

	private bool _replaceCarriageReturnsAndLineFeedsFromFieldValues = true;

	private string _carriageReturnAndLineFeedReplacement = ",";

	public bool ReplaceCarriageReturnsAndLineFeedsFromFieldValues
	{
		get
		{
			return _replaceCarriageReturnsAndLineFeedsFromFieldValues;
		}
		set
		{
			_replaceCarriageReturnsAndLineFeedsFromFieldValues = value;
		}
	}

	public string CarriageReturnAndLineFeedReplacement
	{
		get
		{
			return _carriageReturnAndLineFeedReplacement;
		}
		set
		{
			_carriageReturnAndLineFeedReplacement = value;
		}
	}

	public void WriteCsv(CsvFile csvFile, string filePath)
	{
		WriteCsv(csvFile, filePath, null);
	}

	public void WriteCsv(CsvFile csvFile, string filePath, Encoding encoding)
	{
		if (File.Exists(filePath))
		{
			File.Delete(filePath);
		}
		using (StreamWriter streamWriter = new StreamWriter(filePath, false, encoding ?? Encoding.Default))
		{
			WriteToStream(csvFile, streamWriter);
			streamWriter.Flush();
			streamWriter.Close();
		}
	}

	public void WriteCsv(CsvFile csvFile, Stream stream)
	{
		WriteCsv(csvFile, stream, null);
	}

	public void WriteCsv(CsvFile csvFile, Stream stream, Encoding encoding)
	{
		stream.Position = 0L;
		_streamWriter = new StreamWriter(stream, encoding ?? Encoding.Default);
		WriteToStream(csvFile, _streamWriter);
		_streamWriter.Flush();
		stream.Position = 0L;
	}

	public string WriteCsv(CsvFile csvFile, Encoding encoding)
	{
		string empty = string.Empty;
		using (MemoryStream memoryStream = new MemoryStream())
		{
			using (StreamWriter streamWriter = new StreamWriter(memoryStream, encoding ?? Encoding.Default))
			{
				WriteToStream(csvFile, streamWriter);
				streamWriter.Flush();
				memoryStream.Position = 0L;
				using (StreamReader streamReader = new StreamReader(memoryStream, encoding ?? Encoding.Default))
				{
					empty = streamReader.ReadToEnd();
					streamWriter.Close();
					streamReader.Close();
					memoryStream.Close();
					return empty;
				}
			}
		}
	}

	private void WriteToStream(CsvFile csvFile, TextWriter writer)
	{
		if (csvFile.Headers.Count > 0)
		{
			WriteRecord(csvFile.Headers, writer);
		}
		csvFile.Records.ForEach((CsvRecord record) =>
		{
			WriteRecord(record.Fields, writer);
		});
	}

	private void WriteRecord(IList<string> fields, TextWriter writer)
	{
		for (int i = 0; i < fields.Count; i++)
		{
			bool flag = fields[i].Contains(",");
			bool flag2 = fields[i].Contains("\"");
			string text = ((!flag2) ? fields[i] : fields[i].Replace("\"", "\"\""));
			if (ReplaceCarriageReturnsAndLineFeedsFromFieldValues && (text.Contains("\r") || text.Contains("\n")))
			{
				flag = true;
				text = text.Replace("\r\n", CarriageReturnAndLineFeedReplacement);
				text = text.Replace("\r", CarriageReturnAndLineFeedReplacement);
				text = text.Replace("\n", CarriageReturnAndLineFeedReplacement);
			}
			writer.Write(string.Format("{0}{1}{0}{2}", (!flag && !flag2) ? string.Empty : "\"", text, (i >= fields.Count - 1) ? string.Empty : ","));
		}
		writer.WriteLine();
	}

	public void Dispose()
	{
		if (_streamWriter != null)
		{
			_streamWriter.Close();
			_streamWriter.Dispose();
		}
	}
}
