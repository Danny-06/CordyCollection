using System;
using System.Collections;
using UnityEngine;

[AddComponentMenu("Gameplay/Launch Pad")]
public class LauncherButton : Dispatcher, IPressable
{
	public Transform launchTarget;

	public float launchHeight = 4f;

	public float launchSpeed = 10f;

	public Vector3 targetOffset = new Vector3(0f, 0.5f, 0f);

	public Vector3 padFlipTilt = new Vector3(1f, 1f, 0f);

	public bool useCustomCameraAttribs;

	public CordyCamera.Attribs customCameraAttribs;

	public Transform buttonCap;

	public float extendDistance = 1f;

	public float extendTime = 0.2f;

	public float retractDelay;

	public float retractTime = 0.5f;

	private CordyCamera mCamera;

	private SharedSoundFX mSfx;

	private bool mPressed;

	public event Callback onPressed;

	private void Start()
	{
		onPressed = (Callback)Delegate.Combine(onPressed, new Callback(InitiateLaunch));
		mCamera = SceneHelper.Find<CordyCamera>();
		mSfx = GetComponent<SharedSoundFX>();
		if (launchTarget != null)
		{
			Transform parent = buttonCap.parent;
			if (parent == null)
			{
				parent = buttonCap;
			}
			Vector3 normalized = (launchTarget.position - parent.position).normalized;
			Vector3 right = parent.right;
			normalized -= parent.up * Vector3.Dot(parent.up, normalized);
			right -= parent.up * Vector3.Dot(parent.up, right);
			float num = Vector3.Angle(parent.right, normalized);
			if (Vector3.Dot(Vector3.Cross(normalized, right), parent.up) > 0f)
			{
				num = 0f - num;
			}
			parent.Rotate(0f, num, 0f);
		}
		buttonCap.gameObject.AddComponent<PushButtonPlug>().pushButton = this;
	}

	private void InitiateLaunch(Dispatcher sender)
	{
		if (launchTarget != null)
		{
			StartCoroutine(DoLaunchCordy());
		}
	}

	private IEnumerator DoLaunchCordy()
	{
		if (useCustomCameraAttribs)
		{
			mCamera.PushAttribs(null);
			mCamera.SetAttrib(customCameraAttribs);
		}
		Cordy cordy = Cordy.Inst;
		Vector3 pointA = cordy.Root.position;
		CordyFreefall freefall = cordy.GetController<CordyFreefall>();
		freefall.IsLaunched = true;
		cordy.RequestController<CordyFreefall>();
		cordy.Body.isKinematic = true;
		cordy.EnableSnapToPlane(false);
		cordy.DisablePlaneToggle(this);
		cordy.GetComponent<CordyInput>().DisableInput(null);
		cordy.Body.interpolation = RigidbodyInterpolation.None;
		Vector3 lastPos = cordy.Root.position;
		float u = 0f;
		while (u < 1f)
		{
			Vector3 pointB = launchTarget.position + targetOffset;
			float dist = (pointA - pointB).magnitude;
			u += launchSpeed * Time.deltaTime / dist;
			if (u >= 1f)
			{
				u = 1f;
			}
			Vector3 pos = Vector3.Lerp(pointA, pointB, u);
			pos.y += (1f - (u + u - 1f) * (u + u - 1f)) * launchHeight;
			Vector3 change = pos - lastPos;
			lastPos = pos;
			cordy.Root.position = pos;
			if (change.sqrMagnitude > 0.01f)
			{
				change = cordy.Root.localRotation * change;
				change.y += change.magnitude * (1f + 7f * (1f - 4f * u * (1f - u)));
				Vector3 desiredLocalUp = Vector3.Cross(change, Vector3.Cross(change, Vector3.up));
				if (desiredLocalUp.sqrMagnitude > 0.01f)
				{
					cordy.Rig.SetRotorTarget(Vector3.zero, Quaternion.LookRotation(desiredLocalUp, change));
				}
			}
			yield return null;
		}
		cordy.Root.position = launchTarget.position + targetOffset;
		cordy.Rig.ResetRotorTarget();
		freefall.IsLaunched = false;
		cordy.EnableSnapToPlane(true);
		cordy.EnablePlaneToggle(this);
		cordy.ResetPlane();
		cordy.Body.interpolation = RigidbodyInterpolation.Interpolate;
		cordy.Body.isKinematic = false;
		cordy.GetComponent<CordyInput>().EnableInput(null);
		if (useCustomCameraAttribs)
		{
			mCamera.PopAttribs(null);
		}
	}

	private IEnumerator OnPress()
	{
		if ((bool)mSfx)
		{
			mSfx.Play(1f);
		}
		mPressed = true;
		if (onPressed != null)
		{
			onPressed(this);
		}
		Quaternion initialRotation = buttonCap.localRotation;
		Quaternion finalRotation = initialRotation * Quaternion.FromToRotation(Vector3.up, padFlipTilt.normalized);
		for (float t = Time.deltaTime; t < extendTime; t += Time.deltaTime)
		{
			buttonCap.localRotation = Quaternion.Slerp(initialRotation, finalRotation, Mathf.Clamp01(t / extendTime));
			yield return null;
		}
		buttonCap.localRotation = finalRotation;
		if (retractDelay > 0f)
		{
			yield return new WaitForSeconds(retractDelay);
		}
		for (float t2 = 0f; t2 < retractTime; t2 += Time.deltaTime)
		{
			buttonCap.localRotation = Quaternion.Slerp(finalRotation, initialRotation, Mathf.Clamp01(t2 / retractTime));
			yield return null;
		}
		buttonCap.localRotation = initialRotation;
		mPressed = false;
	}

	public void Press(Dispatcher sender)
	{
		StartCoroutine(OnPress());
	}

	public void Press()
	{
		StartCoroutine(OnPress());
	}

	public bool ShouldDisableOnPress()
	{
		return false;
	}

	public bool CanPress(Collision presserCollision)
	{
		if (presserCollision.rigidbody == Cordy.Inst.Body)
		{
			return !mPressed;
		}
		return false;
	}
}
