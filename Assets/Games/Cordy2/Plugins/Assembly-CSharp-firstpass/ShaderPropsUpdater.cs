using UnityEngine;

public class ShaderPropsUpdater : MonoBehaviour
{
	private const float durationShort = 1f;

	private const float durationLong = 960f;

	private float timeShort;

	private float timeLong;

	private float realtimeShort;

	private float realtimeLong;

	private void Update()
	{
		UpdateWrappedTime();
	}

	private void UpdateWrappedTime()
	{
		timeShort += Time.deltaTime;
		if (timeShort >= 1f)
		{
			timeShort -= Mathf.Floor(timeShort * 1f) * 1f;
		}
		timeLong += Time.deltaTime;
		if (timeLong >= 960f)
		{
			timeLong -= Mathf.Floor(timeLong * 0.0010416667f) * 960f;
		}
		realtimeShort += RealTime.DeltaTime;
		if (realtimeShort >= 1f)
		{
			realtimeShort -= Mathf.Floor(realtimeShort * 1f) * 1f;
		}
		realtimeLong += RealTime.DeltaTime;
		if (realtimeLong >= 960f)
		{
			realtimeLong -= Mathf.Floor(realtimeLong * 0.0010416667f) * 960f;
		}
		Shader.SetGlobalVector("_WrappedTime", new Vector4(realtimeShort, realtimeLong, timeShort, timeLong));
	}
}
