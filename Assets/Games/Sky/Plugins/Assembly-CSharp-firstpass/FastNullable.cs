using System;

public struct FastNullable<T> where T : struct
{
	[NonSerialized]
	public bool HasValue;

	[NonSerialized]
	public T Value;

	public FastNullable(T v)
	{
		Value = v;
		HasValue = true;
	}

	public FastNullable(FastNullable<T> v)
	{
		Value = v.Value;
		HasValue = v.HasValue;
	}

	public static implicit operator T(FastNullable<T> v)
	{
		return v.Value;
	}

	public static implicit operator FastNullable<T>(T v)
	{
		return new FastNullable<T>(v);
	}
}
