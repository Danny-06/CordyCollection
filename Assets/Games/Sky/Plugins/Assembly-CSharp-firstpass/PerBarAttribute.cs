using System;
using System.Collections.Generic;
using System.Reflection;

[AttributeUsage(AttributeTargets.Field)]
public class PerBarAttribute : Attribute
{
	public static IEnumerable<FieldInfo> ListPerBarFieldsInClass(Type classType)
	{
		if (classType == null)
		{
			yield break;
		}
		FieldInfo[] fields = classType.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (FieldInfo field in fields)
		{
			object[] customAttributes = field.GetCustomAttributes(true);
			foreach (object attribute in customAttributes)
			{
				if (attribute is PerBarAttribute)
				{
					yield return field;
				}
			}
		}
	}
}
