using UnityEngine;

public class GenerateStaticBatch
{
	public static void Generate()
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag("StaticRoot");
		int num = array.Length;
		for (int i = 0; i < num; i++)
		{
			StaticBatchingUtility.Combine(array[i]);
		}
	}
}
