using System.Collections;
using UnityEngine;

public class DestructorWithFX : ReloadableMonoBehaviour
{
	public GameObject target;

	public Transform fxPrefab;

	public Transform fxOrigin;

	public int numPlayFX;

	public float fxDelayInbetween;

	public float randPosXRange;

	public float randPosYRange;

	public float randPosZRange;

	private void Start()
	{
		if (target == null)
		{
			target = base.gameObject;
		}
	}

	public void DestroyTarget(Dispatcher d)
	{
		UpdateMgr.Inst.StartSequence(null, DoDestroyTarget(), SequenceType.Normal, true);
	}

	private IEnumerator DoDestroyTarget()
	{
		if (fxPrefab != null)
		{
			CoroutineHandle fxProc = UpdateMgr.Inst.StartSequence(null, DoFX(), SequenceType.Normal, true);
			while (!fxProc.IsDone)
			{
				yield return null;
			}
		}
		Object.Destroy(target);
	}

	private IEnumerator DoFX()
	{
		float timer = 0f;
		while (numPlayFX > 0)
		{
			if (timer >= fxDelayInbetween)
			{
				SceneHelper.Duplicate(fxPrefab, new Vector3(Random.Range(fxOrigin.position.x - randPosXRange, fxOrigin.position.x + randPosXRange), Random.Range(fxOrigin.position.y - randPosYRange, fxOrigin.position.y + randPosYRange), Random.Range(fxOrigin.position.z - randPosZRange, fxOrigin.position.z + randPosZRange)), fxOrigin.rotation);
				numPlayFX--;
				timer = 0f;
			}
			timer += Time.deltaTime;
			yield return null;
		}
	}
}
