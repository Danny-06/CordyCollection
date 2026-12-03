using System.Collections;
using UnityEngine;

public class ParticleTrigger : Dispatcher
{
	public Transform fxPrefab;

	public int numPlayFX;

	public float fxDelayInbetween;

	public float randPosXRange;

	public float randPosYRange;

	public float randPosZRange;

	private void OnTriggerEnter(Collider c)
	{
		if (fxPrefab != null)
		{
			UpdateMgr.Inst.StartSequence(null, DoFX(c.transform, c.ClosestPointOnBounds(base.transform.position)), SequenceType.Normal, true);
		}
	}

	private void OnTriggerExit(Collider c)
	{
		if (fxPrefab != null)
		{
			UpdateMgr.Inst.StartSequence(null, DoFX(c.transform, c.ClosestPointOnBounds(base.transform.position)), SequenceType.Normal, true);
		}
	}

	private IEnumerator DoFX(Transform fxTransform, Vector3 contactPoint)
	{
		int timesPlayed = 0;
		float timer = 0f;
		while (timesPlayed < numPlayFX)
		{
			if (timer >= fxDelayInbetween)
			{
				SceneHelper.Duplicate(fxPrefab, new Vector3(Random.Range(contactPoint.x - randPosXRange, contactPoint.x + randPosXRange), Random.Range(contactPoint.y - randPosYRange, contactPoint.y + randPosYRange), Random.Range(contactPoint.z - randPosZRange, contactPoint.z + randPosZRange)), fxTransform.rotation);
				timesPlayed++;
				timer = 0f;
			}
			timer += Time.deltaTime;
			yield return null;
		}
	}
}
