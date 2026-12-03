using System;
using System.Collections;
using UnityEngine;

public class Volt : EquippableBot
{
	public const float fuelTime = 360f;

	public Transform bigBoostParticlePrefab;

	public Vector3 chargeRotationFactor = new Vector3(0f, 1f, 0f);

	public Vector3 chargeRotationOffset = new Vector3(0f, 90f, 22.5f);

	public static Volt Inst;

	public float upForce = 54f;

	public float upForceWhileFalling = 54f;

	private float fuelSecondsSpent;

	private bool boosting;

	[NonSerialized]
	public bool simulateBoostButton;

	private bool wasBoostingForSound;

	public bool Boosting
	{
		get
		{
			return boosting;
		}
	}

	public bool CanChargeNow
	{
		get
		{
			return false;
		}
	}

	public bool IsClear
	{
		get
		{
			return true;
		}
	}

	public bool Emergency
	{
		get
		{
			return false;
		}
	}

	public event Callback onAttach;

	public event Callback onDetach;

	protected override EquippableBot FindInst()
	{
		return Inst;
	}

	public void DisableVolt()
	{
	}

	public void EnableVolt()
	{
	}

	private void Start()
	{
		UpdateMgr.Inst.StartSequence(null, DoStart(), SequenceType.RealTime, true);
	}

	private IEnumerator DoStart()
	{
		while (Cordy.Inst == null)
		{
			yield return null;
		}
		Vector3 positionAttached = new Vector3(0.2495792f, 0.2574803f, 0f);
		Vector3 rotationAttached = new Vector3(-90f, 90f, 0f);
		SetupBase(positionAttached, rotationAttached, (bool)Inst && !isAttachedToCordy);
		mRig.Player.BlendTo("excitingIdle");
	}

	private void OnDestroy()
	{
		if (Inst == this)
		{
			Inst = null;
		}
	}

	public override void DetachFromCordy(bool skipShow = false)
	{
		isAttachedToCordy = false;
		if (Inst == this)
		{
			Inst = null;
			skipDetachShow = skipShow;
			EquippableBot.SetTransparency(GetType(), Inst);
			if (!skipShow && onDetach != null)
			{
				onDetach(this);
			}
		}
	}

