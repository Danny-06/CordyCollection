using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("Parametric/Tube Spline")]
public class TubeSpline : Parametric
{
	public float radius = 1f;

	public Transform[] knots;

	private QuadraticBezier[] mCurves;

	private Transform mRoot;

	private void Awake()
	{
		ComputeCurves();
	}

	public override Vector3 GetPositionAt(float u)
	{
		if (u <= 0f)
		{
			return knots[0].position;
		}
		if (u >= 1f)
		{
			return knots[knots.Length - 1].position;
		}
		int index;
		GlobalToLocal(ref u, out index);
		return mRoot.TransformPoint(mCurves[index].ValueAt(u));
	}

	public override Vector3 GetDirectionAt(float u)
	{
		u = Mathf.Clamp01(u);
		int index;
		GlobalToLocal(ref u, out index);
		return mRoot.TransformDirection(mCurves[index].DerivAt(u)).normalized;
	}

	private void OnDrawGizmos()
	{
		if (!Application.isPlaying && ComputeCurves())
		{
			Gizmos.color = Color.yellow;
			Vector3 vector = PositionAt(0f);
			int num = 16 * knots.Length;
			float num2 = 1f / (float)num;
			for (int i = 0; i < num; i++)
			{
				Vector3 positionAt = GetPositionAt(((float)i + 1f) * num2);
				Gizmos.DrawLine(vector, positionAt);
				vector = positionAt;
			}
		}
	}

	private bool ComputeCurves()
	{
		mRoot = base.transform;
		if (knots == null || knots.Length < 2)
		{
			return false;
		}
		for (int i = 0; i < knots.Length; i++)
		{
			if (!knots[i])
			{
				return false;
			}
		}
		List<QuadraticBezier> list = new List<QuadraticBezier>(2 * knots.Length);
		Vector3 vector = knots[0].position;
		if (knots.Length > 2)
		{
			Vector3 vector2 = knots[0].position;
			Vector3 vector3 = knots[1].position;
			QuadraticBezier item = default(QuadraticBezier);
			QuadraticBezier item2 = default(QuadraticBezier);
			for (int j = 1; j < knots.Length - 1; j++)
			{
				item.p1 = vector3;
				Vector3 position = knots[j + 1].position;
				Vector3 vector4 = vector3 - vector2;
				Vector3 vector5 = vector3 - position;
				float magnitude = vector4.magnitude;
				float magnitude2 = vector5.magnitude;
				float num = Mathf.Min(radius, 0.5f * Mathf.Min(magnitude, magnitude2));
				item.p0 = item.p1 - num / magnitude * vector4;
				item.p2 = item.p1 - num / magnitude2 * vector5;
				if ((vector - item.p0).sqrMagnitude > 1.0000001E-06f)
				{
					item2.p0 = vector;
					item2.p2 = item.p0;
					item2.p1 = 0.5f * (item2.p0 + item2.p2);
					list.Add(item2);
				}
				list.Add(item);
				vector = item.p2;
				vector2 = vector3;
				vector3 = position;
			}
		}
		Vector3 position2 = knots[knots.Length - 1].position;
		if ((position2 - vector).sqrMagnitude > 1.0000001E-06f)
		{
			QuadraticBezier item3 = default(QuadraticBezier);
			item3.p0 = vector;
			item3.p2 = position2;
			item3.p1 = 0.5f * (item3.p0 + item3.p2);
			list.Add(item3);
		}
		mCurves = list.ToArray();
		Matrix4x4 worldToLocalMatrix = mRoot.worldToLocalMatrix;
		for (int k = 0; k < mCurves.Length; k++)
		{
			mCurves[k].p0 = worldToLocalMatrix.MultiplyPoint3x4(mCurves[k].p0);
			mCurves[k].p1 = worldToLocalMatrix.MultiplyPoint3x4(mCurves[k].p1);
			mCurves[k].p2 = worldToLocalMatrix.MultiplyPoint3x4(mCurves[k].p2);
		}
		return true;
	}

	private void GlobalToLocal(ref float u, out int index)
	{
		if (u >= 1f)
		{
			index = mCurves.Length - 1;
			return;
		}
		u *= mCurves.Length;
		index = Mathf.FloorToInt(u);
		u = Mathf.Clamp01(u - (float)index);
	}
}
