using System;
using System.Collections.Generic;
using UnityEngine;

public class SpringyJointsFX : ReloadableMonoBehaviour
{
	private class JointInfo
	{
		public Transform joint;

		public Vector3 tempOffset;

		public Vector3 prevLocalPos;

		public float depth;
	}

	private JointInfo[] joints;

	private Vector3 prevPos;

	private Transform root;

	private bool skinned;

	public float minDepth = 1f;

	public float maxDepth = 10f;

	public float minFactor = 0.1f;

	public float maxFactor = 0.9f;

	public Transform[] excludeJoints;

	private void Start()
	{
		root = base.transform;
		skinned = GetComponentsInChildren<SkinnedMeshRenderer>().Length != 0 || SceneHelper.SearchUpwardsFor<SkinnedMeshRenderer>(root) != null;
		List<JointInfo> list = new List<JointInfo>();
		GatherJoints(root, list, 0f);
		joints = list.ToArray();
		prevPos = root.position;
	}

	private void OnEnable()
	{
		prevPos = ((!(root != null)) ? base.transform : root).position;
	}

	private bool CheckMesh(Transform t)
	{
		string text = t.name;
		return text.Contains("mesh") || text.StartsWith("m_");
	}

	private bool CheckChildrenMesh(Transform t)
	{
		foreach (Transform item in t)
		{
			if (CheckMesh(item))
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckExcluded(Transform t)
	{
		foreach (Transform item in t)
		{
			if (Array.IndexOf(excludeJoints, item) != -1)
			{
				return true;
			}
		}
		return false;
	}

	private void GatherJoints(Transform t, List<JointInfo> list, float depth)
	{
		if (t.parent != null && !t.CompareTag(t.parent.tag))
		{
			return;
		}
		if (!skinned)
		{
			if (CheckMesh(t))
			{
				list.Add(new JointInfo
				{
					joint = t,
					depth = depth
				});
			}
			else if (CheckExcluded(t) || (depth > 6f && !CheckChildrenMesh(t)))
			{
				depth--;
			}
		}
		else if (CheckExcluded(t))
		{
			depth--;
		}
		else if (!CheckMesh(t))
		{
			list.Add(new JointInfo
			{
				joint = t,
				depth = depth
			});
		}
		foreach (Transform item in t)
		{
			GatherJoints(item, list, depth + 1f);
		}
	}

	private void LateUpdate()
	{
		Vector3 position = root.position;
		Vector3 vector = position - prevPos;
		prevPos = position;
		JointInfo[] array = joints;
		foreach (JointInfo jointInfo in array)
		{
			if (jointInfo.depth != 0f)
			{
				Transform joint = jointInfo.joint;
				Vector3 position2 = joint.position;
				jointInfo.tempOffset *= Ease.AdjustRate2(MathUtil.RescaleClamped(jointInfo.depth, minDepth, maxDepth, minFactor, maxFactor), Time.deltaTime);
				jointInfo.tempOffset -= vector;
				position2 += jointInfo.tempOffset;
				jointInfo.prevLocalPos = position2;
			}
		}
		JointInfo[] array2 = joints;
		foreach (JointInfo jointInfo2 in array2)
		{
			if (jointInfo2.depth != 0f)
			{
				Transform joint2 = jointInfo2.joint;
				joint2.position = jointInfo2.prevLocalPos;
			}
		}
	}
}
