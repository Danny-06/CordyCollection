using UnityEngine;

[AddComponentMenu("Parametric/Cubic Spline")]
public class CubicSpline : Parametric
{
	public bool closed;

	public BezierNode[] nodes;

	private Transform mRoot;

	private void Awake()
	{
		CacheTransform();
	}

	public void CacheTransform()
	{
		mRoot = base.transform;
	}

	public Vector3 GetLocalPositionAt(float u)
	{
		CubicBezier curve;
		GlobalToLocal(ref u, out curve);
		return curve.ValueAt(u);
	}

	public void GetLocalPositionAndDerivAt(float u, out Vector3 pos, out Vector3 deriv)
	{
		CubicBezier curve;
		GlobalToLocal(ref u, out curve);
		curve.ValueAndDerivAt(u, out pos, out deriv);
	}

	public override Vector3 GetPositionAt(float u)
	{
		CubicBezier curve;
		GlobalToLocal(ref u, out curve);
		return mRoot.TransformPoint(curve.ValueAt(u));
	}

	public override Vector3 GetDerivAt(float u)
	{
		CubicBezier curve;
		GlobalToLocal(ref u, out curve);
		return Vector3.Scale(mRoot.TransformDirection(curve.DerivAt(u)), mRoot.localScale);
	}

	public override Vector3 GetDirectionAt(float u)
	{
		return GetDerivAt(u).normalized;
	}

	public void GetPositionAndDerivAt(float u, out Vector3 pos, out Vector3 deriv)
	{
		CubicBezier curve;
		GlobalToLocal(ref u, out curve);
		curve.ValueAndDerivAt(u, out pos, out deriv);
		pos = mRoot.TransformPoint(pos);
		deriv = Vector3.Scale(mRoot.TransformDirection(deriv), mRoot.localScale);
	}

	private void GlobalToLocal(ref float u, out CubicBezier curve)
	{
		if (closed)
		{
			u = MathUtil.Wrap01(u);
			u *= nodes.Length;
			int num = (int)u;
			int num2 = num + 1;
			if (num2 == nodes.Length)
			{
				num2 = 0;
			}
			curve = CubicBezier.FromNodes(nodes[num], nodes[num2]);
			u -= num;
		}
		else if (u < 0f)
		{
			curve = CubicBezier.FromNodes(nodes[0], nodes[1]);
		}
		else if (u >= 1f)
		{
			curve = CubicBezier.FromNodes(nodes[nodes.Length - 2], nodes[nodes.Length - 1]);
		}
		else
		{
			u *= (float)nodes.Length - 1f;
			int num3 = (int)u;
			curve = CubicBezier.FromNodes(nodes[num3], nodes[num3 + 1]);
			u -= num3;
		}
	}

	public float IndexToGlobal(int index)
	{
		return (float)index / (float)nodes.Length;
	}

	public Parametric GetFirstChildParametric()
	{
		foreach (Transform item in mRoot)
		{
			Parametric parametric = SceneHelper.FastGetComponentInChildren<Parametric>(item);
			if (parametric != null)
			{
				return parametric;
			}
		}
		return null;
	}
}
