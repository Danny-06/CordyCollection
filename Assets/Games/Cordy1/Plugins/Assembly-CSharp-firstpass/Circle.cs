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

	public override Vector3 GetDirectionAt(float u)
	{
		float f = turnAmount * u * ((float)Math.PI * 2f);
		return mRoot.TransformDirection(0f - Mathf.Sin(f), Mathf.Cos(f), 0f);
	}

	private void OnDrawGizmos()
	{
		Transform transform = base.transform;
		Complex complex = Complex.Rotation(turnAmount * ((float)Math.PI * 2f) / 32f);
		Complex one = Complex.One;
		Gizmos.color = Color.blue;
		for (int i = 0; i < 32; i++)
		{
			Complex complex2 = one;
			one *= complex;
			if (i > 2)
			{
				Gizmos.color = Color.yellow;
			}
			Gizmos.DrawLine(transform.TransformPoint(new Vector3(complex2.x, complex2.y)), transform.TransformPoint(new Vector3(one.x, one.y)));
		}
		Gizmos.color = Color.blue;
		Gizmos.DrawSphere(transform.TransformPoint(Vector3.right), 0.05f);
	}
}
