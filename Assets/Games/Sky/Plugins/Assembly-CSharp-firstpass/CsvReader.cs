using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

public sealed class CsvReader : IDisposable
{
	private enum Type
	{
		File = 0,
		Stream = 1,
		String = 2
	}

	private FileStream _fileStream;

	private Stream _stream;

	private StreamReader _streamReader;

	private StreamWriter _streamWriter;

	private Stream _memoryStream;

	private Encoding _encoding;

	private readonly StringBuilder _columnBuilder = new StringBuilder(100);

	private readonly Type _type;

	public bool TrimColumns { get; set; }

	public bool HasHeaderRow { get; set; }

	public List<string> Fields { get; private set; }

	public int? FieldCount
	{
		get
		{
			return (Fields == null) ? ((int?)null) : new int?(Fields.Count);
		}
	}

	public CsvReader(string filePath)
	{
		_type = Type.File;
		Initialise(filePath, Encoding.Default);
	}

	public CsvReader(string filePath, Encoding encoding)
	{
		_type = Type.File;
		Initialise(filePath, encoding);
	}

	public CsvReader(Stream stream)
	{
		_type = Type.Stream;
		Initialise(stream, Encoding.Default);
	}

	public CsvReader(Stream stream, Encoding encoding)
	{
		_type = Type.Stream;
		Initialise(stream, encoding);
	}

	public CsvReader(Encoding encoding, string csvContent)
	{
		_type = Type.String;
		Initialise(encoding, csvContent);
	}

	private void Initialise(string filePath, Encoding encoding)
	{
		if (!File.Exists(filePath))
		{
			throw new FileNotFoundException(string.Format("The file '{0}' does not exist.", filePath));
		}
		_fileStream = File.OpenRead(filePath);
		Initialise(_fileStream, encoding);
	}

	private void Initialise(Stream stream, Encoding encoding)
	{
		if (stream == null)
		{
			throw new ArgumentNullException("The supplied stream is null.");
		}
		_stream = stream;
		_stream.Position = 0L;
		_encoding = encoding ?? Encoding.Default;
		_streamReader = new StreamReader(_stream, _encoding);
	}

	private void Initialise(Encoding encoding, string csvContent)
	{
		if (csvContent == null)
		{
			throw new ArgumentNullException("The supplied csvContent is null.");
		}
		_encoding = encoding ?? Encoding.Default;
		_memoryStream = new MemoryStream(csvContent.Length);
		_streamWriter = new StreamWriter(_memoryStream);
		_streamWriter.Write(csvContent);
		_streamWriter.Flush();
		Initialise(_memoryStream, encoding);
	}

	public bool ReadNextRecord()
	{
		Fields = null;
		string text = _streamReader.ReadLine();
		if (text == null)
		{
			return false;
		}
		ParseLine(text);
		return true;
	}

	private void ParseLine(string line)
	{
		Fields = new List<string>();
		bool flag = false;
		bool flag2 = false;
		_columnBuilder.Remove(0, _columnBuilder.Length);
		for (int i = 0; i < line.Length; i++)
		{
			char c = line[i];
			if (!flag && c != ',')
			{
				if (c == '"')
				{
					flag2 = true;
				}
				else
				{
					_columnBuilder.Append(c);
				}
				flag = true;
				continue;
			}
			if (flag2)
			{
				if (c == '"' && ((line.Length > i + 1 && line[i + 1] == ',') || i + 1 == line.Length))
				{
					flag2 = false;
					flag = false;
					i++;
				}
				else if (c == '"' && line.Length > i + 1 && line[i + 1] == '"')
				{
					i++;
				}
			}
			else if (c == ',')
			{
				flag = false;
			}
			if (!flag)
			{
				Fields.Add((!TrimColumns) ? _columnBuilder.ToString() : _columnBuilder.ToString().Trim());
				_columnBuilder.Remove(0, _columnBuilder.Length);
			}
			else
			{
				_columnBuilder.Append(c);
			}
		}
		if (flag)
		{
			Fields.Add((!TrimColumns) ? _columnBuilder.ToString() : _columnBuilder.ToString().Trim());
		}
	}

	public void Dispose()
	{
		if (_streamReader != null)
		{
			_streamReader.Close();
			_streamReader.Dispose();
		}
		if (_streamWriter != null)
		{
			_streamWriter.Close();
			_streamWriter.Dispose();
		}
		if (_memoryStream != null)
		{
			_memoryStream.Close();
			_memoryStream.Dispose();
		}
		if (_fileStream != null)
		{
			_fileStream.Close();
			_fileStream.Dispose();
		}
		if ((_type == Type.String || _type == Type.File) && _stream != null)
		{
			_stream.Close();
			_stream.Dispose();
		}
	}
}
