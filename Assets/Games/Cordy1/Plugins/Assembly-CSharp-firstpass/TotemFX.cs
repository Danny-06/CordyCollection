using System.Collections;
using UnityEngine;

public class TotemFX : MonoBehaviour
{
	public Color dimColor = Color.white;

	public Transform topTeeth;

	public Transform bottomTeeth;

	private Renderer[] mRenderers;

	public void GoBright(Dispatcher sender)
	{
		StartCoroutine(DoBright());
	}

	public void StartTeeth(Dispatcher sender)
	{
		StartCoroutine(DoTeeth());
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

	private IEnumerator DoTeeth()
	{
		float t = 0f;
		Vector3 baseTop = topTeeth.position;
		Vector3 baseBottom = bottomTeeth.position;
		while (true)
		{
			float val = 0.65f * Mathf.Clamp01(Mathf.Sin(t));
			topTeeth.position = baseTop + val * Vector3.up;
			bottomTeeth.position = baseBottom - val * Vector3.up;
			yield return null;
			t += 2f * RealTime.DeltaTime;
		}
	}
}
