using UnityEngine;

public class ChromeCalls : MonoBehaviour
{
	public GUIStyle style;

	public Texture2D fullScreen;

	public Texture2D windowed;

	private static ChromeCalls sInst;

	public bool isInitialized;

	public GAEData[] data;

	public static ChromeCalls Inst
	{
		get
		{
			Debug.Log("HIIHIHIHIHIHIHIHIH");
			if (!sInst)
			{
				new GameObject("ChromeCalls(Clone)").AddComponent<ChromeCalls>();
			}
			return sInst;
		}
	}
}
