using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RawInputMgr : MonoBehaviour
{
	public class AccelerometerResult
	{
		internal Vector3 mValue;

		internal bool mReady;

		public Vector3 value
		{
			get
			{
				return mValue;
			}
		}
	}

	public static RawInputMgr Inst;

	private List<AccelerometerResult> activeAccelerometerResults;

	private CoroutineHandle activeCoroutine;

	public CoroutineHandle GetRawAccelerometerInput(AccelerometerResult results)
	{
		activeAccelerometerResults.Add(results);
		if (activeCoroutine == null)
		{
			activeCoroutine = UpdateMgr.Inst.StartSequence(null, DoGetRawAccelerometerInput(), SequenceType.RealTime, true);
		}
		return activeCoroutine;
	}

	private void Awake()
	{
		if (Inst == null)
		{
			Inst = this;
		}
		activeAccelerometerResults = new List<AccelerometerResult>();
	}

	private IEnumerator DoGetRawAccelerometerInput()
	{
		Vector3 value = Input.acceleration;
		string xyzString = string.Empty;
		if (PortCompat.HasAndroidBridge)
		{
			AndroidJavaObject ajo = DeviceInfo.GetHelper();
			ajo.Call("beginGetAccelerometerInput");
			do
			{
				yield return null;
				xyzString = ajo.Call<string>("endGetAccelerometerInput", new object[0]);
			}
			while (xyzString.Length == 0);
		}
		else
		{
			// Port: no Java plugin, use Unity's own accelerometer reading.
			yield return null;
			value = Input.acceleration;
		}
		string[] xyz = xyzString.Split(',');
		float x;
		float y;
		float z;
		if (xyz.Length == 3 && float.TryParse(xyz[0], out x) && float.TryParse(xyz[1], out y) && float.TryParse(xyz[2], out z))
		{
			value = new Vector3(x, y, z);
			value *= 0.101936795f;
			float temp = value.x;
			value.x = 0f - value.y;
			value.y = temp;
			value.z = 0f - value.z;
		}
		int count = activeAccelerometerResults.Count;
		for (int i = 0; i < count; i++)
		{
			AccelerometerResult result = activeAccelerometerResults[i];
			result.mValue = value;
			result.mReady = true;
		}
		activeAccelerometerResults.Clear();
		activeCoroutine = null;
	}
}
