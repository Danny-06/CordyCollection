using UnityEngine;

public class AmbientFX : ReloadableMonoBehaviour
{
	public Noise noiseX;

	public Noise noiseY;

	public Noise noiseZ;

	public TimeCategory timeType;

	public float speed = 1f;

	private Renderer mRenderer;

	private Transform mRoot;

	private Vector3 mBasePosition;

	private float mTime;

	private void Start()
	{
		mRoot = base.transform;
		mRenderer = SceneHelper.FastGetComponentInChildren<Renderer>(mRoot);
		mBasePosition = mRoot.localPosition;
	}

	private void Update()
	{
		if (Options.Inst.graphicSetting == GraphicSetting.High && (mRenderer == null || mRenderer.isVisible))
		{
			mTime += speed * RealTime.DeltaFor(timeType);
			Vector3 vector = default(Vector3);
			vector.x = noiseX.Perlin(mTime);
			vector.y = noiseY.Perlin(mTime);
			vector.z = noiseZ.Perlin(mTime);
			mRoot.localPosition = mBasePosition + vector;
		}
	}
}
