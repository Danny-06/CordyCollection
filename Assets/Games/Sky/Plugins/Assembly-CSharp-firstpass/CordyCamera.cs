using System;
using System.Collections.Generic;
using UnityEngine;

public class CordyCamera : MonoBehaviour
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

		public Vector3 position = new Vector3(0f, 1f, 4f);

		public float blendDuration = 1f;

		public Transform target;

		public Transform overrideLocation;

		public bool lockX = true;

		public bool lockY = true;

		public Bound limitX;

		public Bound limitY;

		public Bound limitZ;

		public bool limitIsRelative;

		public Vector3 positionEasing = new Vector3(1f, 0.975f, 1f);

		public float rotationEasing = 0.99f;

		public float targetSpeedEasing = 0.9f;

		public float predictionRate = 0.09f;

		public Vector2 lookPredictionRate = Vector2.zero;

		public Vector2 lookPredictionMin = new Vector2(-10f, -10f);

		public Vector2 lookPredictionMax = new Vector2(10f, 10f);

		public float lookPredictionEasing = 0.99f;

		public bool allowTilt = true;

		public Transform ownerTransform;

		public Attribs Clone()
		{
			Attribs attribs = new Attribs();
			attribs.target = target;
			attribs.lookAt = lookAt;
			attribs.position = position;
			attribs.positionEasing = positionEasing;
			attribs.rotationEasing = rotationEasing;
			attribs.targetSpeedEasing = targetSpeedEasing;
			attribs.lookPredictionRate = lookPredictionRate;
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
			return attribs;
		}

		public Plane GetPlane()
		{
			if ((bool)target)
			{
				PlaneBody component = target.GetComponent<PlaneBody>();
				if ((bool)component)
				{
					return component.GetPlane();
				}
				return new Plane(target.forward, target.position);
			}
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
			arm = position + tiltOffset - (lookAt - tiltOffset);
			if (lockY)
			{
				arm.y += (lookAt.y - position.y) * groundedFactor;
			}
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

		private Vector3 lowpassedForce = Vector3.zero;

		private float mGroundedFactor = 1f;

		private bool mFrozenX;

		private float mFrozenXValue;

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
				rotation = attribs.overrideLocation.rotation;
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
			if (freeze)
			{
				mFrozenXValue = position.x;
			}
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

		public void Update(out Vector3 p, out Quaternion r)
		{
			if (attribs.overrideLocation != null)
			{
				if (previous == null)
				{
					p = attribs.overrideLocation.position;
					r = attribs.overrideLocation.rotation;
					return;
				}
				blendTime += RealTime.DeltaTime;
				float num = Mathf.Clamp01(blendTime / attribs.blendDuration);
				if (num < 1f)
				{
					previous.Update(out p, out r);
					num = 1f - (num - 1f) * (num - 1f) * (num - 1f) * (num - 1f);
					p = Vector3.Lerp(p, attribs.overrideLocation.position, num);
					r = Quaternion.Slerp(r, attribs.overrideLocation.rotation, num);
				}
				else
				{
					previous = null;
					p = attribs.overrideLocation.position;
					r = attribs.overrideLocation.rotation;
				}
				return;
			}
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
			if (Vector3.Dot(velocity, vector2) > 0f)
			{
				velocity = Ease.SlerpTowards(velocity, vector2, attribs.targetSpeedEasing, RealTime.DeltaTime);
			}
			else
			{
				velocity = Ease.Towards(velocity, vector2, attribs.targetSpeedEasing, RealTime.DeltaTime);
			}
			Vector3 vector3;
			ComputePosition(out vector3, out rotation);
			bool flag = attribs.limitIsRelative && attribs.ownerTransform != null;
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
			if (attribs.positionEasing.y < 1f)
			{
				position.y = Ease.Towards(position.y, vector3.y, (!attribs.lockY) ? attribs.positionEasing.y : 0.999f, RealTime.DeltaTime);
			}
			else
			{
				position.y = vector3.y;
			}
			if (Cordy.Inst.CurrentController is CordyDie)
			{
				position.y = Cordy.Inst.Rig.Root.position.y;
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
				float num3 = Mathf.Clamp01(blendTime / attribs.blendDuration);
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

		private Vector3 GetCurrentAcceleration()
		{
			Vector3 zero = Vector3.zero;
			zero = Input.acceleration;
			if (!attribs.allowTilt)
			{
				zero.y *= 0.1f;
				zero.x *= 0.1f;
			}
			float y = Cordy.Inst.Body.velocity.y;
			if (y > 15f)
			{
				y -= 15f;
				zero.x = (0f - y) * 1f;
			}
			else
			{
				zero.x = 0f;
			}
			zero.y = 0f;
			return zero;
		}

		private void UpdateTilt()
		{
			Vector3 currentAcceleration = GetCurrentAcceleration();
			lowpassedForce = Vector3.Lerp(lowpassedForce, currentAcceleration, 0.05f);
			if ((lowpassedForce - currentAcceleration).sqrMagnitude < 4f)
			{
				currentAcceleration = lowpassedForce;
			}
			else
			{
				lowpassedForce = currentAcceleration;
			}
			currentAcceleration = lowpassedForce;
			currentAcceleration = Vector3.ClampMagnitude(currentAcceleration, 1f);
			tiltOffset = new Vector3(currentAcceleration.y * 0.5f, currentAcceleration.x * 0.8335f, 0f);
			tiltOffset.y += 0.5f;
			if (attribs.lookPredictionRate.sqrMagnitude > 0.001f)
			{
				Vector3 normal = attribs.GetPlane().normal;
				Vector3 rhs = Vector3.Cross(Vector3.up, normal);
				Vector3 vector = Vector3.right * Vector3.Dot(lookVelocity, rhs);
				vector.y = lookVelocity.y;
				vector = Vector2.Scale(vector, attribs.lookPredictionRate);
				if (attribs.lookPredictionRate.x < 0f)
				{
					vector.x = 0f - vector.x;
				}
				if (vector.x < attribs.lookPredictionMin.x)
				{
					vector.x = attribs.lookPredictionMin.x;
				}
				if (vector.y < attribs.lookPredictionMin.y)
				{
					vector.y = attribs.lookPredictionMin.y;
				}
				if (vector.x > attribs.lookPredictionMax.x)
				{
					vector.x = attribs.lookPredictionMax.x;
				}
				if (vector.y > attribs.lookPredictionMax.y)
				{
					vector.y = attribs.lookPredictionMax.y;
				}
				tiltOffset -= vector;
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
			position += attribs.predictionRate * velocity + arm + attribs.lookAt;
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
			if (attribs.lockX)
			{
				position.x = attribs.position.x;
			}
			if (attribs.lockY)
			{
				position.y = vector.y;
				if (!Cordy.Inst.IsDying && position.y > 8f)
				{
					Vector3 vector3 = Camera.main.WorldToViewportPoint(vector);
					float y = Camera.main.ViewportToWorldPoint(new Vector3(vector3.x, vector3.y + 0.5f, vector3.z)).y;
					float y2 = vector.y;
					float num = MathUtil.Max(0f, Cordy.Inst.GetCurrentDespawnHeight());
					float num2 = position.y - 2f * attribs.lookAt.y + 0.5f + (y - y2);
					float num3 = num + 2f * attribs.lookAt.y + (y - y2);
					if (num3 > num2)
					{
						position.y = MathUtil.Clamp(position.y, num2, num3);
					}
					else
					{
						position.y = MathUtil.Clamp(position.y, num3, num2);
					}
				}
				position.y += attribs.position.y;
				position.y += 2f * (attribs.lookAt.y - attribs.position.y) * mGroundedFactor;
			}
			float num4 = 2f / 3f / ((float)PortScreen.width / (float)PortScreen.height);
			if (attribs.lockX)
			{
			}
			if (attribs.lockY)
			{
				float num5 = position.y - vector.y;
				float num6 = num5 * (1f - num4);
				position.y += num6;
			}
			if (hackForBoost)
			{
				position.y = vector.y + 12f;
				position.x = Mathf.Cos(mShakeRad) * 1.2f;
				mShakeRad += Time.deltaTime * UnityEngine.Random.Range(25f, 50f) * (float)Math.PI;
			}
		}
	}

	public Attribs attribs;

	private Camera mCam;

	private Transform mCamRoot;

	private List<Attribs> mAttribStack;

	private CameraState mState;

	public static bool hackForBoost;

	public static CordyCamera Inst;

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

	public void ResetEasing()
	{
		mState.ResetEasing();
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
		hackForBoost = false;
		mCam = Camera.main;
		mCamRoot = mCam.transform;
		mState = new CameraState(attribs, null);
		Options.Inst.ApplySettingsToCamera();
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
			mCam.fieldOfView = Mathf.Atan(Mathf.Tan(0.34906584f) * ((float)mCam.pixelHeight / (float)mCam.pixelWidth)) * 2f * 57.29578f;
		}
	}
}
