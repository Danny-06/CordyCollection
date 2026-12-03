using System;
using System.Collections;
using UnityEngine;

public class Volt : MonoBehaviour
{
	private const float bumpPenaltyMeter = 1f;

	private const float chargeGearsEatenPerSecond = 200f;

	public Transform bigBoostParticlePrefab;

	public Transform emergencyBubble;

	public float magnetParticleInterval = 0.3f;

	public Transform[] magnetParticles;

	private SharedParticleFX zapPFX;

	[NonSerialized]
	public float pendingGears;

	[NonSerialized]
	public int eatenGears;

	[NonSerialized]
	public float currentBoostMeters;

	[NonSerialized]
	public float coolDownTime;

	[NonSerialized]
	public Transform Root;

	private Vector3 positionAttached = new Vector3(0.2495792f, 0.2574803f, 0f);

	private Vector3 rotationAttached = new Vector3(-90f, 90f, 0f);

	public Vector3 chargeRotationFactor = new Vector3(0f, 1f, 0f);

	public Vector3 chargeRotationOffset = new Vector3(0f, 90f, 22.5f);

	public static Volt Inst;

	[NonSerialized]
	public bool charging;

	[NonSerialized]
	public bool canceled;

	[NonSerialized]
	public bool paused;

	[NonSerialized]
	public bool boosting;

	[NonSerialized]
	public bool boostingCleanup;

	[NonSerialized]
	public bool coolingDown;

	[NonSerialized]
	public bool emergency;

	[NonSerialized]
	public bool bubble;

	public int voltDisabled;

	private bool mCordyCollisionDisabled;

	private bool mUseHightSpeed;

	private Renderer[] mRenderers;

	private Renderer emergencyBubbleRenderer;

	private Rig mRig;

	public bool Charging
	{
		get
		{
			return charging;
		}
	}

	public bool Canceled
	{
		get
		{
			return canceled;
		}
	}

	public bool Paused
	{
		get
		{
			return paused;
		}
		set
		{
			if (value)
			{
				PauseCharging();
			}
			else
			{
				ResumeCharging();
			}
		}
	}

	public bool Boosting
	{
		get
		{
			return boosting;
		}
	}

	public bool CoolingDown
	{
		get
		{
			return coolingDown;
		}
	}

	public bool Emergency
	{
		get
		{
			return emergency;
		}
	}

	public Rig Rig
	{
		get
		{
			return mRig;
		}
	}

	public bool CanChargeNow
	{
		get
		{
			return !charging && !emergency && !boosting && CordyStatus.Inst.voltTokenCount > 0 && !boostingCleanup && CordyInput.Inst.enabled && voltDisabled <= 0 && MathUtil.Abs(Cordy.Inst.Body.position.z) < 2f && !(Cordy.Inst.CurrentController is CordyDie) && SpringPad.startBumperActive == 0 && Cordy.Inst.HiddenVelocity.y < 25f;
		}
	}

	private bool CanEmergencyBoost
	{
		get
		{
			return !charging && !coolingDown && !emergency && !boosting && !boostingCleanup && CordyInput.Inst.enabled;
		}
	}

	public bool IsClear
	{
		get
		{
			return !charging && !boosting && !boostingCleanup;
		}
	}

	public event Delegates.Action onBoostStart;

	public event Delegates.Action onBoostEnd;

	private IEnumerator Start()
	{
		while (HUD.Inst == null)
		{
			yield return null;
		}
		HUD.Inst.onVoltPressed += StartCharging;
		HUD.Inst.onVoltReleased += FinishCharging;
		HUD.Inst.onVoltCanceled += CancelCharging;
		HUD.Inst.onVoltPaused += PauseCharging;
		HUD.Inst.onVoltResumed += ResumeCharging;
		HUD.Inst.onMenuClicked += CancelCharging;
		mRenderers = GetComponentsInChildren<Renderer>();
		mRig = GetComponentInChildren<Rig>();
		if (emergencyBubble != null)
		{
			emergencyBubble.gameObject.active = false;
			emergencyBubbleRenderer = emergencyBubble.GetComponent<Renderer>();
			if (emergencyBubbleRenderer != null)
			{
				ArrayHelper.Remove(ref mRenderers, emergencyBubbleRenderer);
				emergencyBubbleRenderer.enabled = false;
			}
		}
		zapPFX = base.gameObject.GetComponent<SharedParticleFX>();
	}

