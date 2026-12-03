using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaterRegion : ReloadableMonoBehaviour
{
	private class BodyInfo
	{
		public Rigidbody body;

		public Vector3 prevVelocity;

		public BodyInfo(Rigidbody b)
		{
			body = b;
			if (b != null)
			{
				prevVelocity = b.velocity;
			}
		}
	}

	public Vector3 dragFactor = Vector3.zero;

	public Vector3 extraForce = Vector3.zero;

	private float maxHeight;

	private List<BodyInfo> mBodies = new List<BodyInfo>();

	private CoroutineHandle updateCoro;

	private void Awake()
	{
		TagTrigger[] componentsInChildren = GetComponentsInChildren<TagTrigger>(true);
		foreach (TagTrigger tagTrigger in componentsInChildren)
		{
			tagTrigger.onTriggered2 += OnEnter;
			tagTrigger.onExited2 += OnExit;
		}
		maxHeight = float.MinValue;
		Collider[] componentsInChildren2 = GetComponentsInChildren<Collider>(true);
		foreach (Collider collider in componentsInChildren2)
		{
			maxHeight = MathUtil.Max(maxHeight, collider.bounds.max.y);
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
		if (c.isTrigger)
		{
			return;
		}
		Rigidbody attachedRigidbody = c.attachedRigidbody;
		if (attachedRigidbody == null)
		{
			return;
		}
		mBodies.Add(new BodyInfo(attachedRigidbody));
		if (GlobalEmitters.Inst != null)
		{
			GlobalEmitters.Inst.EmitEx(GlobalEmitters.Inst.splash, attachedRigidbody.position, Vector3.up, new Vector3(attachedRigidbody.velocity.x, 0f, 0f));
		}
		PlaneBody component = attachedRigidbody.GetComponent<PlaneBody>();
		if ((bool)component)
		{
			component.underwaterness++;
			if (component is Cordy && Jukebox.Inst != null)
			{
				Jukebox.Inst.PlaySFX("SFX_splash", Random.Range(0.95f, 1.05f));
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
		if (attachedRigidbody == null)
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
		if (GlobalEmitters.Inst != null)
		{
			GlobalEmitters.Inst.EmitEx(GlobalEmitters.Inst.splash, attachedRigidbody.position, Vector3.up, new Vector3(attachedRigidbody.velocity.x, 0f, 0f));
		}
		PlaneBody component = attachedRigidbody.GetComponent<PlaneBody>();
		if ((bool)component)
		{
			component.underwaterness--;
			if (component is Cordy && Jukebox.Inst != null)
			{
				Jukebox.Inst.PlaySFX("SFX_splash", Random.Range(0.95f, 1.05f));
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
				if ((bool)body && !body.isKinematic)
				{
					Vector3 v = body.velocity;
					v = new Vector3(Ease.Towards(v.x, 0f, dragFactor.x), Ease.Towards(v.y, 0f, dragFactor.y), Ease.Towards(v.z, 0f, dragFactor.z));
					v += extraForce * Time.deltaTime;
					if (!body.isKinematic)
					{
						body.velocity = v;
					}
					if (MathUtil.Dist(v.sqrMagnitude, bodyInfo.prevVelocity.sqrMagnitude) > 64f)
					{
						Vector3 pos = body.position;
						float distFromTop = maxHeight - pos.y;
						if (distFromTop > 0f && GlobalEmitters.Inst != null)
						{
							float extraVelocity = MathUtil.Min(0f, distFromTop - 3f) * 5.5f;
							GlobalEmitters.Inst.EmitEx(GlobalEmitters.Inst.bubbles, pos, Vector3.up, new Vector3(0f - v.x, extraVelocity, 0f - v.z));
						}
					}
					bodyInfo.prevVelocity = v;
				}
				else
				{
					mBodies.RemoveAt(i--);
					bodyCount--;
				}
			}
		}
	}
}
