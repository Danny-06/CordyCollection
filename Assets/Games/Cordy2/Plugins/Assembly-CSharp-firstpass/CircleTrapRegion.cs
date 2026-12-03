using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CircleTrapRegion : ReloadableMonoBehaviour
{
	private class BodyInfo
	{
		public Rigidbody body;

		public BodyInfo(Rigidbody b)
		{
			body = b;
		}
	}

	public float radius = 3.72f;

	private Transform root;

	private List<BodyInfo> mBodies = new List<BodyInfo>();

	private CoroutineHandle updateCoro;

	private void Awake()
	{
		root = base.transform;
		TagTrigger[] componentsInChildren = GetComponentsInChildren<TagTrigger>(true);
		foreach (TagTrigger tagTrigger in componentsInChildren)
		{
			tagTrigger.onTriggered2 += OnEnter;
			tagTrigger.onExited2 += OnExit;
		}
	}

	private void Start()
	{
		updateCoro = UpdateMgr.Inst.StartSequence(base.gameObject, DoUpdate());
		if (!base.gameObject.activeInHierarchy)
		{
			UpdateMgr.Inst.StopSequence(updateCoro);
		}
	}

	private void OnEnable()
	{
		if (updateCoro != null)
		{
			UpdateMgr.Inst.ResumeSequence(updateCoro);
		}
	}

	private void OnEnter(Collider c)
	{
		if (!c.isTrigger)
		{
			Rigidbody attachedRigidbody = c.attachedRigidbody;
			if (!(attachedRigidbody == null))
			{
				mBodies.Add(new BodyInfo(attachedRigidbody));
			}
		}
	}

	private void OnExit(Collider c)
	{
		if (c.isTrigger)
		{
			return;
		}
		Rigidbody attachedRigidbody = c.attachedRigidbody;
		if (attachedRigidbody == null || !attachedRigidbody.isKinematic)
		{
			return;
		}
		int count = mBodies.Count;
		for (int i = 0; i < count; i++)
		{
			if (mBodies[i].body == attachedRigidbody)
			{
				mBodies.RemoveAt(i);
				break;
			}
		}
	}

	private IEnumerator DoUpdate()
	{
		while (true)
		{
			yield return null;
			int bodyCount = mBodies.Count;
			for (int i = 0; i < bodyCount; i++)
			{
				BodyInfo bodyInfo = mBodies[i];
				Rigidbody body = bodyInfo.body;
				if ((bool)body)
				{
					if (!body.isKinematic)
					{
						Vector3 bodyPos = body.position;
						Vector3 rootPos = root.position;
						Vector3 diff = bodyPos - rootPos;
						float sqrMagnitude = diff.sqrMagnitude;
						if (sqrMagnitude > radius * radius)
						{
							diff *= radius / Mathf.Sqrt(sqrMagnitude);
							body.position = rootPos + diff;
						}
					}
				}
				else
				{
					mBodies.RemoveAt(i--);
					bodyCount--;
				}
			}
		}
	}

	public void Clear()
	{
		mBodies.Clear();
	}
}