	private void Awake()
	{
		if (Inst == null)
		{
			Inst = this;
		}
		Root = base.transform;
	}

	private void OnDestroy()
	{
		if (Inst == this)
		{
			Inst = null;
		}
	}

	public void StartCharging()
	{
		if (CanChargeNow)
		{
			StartCoroutine(DoCharge());
		}
		else
		{
			Jukebox.Inst.PlaySFX("SFX_CS_VoltGearsEmpty");
		}
	}

	public void FinishCharging()
	{
		charging = false;
	}

	public void CancelCharging()
	{
		if (charging)
		{
			charging = false;
			canceled = true;
		}
	}

	public void PauseCharging()
	{
		if (!paused)
		{
			paused = true;
		}
	}

	public void ResumeCharging()
	{
		if (paused)
		{
			paused = false;
		}
	}

	private Vector3 GetWorldPositionBehindVoltButton()
	{
		Vector3 vector = Camera.main.WorldToViewportPoint(Cordy.Inst.Root.localPosition + new Vector3(0f, 0f, 4f));
		Vector2 voltButtonViewportPos = HUD.Inst.GetVoltButtonViewportPos();
		return Camera.main.ViewportToWorldPoint(new Vector3(voltButtonViewportPos.x, voltButtonViewportPos.y, vector.z));
	}

	public float CurrentChargedGearAmount()
	{
		return eatenGears + BoostMetersToGears(currentBoostMeters);
	}

	public float CurrentChargedGearRatio()
	{
		return Mathf.Clamp01(CurrentChargedGearAmount() / Purchase.Inst.maxVoltGearCap);
	}

	public float CurrentCoolDownRatio()
	{
		return Mathf.Clamp01(coolDownTime / GearsToCoolDownTime((int)Purchase.Inst.maxVoltGearCap));
	}

	public bool StartBumperBoost(bool isBlast)
	{
		coolingDown = false;
		coolDownTime = 0f;
		if (CanEmergencyBoost)
		{
			int num = 0;
			num = ((!isBlast) ? ((int)(Purchase.Inst.startBumperBoostMeters * Purchase.Inst.boostGearsEatenPerMeter)) : ((int)(Purchase.Inst.startBumperBlastMeters * Purchase.Inst.boostGearsEatenPerMeter)));
			emergency = true;
			bubble = false;
			Renderer[] array = mRenderers;
			foreach (Renderer renderer in array)
			{
				renderer.enabled = false;
			}
			mUseHightSpeed = true;
			mCordyCollisionDisabled = true;
			Cordy.Inst.EnableCollisionNew(false);
			StartCoroutine(DoBoost(num));
			return true;
		}
		return false;
	}

	public bool EmergencyBoost()
	{
		coolingDown = false;
		coolDownTime = 0f;
		if (CanEmergencyBoost)
		{
			Jukebox.Inst.PlaySFXLoop("SFX_CS_EmergencyBubble");
			emergency = true;
			bubble = true;
			emergencyBubble.gameObject.active = true;
			emergencyBubbleRenderer.enabled = true;
			Renderer[] array = mRenderers;
			foreach (Renderer renderer in array)
			{
				renderer.enabled = false;
			}
			StartCoroutine(DoCharge());
			return true;
		}
		return false;
	}

