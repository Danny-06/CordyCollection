using UnityEngine;

public class Wide2DFX : MonoBehaviour
{
	public float width = 682f;

	private Transform mScaler;

	private Transform mRoot;

	private void Start()
	{
		mRoot = base.transform;
		mScaler = mRoot;
		while (mScaler != null && mScaler.GetComponent<RescaleScreenFX>() == null)
		{
			mScaler = mScaler.parent;
		}
		Adjust();
	}

	private void Adjust()
	{
		if (mScaler != null)
		{
			float num = width * mScaler.localScale.x;
			float x = 768f / num;
			mRoot.localScale = new Vector3(x, 1f, 1f);
		}
	}
}
