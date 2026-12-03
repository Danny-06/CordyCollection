using System.Collections;
using UnityEngine;

public class TimeBandit : ReloadableMonoBehaviour
{
	public float timeScale = 1f;

	public float duration = 0.25f;

	public float timeout;

	public void ApplyTimeScale(Dispatcher sender)
	{
		StopAllCoroutines();
		StartCoroutine(DoTransition(timeScale));
	}

	public void ReleaseTimeScale(Dispatcher sender)
	{
		StopAllCoroutines();
		StartCoroutine(DoTransition(1f));
	}

	private IEnumerator DoTransition(float toThis)
	{
		float speed = 1f / duration;
		float low = PauseManager.Inst.UnpausedTimeScale;
		for (float t = 0f; t < duration; t += RealTime.DeltaTime)
		{
			PauseManager.Inst.SetUnpausedTimeScale(Mathf.Lerp(low, toThis, speed * t));
			yield return null;
		}
		PauseManager.Inst.SetUnpausedTimeScale(toThis);
		if (timeout > 1E-30f)
		{
			for (float t2 = 0f; t2 < timeout; t2 += RealTime.DeltaTime)
			{
				yield return null;
			}
			for (float t3 = 0f; t3 < duration; t3 += RealTime.DeltaTime)
			{
				PauseManager.Inst.SetUnpausedTimeScale(Mathf.Lerp(toThis, low, speed * t3));
				yield return null;
			}
			PauseManager.Inst.SetUnpausedTimeScale(1f);
		}
	}

	private void OnDestroy()
	{
		PauseManager.Inst.SetUnpausedTimeScale(1f);
	}
}
