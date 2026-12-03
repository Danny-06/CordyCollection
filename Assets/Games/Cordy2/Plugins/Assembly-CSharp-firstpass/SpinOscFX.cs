using UnityEngine;

public class SpinOscFX : ReloadableMonoBehaviour
{
	public Vector3 localAxis = Vector3.forward;

	public float sweepsPerSecond = 1f;

	public float angleRange = 30f;

	public float phase;

	public TimeCategory timeType = TimeCategory.Game;

	public bool disableInLiteMode;

	private float mTime;

	private Quaternion mOrigRotation;

	private Transform mRoot;

	private void Start()
	{
		mRoot = base.transform;
		mOrigRotation = mRoot.localRotation;
		mTime = phase;
	}

	private void Update()
	{
		if (Options.Inst == null || Options.Inst.graphicSetting == GraphicSetting.High || !disableInLiteMode)
		{
			mTime += RealTime.DeltaFor(timeType);
			float angle = Mathf.Sin(mTime * sweepsPerSecond) * angleRange;
			mRoot.localRotation = Quaternion.AngleAxis(angle, localAxis) * mOrigRotation;
		}
	}
}
