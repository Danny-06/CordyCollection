using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("Gameplay/SpringPad")]
public class SpringPad : Dispatcher
{
	public float power = 10f;

	public bool stopBeforeLaunch;

	public bool triggerOnlyOnFall = true;

	public bool dynamicColoring;

	public bool startBumper;

	public float extendDistance = 1f;

	public float extendTime = 0.2f;

	public float retractDelay;

	public float retractTime = 0.5f;

	public Transform thingToExtend;

	private SharedParticleFX bouncePFX;

	private bool mAnimating;

	private bool mRestartAnimation;

	private Transform mOriginalTransform;

	private Transform mPlungerTransform;

	private Transform myTransform;

	private Rigidbody mParentRigidbody;

	private float mLastSproingTime;

	private Rigidbody mLastSproingBody;

	public static int startBumperActive;

	private SharedSoundFX sfx;

	private Renderer[] renderers;

	private Material[] sharedMats;

	private bool waitingForFall;

	private Vector3 initialPosition;

	public event Callback onSproing;

	private void Start()
	{
		myTransform = base.transform;
		mPlungerTransform = thingToExtend;
		if (mPlungerTransform == null)
		{
			mPlungerTransform = myTransform;
		}
		sfx = base.gameObject.GetComponent<SharedSoundFX>();
		bouncePFX = base.gameObject.GetComponent<SharedParticleFX>();
		if (myTransform.parent != null)
		{
			mParentRigidbody = myTransform.parent.GetComponent<Rigidbody>();
		}
		if (startBumper && !CordyStatus.Inst.shouldDoBumperBooster && !CordyStatus.Inst.shouldDoBumperBlaster)
		{
			UpdateMgr.Inst.StartSequence(null, DoShowHUD(), SequenceType.RealTime, true);
			if ((bool)PauseUI.Inst)
			{
				PauseUI.Inst.ShouldShowPowerUpUI = true;
			}
		}
	}

	protected override void Awake()
	{
		base.Awake();
		mOriginalTransform = base.transform;
		if (dynamicColoring)
		{
			renderers = GetComponentsInChildren<Renderer>(true);
			List<Material> list = new List<Material>();
			for (int i = 0; i < renderers.Length; i++)
			{
				Renderer renderer = renderers[i];
				if (renderer.sharedMaterial.HasProperty("_Color"))
				{
					Material item = (renderer.sharedMaterial = new Material(renderer.material));
					list.Add(item);
				}
			}
			if (list.Count > 0)
			{
				sharedMats = list.ToArray();
			}
		}
		if (!startBumper)
		{
			Spawnable.RegisterCallbacks(this, null, OnAfterWake);
		}
		else
		{
			startBumperActive++;
		}
	}

	private void OnDestroy()
	{
		if (startBumper)
		{
			startBumperActive--;
		}
		if (sharedMats != null)
		{
			Material[] array = sharedMats;
			foreach (Material o in array)
			{
				MeshHelper.DelayDestroy(o);
			}
		}
	}

	private IEnumerator DoUpdateColor()
	{
		yield return null;
		float prevA = -1f;
		while (true)
		{
			float a = Vector3.Dot(myTransform.up, Vector3.down) * 0.5f + 0.5f;
			if (prevA != a)
			{
				prevA = a;
				Material[] array = sharedMats;
				foreach (Material sharedMat in array)
				{
					Color sidewaysColor = new Color(1f, 0.875f, 0f);
					Color c;
					if (a >= 0.5f)
					{
						Color downColor = new Color(1f, 0f, 0f);
						c = MathUtil.Lerp(sidewaysColor, downColor, (a - 0.5f) * 2f);
					}
					else
					{
						Color upColor = new Color(0.375f, 0.875f, 0f);
						c = MathUtil.Lerp(upColor, sidewaysColor, a * 2f);
					}
					sharedMat.color = c;
				}
			}
			yield return null;
			yield return null;
			yield return null;
		}
	}

