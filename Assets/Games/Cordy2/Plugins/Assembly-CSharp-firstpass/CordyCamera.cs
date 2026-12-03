using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CordyCamera : ReloadableMonoBehaviour
{
	[Serializable]
	public class Bound
	{
		public bool limit;

		public float min;

		public float max;

		public Bound Clone()
		{
			Bound bound = new Bound();
			bound.limit = limit;
			bound.min = min;
			bound.max = max;
			return bound;
		}

		public void Clamp(ref float u)
		{
			if (limit)
			{
				u = Mathf.Clamp(u, min, max);
			}
		}
	}

	[Serializable]
	public class Attribs
	{
		public Vector3 lookAt = new Vector3(0f, 1f, 0f);

		public Vector3 position = new Vector3(0f, 1f, 8.25f);

		public float blendDuration = 2f;

		public Transform target;

		public Transform overrideLocation;

		public float overrideRotationFactor = 0.5f;

		public bool lockX;

		public bool lockY;

		public Bound limitX;

		public Bound limitY;

		public Bound limitZ;

		public bool limitIsRelative;

		[HideInInspector]
		public bool lockToLine;

		[HideInInspector]
		public Vector3 lockToLineOrigin;

		[HideInInspector]
		public Vector3 lockToLineDirection;

		public Vector3 positionEasing = new Vector3(0.999f, 0.95f, 0.999f);

		public float rotationEasing = 0.99f;

		public float targetSpeedEasing = 0.8f;

		public float predictionRate = 0.4f;

		public Vector2 lookPredictionRate = new Vector2(0.08f, 0.08f);

		public Vector2 lookPredictionRateWhenFalling = new Vector2(0.08f, 0.16f);

		public Vector2 lookPredictionMin = new Vector2(-2f, 0f);

		public Vector2 lookPredictionMax = new Vector2(2f, 0f);

		public float lookPredictionEasing = 0.8f;

		public bool allowTilt;

		public Transform ownerTransform;

		public Vector3 positionCorrected
		{
			get
			{
				Vector3 result = position;
				result.x = 2f * lookAt.x - position.x;
				return result;
			}
		}

		public Attribs Clone()
		{
			Attribs attribs = new Attribs();
			attribs.target = target;
			attribs.overrideLocation = overrideLocation;
			attribs.overrideRotationFactor = overrideRotationFactor;
			attribs.lookAt = lookAt;
			attribs.position = position;
			attribs.positionEasing = positionEasing;
			attribs.rotationEasing = rotationEasing;
			attribs.targetSpeedEasing = targetSpeedEasing;
			attribs.lookPredictionRate = lookPredictionRate;
			attribs.lookPredictionRateWhenFalling = lookPredictionRateWhenFalling;
			attribs.lookPredictionMin = lookPredictionMin;
			attribs.lookPredictionMax = lookPredictionMax;
			attribs.lookPredictionEasing = lookPredictionEasing;
			attribs.predictionRate = predictionRate;
			attribs.blendDuration = blendDuration;
			attribs.limitX = limitX.Clone();
			attribs.limitY = limitY.Clone();
			attribs.limitZ = limitZ.Clone();
			attribs.allowTilt = allowTilt;
			attribs.limitIsRelative = limitIsRelative;
			attribs.ownerTransform = ownerTransform;
			attribs.lockToLine = lockToLine;
			attribs.lockToLineOrigin = lockToLineOrigin;
			attribs.lockToLineDirection = lockToLineDirection;
			return attribs;
		}

		public Plane GetPlane()
		{
			return Cordy.Inst.GetPlane();
		}

		public void GetPredictionVelocity(out Vector3 velocity)
		{
			if ((bool)target)
			{
				Rigidbody rigidbody = target.GetComponent<Rigidbody>();
				velocity = ((!rigidbody) ? Vector3.zero : rigidbody.velocity);
			}
			else
			{
				velocity = Cordy.Inst.Body.velocity;
			}
			velocity *= Time.timeScale;
		}

		public void GetArmTarget(out Vector3 arm, out float pitchDegrees, Vector3 tiltOffset, float groundedFactor)
		{
			Quaternion quaternion = Quaternion.LookRotation(GetPlane().normal);
			arm = positionCorrected + tiltOffset - (lookAt - tiltOffset);
			float magnitude = arm.magnitude;
			arm /= magnitude;
			pitchDegrees = Mathf.Asin(0f - arm.y) * 57.29578f;
			arm.y = 0f;
			arm = quaternion * (arm * magnitude);
		}
	}

	private class CameraState
	{
		public Vector3 position;

		public Quaternion rotation;

		public float blendTime;

		public CameraState previous;

		public Attribs attribs;

		public Vector3 arm;

		public float pitchDegrees;

		public Vector3 velocity;

		public Vector3 lookVelocity;

		public Vector3 tempTargetOffset;

		private Vector3 tiltOffset = Vector3.zero;

		private float mGroundedFactor = 1f;

		private bool mFrozenX;

		private float mShakeRad;

		public CameraState(Attribs attribs, CameraState previous)
		{
			this.attribs = attribs;
			this.previous = previous;
			blendTime = ((previous != null) ? 0f : attribs.blendDuration);
			mShakeRad = 0f;
			if ((bool)attribs.overrideLocation)
			{
				position = attribs.overrideLocation.position;
				rotation = GetOverrideRotation();
			}
			else if (previous == null || (bool)previous.attribs.overrideLocation)
			{
				attribs.GetArmTarget(out arm, out pitchDegrees, tiltOffset, mGroundedFactor);
				attribs.GetPredictionVelocity(out velocity);
				lookVelocity = velocity;
				ComputePosition(out position, out rotation);
			}
			else
			{
				arm = previous.arm;
				pitchDegrees = previous.pitchDegrees;
				lookVelocity = previous.lookVelocity;
				velocity = previous.velocity;
				position = previous.position;
				rotation = previous.rotation;
			}
		}

		public void FreezeX(bool freeze)
		{
			mFrozenX = freeze;
		}

		public void ResetEasing()
		{
			attribs.GetArmTarget(out arm, out pitchDegrees, tiltOffset, mGroundedFactor);
			attribs.GetPredictionVelocity(out velocity);
			lookVelocity = velocity;
			ComputePosition(out position, out rotation);
			blendTime = attribs.blendDuration;
			previous = null;
		}

		private Quaternion GetOverrideRotation()
		{
			Vector3 vector = ((!attribs.target) ? Cordy.Inst.Rig.Root.position : attribs.target.position);
			return Quaternion.Lerp(Quaternion.LookRotation(vector - attribs.overrideLocation.position), attribs.overrideLocation.rotation, attribs.overrideRotationFactor);
		}

		public void Update(out Vector3 p, out Quaternion r)
		{
			if (attribs.overrideLocation != null)
			{
				if (previous == null)
				{
					p = attribs.overrideLocation.position;
					r = GetOverrideRotation();
					return;
				}
				blendTime += RealTime.DeltaTime;
				float num = Mathf.Clamp01(blendTime / MathUtil.Max(0.01f, attribs.blendDuration));
				if (num < 1f)
				{
					previous.Update(out p, out r);
					num = 1f - (num - 1f) * (num - 1f) * (num - 1f) * (num - 1f);
					p = Vector3.Lerp(p, attribs.overrideLocation.position, num);
					r = Quaternion.Slerp(r, GetOverrideRotation(), num);
				}
				else
				{
					previous = null;
					p = attribs.overrideLocation.position;
					r = GetOverrideRotation();
				}
				return;
			}
			UpdateTilt();
			float num2 = ((!Cordy.Inst.IsGrounded) ? 0f : 1f);
			mGroundedFactor = Ease.Towards(mGroundedFactor, num2, 1f - 0.75f * MathUtil.Abs(mGroundedFactor - num2), RealTime.DeltaTime);
			Vector3 target;
			float target2;
			attribs.GetArmTarget(out target, out target2, tiltOffset, mGroundedFactor);
			Vector3 vector = arm;
			arm = Ease.SlerpTowards(arm, target, attribs.rotationEasing, RealTime.DeltaTime);
			pitchDegrees = Ease.Towards(pitchDegrees, target2, attribs.rotationEasing, RealTime.DeltaTime);
			Vector3 vector2;
			attribs.GetPredictionVelocity(out vector2);
			lookVelocity = Ease.Towards(lookVelocity, vector2, attribs.lookPredictionEasing, RealTime.DeltaTime);
			Vector3 curr = ((!Cordy.Inst.IsGrounded || !(Vector3.Dot(velocity, vector2) > 0f)) ? velocity : MathUtil.Rescale(velocity * 3f + vector2, velocity.magnitude));
			velocity = Ease.Towards(curr, vector2, attribs.targetSpeedEasing, RealTime.DeltaTime);
			Vector3 vector3;
			ComputePosition(out vector3, out rotation);
			bool flag = attribs.limitIsRelative && attribs.ownerTransform != null;
			if (!zoomOutActive)
			{
				if (flag)
				{
					vector3 -= attribs.ownerTransform.position;
				}
				attribs.limitX.Clamp(ref vector3.x);
				attribs.limitY.Clamp(ref vector3.y);
				attribs.limitZ.Clamp(ref vector3.z);
				if (flag)
				{
					vector3 += attribs.ownerTransform.position;
				}
				if (!mFrozenX)
				{
					position.x = Ease.Towards(position.x, vector3.x, attribs.positionEasing.x, RealTime.DeltaTime);
				}
				else
				{
					position.x = Ease.Towards(position.x, vector3.x, attribs.positionEasing.x, RealTime.DeltaTime * 0.125f);
				}
				if (vector3.y >= position.y)
				{
					position.y = Ease.Towards(position.y, vector3.y, attribs.positionEasing.y, RealTime.DeltaTime);
				}
				else
				{
					position.y = Ease.Towards(position.y, vector3.y, MathUtil.Max(0.999f, attribs.positionEasing.y), RealTime.DeltaTime);
				}
			}
			position.z = Ease.Towards(position.z, vector3.z, attribs.positionEasing.z, RealTime.DeltaTime);
			position += arm - vector;
			if (previous == null)
			{
				p = position;
				r = rotation;
			}
			else
			{
				blendTime += RealTime.DeltaTime;
				float num3 = Mathf.Clamp01(blendTime / MathUtil.Max(0.01f, attribs.blendDuration));
				if (num3 < 1f)
				{
					previous.Update(out p, out r);
					num3 = 1f - (num3 - 1f) * (num3 - 1f) * (num3 - 1f) * (num3 - 1f);
					p = Vector3.Lerp(p, position, num3);
					r = Quaternion.Slerp(r, rotation, num3);
				}
				else
				{
					previous = null;
					p = position;
					r = rotation;
				}
			}
			tempTargetOffset = Vector3.zero;
		}

		private void UpdateTilt()
		{
			tiltOffset = Vector3.zero;
			Vector3 vector = ((!(lookVelocity.y > -0.01f)) ? attribs.lookPredictionRateWhenFalling : attribs.lookPredictionRate);
			if (vector.sqrMagnitude > 0.001f)
			{
				Vector3 normal = attribs.GetPlane().normal;
				Vector3 rhs = Vector3.Cross(Vector3.up, normal);
				Vector3 vector2 = Vector3.right * Vector3.Dot(lookVelocity, rhs);
				vector2.y = lookVelocity.y;
				vector2 = Vector2.Scale(vector2, vector);
				if (vector.x < 0f)
				{
					vector2.x = 0f - vector2.x;
				}
				if (vector2.x < attribs.lookPredictionMin.x)
				{
					vector2.x = attribs.lookPredictionMin.x;
				}
				if (vector2.y < attribs.lookPredictionMin.y)
				{
					vector2.y = attribs.lookPredictionMin.y;
				}
				if (vector2.x > attribs.lookPredictionMax.x)
				{
					vector2.x = attribs.lookPredictionMax.x;
				}
				if (vector2.y > attribs.lookPredictionMax.y)
				{
					vector2.y = attribs.lookPredictionMax.y;
				}
				tiltOffset -= vector2;
				if (attribs.lockX)
				{
					tiltOffset.x = 0f;
					tiltOffset.z = 0f;
				}
				if (attribs.lockY)
				{
					tiltOffset.y = 0f;
				}
			}
		}

		private void ComputePosition(out Vector3 position, out Quaternion rotation)
		{
			Vector3 vector = Cordy.Inst.Rig.Root.position;
			if ((bool)attribs.target)
			{
				position = attribs.target.position;
			}
			else
			{
				position = vector;
			}
			if (attribs.lockToLine)
			{
				position = attribs.lockToLineOrigin + attribs.lockToLineDirection * Vector3.Dot(position - attribs.lockToLineOrigin, attribs.lockToLineDirection);
			}
			position += attribs.predictionRate * velocity + arm + attribs.lookAt;
			if (!attribs.lockY)
			{
				position.y += attribs.position.y - attribs.lookAt.y;
			}
			position += tempTargetOffset;
			Vector3 vector2 = tiltOffset;
			Vector3 normal = attribs.GetPlane().normal;
			if (normal.z < 0.9f)
			{
				if (normal.z < -0.9f)
				{
					vector2.x = 0f - vector2.x;
					vector2.z = 0f - vector2.z;
				}
				else
				{
					vector2 = Quaternion.FromToRotation(Vector3.forward, attribs.GetPlane().normal) * vector2;
				}
			}
			position += vector2;
			Vector3 normalized = Vector3.Cross(Vector3.up, arm).normalized;
			rotation = Quaternion.AngleAxis(pitchDegrees, normalized) * Quaternion.LookRotation(-arm);
			float x = attribs.positionCorrected.x;
			if (attribs.lockX)
			{
				position.x = x;
			}
			if (attribs.lockY)
			{
				position.y = vector.y;
				position.y += attribs.position.y;
				position.y += 2f * (attribs.lookAt.y - attribs.position.y) * mGroundedFactor;
			}
			float num = 1.5f / ((float)PortScreen.width / (float)PortScreen.height);
			if (attribs.lockX)
			{
			}
			if (attribs.lockY)
			{
				float num2 = position.y - vector.y;
				float num3 = num2 * (1f - num);
				position.y += num3;
			}
			if (cameraShake)
			{
				position.y += Mathf.Sin(mShakeRad) * 4.8f;
				position.x += Mathf.Cos(mShakeRad) * 0.3f;
				mShakeRad += Time.deltaTime * UnityEngine.Random.Range(25f, 50f) * (float)Math.PI;
			}
		}
	}

	public Attribs attribs;

	private Camera mCam;

	private Transform mCamRoot;

	private List<Attribs> mAttribStack;

	private CameraState mState;

	public static CordyCamera Inst;

	public static bool cameraShake;

	private static bool zoomOutActive;

	public Camera CurrentMainCam
	{
		get
		{
			return mCam;
		}
	}

	public void PushAttribs(Dispatcher sender)
	{
		if (mAttribStack == null)
		{
			mAttribStack = new List<Attribs>(4);
			if (mState == null)
			{
				mState = new CameraState(attribs, null);
			}
		}
		mAttribStack.Add(mState.attribs);
	}

	public void PopAttribs(Dispatcher sender)
	{
		if (mAttribStack != null && mAttribStack.Count > 0)
		{
			SetAttrib(mAttribStack[mAttribStack.Count - 1]);
			mAttribStack.RemoveAt(mAttribStack.Count - 1);
		}
		else
		{
			SetAttrib(attribs);
		}
	}

	public void PushAttribs2(Attribs newAttribs)
	{
		PushAttribs(null);
		SetAttrib(newAttribs);
	}

	public void PopAttribs2(Attribs oldAttribs)
	{
		if (mAttribStack != null && mAttribStack.Count > 0)
		{
			if (mState.attribs == oldAttribs)
			{
				SetAttrib(mAttribStack[mAttribStack.Count - 1]);
				mAttribStack.RemoveAt(mAttribStack.Count - 1);
			}
			else
			{
				mAttribStack.Remove(oldAttribs);
			}
		}
		else
		{
			SetAttrib(attribs);
		}
	}

	public void PopAllAttribs()
	{
		if (mAttribStack != null)
		{
			mAttribStack.Clear();
		}
		mState = new CameraState(attribs, null);
		ResetEasing();
	}

	public void SetOverride(Transform overrideLocation, float blendTime)
	{
		Attribs attribs = new Attribs();
		attribs.overrideLocation = overrideLocation;
		attribs.blendDuration = blendTime;
		SetAttrib(attribs);
	}

	public void SetAttrib(Attribs a)
	{
		if (a != mState.attribs)
		{
			if (mState.blendTime < 0.01f)
			{
				mState = new CameraState(a, mState.previous);
			}
			else
			{
				mState = new CameraState(a, mState);
			}
		}
	}

	public Attribs GetCurAttrib()
	{
		return (mState == null) ? attribs : mState.attribs;
	}

	public void ResetEasing()
	{
		mState.ResetEasing();
	}

	public void SnapCamera(Dispatcher sender)
	{
		ResetEasing();
	}

	public void TemporarilyOffsetBy(Vector3 diff)
	{
		mState.tempTargetOffset = diff;
	}

	public Vector3 InverseTransformDirection(Vector3 diff)
	{
		return Quaternion.FromToRotation(Camera.main.transform.forward, -attribs.GetPlane().normal) * diff;
	}

	public void FreezeX(bool freeze)
	{
		mState.FreezeX(freeze);
	}

	private void Awake()
	{
		if (Inst == null)
		{
			Inst = this;
		}
	}

	private void OnCordyStarted(Cordy c)
	{
		cameraShake = false;
		mCam = WorldMapSequence.GetMainLevelCamera();
		mCamRoot = mCam.transform;
		mState = new CameraState(attribs, null);
		if (Options.Inst != null)
		{
			Options.Inst.ApplySettingsToCamera();
		}
		if (!MetagameHelper.Inst || !MetagameHelper.Inst.skipIrisIn)
		{
			UpdateMgr.Inst.StartSequence(null, DoZoomOut(), SequenceType.RealTime, true);
		}
	}

	private IEnumerator DoZoomOut()
	{
		zoomOutActive = true;
		float targetFOV = mCam.fieldOfView;
		mCam.fieldOfView = 7f;
		for (int i = 0; i < 3; i++)
		{
			yield return null;
		}
		for (float t = 0f; t < 2f; t += Time.deltaTime)
		{
			if (!PauseManager.Inst.IsPaused())
			{
				float f = t * 0.5f;
				mCam.fieldOfView = MathUtil.Lerp(7f, targetFOV, 0.5f - 0.5f * Mathf.Cos(f * (float)Math.PI));
			}
			yield return null;
		}
		mCam.fieldOfView = targetFOV;
		zoomOutActive = false;
	}

	public void ZoomIn()
	{
		UpdateMgr.Inst.StartSequence(null, DoZoomIn(), SequenceType.RealTime, true);
	}

	private IEnumerator DoZoomIn()
	{
		float targetFOV = mCam.fieldOfView;
		for (float t = 0f; t < 1f; t += Time.deltaTime)
		{
			float f = 1f - t * 1f;
			mCam.fieldOfView = MathUtil.Lerp(7f, targetFOV, 0.5f - 0.5f * Mathf.Cos(f * (float)Math.PI));
			yield return null;
		}
		for (float t2 = 0f; t2 < 2f; t2 += Time.deltaTime)
		{
			yield return null;
		}
		mCam.fieldOfView = targetFOV;
		yield return UpdateMgr.Inst.StartSequence(null, DoZoomOut(), SequenceType.RealTime, true);
	}

	private void LateUpdate()
	{
		if (Time.timeScale != 0f)
		{
			Vector3 p;
			Quaternion r;
			mState.Update(out p, out r);
			mCamRoot.position = p;
			mCamRoot.rotation = r;
		}
	}

	private void OnDestroy()
	{
		if (Inst == this)
		{
			Inst = null;
		}
	}
}
