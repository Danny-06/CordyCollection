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

	public override Vector3 GetDirectionAt(float u)
	{
		float num = 57.29578f * twist / numberOfTurns + u * numberOfTurns * ((float)Math.PI * 2f);
		num = ((!clockWise) ? (0f - num) : num);
		float num2 = Mathf.Lerp(startRadius, endRadius, u);
		return mRoot.TransformDirection((0f - num2) * Mathf.Sin(num), num2 * Mathf.Cos(num), height / ((float)Math.PI * 2f * numberOfTurns)).normalized;
	}

	private void Awake()
	{
		mRoot = base.transform;
	}

	private void OnDrawGizmos()
	{
		mRoot = ((!(mRoot == null)) ? mRoot : (mRoot = base.transform));
		Gizmos.color = Color.yellow;
		Vector3 vector = PositionAt(0f);
		int num = 16 * (Mathf.FloorToInt(numberOfTurns) + 1);
		float num2 = 1f / (float)num;
		for (int i = 0; i < num; i++)
		{
			Vector3 vector2 = PositionAt(((float)i + 1f) * num2);
			Gizmos.DrawLine(vector, vector2);
			vector = vector2;
		}
	}
}
