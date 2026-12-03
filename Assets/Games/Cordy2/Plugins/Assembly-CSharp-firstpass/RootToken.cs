using UnityEngine;

public class RootToken : ReloadableMonoBehaviour
{
	public Transform root;

	public new string name;

	public static RootToken FindLevelToken(string name)
	{
		Object[] array = Object.FindObjectsOfType(typeof(RootToken));
		for (int i = 0; i < array.Length; i++)
		{
			RootToken rootToken = (RootToken)array[i];
			if (rootToken.name == name)
			{
				return rootToken;
			}
		}
		return null;
	}
}
