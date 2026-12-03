using System.Collections;
using UnityEngine;

public class OutletFX : ReloadableMonoBehaviour
{
	public const float chargeUpDuration = 0.1f;

	public const float chargeDownDuration = 0.3f;

	public Texture2D litUpTexture;

	public Color emissiveColor = Color.white;

	private Material mMat;

	private void Start()
	{
		Renderer componentInChildren = GetComponentInChildren<Renderer>();
		mMat = new Material(componentInChildren.sharedMaterial);
		componentInChildren.sharedMaterial = mMat;
		Outlet component = GetComponent<Outlet>();
		component.onCharged += (Dispatcher sender) =>
		{
			StartCoroutine(DoCharge());
		};
		component.onIdempotentCharge += ShortCircuit;
	}

	private void ShortCircuit()
	{
		mMat.mainTexture = litUpTexture;
	}

	private IEnumerator DoCharge()
	{
		float duration = 0.1f;
		for (float t = 0f; t < duration; t += RealTime.DeltaTime)
		{
			mMat.SetColor("_Emissive", t / duration * emissiveColor);
			yield return null;
		}
		mMat.SetColor("_Emissive", emissiveColor);
		mMat.mainTexture = litUpTexture;
		duration = 0.3f;
		for (float t2 = 0f; t2 < duration; t2 += RealTime.DeltaTime)
		{
			mMat.SetColor("_Emissive", (1f - t2 / duration) * emissiveColor);
			yield return null;
		}
		mMat.SetColor("_Emissive", Color.black);
	}
}
