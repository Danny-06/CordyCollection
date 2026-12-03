using System;
using UnityEngine;

[AddComponentMenu("Parametric/Helix")]
public class Helix : Parametric
{
	public bool clockWise = true;

	public float twist;

	public float numberOfTurns = 1f;

	public float startRadius = 1f;

	public float endRadius = 1f;

	public float height = 1f;

	private Transform mRoot;

	public override Vector3 GetPositionAt(float u)
	{
		float num = 57.29578f * twist / numberOfTurns + u * numberOfTurns * ((float)Math.PI * 2f);
		num = ((!clockWise) ? (0f - num) : num);
		float num2 = Mathf.Lerp(startRadius, endRadius, u);
		return mRoot.TransformPoint(num2 * Mathf.Cos(num), num2 * Mathf.Sin(num), height * u);
	}

	public override Vector3 GetDerivAt(float u)
	{
		float num = 57.29578f * twist / numberOfTurns + u * numberOfTurns * ((float)Math.PI * 2f);
		num = ((!clockWise) ? (0f - num) : num);
		float num2 = Mathf.Lerp(startRadius, endRadius, u);
		return mRoot.TransformDirection((0f - num2) * Mathf.Sin(num), num2 * Mathf.Cos(num), height / ((float)Math.PI * 2f * numberOfTurns)).normalized;
	}

	public override Vector3 GetDirectionAt(float u)
	{
		return GetDerivAt(u).normalized;
	}

	private void Awake()
	{
		mRoot = base.transform;
	}
}
