using UnityEngine;

public class LogToScreen : MonoBehaviour
{
	public int maxLines = 36;

	private GUIText mText;

	private string[] mBuffers;

	private int mPos;

	private void Start()
	{
		mText = GetComponent<GUIText>();
		mBuffers = new string[maxLines];
		for (int i = 0; i < maxLines; i++)
		{
			mBuffers[i] = string.Empty;
		}
		Application.RegisterLogCallback(HandleLog);
		Object.DontDestroyOnLoad(base.gameObject);
	}

	private void HandleLog(string logString, string stackTrace, LogType type)
	{
		mBuffers[mPos] = logString;
		mPos++;
		if (mPos >= maxLines)
		{
			mPos = 0;
		}
	}

	private void Update()
	{
		mText.text = string.Empty;
		for (int i = mPos; i < maxLines; i++)
		{
			if (mBuffers[i] != string.Empty)
			{
				GUIText gUIText = mText;
				gUIText.text = gUIText.text + mBuffers[i] + "\n";
			}
		}
		for (int j = 0; j < mPos; j++)
		{
			if (mBuffers[j] != string.Empty)
			{
				GUIText gUIText2 = mText;
				gUIText2.text = gUIText2.text + mBuffers[j] + "\n";
			}
		}
	}
}
