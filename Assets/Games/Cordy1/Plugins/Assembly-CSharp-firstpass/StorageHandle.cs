using System.Collections;
using UnityEngine;

public class StorageHandle : IEnumerator
{
	public enum Result
	{
		UNKNOWN = 0,
		OK = 1,
		ERROR = 2
	}

	private Result mResult;

	private IEnumerator mIOProcess;

	public object Current
	{
		get
		{
			return mIOProcess.Current;
		}
	}

	public bool MoveNext()
	{
		if (mIOProcess == null)
		{
			Debug.LogError("io process is null");
			return false;
		}
		return mIOProcess.MoveNext();
	}

	public void Reset()
	{
		Debug.LogError("Reset is not supported");
	}

	public Result GetResult()
	{
		return mResult;
	}

	public void _SetResult(Result result)
	{
		mResult = result;
	}

	public void _SetIOProcess(IEnumerator process)
	{
		mIOProcess = process;
	}
}