	private void OnTriggerEnter(Collider c0)
	{
		if (c0.isTrigger || !mPlungerTransform)
		{
			return;
		}
		Rigidbody attachedRigidbody = c0.attachedRigidbody;
		if (triggerOnlyOnFall && (bool)attachedRigidbody && (attachedRigidbody.velocity.y >= 1f || attachedRigidbody.position.y < myTransform.position.y - 0.5f))
		{
			if (!waitingForFall)
			{
				waitingForFall = true;
				UpdateMgr.Inst.StartSequence(base.gameObject, DoWaitForFall(c0));
			}
			return;
		}
		waitingForFall = false;
		if ((bool)bouncePFX)
		{
			bouncePFX.Play(myTransform.position + new Vector3(0f, 0.1f, 0f), 0.3f);
		}
		if ((bool)attachedRigidbody && !attachedRigidbody.isKinematic)
		{
			if (mParentRigidbody != null && !mParentRigidbody.isKinematic)
			{
				Launch(attachedRigidbody, power);
				Launch(mParentRigidbody, power * -0.5f);
				return;
			}
			if (startBumper)
			{
				PowerUpUI.Inst.Hide();
			}
			if (CordyStatus.Inst.shouldDoBumperBooster)
			{
				if (Volt.Inst.StartBumperBoost(false))
				{
					CordyStatus.Inst.shouldDoBumperBooster = false;
					PauseUI.Inst.ShouldShowPowerUpUI = false;
				}
			}
			else if (CordyStatus.Inst.shouldDoBumperBlaster)
			{
				if (Volt.Inst.StartBumperBoost(true))
				{
					CordyStatus.Inst.shouldDoBumperBlaster = false;
					PauseUI.Inst.ShouldShowPowerUpUI = false;
				}
			}
			else
			{
				Launch(attachedRigidbody, power);
			}
		}
		else if (mParentRigidbody != null && !mParentRigidbody.isKinematic)
		{
			Launch(mParentRigidbody, 0f - power);
		}
	}

	private void OnTriggerExit(Collider c0)
	{
		waitingForFall = false;
	}

	private IEnumerator DoWaitForFall(Collider c)
	{
		Rigidbody rigidbody = c.attachedRigidbody;
		while (waitingForFall && (bool)rigidbody && rigidbody.velocity.y >= 1f)
		{
			yield return null;
		}
		if (waitingForFall)
		{
			if (rigidbody.position.y >= myTransform.position.y - 0.5f)
			{
				OnTriggerEnter(c);
			}
			waitingForFall = false;
		}
	}

	private void OnAfterWake(bool firstTime)
	{
		if (!firstTime)
		{
			base.transform.localScale = mOriginalTransform.localScale;
			waitingForFall = false;
			if (mAnimating)
			{
				mAnimating = false;
				if (thingToExtend != null)
				{
					thingToExtend.localPosition = initialPosition;
				}
			}
		}
		CordyStatus.Inst.shouldDoBumperBooster = false;
		CordyStatus.Inst.shouldDoBumperBlaster = false;
		if (dynamicColoring && sharedMats != null)
		{
			if (UpdateMgr.Inst != null)
			{
				UpdateMgr.Inst.StartSequence(base.gameObject, DoUpdateColor());
			}
			else
			{
				StartCoroutine(DoUpdateColor());
			}
		}
	}