	protected override IEnumerator DoAttachToCordy(bool skipShow = false)
	{
		mCordy.DetachRobots(skipShow);
		mCordy.attachingRobot = true;
		Inst = this;
		EquippableBot.SetTransparency(GetType(), Inst);
		PlanarStream.DisableAutomaticDespawn(Root);
		isAttachedToCordy = true;
		canAttachToCordy = false;
		if ((bool)swingTarget)
		{
			swingTarget.gameObject.SetActive(false);
		}
		skipDetachShow = false;
		Renderer[] array = mRenderers;
		foreach (Renderer r in array)
		{
			r.gameObject.layer = 11;
		}
		if (!skipShow && onAttach != null)
		{
			onAttach(this);
		}
		Vector3 min = mCordy.Root.localPosition + new Vector3(-8f, -12f, -5f);
		Vector3 max = mCordy.Root.localPosition + new Vector3(8f, 12f, 5f);
		Root.position = MathUtil.Clamp(Root.position, min, max);
		mRig.Player.BlendTo("readyToAttach");
		if (!skipShow)
		{
			float circleAnimTime = 0f;
			for (float t = 0f; t < 0.7f; t += Time.deltaTime)
			{
				circleAnimTime += 400f * Time.deltaTime;
				Vector3 pos = mCordy.Root.localPosition;
				float angle = circleAnimTime * 0.025f;
				float radius01 = Mathf.Sin(angle * 0.4f) * 0.5f + 0.5f;
				float radius2 = MathUtil.Lerp(0.85f, 2.25f, radius01);
				float height01 = Mathf.Sin(angle * 1.5f) * 0.5f + 0.5f;
				pos += new Vector3(Mathf.Sin(angle) * radius2, 0f + height01 * 1f, Mathf.Cos(angle) * radius2);
				Vector3 rotoff = chargeRotationOffset;
				rotoff.z *= (height01 + 0.5f) * radius01;
				Root.position = Ease.Towards(Root.position, pos, 0.999f);
				Root.localRotation = Quaternion.Euler(angle * (180f / (float)Math.PI) * chargeRotationFactor + rotoff);
				if (!mCordy.Body.isKinematic && ButtonMgr.Inst.jumpButton.IsPressed)
				{
					Vector3 v = mCordy.Body.velocity;
					if (v.y < 0f)
					{
						mCordy.Body.velocity = new Vector3(v.x, 0f, v.z);
					}
				}
				yield return null;
			}
		}
		Transform parent = mCordy.Rig.Root.Find("root/waist") ?? mCordy.Rig.Root;
		Root.parent = parent;
		if (GlobalEmitters.Inst != null)
		{
			GlobalEmitters.Inst.EmitAt(GlobalEmitters.Inst.zapBurst, Root.position);
			GlobalEmitters.Inst.EmitAt(GlobalEmitters.Inst.zapBurst, mCordy.Body.position);
		}
		while (mCordy.Body.isKinematic)
		{
			yield return null;
		}
		if (!skipShow)
		{
			for (float t2 = 0f; t2 < 0.2f; t2 += Time.deltaTime)
			{
				mCordy.RequestController<CordyFreefall>(true);
				if (!mCordy.Body.isKinematic)
				{
					Vector3 zeroOrUp = new Vector3(mCordy.Body.velocity.x, MathUtil.Max(0f, mCordy.Body.velocity.y), mCordy.Body.velocity.z);
					mCordy.Body.velocity = Ease.Towards(mCordy.Body.velocity, zeroOrUp, 0.9999f);
				}
				Root.localPosition = Ease.Towards(Root.localPosition, positionAttached, 0.999f);
				Root.localRotation = Ease.SlerpTowards(Root.localRotation, rotationAttachedQ, 0.999f);
				Root.parent = parent;
				do
				{
					yield return null;
				}
				while (mCordy.Body.isKinematic);
				if (!mCordy.Body.isKinematic && ButtonMgr.Inst.jumpButton.IsPressed)
				{
					Vector3 v2 = mCordy.Body.velocity;
					if (v2.y < 0f)
					{
						mCordy.Body.velocity = new Vector3(v2.x, 0f, v2.z);
					}
				}
			}
		}
		mRig.Player.BlendTo("attachToCordy");
		mCordy.Rig.Player.BlendTo("voltAttaching");
		if (!skipShow)
		{
			for (float t3 = 0f; t3 < 0.1f; t3 += Time.deltaTime)
			{
				mCordy.RequestController<CordyFreefall>(true);
				if (!mCordy.Body.isKinematic)
				{
					mCordy.Body.velocity = Ease.Towards(mCordy.Body.velocity, Vector3.zero, 0.9999f);
				}
				Root.localPosition = Ease.Towards(Root.localPosition, positionAttached, 0.999f);
				Root.localRotation = Ease.SlerpTowards(Root.localRotation, rotationAttachedQ, 0.999f);
				do
				{
					yield return null;
				}
				while (mCordy.Body.isKinematic);
				if (!mCordy.Body.isKinematic && ButtonMgr.Inst.jumpButton.IsPressed)
				{
					Vector3 v3 = mCordy.Body.velocity;
					if (v3.y < 0f)
					{
						mCordy.Body.velocity = new Vector3(v3.x, 0f, v3.z);
					}
				}
			}
		}
		Root.localPosition = positionAttached;
		Root.localRotation = rotationAttachedQ;
		while (mCordy.Body.isKinematic)
		{
			yield return null;
		}
		mRig.Player.BlendTo("flyWithCordy");
		Transform particlePrefab = bigBoostParticlePrefab;
		ParticleEmitter boostParticle = null;
		Transform boostParticleTransform = null;
		ParticleAnimator particleAnimator = null;
		TrailRenderer[] boostTrails = null;
		if ((bool)particlePrefab)
		{
			boostParticleTransform = SceneHelper.Duplicate(particlePrefab);
			if (boostParticleTransform != null)
			{
				boostParticleTransform.parent = Root;
				boostParticleTransform.localPosition = Vector3.zero;
				boostParticleTransform.position += new Vector3(0f, -0.5f, 0f);
				boostParticle = boostParticleTransform.GetComponent<ParticleEmitter>();
				if (boostParticle != null)
				{
					particleAnimator = boostParticle.GetComponent<ParticleAnimator>();
					boostParticle.emit = false;
				}
				boostTrails = boostParticleTransform.GetComponentsInChildren<TrailRenderer>();
				TrailRenderer[] array2 = boostTrails;
				foreach (TrailRenderer trail in array2)
				{
					trail.enabled = false;
				}
			}
		}
		float origMinEmission = 0f;
		float origMaxEmission = 0f;
		float origMinSize = 0f;
		float origMaxSize = 0f;
		float origMinEnergy = 0f;
		float origMaxEnergy = 0f;
		float origParticleDamping = 1f;
		Vector3 origParticleVelocity = Vector3.zero;
		if (boostParticle != null)
		{
			origMinEmission = boostParticle.minEmission;
			origMaxEmission = boostParticle.maxEmission;
			origMinSize = boostParticle.minSize;
			origMaxSize = boostParticle.maxSize;
			origMinEnergy = boostParticle.minEnergy;
			origMaxEnergy = boostParticle.maxEnergy;
			origParticleVelocity = boostParticle.worldVelocity;
			origParticleDamping = particleAnimator.damping;
		}
		CordyJump jump = mCordy.GetController<CordyJump>();
		CordyFX fx = mCordy.GetComponent<CordyFX>();
		bool forceJetOn = false;
		fuelSecondsSpent = 0f;
		mCordy.attachingRobot = false;
		bool magnetHack = false;
		float magnetHackTime = 0f;
		while (isAttachedToCordy)
		{
			if (jump.RecentlyDoubleJumped || forceJetOn)
			{
				jump.DoubleJumps = 0;
				jump.JumpAssists = 0;
				while ((!mCordy.IsGrounded || forceJetOn) && isAttachedToCordy)
				{
					if ((ButtonMgr.Inst.jumpButton.IsPressed || simulateBoostButton) && fuelSecondsSpent < 360f)
					{
						boosting = false;
						if (!magnetHack && ButtonMgr.Inst.jumpButton.IsJustPressed)
						{
							mCordy.magnetOn = true;
							magnetHack = true;
							magnetHackTime = 0.425f;
							if (GlobalEmitters.Inst != null)
							{
								GlobalEmitters.Inst.EmitAt(GlobalEmitters.Inst.zapBurst, Root.position + mCordy.Body.velocity * 0.0625f);
							}
						}
						while ((ButtonMgr.Inst.jumpButton.IsPressed || simulateBoostButton) && !mCordy.Body.isKinematic && isAttachedToCordy)
						{
							fuelSecondsSpent += Time.deltaTime;
							if (fuelSecondsSpent >= 360f && mCordy.Body.velocity.y > 0f)
							{
								break;
							}
							if (mCordy.IsGrounded)
							{
								if (fuelSecondsSpent >= 18f)
								{
									Achievement.Inst.Unlock("WrightBrothers");
								}
								fuelSecondsSpent = 0f;
								mCordy.Body.velocity += new Vector3(0f, MathUtil.Max(1f, 0f - mCordy.Body.velocity.y), 0f);
								jump.Jump(false, true);
								if (boostParticle != null)
								{
									particleAnimator.damping = 0f;
									yield return null;
									particleAnimator.damping = origParticleDamping;
								}
							}
							else if (mCordy.GroundDistance < 5f || jump.RecentlyDoubleJumped)
							{
								if (fuelSecondsSpent >= 18f)
								{
									Achievement.Inst.Unlock("WrightBrothers");
								}
								fuelSecondsSpent = 0f;
							}
							if (!jump.RecentlyDoubleJumped)
							{
								mCordy.Body.velocity += new Vector3(0f, (!(mCordy.Body.velocity.y > 1f)) ? upForceWhileFalling : upForce, 0f) * Time.deltaTime;
								mCordy.CapSpeed();
								mCordy.HiddenVelocity = Vector3.zero;
								if (!boosting)
								{
									if (boostParticle != null)
									{
										boostParticle.emit = true;
										particleAnimator.damping = origParticleDamping;
									}
									boosting = true;
									forceJetOn = false;
								}
							}
							if (boostParticle != null)
							{
								origParticleVelocity.y = MathUtil.Min(mCordy.Body.velocity.y, mCordy.maxVelocityY);
								if (origParticleVelocity.y > 0f)
								{
									origParticleVelocity.y *= 0.5f;
								}
								boostParticle.worldVelocity = origParticleVelocity;
								boostParticle.minEmission = MathUtil.RescaleClamped(fuelSecondsSpent, 0f, 1f, origMinEmission * 4f, origMinEmission);
								boostParticle.maxEmission = MathUtil.RescaleClamped(fuelSecondsSpent, 0f, 1f, origMaxEmission * 4f, origMaxEmission);
								boostParticle.minSize = MathUtil.RescaleClamped(fuelSecondsSpent, 0f, 10f, origMinSize, origMinSize * 0.25f);
								boostParticle.maxSize = MathUtil.RescaleClamped(fuelSecondsSpent, 0f, 10f, origMaxSize, origMaxSize * 0.25f);
								boostParticle.minEnergy = MathUtil.RescaleClamped(fuelSecondsSpent, 0f, 10f, origMinEnergy, origMinEnergy * 0.5f);
								boostParticle.maxEnergy = MathUtil.RescaleClamped(fuelSecondsSpent, 0f, 10f, origMaxEnergy, origMaxEnergy * 0.5f);
								boostParticle.minEmission *= 1f + fuelSecondsSpent / 10f;
								boostParticle.maxEmission *= 1f + fuelSecondsSpent / 10f;
							}
							UpdateAttachedPosition();
							UpdateBoostFX(boostTrails, boostParticleTransform, fx);
							yield return null;
							if (magnetHack)
							{
								magnetHackTime -= Time.deltaTime;
								if (magnetHackTime <= 0f)
								{
									magnetHack = false;
									mCordy.magnetOn = false;
								}
							}
						}
						boosting = false;
						if (boostParticle != null)
						{
							boostParticle.emit = false;
							particleAnimator.damping = 0.0125f;
							TrailRenderer[] array3 = boostTrails;
							foreach (TrailRenderer trail2 in array3)
							{
								trail2.enabled = false;
							}
						}
						jump.DoubleJumps = 0;
						jump.JumpAssists = 0;
					}
					forceJetOn = false;
					UpdateAttachedPosition();
					UpdateBoostFX(boostTrails, boostParticleTransform, fx);
					yield return null;
					if (magnetHack)
					{
						magnetHackTime -= Time.deltaTime;
						if (magnetHackTime <= 0f)
						{
							magnetHack = false;
							mCordy.magnetOn = false;
						}
					}
				}
				if (fuelSecondsSpent >= 18f)
				{
					Achievement.Inst.Unlock("WrightBrothers");
				}
				fuelSecondsSpent = 0f;
				if (ButtonMgr.Inst.jumpButton.IsPressed || simulateBoostButton)
				{
					forceJetOn = true;
				}
			}
			else if (!mCordy.IsGrounded && mCordy.Body.velocity.y < 0f && (ButtonMgr.Inst.jumpButton.IsPressed || simulateBoostButton))
			{
				forceJetOn = true;
				jump.PlaySuperJumpAnim(true, true);
			}
			if (magnetHack)
			{
				magnetHack = false;
				mCordy.magnetOn = false;
			}
			UpdateAttachedPosition();
			yield return null;
		}
		if (magnetHack)
		{
			magnetHack = false;
			mCordy.magnetOn = false;
		}
		Renderer[] array4 = mRenderers;
		foreach (Renderer r2 in array4)
		{
			if ((bool)r2)
			{
				r2.gameObject.layer = 0;
			}
		}
		Root.parent = null;
		mRig.Player.BlendTo("excitingIdle");
		CoroutineHandle returnPosCoro = UpdateMgr.Inst.StartSequence(base.gameObject, DoReturnToOriginalPosition(12f, 2f, 4f));
		for (float t4 = 0f; t4 < 2f || !returnPosCoro.IsDone; t4 += Time.deltaTime)
		{
			Root.localRotation = Ease.SlerpTowards(Root.localRotation, mOrigRotation, 0.999f);
			yield return null;
		}
		Root.localRotation = mOrigRotation;
		canAttachToCordy = true;
		if ((bool)swingTarget && !Inst)
		{
			swingTarget.gameObject.SetActive(true);
		}
		PlanarStream.ReEnableAutomaticDespawn(Root);
	}

