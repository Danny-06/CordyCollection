using UnityEngine;

public class SpinFX : ReloadableMonoBehaviour
{
	public Vector3 localAxis = Vector3.forward;

	public float degreesPerSecond = 90f;

	public TimeCategory timeType = TimeCategory.Game;

	private Transform mRoot;

	private Quaternion mPrevLocalRotation;

	private void Start()
	{
		mRoot = base.transform;
		mPrevLocalRotation = mRoot.localRotation;
	}

	private void Update()
	{
		mPrevLocalRotation = Quaternion.AngleAxis(degreesPerSecond * RealTime.DeltaFor(timeType), localAxis) * mPrevLocalRotation;
		mRoot.localRotation = mPrevLocalRotation;
	}
}
