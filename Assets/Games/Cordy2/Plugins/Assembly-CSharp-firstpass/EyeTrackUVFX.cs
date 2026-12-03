using System;
using UnityEngine;

public class EyeTrackUVFX : ReloadableMonoBehaviour
{
	private const float blinkingTimerMax = 0.25f;

	public Transform target;

	public float maxDist = 4f;

	public float maxYLookDir = 1f;

	public bool lessX;

	private Transform root;

	private Vector2 origScale;

	private Renderer mRenderer;

	private Material material;

	private Vector3 curEyeDiff;

	private float blinkTimer;

	private float blinkTimerMax;

	private float blinkingTimer;

	private bool blinking;

	private bool blinkDir = true;

	private void Start()
	{
		root = base.transform;
		if (target == null && Cordy.Inst != null)
		{
			target = Cordy.Inst.Root;
		}
		mRenderer = base.GetComponent<Renderer>();
		material = new Material(mRenderer.sharedMaterial);
		mRenderer.sharedMaterial = material;
		Vector4 vector = material.GetVector("_OffsetAndScale");
		origScale = new Vector2(vector.z, vector.w);
		blinkTimerMax = UnityEngine.Random.Range(1f, 4f);
	}

	private void OnDestroy()
	{
		if (material != null)
		{
			UnityEngine.Object.Destroy(material);
		}
	}

	private void Update()
	{
		Vector2 vector = origScale;
		Vector3 vector2 = ((!target) ? Vector3.zero : (target.localPosition - root.position));
		Vector3 vector3 = vector2;
		vector2.y += 0.75f;
		vector /= MathUtil.RescaleClamped(vector2.sqrMagnitude, 1f, maxDist * maxDist * 0.5f, 0.825f, 1f);
		vector2 += UnityEngine.Random.insideUnitSphere;
		if (vector2.sqrMagnitude < maxDist * maxDist)
		{
			vector2 = vector2.normalized;
			if (vector2.y > maxYLookDir)
			{
				vector2.y = maxYLookDir;
			}
			if (lessX)
			{
				vector2.x *= 0.6f;
			}
		}
		else
		{
			vector2 = Vector3.zero;
			vector += UnityEngine.Random.insideUnitCircle * 0.25f;
		}
		if (!blinking)
		{
			blinkTimer += Time.deltaTime;
			if (blinkTimer > blinkTimerMax)
			{
				blinking = true;
				blinkDir = UnityEngine.Random.value < 0.75f;
				blinkingTimer = 0f;
			}
		}
		else
		{
			blinkingTimer += Time.deltaTime;
			if (blinkingTimer > 0.25f)
			{
				blinkTimer = 0f;
				blinkTimerMax = UnityEngine.Random.Range(1f, 4f);
				blinking = false;
			}
			else
			{
				if (blinkDir)
				{
					vector.y += Mathf.Sin(blinkingTimer * ((float)Math.PI * 4f));
					vector.x -= 0.5f * Mathf.Sin(blinkingTimer * ((float)Math.PI * 8f));
				}
				else
				{
					vector.x += Mathf.Sin(blinkingTimer * ((float)Math.PI * 4f));
					vector.y -= 0.5f * Mathf.Sin(blinkingTimer * ((float)Math.PI * 8f));
				}
				vector2 *= 1f - Mathf.Sin(blinkingTimer * ((float)Math.PI * 4f));
			}
		}
		curEyeDiff = Ease.Towards(curEyeDiff, vector2, 0.99f);
		Vector4 vector4 = new Vector4(-0.27f * curEyeDiff.x, -0.27f * curEyeDiff.y, vector.x, vector.y);
		material.SetVector("_OffsetAndScale", vector4);
		material.SetColor("_Color", new Color(0f, 0f, 0f, Mathf.Clamp01(1f - maxDist * 2f / vector3.sqrMagnitude)));
	}
}
