using System;
using UnityEngine;

[Serializable]
public class SerializablePrimitive
{
	public enum Type
	{
		Int = 0,
		Float = 1,
		String = 2,
		Bool = 3,
		Enum = 4,
		Object = 5,
		Vector2 = 6,
		Vector3 = 7,
		Vector4 = 8,
		Color = 9
	}

	public Type type;

	public int i;

	public float f;

	public string s;

	public bool b;

	public UnityEngine.Object o;

	public Vector2 v2;

	public Vector3 v3;

	public Vector4 v4;

	public Color c;

	public object Get()
	{
		switch (type)
		{
		case Type.Int:
			return i;
		case Type.Float:
			return f;
		case Type.String:
			return s;
		case Type.Bool:
			return b;
		case Type.Enum:
			return i;
		case Type.Object:
			return o;
		case Type.Vector2:
			return v2;
		case Type.Vector3:
			return v3;
		case Type.Vector4:
			return v4;
		case Type.Color:
			return c;
		default:
			return null;
		}
	}

	public void Set(object obj)
	{
		if (obj is float)
		{
			f = (float)obj;
			type = Type.Float;
		}
		if (obj is int)
		{
			i = (int)obj;
			type = Type.Int;
		}
		if (obj is string)
		{
			s = (string)obj;
			type = Type.String;
		}
		if (obj is bool)
		{
			b = (bool)obj;
			type = Type.Bool;
		}
		if (obj is Enum)
		{
			i = (int)obj;
			type = Type.Enum;
		}
		if (obj is UnityEngine.Object || obj == null)
		{
			o = (UnityEngine.Object)obj;
			type = Type.Object;
		}
		if (obj is Color)
		{
			c = (Color)obj;
			type = Type.Color;
		}
		if (obj is Vector2)
		{
			v2 = (Vector2)obj;
			type = Type.Vector2;
		}
		if (obj is Vector3)
		{
			v3 = (Vector3)obj;
			type = Type.Vector3;
		}
		if (obj is Vector4)
		{
			v4 = (Vector4)obj;
			type = Type.Vector4;
		}
	}
}
