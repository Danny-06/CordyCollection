using System.Collections;
using UnityEngine;

public class WindmillFX : MonoBehaviour
{
	public Color dimColor = Color.white;

	public Transform rotor;

	private Renderer[] mRenderers;

	public void GoBright(Dispatcher sender)
	{
		StartCoroutine(DoBright());
	}

	public void StartMill(Dispatcher sender)
	{
		StartCoroutine(DoMill());
		ZapFX[] componentsInChildren = GetComponentsInChildren<ZapFX>();
		foreach (ZapFX zapFX in componentsInChildren)
		{
			zapFX.Zap(null);
		}
	}

	private void Start()
	{
		mRenderers = GetComponentsInChildren<MeshRenderer>();
		for (int i = 0; i < mRenderers.Length; i++)
		{
			Material material = new Material(mRenderers[i].sharedMaterial);
			mRenderers[i].sharedMaterial = material;
			Material material2 = material;
			material2.color = dimColor;
		}
	}

	private IEnumerator DoBright()
	{
		for (float t = 0f; t < 2f; t += RealTime.DeltaTime)
		{
			Color c = Color.Lerp(dimColor, Color.white, t / 2f);
			for (int i = 0; i < mRenderers.Length; i++)
			{
				mRenderers[i].sharedMaterial.color = c;
			}
			yield return null;
		}
	}

	private IEnumerator DoMill()
	{
		float speed = 0f;
		while (true)
		{
			speed = Ease.Towards(speed, 90f, 0.95f);
			rotor.Rotate(Vector3.forward, speed * RealTime.DeltaTime);
			yield return null;
		}
	}
}
