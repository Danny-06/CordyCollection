using System;
using UnityEngine;

[Serializable]
public class BezierNode
{
	public Vector3 position = Vector3.zero;

	public Vector3 inTangent = Vector3.right;

	public Vector3 outTangent = Vector3.right;

	public Vector3 InControl
	{
		get
		{
			return position + inTangent;
		}
	}

	public Vector3 OutControl
	{
		get
		{
			return position - outTangent;
		}
	}

	public BezierNode(Vector3 position, Vector3 direction)
	{
		this.position = position;
		inTangent = (outTangent = direction);
	}
}
