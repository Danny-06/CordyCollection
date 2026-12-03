using UnityEngine;

[AddComponentMenu("Parametric/Linear Spline")]
public class LinearSpline : Parametric
{
	private struct Segment
	{
		public Vector3 startPosition;

		public float startU;

		public Vector3 endPosition;

		public float endU;
	}

	public Transform[] knots;

	private Segment[] mSegments;

	public override Vector3 GetPositionAt(float u)
	{
		int num = FindSegment(ref u);
		return Vector3.Lerp(mSegments[num].startPosition, mSegments[num].endPosition, u);
	}

	public override Vector3 GetDirectionAt(float u)
	{
		int num = FindSegment(ref u);
		return (mSegments[num].endPosition - mSegments[num].startPosition).normalized;
	}

	private void OnDrawGizmos()
	{
		if (knots == null)
		{
			return;
		}
		Gizmos.color = Color.yellow;
		for (int i = 0; i < knots.Length - 1; i++)
		{
			if ((bool)knots[i] && (bool)knots[i + 1])
			{
				Gizmos.DrawLine(knots[i].position, knots[i + 1].position);
			}
		}
	}

	private void Awake()
	{
		if (knots.Length > 2)
		{
			mSegments = new Segment[knots.Length - 1];
			float[] array = new float[knots.Length - 1];
			for (int i = 0; i < mSegments.Length; i++)
			{
				mSegments[i].startPosition = knots[i].position;
				mSegments[i].endPosition = knots[i + 1].position;
				array[i] = (mSegments[i].endPosition - mSegments[i].startPosition).magnitude;
				if (i > 0)
				{
					array[i] += array[i - 1];
				}
			}
			mSegments[0].startU = 0f;
			mSegments[mSegments.Length - 1].endU = 1f;
			float num = 1f / array[array.Length - 1];
			for (int j = 0; j < mSegments.Length - 1; j++)
			{
				mSegments[j + 1].startU = (mSegments[j].endU = array[j] * num);
				Debug.Log(array[j] * num);
			}
		}
		else if (knots.Length == 2)
		{
			mSegments = new Segment[1];
			mSegments[0].startPosition = knots[0].position;
			mSegments[0].startU = 0f;
			mSegments[0].endPosition = knots[1].position;
			mSegments[0].endU = 1f;
		}
		else if (knots.Length == 1)
		{
			mSegments = new Segment[1];
			mSegments[0].startPosition = knots[0].position;
			mSegments[0].startU = 0f;
			mSegments[0].endPosition = knots[0].position;
			mSegments[0].endU = 1f;
		}
		else
		{
			Transform transform = base.transform;
			mSegments[0].startPosition = transform.position;
			mSegments[0].startU = 0f;
			mSegments[0].endPosition = transform.position;
			mSegments[0].endU = 1f;
		}
	}

	private int FindSegment(ref float u)
	{
		if (mSegments.Length == 1)
		{
			return 0;
		}
		int num = 0;
		while (mSegments[num].endU < u)
		{
			num++;
			if (num == mSegments.Length)
			{
				num = mSegments.Length - 1;
				break;
			}
		}
		u = Mathf.InverseLerp(mSegments[num].startU, mSegments[num].endU, u);
		return num;
	}
}
