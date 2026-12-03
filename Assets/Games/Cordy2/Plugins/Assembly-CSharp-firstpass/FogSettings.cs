using UnityEngine;

public class FogSettings : ReloadableMonoBehaviour
{
	public bool fog = true;

	public Color fogColor = new Color(252f / 255f, 0.7305568f, 0.716955f);

	public FogMode fogMode = FogMode.ExponentialSquared;

	public float fogDensity = 0.0035f;

	public float linearFogStart;

	public float linearFogEnd = 300f;

	public void Set(Dispatcher sender = null)
	{
		RenderSettings.fogStartDistance = linearFogStart;
		RenderSettings.fogEndDistance = linearFogEnd;
		RenderSettings.fogDensity = fogDensity;
		RenderSettings.fogMode = fogMode;
		RenderSettings.fogColor = fogColor;
		RenderSettings.fog = fog;
	}

	private void OnEnable()
	{
		Set();
	}
}
