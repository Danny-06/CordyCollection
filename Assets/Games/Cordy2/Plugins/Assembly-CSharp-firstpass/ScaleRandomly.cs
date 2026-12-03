using UnityEngine;

public class ScaleRandomly : ReloadableMonoBehaviour
{
	public Vector3 minScale = new Vector3(0.8f, 0.8f, 0.8f);

	public Vector3 maxScale = new Vector3(1.2f, 1.2f, 1.2f);

	public bool nonuniformRandomization;

	private Transform root;

	private Vector3 origScale;

	private void Start()
	{
	}

	private void Awake()
	{
		root = base.transform;
		OnAfterWake(true);
	}

	private void OnAfterWake(bool isFirstTime)
	{
		if (isFirstTime)
		{
			origScale = root.localScale;
		}
		Vector3 b;
		if (nonuniformRandomization)
		{
			b = new Vector3(Random.Range(minScale.x, maxScale.x), Random.Range(minScale.y, maxScale.y), Random.Range(minScale.z, maxScale.z));
		}
		else
		{
			float value = Random.value;
			b = new Vector3(MathUtil.Lerp(minScale.x, maxScale.x, value), MathUtil.Lerp(minScale.y, maxScale.y, value), MathUtil.Lerp(minScale.z, maxScale.z, value));
		}
		root.localScale = Vector3.Scale(origScale, b);
	}
}