	private void UpdateAttachedPosition()
	{
		Root.localPosition = Ease.Towards(Root.localPosition, positionAttached, 0.999f);
		Root.localRotation = Ease.SlerpTowards(Root.localRotation, rotationAttachedQ, 0.999f);
		if (mCordy.IsGrounded)
		{
			mRig.Player.BlendTo("bindPose");
		}
		else if (boosting)
		{
			mRig.Player.BlendTo("flyWithCordy");
		}
		else
		{
			mRig.Player.BlendTo("readyToAttach");
		}
	}

	private void UpdateBoostFX(TrailRenderer[] boostTrails, Transform boostParticleTransform, CordyFX fx)
	{
		if (boostParticleTransform != null)
		{
			boostParticleTransform.localPosition = Vector3.zero;
			boostParticleTransform.position += new Vector3(0f, -0.5f, 0f);
			boostParticleTransform.rotation = Quaternion.identity;
		}
		if (boostTrails != null)
		{
			bool flag = boosting && mCordy.Body.velocity.y > 0f;
			foreach (TrailRenderer trailRenderer in boostTrails)
			{
				trailRenderer.enabled = flag;
			}
		}
		if (mCordy.Body.velocity.y > 2.5f)
		{
			Cordy.Inst.Rig.SetFacialExpression(CordyRig.FacialExpression.Cheerful);
		}
		else if (mCordy.Body.velocity.y > -2.5f)
		{
			Cordy.Inst.Rig.SetFacialExpression(CordyRig.FacialExpression.Smug);
		}
		else
		{
			Cordy.Inst.Rig.SetFacialExpression(CordyRig.FacialExpression.Worried);
		}
		if ((bool)Jukebox.Inst)
		{
			if (boosting && !simulateBoostButton)
			{
				Jukebox.Inst.PlaySFXLoop("SFX_jetloop", 1f, MathUtil.RescaleClamped(fuelSecondsSpent, 0f, 5f, 1.05f, 0.95f));
				wasBoostingForSound = true;
			}
			else if (wasBoostingForSound)
			{
				Jukebox.Inst.FadeOutSFX("SFX_jetloop", 0f);
				wasBoostingForSound = false;
			}
		}
	}

	public void RefillFuel()
	{
		fuelSecondsSpent = 0f;
	}
}
