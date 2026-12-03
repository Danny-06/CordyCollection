using UnityEngine;

public class SimpleFloatFX : MonoBehaviour
{
	public float rate = 1f;

	public float factor = 1f;

	public float phase;

	public bool sleepWhileOffscreen = true;

	public bool globalTranslation;

	public Vector3 axis = Vector3.up;

	private Transform mRoot;

	private Vector3 mOrigPosition;

	private Vector3 mPrevPosition;

	private Renderer[] renderers;

	private void Start()
	{
		mRoot = base.transform;
		renderers = base.gameObject.GetComponentsInChildren<Renderer>();
		mOrigPosition = ((!globalTranslation) ? mRoot.localPosition : mRoot.position);
		mPrevPosition = mOrigPosition;
	}

	public bool IsVisible()
	{
		Renderer[] array = renderers;
		foreach (Renderer renderer in array)
		{
			if ((bool)renderer && renderer.isVisible)
			{
				return true;
			}
		}
		return false;
	}

	private void Update()
	{
		if (!sleepWhileOffscreen || IsVisible())
		{
			Vector3 vector = ((!globalTranslation) ? mRoot.localPosition : mRoot.position);
			if (globalTranslation)
			{
				mOrigPosition += vector - mPrevPosition;
			}
			Vector3 vector2 = mOrigPosition + axis * (Mathf.Sin(rate * Time.time + phase) * factor);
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
