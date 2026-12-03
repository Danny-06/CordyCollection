using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpringSnapFX : ReloadableMonoBehaviour
{
	public Transform[] whipperSnappers;

	public float springStiffness = 0.1f;

	public float springStiffnessSlop = 0.05f;

	public float dampening = 0.1f;

	public bool autoAddSnappers = true;

	public bool hideSnappersUntilSnap = true;

	public string snapBeginSfxId = string.Empty;

	public float sfxFrequencyMin = 1f;

	public float sfxFrequencyMax = 1f;

	public int sfxFrequencyCount = 4;

	private static int curSfxFrequencyCount;

	public bool resetOnDeactivate;

	private Vector3[] initialPositions;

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

	private void OnDisable()
	{
		if (!resetOnDeactivate || initialPositions == null)
		{
			return;
		}
		int num = whipperSnappers.Length;
		for (int i = 0; i < num; i++)
		{
			if ((bool)whipperSnappers[i])
			{
				whipperSnappers[i].position = initialPositions[i];
			}
		}
		if (!hideSnappersUntilSnap || !mDirty)
		{
			return;
		}
		mDirty = false;
		for (int j = 0; j < num; j++)
		{
			if ((bool)whipperSnappers[j])
			{
				whipperSnappers[j].gameObject.SetActive(false);
			}
		}
	}

	private void Start()
	{
		UpdateMgr.Inst.StartSequence(null, DoStart(), SequenceType.RealTime, true);
	}

	private IEnumerator DoStart()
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
				whipperSnappers[i].gameObject.SetActive(false);
			}
		}
		if (resetOnDeactivate)
		{
			int len2 = whipperSnappers.Length;
			initialPositions = new Vector3[len2];
			for (int j = 0; j < len2; j++)
			{
				initialPositions[j] = whipperSnappers[j].position;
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
					transform.gameObject.SetActive(true);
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
		if ((bool)this && !resetOnDeactivate)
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
		curSfxFrequencyCount++;
		if (curSfxFrequencyCount >= sfxFrequencyCount)
		{
			curSfxFrequencyCount = 0;
		}
		Jukebox.Inst.PlaySFX(snapBeginSfxId, MathUtil.Lerp(sfxFrequencyMin, sfxFrequencyMax, (sfxFrequencyCount > 1) ? ((float)curSfxFrequencyCount / (float)(sfxFrequencyCount - 1)) : 0.5f));
		float damp = dampening;
		CollectibleGear gear = child.GetComponent<CollectibleGear>();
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
			if (child == null || parent != child.parent || ((bool)gear && gear.IsBeingCollected))
			{
				yield break;
			}
		}
		child.localPosition = Vector3.zero;
	}
}
