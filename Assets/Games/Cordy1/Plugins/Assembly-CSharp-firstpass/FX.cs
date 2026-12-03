using System.Collections;
using UnityEngine;

public class FX
{
	private const float kDuration = 0.25f;

	private const float kDurationInv = 4f;

	private const float kEasingRate = 0.55f;

	public static IEnumerator FlashScreen(Material screen, Texture2D afterImage = null)
	{
		float u = 0f;
		for (float t = 0f; t < 0.25f; t += RealTime.DeltaTime)
		{
			yield return null;
			u = t * 4f;
			u *= u;
			screen.SetColor("_Emissive", new Color(u, u, u));
		}
		if ((bool)afterImage)
		{
			screen.mainTexture = afterImage;
		}
		for (float t = 0f; t < 1f; t += RealTime.DeltaTime)
		{
			yield return null;
			u = 1f - t;
			u = 1f - (u - 1f) * (u - 1f) * (u - 1f) * (u - 1f);
			u *= 0.8f;
			screen.SetColor("_Emissive", new Color(u, u, u));
		}
	}

	public static IEnumerator PowerUpChasis(Material chasis)
	{
		float u = 0f;
		while ((double)u < 1.5)
		{
			u = Ease.Towards(u, 1.6f, 0.55f, RealTime.DeltaTime);
			chasis.SetFloat("_Norm", u);
			yield return null;
		}
		while ((double)u > 1.01)
		{
			u = Ease.Towards(u, 1f, 0.55f, RealTime.DeltaTime);
			chasis.SetFloat("_Norm", u);
			yield return null;
		}
		chasis.SetFloat("_Norm", 1f);
	}
}
