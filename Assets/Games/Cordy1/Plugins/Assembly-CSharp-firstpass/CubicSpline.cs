using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("Parametric/Cubic Spline")]
public class CubicSpline : Parametric
{
	public bool closed;

	public List<BezierNode> nodes;

	private Transform mRoot;

	private int NodeCount
	{
		get
		{
			return (!closed) ? nodes.Count : (nodes.Count + 1);
		}
	}

	private BezierNode NodeAt(int i)
	{
		return nodes[i % nodes.Count];
	}

	private void Awake()
	{
		mRoot = base.transform;
	}

	public override Vector3 GetPositionAt(float u)
	{
		if (u <= 0f)
		{
			return mRoot.TransformPoint(nodes[0].position);
		}
		if (u >= 1f)
		{
			return mRoot.TransformPoint(NodeAt(NodeCount - 1).position);
		}
		CubicBezier curve;
		GlobalToLocal(ref u, out curve);
		return mRoot.TransformPoint(curve.ValueAt(u));
	}

	public override Vector3 GetDirectionAt(float u)
	{
		if (u <= 0f)
		{
			return mRoot.TransformDirection(nodes[0].inTangent).normalized;
		}
		if (u >= 1f)
		{
			return mRoot.TransformDirection(NodeAt(NodeCount - 1).outTangent).normalized;
		}
		CubicBezier curve;
		GlobalToLocal(ref u, out curve);
		return mRoot.TransformDirection(curve.DerivAt(u)).normalized;
	}

	private void GlobalToLocal(ref float u, out CubicBezier curve)
	{
		u *= (float)NodeCount - 1f;
		int num = Mathf.FloorToInt(u);
		curve = CubicBezier.FromNodes(nodes[num], NodeAt(num + 1));
		u = Mathf.Clamp01(u - (float)num);
	}

	private void OnDrawGizmos()
	{
		if (nodes != null && nodes.Count >= 2)
		{
			if (mRoot == null)
			{
				mRoot = base.transform;
			}
			Gizmos.color = Color.yellow;
			Vector3 vector = PositionAt(0f);
			int num = 16 * (NodeCount - 1);
			float num2 = 1f / (float)num;
			for (int i = 0; i < num; i++)
			{
				Vector3 positionAt = GetPositionAt(((float)i + 1f) * num2);
				Gizmos.DrawLine(vector, positionAt);
				vector = positionAt;
			}
		}
	}
}
