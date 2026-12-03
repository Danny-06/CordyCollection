using System;
using UnityEngine;

public class SkyFogFX : ReloadableMonoBehaviour
{
	[Serializable]
	public class Fog
	{
		public float height = 1000f;

		public Color color = Color.white;

		public float startDistance = 20f;

		public float endDistance = 300f;
	}

	public Fog[] fogPoints;

	private void Start()
	{
		RenderSettings.fogMode = FogMode.Linear;
		InvokeRepeating("OccasionalUpdate", 0f, 0.125f);
	}

	private void OccasionalUpdate()
	{
		Fog fog = null;
		Fog fog2 = null;
		float sourceTo = 0f;
		float sourceFrom = 0f;
		float y = Cordy.Inst.Root.localPosition.y;
		float num = 0f;
		float num2 = 0f;
		for (int i = 0; i < fogPoints.Length; i++)
		{
			Fog fog3 = fogPoints[i];
			num2 += fog3.height;
			if (num2 >= y)
			{
				if (fog != null)
				{
					fog2 = fog3;
					break;
				}
				fog = fog3;
				sourceTo = num2;
				sourceFrom = num;
			}
			num += fog3.height;
		}
		if (fog != null)
		{
			float t = MathUtil.Rescale(y, sourceFrom, sourceTo, 0f, 1f);
			if (fog2 == null)
			{
				RenderSettings.fogColor = fog.color;
				RenderSettings.fogEndDistance = fog.endDistance;
				RenderSettings.fogStartDistance = fog.startDistance;
			}
			else
			{
				RenderSettings.fogColor = MathUtil.Lerp(fog.color, fog2.color, t);
				RenderSettings.fogEndDistance = MathUtil.Lerp(fog.endDistance, fog2.endDistance, t);
				RenderSettings.fogStartDistance = MathUtil.Lerp(fog.startDistance, fog2.startDistance, t);
			}
		}
	}
}
