using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WindRegion : ReloadableMonoBehaviour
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

	private CoroutineHandle updateCoro;

	public Transform GetTransform()
	{
		return mTransform;
	}

	private void Awake()
	{
		mTransform = base.transform;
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
				CordyJump controller = Cordy.Inst.GetController<CordyJump>();
				controller.DoubleJumps = 1;
				controller.JumpAssists = 2;
			}
		}
	}

	private IEnumerator DoUpdate()
	{
		yield return WaitTimer.Wait(Random.Range(0f, updateInterval));
		while (true)
		{
			Vector3 up = mTransform.up;
			int bodyCount = mBodies.Count;
			for (int i = 0; i < bodyCount; i++)
			{
				Rigidbody body = mBodies[i];
				if ((bool)body && !body.isKinematic)
				{
					Vector3 diff = mTransform.position - body.position;
					float heightDiff = 0f - Vector3.Dot(diff, up);
					diff += up * heightDiff;
					float topness = Mathf.InverseLerp(0f, height, heightDiff);
					float forceFactor = Mathf.Lerp(forceIntensityAtBottom, forceIntensityAtTop, topness);
					float funFactor = Mathf.Lerp(funnelIntensityAtBottom, funnelIntensityAtTop, topness);
					Vector3 dvel = (up * forceFactor + diff * funFactor) * updateInterval;
					dvel -= body.velocity * (1f - Ease.AdjustRate(dragFactor, updateInterval));
					body.velocity += dvel;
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
			yield return WaitTimer.Wait(updateInterval);
		}
	}
}
