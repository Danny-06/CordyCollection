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

	public string snapBeginSfxId = string.Empty;

	public string snapEndSfxId = "SFX_CS_Hinge1";

	private bool mDirty;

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

	public IEnumerator Start()
	{
		if (autoAddSnappers && base.transform.childCount > 0)
		{
			whipperSnappers = FindChildSnappers().ToArray();
		}
		yield return null;
		if (hideSnappersUntilSnap && !mDirty)
		{
			int len = whipperSnappers.Length;
			for (int i = 0; i < len; i++)
			{
				whipperSnappers[i].gameObject.SetActiveRecursively(false);
			}
		}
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
			Transform transform = whipperSnappers[i];
			if (transform != null)
			{
				if (hideSnappersUntilSnap)
				{
					transform.gameObject.SetActiveRecursively(true);
				}
				if (UpdateMgr.Inst != null)
				{
					UpdateMgr.Inst.StartSequence(null, DoSnap(transform), SequenceType.Normal, true);
				}
				else
				{
					StartCoroutine(DoSnap(transform));
				}
			}
		}
		if ((bool)this)
		{
			base.enabled = false;
		}
	}

	private IEnumerator DoSnap(Transform child)
	{
		float stiffness = springStiffness + Random.Range(0f - springStiffnessSlop, springStiffnessSlop);
		Vector3 velocity = Vector3.zero;
		Vector3 offset = child.localPosition;
		Transform parent = child.parent;
		Jukebox.Inst.PlaySFXLoop(snapBeginSfxId);
		float damp = dampening;
		string endSfxId = snapEndSfxId;
		while (offset.sqrMagnitude > 0.0025000002f || velocity.sqrMagnitude > 0.0025000002f)
		{
			float deltaTime = Time.deltaTime;
			if (deltaTime > 1f / 15f)
			{
				deltaTime = 1f / 15f;
			}
			velocity -= stiffness * offset * deltaTime;
			velocity -= velocity * damp * deltaTime;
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
		Jukebox.Inst.PlaySFXLoop(endSfxId);
		child.localPosition = Vector3.zero;
	}
}
