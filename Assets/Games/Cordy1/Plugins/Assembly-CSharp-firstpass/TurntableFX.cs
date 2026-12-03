using UnityEngine;

public class TurntableFX : MonoBehaviour
{
	public float xRotationRate = 1f;

	public float yRotationRate = 1f;

	public float minRotX = -45f;

	public float maxRotX;

	public float easing = 1f;

	private Vector3 mPrevPos;

	private Transform mTform;

	private Vector3 mRot = Vector3.zero;

	private Vector3 mCurr = Vector3.zero;

	private void Start()
	{
		mTform = base.transform;
		mPrevPos = Input.mousePosition;
	}

	private void Update()
	{
		if (GameInput.GetMouseButtonDown(0))
		{
			mPrevPos = Input.mousePosition;
		}
		if (GameInput.GetMouseButton(0))
		{
			Vector3 vector = Input.mousePosition - mPrevPos;
			mRot.x = Mathf.Clamp(mRot.x + xRotationRate * vector.y, minRotX, maxRotX);
			mRot.y += yRotationRate * vector.x;
		}
		mCurr.x = Ease.Towards(mCurr.x, mRot.x, easing);
		mCurr.y = Ease.Towards(mCurr.y, mRot.y, easing);
		mTform.rotation = Quaternion.Euler(new Vector3(0f, mCurr.y, 0f)) * Quaternion.Euler(new Vector3(mCurr.x, 0f, 0f));
		mPrevPos = Input.mousePosition;
	}
}
