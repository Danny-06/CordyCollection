using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoiResponder : ReloadableMonoBehaviour
{
	public Transform headJoint;

	public float xAngleMin = -60f;

	public float xAngleMax = 60f;

	public float yAngleMin = -45f;

	public float yAngleMax = 45f;

	public float targetUpdateInterval = 0.6f;

	public float blendSpeed = 2f;

	public TimeCategory timeType = TimeCategory.Game;

	[NonSerialized]
	public List<Transform> pointsOfInterest;

	[NonSerialized]
	public float nextTargetUpdate;

	[NonSerialized]
	public bool disable;

	private Transform pointOfInterest;

	private Transform oldPointOfInterest;

	private float factor;

	public bool lookAtTouchables = true;

	private CordyInput mCordyInput;

	public bool lookAtZapDrops = true;

	private List<Transform> allZapDrops;

	public bool lookAtEnemies = true;

	private List<Transform> allEnemies;

	public bool lookAtCordy;

	private List<Transform> allStandardPoiTargets;

	private void Awake()
	{
		pointsOfInterest = new List<Transform>();
		nextTargetUpdate = 1.5f;
	}

	private void Start()
	{
		Cordy inst = Cordy.Inst;
		if ((bool)inst)
		{
			mCordyInput = inst.GetComponent<CordyInput>();
		}
		allZapDrops = new List<Transform>();
		UnityEngine.Object[] array = UnityEngine.Object.FindObjectsOfType(typeof(AppDrop));
		for (int i = 0; i < array.Length; i++)
		{
			Component component = (Component)array[i];
			allZapDrops.Add(component.transform);
		}
		allEnemies = new List<Transform>();
		UnityEngine.Object[] array2 = UnityEngine.Object.FindObjectsOfType(typeof(EnemyBody));
		for (int j = 0; j < array2.Length; j++)
		{
			Component component2 = (Component)array2[j];
			allEnemies.Add(component2.transform);
		}
		allStandardPoiTargets = new List<Transform>();
		GameObject[] array3 = GameObject.FindGameObjectsWithTag("POITarget");
		foreach (GameObject gameObject in array3)
		{
			PoiResponder poiResponder = SceneHelper.SearchUpwardsFor<PoiResponder>(gameObject.transform);
			if (poiResponder != this)
			{
				allStandardPoiTargets.Add(gameObject.transform);
			}
		}
	}

	private void LateUpdate()
	{
		float num = RealTime.TimeFor(timeType);
		if (num > nextTargetUpdate)
		{
			pointOfInterest = ChooseTarget();
			nextTargetUpdate = num + targetUpdateInterval;
		}
		if (oldPointOfInterest != pointOfInterest)
		{
			if (factor >= 1f)
			{
				factor = 0f;
			}
			factor += RealTime.DeltaFor(timeType) * blendSpeed;
			if (factor >= 1f)
			{
				factor = 0f;
				oldPointOfInterest = pointOfInterest;
			}
		}
		if ((bool)headJoint && ((bool)pointOfInterest || ((bool)oldPointOfInterest && factor < 1f)))
		{
			Vector3 vector = ((factor >= 1f) ? pointOfInterest.position : (((bool)pointOfInterest && (bool)oldPointOfInterest) ? MathUtil.Lerp(oldPointOfInterest.position, pointOfInterest.position, factor) : ((!pointOfInterest) ? oldPointOfInterest.position : pointOfInterest.position)));
			Vector3 normalized = (vector - headJoint.position).normalized;
			float num2 = MathUtil.RescaleClamped(normalized.x, -1f, 1f, xAngleMin, xAngleMax);
			float num3 = MathUtil.RescaleClamped(normalized.y, -1f, 1f, yAngleMin, yAngleMax);
			Quaternion quaternion = Quaternion.AngleAxis(num2 * Vector3.Dot(headJoint.forward, Vector3.right), Vector3.right) * Quaternion.AngleAxis(num3 * Vector3.Dot(headJoint.right, -Vector3.up) * MathUtil.Min(1f, 1f + Vector3.Dot(headJoint.up, normalized)), Vector3.forward);
			if (factor >= 1f || ((bool)pointOfInterest && (bool)oldPointOfInterest))
			{
				headJoint.localRotation *= quaternion;
			}
			else if ((bool)pointOfInterest)
			{
				headJoint.localRotation *= Quaternion.Lerp(Quaternion.identity, quaternion, factor);
			}
			else
			{
				headJoint.localRotation *= Quaternion.Lerp(Quaternion.identity, quaternion, 1f - factor);
			}
		}
	}

	private Transform ChooseTarget()
	{
		if (disable)
		{
			return null;
		}
		Transform nearest = GetNearest(pointsOfInterest);
		if ((bool)nearest)
		{
			return nearest;
		}
		return ChooseFallbackTarget();
	}

	private Transform GetNearest(List<Transform> pointsOfInterest, float maxDist = 999999f, float maxYDist = 999999f)
	{
		int count = pointsOfInterest.Count;
		switch (count)
		{
		case 0:
			return null;
		case 1:
			if (maxDist >= 999999f)
			{
				Transform transform = pointsOfInterest[0];
				if (!transform || !transform.gameObject.activeInHierarchy)
				{
					return null;
				}
				return transform;
			}
			break;
		}
		Vector3 vector = ((!(headJoint != null)) ? base.transform.position : headJoint.position);
		float num = maxDist * maxDist;
		int num2 = -1;
		for (int i = 0; i < count; i++)
		{
			Transform transform2 = pointsOfInterest[i];
			if ((bool)transform2 && transform2.gameObject.activeInHierarchy)
			{
				Vector3 vector2 = transform2.position - vector;
				float sqrMagnitude = vector2.sqrMagnitude;
				if (sqrMagnitude < num && MathUtil.Abs(vector2.y) < maxYDist)
				{
					num = sqrMagnitude;
					num2 = i;
				}
			}
		}
		if (num2 == -1)
		{
			return null;
		}
		return pointsOfInterest[num2];
	}

	private Transform ChooseFallbackTarget()
	{
		if (lookAtTouchables && (bool)mCordyInput && mCordyInput.enabled)
		{
			ITouchable bestTouchTarget = mCordyInput.GetBestTouchTarget();
			if (bestTouchTarget != null)
			{
				MonoBehaviour monoBehavior = bestTouchTarget.GetMonoBehavior();
				if ((bool)monoBehavior && monoBehavior.gameObject.activeInHierarchy)
				{
					return monoBehavior.transform;
				}
			}
		}
		Transform nearest = GetNearest(allStandardPoiTargets, 8f, 5.1f);
		if (!nearest && lookAtZapDrops)
		{
			nearest = GetNearest(allZapDrops, 8f, 4.5f);
		}
		if (!nearest && lookAtEnemies)
		{
			nearest = GetNearest(allEnemies, 8f, 4.5f);
		}
		if (!nearest && lookAtCordy)
		{
			nearest = Cordy.Inst.Rig.headJoint;
		}
		return nearest;
	}

	public void ForceSetTarget(Transform target, float delay)
	{
		if (delay > 1E-05f)
		{
			UpdateMgr.Inst.StartSequence(null, DoForceSetTargetAfterDelay(target, delay), (timeType != TimeCategory.Game) ? SequenceType.RealTime : SequenceType.Normal);
			return;
		}
		pointOfInterest = target;
		nextTargetUpdate = ((!(target == null)) ? float.MaxValue : Time.time);
	}

	private IEnumerator DoForceSetTargetAfterDelay(Transform target, float delay)
	{
		for (float t = 0f; t < delay; t += RealTime.DeltaFor(timeType))
		{
			yield return null;
		}
		ForceSetTarget(target, 0f);
	}
}