	private void Launch(Rigidbody launchee, float factor)
	{
		float time = Time.time;
		if (!(time > mLastSproingTime + 0.1f) && !(launchee != mLastSproingBody))
		{
			return;
		}
		mLastSproingTime = time;
		mLastSproingBody = launchee;
		if ((bool)sfx)
		{
			sfx.Play(1f);
		}
		Vector3 up = mPlungerTransform.up;
		Vector3 velocity = launchee.velocity;
		if (stopBeforeLaunch)
		{
			launchee.velocity = up * factor;
		}
		else
		{
			Vector3 velocity2 = launchee.velocity;
			if (up.y > 0.25f && velocity2.y < 0f)
			{
				velocity2.y = 0f;
			}
			else if (up.y < -0.25f && velocity2.y > 0f)
			{
				velocity2.y = 0f;
			}
			velocity2 += up * (factor - Vector3.Dot(velocity2, mPlungerTransform.up) * 0.5f + 0.5f);
			launchee.velocity = velocity2;
		}
		if (onSproing != null)
		{
			onSproing(this);
		}
		if (launchee == Cordy.Inst.Body && (!Cordy.Inst.IsGrounded || launchee.velocity.y > 0.01f) && !(Cordy.Inst.CurrentController is CordySwing))
		{
			CordyJump controller = Cordy.Inst.GetController<CordyJump>();
			controller.SuperJump(false, 1f, true, (!(power > 25f)) ? 1 : 2);
			if (power > 25f && startBumper)
			{
				PauseUI.Inst.ShouldShowPowerUpUI = false;
				if ((bool)FlurryHelper.Inst)
				{
					if (FlurryHelper.Inst.gameStartsThisSession == 1)
					{
						FlurryHelper.Inst.flurryLogEvent("FunnelBootToPlay_GameStartJumped", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.FirstTime(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.LifetimeGears(), FlurryHelper.Inst.RecordHeight(), FlurryHelper.Inst.AverageHeight(), FlurryHelper.Inst.DaysSinceFirstPlay(), FlurryHelper.Inst.DaysSinceLastPlay()));
					}
					FlurryHelper.Inst.flurryLogEvent("Gameplay_GameStartJumped", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.AverageHeight(), FlurryHelper.Inst.RecordHeight(), FlurryHelper.Inst.ConsecutiveGames(), FlurryHelper.Inst.Boosters(), FlurryHelper.Inst.Blasters(), FlurryHelper.Inst.Bubbles()));
				}
			}
			if (velocity.y < 3f)
			{
				controller.JumpAssists = 1;
			}
			controller.DoubleJumps = ((launchee.velocity.y > 1f || Options.Inst.difficulty != Difficulty.Easy) ? 1 : 2);
			if (!triggerOnlyOnFall)
			{
				CordyInput.Inst.inputLockTime = Mathf.Min(CordyInput.Inst.inputLockTime + 0.2f, 0.4f);
			}
		}
		if (!mAnimating && base.transform.gameObject.active)
		{
			UpdateMgr.Inst.StartSequence(base.gameObject, AnimateSpring(), SequenceType.Normal, true);
		}
		else
		{
			mRestartAnimation = true;
		}
	}

	private IEnumerator AnimateSpring()
	{
		mAnimating = true;
		do
		{
			mRestartAnimation = false;
			if (thingToExtend != null)
			{
				initialPosition = thingToExtend.localPosition;
				Vector3 finalPosition = initialPosition + thingToExtend.localRotation * Vector3.up * extendDistance;
				float invExtendTime = 1f / extendTime;
				for (float t = Time.deltaTime; t < extendTime; t += Time.deltaTime)
				{
					if (mRestartAnimation)
					{
						break;
					}
					thingToExtend.localPosition = Vector3.Lerp(initialPosition, finalPosition, t * invExtendTime);
					yield return null;
				}
				thingToExtend.localPosition = finalPosition;
				if (retractDelay > 0f && !mRestartAnimation)
				{
					yield return WaitTimer.Wait(retractDelay);
				}
				float invRetractTime = 1f / retractTime;
				for (float t2 = 0f; t2 < retractTime; t2 += Time.deltaTime)
				{
					if (mRestartAnimation)
					{
						break;
					}
					thingToExtend.localPosition = Vector3.Lerp(finalPosition, initialPosition, t2 * invRetractTime);
					yield return null;
				}
				thingToExtend.localPosition = initialPosition;
			}
			else
			{
				yield return WaitTimer.Wait(extendTime + retractDelay + retractTime);
			}
		}
		while (mRestartAnimation);
		mAnimating = false;
	}

	private IEnumerator DoShowHUD()
	{
		yield return null;
		yield return null;
		yield return null;
		if (PowerUpUI.Inst != null)
		{
			PowerUpUI.Inst.Show(this);
		}
	}
}
