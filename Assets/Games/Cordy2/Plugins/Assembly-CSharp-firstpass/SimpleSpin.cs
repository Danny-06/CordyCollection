using System.Collections;
using UnityEngine;

public class SimpleSpin : Dispatcher
{
	private const float angleDeltaThreshold = 0.001f;

	public bool rotateAutomatically = true;

	public float rotationDegreesPerSecond = 45f;

	public Vector3 localRotationAxis = Vector3.forward;

	public float degreesBetweenPauses = float.PositiveInfinity;

	public float pauseTime;

	public float pauseSnapToAngle = 15f;

	public float anglePhase;

	public string sfxId = string.Empty;

	private bool origRotateAutomatically = true;

	private float origAngle;

	private float mAngle;

	private Rigidbody mRigidbody;

	private Quaternion mOrigRotation;

	private bool rotationPaused;

	public float Angle
	{
		get
		{
			return mAngle;
		}
		set
		{
			if (Mathf.Abs(mAngle - value) >= 0.001f)
			{
				RotateTo(value);
			}
			mAngle = value;
		}
	}

	public float RotationSpeed
	{
		get
		{
			return (!rotateAutomatically) ? 0f : rotationDegreesPerSecond;
		}
		set
		{
			rotationDegreesPerSecond = value;
			if (!rotateAutomatically)
			{
				rotateAutomatically = true;
				base.enabled = true;
			}
		}
	}

	public event Callback onPauseBegin;

	public event Callback onPauseEnd;

	public void StartAutoSpin(Dispatcher dispatcher)
	{
		rotateAutomatically = true;
		if (sfxId != null)
		{
			Jukebox.Inst.PlaySFX(sfxId);
		}
		base.enabled = true;
	}

	public void StopAutoSpin(Dispatcher dispatcher)
	{
		if ((bool)this)
		{
			rotateAutomatically = false;
			base.enabled = false;
		}
	}

	private void Start()
	{
		Transform transform = base.transform;
		mOrigRotation = transform.localRotation;
		if (!rotateAutomatically)
		{
			base.enabled = false;
		}
		Rigidbody rigidbody = transform.GetComponent<Rigidbody>();
		if (!rigidbody)
		{
			Rigidbody rigidbody2 = transform.gameObject.AddComponent<Rigidbody>();
			rigidbody = rigidbody2;
			if ((bool)rigidbody)
			{
				rigidbody.isKinematic = true;
				rigidbody.useGravity = false;
			}
		}
		mRigidbody = rigidbody;
	}

	private void RotateTo(float angle)
	{
		mRigidbody.MoveRotation(mOrigRotation * Quaternion.AngleAxis(angle, localRotationAxis));
	}

	private void FixedUpdate()
	{
		if (rotationPaused)
		{
			return;
		}
		float num = (Angle + Time.deltaTime * rotationDegreesPerSecond) % 360f;
		anglePhase += Time.deltaTime * Mathf.Abs(rotationDegreesPerSecond);
		if (anglePhase > degreesBetweenPauses)
		{
			anglePhase -= degreesBetweenPauses;
			if (pauseSnapToAngle > 0.25f)
			{
				num = Mathf.Floor((num + pauseSnapToAngle * 0.5f) / pauseSnapToAngle) * pauseSnapToAngle;
			}
			rotationPaused = true;
			Angle = num;
			if (onPauseBegin != null)
			{
				onPauseBegin(this);
			}
			UpdateMgr.Inst.StartSequence(null, ReactivateAfter(pauseTime));
		}
		else
		{
			Angle = num;
		}
	}

	private IEnumerator ReactivateAfter(float seconds)
	{
		yield return WaitTimer.Wait(seconds);
		if ((bool)this)
		{
			rotationPaused = false;
			if (sfxId != null)
			{
				Jukebox.Inst.PlaySFX(sfxId);
			}
			if (onPauseEnd != null)
			{
				onPauseEnd(this);
			}
		}
	}

	private new void Awake()
	{
		base.Awake();
		OnRestart();
	}

	private void OnRestart(bool firstTime = true)
	{
		if (firstTime)
		{
			origRotateAutomatically = rotateAutomatically;
			origAngle = Angle;
			return;
		}
		rotateAutomatically = origRotateAutomatically;
		if (rotateAutomatically)
		{
			rotationPaused = false;
			return;
		}
		Angle = origAngle;
		rotationPaused = false;
		base.enabled = false;
	}
}
