using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WindBurstRegion : Dispatcher
{
	[NonSerialized]
	public Transform Root;

	private List<Rigidbody> mBodies = new List<Rigidbody>();

	private bool isAffectingCordy;

	public bool mPaused;

	public float timeBetweenBursts = 1f;

	public float randomTimeBetweenBursts;

	public float initialDelay;

	public float randomInitialDelay;

	public float forceAtBottom = 30f;

	public float forceAtTop = 25f;

	public bool ignoreMass = true;

	public float radius = 0.9f;

	public float height = 6f;

	private CoroutineHandle updateCoro;

	public event Callback onBurst;

	public event Callback onEmptyBurst;

	protected override void Awake()
	{
		Root = base.transform;
		base.Awake();
	}

	private void OnAfterWake(bool firstTime = true)
	{
		updateCoro = UpdateMgr.Inst.StartSequence(base.gameObject, DoUpdate());
		if (!base.gameObject.activeInHierarchy)
		{
			UpdateMgr.Inst.StopSequence(updateCoro);
		}
	}

	private void Start()
	{
		OnAfterWake();
		BoxCollider orAddComponent = SceneHelper.GetOrAddComponent<BoxCollider>(base.gameObject);
		orAddComponent.isTrigger = true;
		orAddComponent.size = new Vector3(2f * radius, height, 2f * radius);
		orAddComponent.center = new Vector3(0f, height * 0.5f, 0f);
	}

	private void OnEnable()
	{
		if (updateCoro != null)
		{
			UpdateMgr.Inst.ResumeSequence(updateCoro);
		}
	}

	private void OnDisable()
	{
		if (mBodies != null)
		{
			mBodies.Clear();
		}
		isAffectingCordy = false;
	}

	private void OnTriggerEnter(Collider c)
	{
		if (c.isTrigger)
		{
			return;
		}
		Rigidbody attachedRigidbody = c.attachedRigidbody;
		if (!(attachedRigidbody == null) && !attachedRigidbody.isKinematic)
		{
			mBodies.Add(attachedRigidbody);
			if (attachedRigidbody.GetComponent<Cordy>() != null)
			{
				isAffectingCordy = true;
			}
		}
	}

	private void OnTriggerExit(Collider c)
	{
		if (c.isTrigger)
		{
			return;
		}
		Rigidbody attachedRigidbody = c.attachedRigidbody;
		if (!(attachedRigidbody == null))
		{
			mBodies.Remove(attachedRigidbody);
			if (attachedRigidbody.GetComponent<Cordy>() != null)
			{
				isAffectingCordy = false;
			}
		}
	}

	private IEnumerator DoAddVelocity(Rigidbody body, Vector3 force, Vector3 up, float delay)
	{
		yield return WaitTimer.Wait(delay);
		if ((bool)body && !body.isKinematic)
		{
			Vector3 v = body.velocity;
			v -= up * Vector3.Dot(v, up);
			v += force;
			body.velocity = v;
		}
	}

	private IEnumerator DoUpdate()
	{
		yield return WaitTimer.Wait(UnityEngine.Random.Range(initialDelay, initialDelay + randomInitialDelay));
		while (true)
		{
			if (mPaused)
			{
				yield return null;
				continue;
			}
			Vector3 up = Root.up;
			int bodyCount = mBodies.Count;
			for (int i = 0; i < bodyCount; i++)
			{
				Rigidbody body = mBodies[i];
				if ((bool)body && !body.isKinematic)
				{
					Vector3 diff = Root.position - body.position;
					float heightDiff = 0f - Vector3.Dot(diff, up);
					diff += up * heightDiff;
					float topness = Mathf.InverseLerp(0f, height, heightDiff);
					float forceFactor = Mathf.Lerp(forceAtBottom, forceAtTop, topness);
					Vector3 dvel = up * forceFactor;
					if (!ignoreMass)
					{
						dvel /= body.mass;
					}
					UpdateMgr.Inst.StartSequence(base.gameObject, DoAddVelocity(body, dvel, up, topness * height / dvel.magnitude));
				}
			}
			if (isAffectingCordy)
			{
				Cordy cordy = Cordy.Inst;
				if (cordy.CurrentController is CordyWalk)
				{
					Vector3 v = cordy.Body.velocity;
					cordy.GetController<CordyJump>().Jump(false, true);
					cordy.Body.velocity = v;
				}
				CordyJump cordyJump = cordy.GetController<CordyJump>();
				cordyJump.DoubleJumps = 1;
				cordyJump.JumpAssists = 2;
			}
			if (bodyCount != 0)
			{
				if (onBurst != null)
				{
					onBurst(this);
				}
			}
			else if (onEmptyBurst != null)
			{
				onEmptyBurst(this);
			}
			yield return WaitTimer.Wait(UnityEngine.Random.Range(timeBetweenBursts, timeBetweenBursts + randomTimeBetweenBursts));
		}
	}

	public void PauseBursts(Dispatcher sender)
	{
		mPaused = true;
	}

	public void ResumeBursts(Dispatcher sender)
	{
		mPaused = false;
	}
}
