using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("Parametric/Tube Spline")]
public class TubeSpline : Parametric
{
	public float radius = 1f;

	public Transform[] knots;

	private Transform[] curKnots;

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
			return curKnots[0].position;
		}
		if (u >= 1f)
		{
			return curKnots[curKnots.Length - 1].position;
		}
		int index;
		GlobalToLocal(ref u, out index);
		return mRoot.TransformPoint(mCurves[index].ValueAt(u));
	}

	public override Vector3 GetDerivAt(float u)
	{
		u = MathUtil.Clamp01(u);
		int index;
		GlobalToLocal(ref u, out index);
		return mRoot.TransformDirection(mCurves[index].DerivAt(u));
	}

	public override Vector3 GetDirectionAt(float u)
	{
		u = MathUtil.Clamp01(u);
		int index;
		GlobalToLocal(ref u, out index);
		return mRoot.TransformDirection(mCurves[index].DerivAt(u)).normalized;
	}

	private bool ComputeCurves()
	{
		mRoot = base.transform;
		curKnots = knots;
		if (curKnots == null || curKnots.Length < 2)
		{
			List<Transform> list = new List<Transform>();
			foreach (Transform item4 in base.transform)
			{
				if (!item4.gameObject.name.StartsWith("Tube"))
				{
					list.Add(item4);
				}
			}
			list.Sort((Transform a, Transform b) => a.gameObject.name.ToLower().CompareTo(b.gameObject.name.ToLower()));
			curKnots = list.ToArray();
		}
		if (curKnots == null || curKnots.Length < 2)
		{
			return false;
		}
		for (int num = 0; num < curKnots.Length; num++)
		{
			if (!curKnots[num])
			{
				return false;
			}
		}
		List<QuadraticBezier> list2 = new List<QuadraticBezier>(2 * curKnots.Length);
		Vector3 vector = curKnots[0].position;
		if (curKnots.Length > 2)
		{
			Vector3 vector2 = curKnots[0].position;
			Vector3 vector3 = curKnots[1].position;
			QuadraticBezier item = default(QuadraticBezier);
			QuadraticBezier item2 = default(QuadraticBezier);
			for (int num2 = 1; num2 < curKnots.Length - 1; num2++)
			{
				item.p1 = vector3;
				Vector3 position = curKnots[num2 + 1].position;
				Vector3 vector4 = vector3 - vector2;
				Vector3 vector5 = vector3 - position;
				float magnitude = vector4.magnitude;
				float magnitude2 = vector5.magnitude;
				float num3 = MathUtil.Min(radius, 0.5f * MathUtil.Min(magnitude, magnitude2));
				item.p0 = item.p1 - num3 / magnitude * vector4;
				item.p2 = item.p1 - num3 / magnitude2 * vector5;
				if ((vector - item.p0).sqrMagnitude > 1.0000001E-06f)
				{
					item2.p0 = vector;
					item2.p2 = item.p0;
					item2.p1 = 0.5f * (item2.p0 + item2.p2);
					list2.Add(item2);
				}
				list2.Add(item);
				vector = item.p2;
				vector2 = vector3;
				vector3 = position;
			}
		}
		Vector3 position2 = curKnots[curKnots.Length - 1].position;
		if ((position2 - vector).sqrMagnitude > 1.0000001E-06f)
		{
			QuadraticBezier item3 = default(QuadraticBezier);
			item3.p0 = vector;
			item3.p2 = position2;
			item3.p1 = 0.5f * (item3.p0 + item3.p2);
			list2.Add(item3);
		}
		mCurves = list2.ToArray();
		Matrix4x4 worldToLocalMatrix = mRoot.worldToLocalMatrix;
		for (int num4 = 0; num4 < mCurves.Length; num4++)
		{
			mCurves[num4].p0 = worldToLocalMatrix.MultiplyPoint3x4(mCurves[num4].p0);
			mCurves[num4].p1 = worldToLocalMatrix.MultiplyPoint3x4(mCurves[num4].p1);
			mCurves[num4].p2 = worldToLocalMatrix.MultiplyPoint3x4(mCurves[num4].p2);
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
		u = MathUtil.Clamp01(u - (float)index);
	}
}
