using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WindRegion : MonoBehaviour
{
	private List<Rigidbody> mBodies = new List<Rigidbody>();

	private bool isAffectingCordy;

	private Transform mTransform;

	public float forceIntensityAtBottom = 60f;

	public float forceIntensityAtTop = 40f;

	public float funnelIntensityAtBottom = 50f;

	public float funnelIntensityAtTop;

	public float dragFactor = 0.95f;

	public float updateInterval = 0.1f;

	public float radius = 0.9f;

	public float height = 6f;

	public Transform GetTransform()
	{
		return mTransform;
	}

	private void Awake()
	{
		mTransform = base.transform;
		Spawnable spawnable = SceneHelper.SearchUpwardsFor<Spawnable>(base.transform);
		if (spawnable != null)
		{
			spawnable.onAfterWake = (Delegates.Action<bool>)Delegate.Combine(spawnable.onAfterWake, new Delegates.Action<bool>(OnRestart));
		}
	}

	private void OnRestart(bool firstTime = true)
	{
		StartCoroutine(DoUpdate());
	}

	private void Start()
	{
		BoxCollider boxCollider = base.gameObject.AddComponent<BoxCollider>();
		boxCollider.isTrigger = true;
		boxCollider.size = new Vector3(2f * radius, height, 2f * radius);
		boxCollider.center = new Vector3(0f, height * 0.5f, 0f);
		StartCoroutine(DoUpdate());
	}

	private void OnTriggerEnter(Collider c0)
	{
		if (c0.isTrigger)
		{
			return;
		}
		Rigidbody attachedRigidbody = c0.attachedRigidbody;
		if (!(attachedRigidbody == null))
		{
			mBodies.Add(attachedRigidbody);
			if (attachedRigidbody.GetComponent<Cordy>() != null)
			{
				isAffectingCordy = true;
			}
		}
	}

	private void OnTriggerExit(Collider c0)
	{
		if (c0.isTrigger)
		{
			return;
		}
		Rigidbody attachedRigidbody = c0.attachedRigidbody;
		if (!(attachedRigidbody == null))
		{
			mBodies.Remove(attachedRigidbody);
			if (attachedRigidbody.GetComponent<Cordy>() != null)
			{
				isAffectingCordy = false;
				CordyJump component = Cordy.Inst.GetComponent<CordyJump>();
				component.DoubleJumps = ((Cordy.Inst.Body.velocity.y > 1f && Options.Inst.difficulty != Difficulty.Easy) ? 1 : 2);
				component.JumpAssists = 2;
			}
		}
	}

	private IEnumerator DoUpdate()
	{
		yield return new WaitForSeconds(UnityEngine.Random.Range(0f, updateInterval));
		while (true)
		{
			Vector3 up = mTransform.up;
			int bodyCount = mBodies.Count;
			for (int i = 0; i < bodyCount; i++)
			{
				Rigidbody body = mBodies[i];
				if ((bool)body)
				{
					Vector3 diff = mTransform.position - body.position;
					float heightDiff = 0f - Vector3.Dot(diff, up);
					diff += up * heightDiff;
					float topness = Mathf.InverseLerp(0f, height, heightDiff);
					float forceFactor = Mathf.Lerp(forceIntensityAtBottom, forceIntensityAtTop, topness);
					float funFactor = Mathf.Lerp(funnelIntensityAtBottom, funnelIntensityAtTop, topness);
					Vector3 dvel = (up * forceFactor + diff * funFactor) * updateInterval;
					dvel -= body.velocity * (1f - Ease.AdjustRate(dragFactor, updateInterval));
					body.AddForce(dvel, ForceMode.VelocityChange);
				}
			}
			if (isAffectingCordy && up.y > 0.25f)
			{
				Cordy cordy = Cordy.Inst;
				if (cordy.CurrentController is CordyWalk)
				{
					cordy.GetController<CordyJump>().Jump(false, true);
				}
			}
			yield return new WaitForSeconds(updateInterval);
		}
	}
}
