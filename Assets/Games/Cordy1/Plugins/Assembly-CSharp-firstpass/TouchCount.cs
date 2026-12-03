using UnityEngine;

public class TouchCount : MonoBehaviour
{
	private GUIText mText;

	private void Start()
	{
		mText = GetComponent<GUIText>();
	}

	private void Update()
	{
		string text = "Count: " + GameInput.touchCount;
		for (int i = 0; i < GameInput.touchCount; i++)
		{
			text = text + " id: " + GameInput.GetTouch(i).fingerId;
		}
		mText.text = text;
	}
}