	private IEnumerator DoCharge()
	{
		charging = true;
		canceled = false;
		paused = false;
		pendingGears = 0f;
		eatenGears = 0;
		if (!mRenderers[0].isVisible)
		{
			Root.localPosition = GetWorldPositionBehindVoltButton();
		}
		else if (!boosting)
		{
			Vector3 min = Cordy.Inst.Root.localPosition + new Vector3(-8f, -12f, -5f);
			Vector3 max = Cordy.Inst.Root.localPosition + new Vector3(8f, 12f, 5f);
			Root.localPosition = MathUtil.Clamp(Root.localPosition, min, max);
		}
		if (!emergency)
		{
			Renderer[] array = mRenderers;
			foreach (Renderer r in array)
			{
				r.enabled = true;
			}
		}
		if (!paused && !boosting)
		{
			mRig.Player.BlendTo("readyToAttach");
		}
		float currentEatPerSecond = 200f;
		while (charging && !emergency)
		{
			if (!paused)
			{
				pendingGears += currentEatPerSecond * Time.deltaTime;
				currentEatPerSecond += 10f * Time.deltaTime;
				int pendingEaten = (int)pendingGears;
				if (pendingEaten > eatenGears)
				{
					eatenGears -= eatenGears - pendingEaten;
					if (eatenGears < pendingEaten)
					{
						Jukebox.Inst.FadeOutSFX("SFX_CS_RocketLoop", 0.1f);
						break;
					}
					Jukebox.Inst.PlaySFXLoop("SFX_CS_RocketLoop");
				}
				if (!boosting)
				{
					Vector3 pos = Cordy.Inst.Root.localPosition;
					float angle = pendingGears * 0.025f;
					float radius01 = Mathf.Sin(angle * 0.4f) * 0.5f + 0.5f;
					float radius2 = MathUtil.Lerp(0.85f, 2.25f, radius01);
					float height01 = Mathf.Sin(angle * 1.5f) * 0.5f + 0.5f;
					pos += new Vector3(Mathf.Sin(angle) * radius2, 0f + height01 * 1f, Mathf.Cos(angle) * radius2);
					Vector3 rotoff = chargeRotationOffset;
					rotoff.z *= (height01 + 0.5f) * radius01;
					Root.localPosition = Ease.Towards(Root.localPosition, pos, 0.999f);
					Root.localRotation = Quaternion.Euler(angle * (180f / (float)Math.PI) * chargeRotationFactor + rotoff);
					Vector3 zeroOrUp = new Vector3(0f, MathUtil.Max(0f, Cordy.Inst.Body.velocity.y), 0f);
					Cordy.Inst.Body.velocity = Ease.Towards(Cordy.Inst.Body.velocity, zeroOrUp, 0.9999f);
				}
			}
			if (CurrentChargedGearAmount() >= Purchase.Inst.maxVoltGearCap)
			{
				break;
			}
			yield return null;
		}
		if (emergency)
		{
			charging = false;
			int gearsForEmergency = (int)(Purchase.Inst.emergencyMeters * Purchase.Inst.boostGearsEatenPerMeter);
			StartCoroutine(DoBoost(gearsForEmergency));
		}
		else if (!paused)
		{
			if (!canceled)
			{
				if (boosting)
				{
					BoostBoost(eatenGears);
				}
				else
				{
					CordyStatus.Inst.EarnVoltToken(-1);
					int gears = BoostMetersToGears(Purchase.Inst.VoltMeters);
					StartCoroutine(DoBoost(gears));
					FlurryHelper.Inst.savedData.voltUsedThisGame++;
					FlurryHelper.Inst.savedData.voltUsedLifetime++;
					FlurryHelper.Inst.flurryLogEvent("Gameplay_Volt", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.CurrentHeight(), FlurryHelper.Inst.RecordHeight(), FlurryHelper.Inst.Boosters(), FlurryHelper.Inst.Blasters(), FlurryHelper.Inst.Bubbles(), FlurryHelper.Inst.VoltUsedThisGame(), FlurryHelper.Inst.VoltUsedLifetime(), FlurryHelper.Inst.LastLoadedTrackerName()));
				}
			}
			eatenGears = 0;
		}
		canceled = false;
		paused = false;
	}

	private static float GearsToBoostMeters(int numGears)
	{
		return (float)numGears * (1f / Purchase.Inst.boostGearsEatenPerMeter);
	}

	private static int BoostMetersToGears(float meters)
	{
		return (int)(meters * Purchase.Inst.boostGearsEatenPerMeter);
	}

	private static float GearsToCoolDownTime(int numGears)
	{
		return 0f;
	}

	private static float MetersToCoolDownTime(float meters)
	{
		return 0f;
	}

	public void ClearCoolDown()
	{
		coolingDown = false;
		coolDownTime = 0f;
	}

	private static void AddForceToCordy(Vector3 force, float maxY)
	{
		Vector3 velocity = Cordy.Inst.Body.velocity;
		velocity += force * Time.deltaTime;
		if (velocity.y > maxY)
		{
			velocity.y = maxY;
		}
		Cordy.Inst.Body.velocity = velocity;
	}

	private IEnumerator DoBoost(int numGears)
	{
		if (emergency)
		{
			Cordy.Inst.capSpeedOverride = 80f;
			CordyCamera.hackForBoost = true;
			SpawnMgr.Inst.pauseSpawn = true;
		}
		if (onBoostStart != null)
		{
			onBoostStart();
		}
		boosting = true;
		Quaternion prevRotation = Root.localRotation;
		Transform parent = Cordy.Inst.Rig.Root.Find("root/waist") ?? Cordy.Inst.Rig.Root;
		Root.parent = parent;
		if (numGears < 7)
		{
			numGears = 7;
		}
		if (!emergency)
		{
			float boostMeters = 25f;
			switch (Purchase.Inst.VoltPowerUp)
			{
			case Purchase.Level.lvl1:
				boostMeters = 50f;
				break;
			case Purchase.Level.lvl2:
				boostMeters = 75f;
				break;
			case Purchase.Level.lvl3:
				boostMeters = 100f;
				break;
			}
			currentBoostMeters = boostMeters;
			coolDownTime = 0.01f;
		}
		else
		{
			currentBoostMeters = GearsToBoostMeters(numGears);
			coolDownTime = GearsToCoolDownTime(numGears);
		}
		CordyJump jump = Cordy.Inst.GetController<CordyJump>();
		Quaternion rotationAttachedQ = Quaternion.Euler(rotationAttached);
		for (float t = 0f; t < 0.2f; t += Time.deltaTime)
		{
			Cordy.Inst.RequestController<CordyFreefall>(true);
			Vector3 zeroOrUp = new Vector3(0f, MathUtil.Max(0f, Cordy.Inst.Body.velocity.y), 0f);
			Cordy.Inst.Body.velocity = Ease.Towards(Cordy.Inst.Body.velocity, zeroOrUp, 0.9999f);
			Root.localPosition = Ease.Towards(Root.localPosition, positionAttached, 0.999f);
			Root.localRotation = Ease.SlerpTowards(Root.localRotation, rotationAttachedQ, 0.999f);
			Root.parent = parent;
			yield return null;
		}
		mRig.Player.BlendTo("attachToCordy");
		Cordy.Inst.Rig.Player.BlendTo("voltAttaching");
		for (float t2 = 0f; t2 < 0.1f; t2 += Time.deltaTime)
		{
			Cordy.Inst.RequestController<CordyFreefall>(true);
			Cordy.Inst.Body.velocity = Ease.Towards(Cordy.Inst.Body.velocity, Vector3.zero, 0.9999f);
			Root.localPosition = Ease.Towards(Root.localPosition, positionAttached, 0.999f);
			Root.localRotation = Ease.SlerpTowards(Root.localRotation, rotationAttachedQ, 0.999f);
			yield return null;
		}
		if (zapPFX != null)
		{
			zapPFX.Play();
		}
		mRig.Player.BlendTo("flyWithCordy");
		Transform particlePrefab = bigBoostParticlePrefab;
		ParticleEmitter boostParticle = null;
		Transform boostParticleTransform = null;
		if ((bool)particlePrefab && !bubble)
		{
			boostParticleTransform = SceneHelper.Duplicate(particlePrefab);
			if (boostParticleTransform != null)
			{
				boostParticleTransform.parent = Root;
				boostParticleTransform.localPosition = Vector3.zero;
				boostParticleTransform.position += new Vector3(0f, -0.5f, 0f);
				boostParticle = boostParticleTransform.GetComponent<ParticleEmitter>();
			}
		}
		float origMinEmission = 0f;
		float origMaxEmission = 0f;
		if (boostParticle != null)
		{
			origMinEmission = boostParticle.minEmission;
			origMaxEmission = boostParticle.maxEmission;
		}
		float panicCountup = 0f;
		float time = 0f;
		float magnetTimer = 0f;
		while (currentBoostMeters > 0f)
		{
			if (currentBoostMeters < 75f)
			{
				SpawnMgr.Inst.pauseSpawn = false;
			}
			if (currentBoostMeters < 50f)
			{
				CordyCamera.hackForBoost = false;
				Cordy.Inst.capSpeedOverride = -1f;
			}
			if (voltDisabled > 0)
			{
				coolDownTime -= MetersToCoolDownTime(currentBoostMeters);
				break;
			}
			if (PauseManager.Inst.IsPaused())
			{
				yield return null;
				continue;
			}
			if (magnetTimer > magnetParticleInterval)
			{
				if (Purchase.Inst.VoltMagneticTouch != Purchase.Level.None)
				{
					int lvl = (int)(Purchase.Inst.VoltMagneticTouch - 1);
					SceneHelper.Duplicate(magnetParticles[lvl], Cordy.Inst.Body.position).parent = Cordy.Inst.Root;
				}
				magnetTimer = 0f;
			}
			if (mUseHightSpeed)
			{
				AddForceToCordy(new Vector3(0f, 200f, 0f), Cordy.Inst.MaxVelocityY);
			}
			else if (!bubble)
			{
				AddForceToCordy(new Vector3(0f, 100f, 0f), Cordy.Inst.MaxVelocityY);
			}
			else
			{
				Jukebox.Inst.PlaySFXLoop("SFX_CS_EmergencyBubble");
				AddForceToCordy(new Vector3(0f, 30f, 0f), Cordy.Inst.MaxVelocityY);
			}
			if (time > 1f && Cordy.Inst.Body.velocity.y < 1f)
			{
				currentBoostMeters--;
				panicCountup += Time.deltaTime;
				Cordy.Inst.Body.position += new Vector3(0f, 256f * panicCountup * Time.deltaTime, 0f);
			}
			else if (panicCountup > 0.25f)
			{
				panicCountup -= Time.deltaTime;
			}
			if (!emergency)
			{
				if (jump.DoubleJumps == 0)
				{
					jump.JumpAssists = 1;
				}
			}
			else
			{
				jump.DoubleJumps = 0;
				jump.JumpAssists = 0;
			}
			if (boostParticle != null)
			{
				Vector3 v = boostParticle.worldVelocity;
				v.y = MathUtil.Min(Cordy.Inst.Body.velocity.y, Cordy.Inst.maxVelocityY);
				boostParticle.worldVelocity = v;
				boostParticle.minEmission = MathUtil.RescaleClamped(time, 0f, 1f, origMinEmission * 4f, origMinEmission);
				boostParticle.maxEmission = MathUtil.RescaleClamped(time, 0f, 1f, origMaxEmission * 4f, origMaxEmission);
			}
			Root.localPosition = Ease.Towards(Root.localPosition, positionAttached, 0.999f);
			Root.localRotation = Ease.SlerpTowards(Root.localRotation, rotationAttachedQ, 0.999f);
			if (boostParticleTransform != null)
			{
				boostParticleTransform.localPosition = Vector3.zero;
				boostParticleTransform.position += new Vector3(0f, -0.5f, 0f);
				boostParticleTransform.rotation = Quaternion.identity;
			}
			if (!bubble)
			{
				Jukebox.Inst.PlaySFXLoop("SFX_CS_RocketLoop");
			}
			float cordyHeight = CordyStatus.Inst.cordyHeight;
			yield return null;
			float dist = CordyStatus.Inst.cordyHeight - cordyHeight;
			if (dist < 0f)
			{
				dist = 0f;
			}
			currentBoostMeters -= dist;
			time += Time.deltaTime;
			magnetTimer += Time.deltaTime;
		}
		currentBoostMeters = 0f;
		if (!bubble)
		{
			Root.parent = null;
			if (!emergency && zapPFX != null)
			{
				zapPFX.Play();
			}
		}
		boosting = false;
		boostingCleanup = true;
		coolingDown = true;
		if (mCordyCollisionDisabled)
		{
			Cordy.Inst.EnableCollisionNew(true);
			mCordyCollisionDisabled = false;
		}
		Jukebox.Inst.FadeOutSFX("SFX_CS_RocketLoop", 0.1f);
		Jukebox.Inst.PlaySFX("SFX_CS_VoltGearsEmpty");
		Cordy.Inst.HiddenVelocity = Vector3.zero;
		if (voltDisabled == 0)
		{
			Vector3 v2 = Cordy.Inst.Body.velocity;
			v2.y = Cordy.Inst.maxVelocityY;
			Cordy.Inst.Body.velocity = v2;
			jump.DoubleJumps = 1;
			jump.JumpAssists = 1;
		}
		float xSign = ((!(Root.localPosition.x < 0f)) ? 1f : (-1f));
		if (boostParticle != null)
		{
			ParticleEmitter[] componentsInChildren = boostParticleTransform.GetComponentsInChildren<ParticleEmitter>();
			foreach (ParticleEmitter emitter in componentsInChildren)
			{
				emitter.emit = false;
			}
			TrailRenderer[] componentsInChildren2 = boostParticleTransform.GetComponentsInChildren<TrailRenderer>();
			foreach (TrailRenderer trail in componentsInChildren2)
			{
				trail.enabled = false;
			}
			boostParticle.GetComponent<ParticleAnimator>().damping = 0.05f;
			while (boostParticle.particleCount > 0)
			{
				if (!emergency)
				{
					Root.localPosition += new Vector3(xSign * 4f * Time.deltaTime, -4f * Time.deltaTime, 0f);
					Root.Rotate(new Vector3(-90f * Time.deltaTime, 180f * Time.deltaTime, -360f * Time.deltaTime));
				}
				yield return null;
			}
			if (boostParticle != null)
			{
				UnityEngine.Object.Destroy(boostParticle.gameObject);
			}
		}
		if (bubble)
		{
			Root.parent = null;
			emergencyBubble.gameObject.active = false;
			emergencyBubbleRenderer.enabled = false;
			if (zapPFX != null)
			{
				zapPFX.Play();
			}
		}
		while (mRenderers[0].isVisible)
		{
			yield return null;
			if (!emergency)
			{
				Root.localPosition += new Vector3(xSign * 4f * Time.deltaTime, -4f * Time.deltaTime, 0f);
				Root.Rotate(new Vector3(-90f * Time.deltaTime, 180f * Time.deltaTime, -360f * Time.deltaTime));
			}
		}
		Root.localRotation = prevRotation;
		for (float t3 = 0f; t3 < 0.5f; t3 += Time.deltaTime)
		{
			yield return null;
			Root.localPosition += new Vector3(0f, 5000f * Time.deltaTime, 0f);
		}
		Renderer[] array = mRenderers;
		foreach (Renderer r in array)
		{
			r.enabled = false;
		}
		boostingCleanup = false;
		if (onBoostEnd != null)
		{
			onBoostEnd();
		}
		if (!emergency)
		{
			if (coolDownTime > 0f)
			{
				while (coolDownTime > 0f)
				{
					yield return null;
					coolDownTime -= Time.deltaTime;
				}
			}
		}
		else
		{
			Cordy.Inst.capSpeedOverride = -1f;
			CordyCamera.hackForBoost = false;
			SpawnMgr.Inst.pauseSpawn = false;
		}
		coolingDown = false;
		coolDownTime = 0f;
		emergency = false;
		bubble = false;
		mUseHightSpeed = false;
	}

	private void BoostBoost(int extraGears)
	{
		currentBoostMeters += GearsToBoostMeters(extraGears);
	}

	private void Update()
	{
		if (ButtonMgr.Inst.voltButton.IsJustPressed)
		{
			StartCharging();
		}
		if (ButtonMgr.Inst.voltButton.IsJustReleased)
		{
			FinishCharging();
		}
	}

	public void DisableVolt(float maxYVel)
	{
		voltDisabled++;
		if (boosting)
		{
			Cordy.Inst.Body.velocity = MathUtil.Clamp(Cordy.Inst.Body.velocity, new Vector3(-1f, 0f, -1f), new Vector3(1f, maxYVel, 1f));
			Cordy.Inst.HiddenVelocity = Vector3.zero;
		}
		if (charging)
		{
			CancelCharging();
		}
	}

	public void EnableVolt()
	{
		voltDisabled--;
	}
}
