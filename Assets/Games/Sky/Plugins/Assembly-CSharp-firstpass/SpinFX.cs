using UnityEngine;

public class SpinFX : MonoBehaviour
{
	public Vector3 localAxis = Vector3.forward;

	public float degreesPerSecond = 90f;

	public TimeCategory timeType;

	public bool disableInLiteMode = true;

	private Renderer mRenderer;

	private Transform mRoot;

	private void Start()
	{
		mRenderer = GetComponentInChildren<Renderer>();
		mRoot = base.transform;
	}

	private void Update()
	{
		if ((Options.Inst == null || Options.Inst.graphicSetting == GraphicSetting.High || !disableInLiteMode) && (mRenderer == null || mRenderer.isVisible))
		{
			mRoot.Rotate(localAxis, degreesPerSecond * RealTime.DeltaFor(timeType));
		}
	}
}
