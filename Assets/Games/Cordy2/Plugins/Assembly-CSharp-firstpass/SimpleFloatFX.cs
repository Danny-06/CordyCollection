using UnityEngine;

public class SimpleFloatFX : ReloadableMonoBehaviour
{
	public float rate = 1f;

	public float factor = 1f;

	public float phase;

	public bool globalTranslation;

	public Vector3 axis = Vector3.up;

	public TimeCategory timeType = TimeCategory.Game;

	private Transform mRoot;

	private Vector3 mOrigPosition;

	private Vector3 mPrevPosition;

	private bool mPaused;

	private void Pause(Dispatcher sender)
	{
		mPaused = true;
	}

	private void Unpause(Dispatcher sender)
	{
		mPaused = false;
	}

	private void Start()
	{
		mRoot = base.transform;
		mOrigPosition = ((!globalTranslation) ? mRoot.localPosition : mRoot.position);
		mPrevPosition = mOrigPosition;
		mPaused = false;
	}

	private void Update()
	{
		if (!mPaused)
		{
			Vector3 vector = ((!globalTranslation) ? mRoot.localPosition : mRoot.position);
			if (globalTranslation)
			{
				mOrigPosition += vector - mPrevPosition;
			}
			Vector3 vector2 = mOrigPosition + axis * (Mathf.Sin(rate * RealTime.TimeFor(timeType) + phase) * factor);
			if (globalTranslation)
			{
				mRoot.position = mRoot.position * 0.9f + vector2 * 0.1f;
			}
			else
			{
				mRoot.localPosition = mRoot.localPosition * 0.9f + vector2 * 0.1f;
			}
			if (globalTranslation)
			{
				mPrevPosition = vector;
			}
		}
	}
}
