using System;
using UnityEngine;

[AddComponentMenu("Parametric/Circle")]
public class Circle : Parametric
{
	public float turnAmount = 1f;

	private Transform mRoot;

	private void Awake()
	{
		mRoot = base.transform;
	}

	public override Vector3 GetPositionAt(float u)
	{
		float f = turnAmount * u * ((float)Math.PI * 2f);
		return mRoot.TransformPoint(Mathf.Cos(f), Mathf.Sin(f), 0f);
	}

	public override Vector3 GetDerivAt(float u)
	{
		float f = turnAmount * u * ((float)Math.PI * 2f);
		return mRoot.TransformDirection(0f - Mathf.Sin(f), Mathf.Cos(f), 0f);
	}

	public override Vector3 GetDirectionAt(float u)
	{
		float f = turnAmount * u * ((float)Math.PI * 2f);
		return mRoot.TransformDirection(0f - Mathf.Sin(f), Mathf.Cos(f), 0f);
	}

	public override float ComputeArcLength()
	{
		float x = mRoot.lossyScale.x;
		return (float)Math.PI * 2f * turnAmount * x;
	}
}
