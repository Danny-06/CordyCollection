using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpringSnapFX : MonoBehaviour
{
	public Transform[] whipperSnappers;

	public float springStiffness = 0.1f;

	public float springStiffnessSlop = 0.05f;

	public float dampening = 0.1f;

	public bool autoAddSnappers = true;

	public bool hideSnappersUntilSnap = true;

	private bool mDirty;

	private bool mStarted;

	private List<Transform> FindChildSnappers()
	{
		List<Transform> list = new List<Transform>();
		Transform[] array = whipperSnappers;
		foreach (Transform item in array)
		{
			list.Add(item);
		}
		foreach (Transform item3 in base.transform)
		{
			foreach (Transform item4 in item3)
			{
				if (!list.Contains(item4))
				{
					list.Add(item4);
				}
			}
		}
		return list;
	}

	public void Awake()
	{
		if (autoAddSnappers && base.transform.childCount > 0)
		{
			whipperSnappers = FindChildSnappers().ToArray();
		}
	}

	public IEnumerator Start()
	{
		yield return null;
		if (hideSnappersUntilSnap)
		{
			int len = whipperSnappers.Length;
			for (int i = 0; i < len; i++)
			{
				whipperSnappers[i].gameObject.SetActiveRecursively(false);
			}
		}
		mStarted = true;
	}

	public void Snap(Dispatcher sender)
	{
		if (mDirty)
		{
			return;
		}
		mDirty = true;
		int num = whipperSnappers.Length;
		for (int i = 0; i < num; i++)
		{
			if (hideSnappersUntilSnap)
			{
				whipperSnappers[i].gameObject.SetActiveRecursively(true);
			}
			StartCoroutine(DoSnap(whipperSnappers[i]));
		}
		base.enabled = false;
	}

	private IEnumerator DoSnap(Transform child)
	{
		float stiffness = springStiffness + Random.Range(0f - springStiffnessSlop, springStiffnessSlop);
		Vector3 velocity = Vector3.zero;
		Vector3 offset = child.localPosition;
		Transform parent = child.parent;
		while (offset.sqrMagnitude > 0.0025000002f || velocity.sqrMagnitude > 0.0025000002f)
		{
			float deltaTime = Time.deltaTime;
			if (deltaTime > 1f / 15f)
			{
				deltaTime = 1f / 15f;
			}
			velocity -= stiffness * offset * deltaTime;
			velocity -= velocity * dampening * deltaTime;
			offset += velocity * deltaTime;
			if (velocity.sqrMagnitude > 1000000f)
			{
				break;
			}
			child.localPosition = offset;
			yield return null;
			if (child == null || parent != child.parent)
			{
				yield break;
			}
		}
		child.localPosition = Vector3.zero;
	}

	private void OnDrawGizmos()
	{
		if (!base.enabled)
		{
			return;
		}
		Transform[] array = whipperSnappers;
		if (autoAddSnappers && !mStarted && base.transform.childCount > 0)
		{
			array = FindChildSnappers().ToArray();
		}
		Gizmos.color = new Color(1f, 0.75f, 1f, 0.5f);
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != null)
			{
				Gizmos.DrawLine(array[i].position, array[i].position - array[i].localPosition);
			}
		}
	}
}
