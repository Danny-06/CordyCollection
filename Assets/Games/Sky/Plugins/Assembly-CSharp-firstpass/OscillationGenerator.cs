using System;
using UnityEngine;

[AddComponentMenu("Signals/Oscillation Generator")]
public class OscillationGenerator : MonoBehaviour
{
	public const float kTwoPi = (float)Math.PI * 2f;

	public float oscillationsPerSecond = 1f;

	private float mAngle;

	private float mValue;

	public float Value
	{
		get
		{
			return mValue;
		}
	}

	private void Update()
	{
		mAngle += oscillationsPerSecond * ((float)Math.PI * 2f) * Time.deltaTime;
		mAngle %= (float)Math.PI * 2f;
		mValue = Mathf.Sin(mAngle);
	}
}
