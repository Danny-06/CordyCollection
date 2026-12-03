using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("Gameplay/SpringPad")]
public class SpringPad : Dispatcher
{
	public enum EffectType
	{
		None = 0,
		Spring = 1,
		Bumper = 2,
		Spring2 = 3,
		Bumper2 = 4,
		BumperBlue = 5
	}

	public float power = 10f;

	public bool stopBeforeLaunch;

	public bool triggerOnlyOnFall;

	public bool dynamicColoring;

	public float extendDistance = 1f;

	public float extendTime = 0.2f;

	public float retractDelay;

	public float retractTime = 0.5f;

	public float selfPropelFactor = -1f;

	public Transform thingToExtend;

	private bool mAnimating;

	private bool mRestartAnimation;

	private Transform mPlungerTransform;

	private Transform myTransform;

	private bool mStarted;

	public EffectType effect;

	private Rigidbody mParentRigidbody;

	private float mLastSproingTime;

	private Rigidbody mLastSproingBody;

	private Renderer[] renderers;

	private Material[] sharedMats;

	private bool waitingForFall;

	private Vector3 initialPosition;

	public event Callback onSproing;

	public event Callback onSproingCordy;

	private void Start()
	{
		myTransform = base.transform;
		mPlungerTransform = thingToExtend;
		if (mPlungerTransform == null)
		{
			mPlungerTransform = myTransform;
		}
		if (myTransform.parent != null)
		{
			mParentRigidbody = myTransform.parent.GetComponent<Rigidbody>();
		}
	}

	protected override void Awake()
	{
		base.Awake();
		if (dynamicColoring)
		{
			renderers = GetComponentsInChildren<Renderer>(true);
			List<Material> list = new List<Material>();
			for (int i = 0; i < renderers.Length; i++)
			{
				Renderer renderer = renderers[i];
				if (renderer.sharedMaterial.HasProperty("_Color"))
				{
					Material item = (renderer.sharedMaterial = new Material(renderer.sharedMaterial));
					list.Add(item);
				}
			}
			if (list.Count > 0)
			{
				sharedMats = list.ToArray();
			}
		}
		mStarted = true;
		OnAfterWake(true);
	}

	private void OnDestroy()
	{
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
			if (!MathUtil.NearEqual(prevA, a))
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

	private void OnTriggerEnter(Collider c)
	{
		if (c.isTrigger || !mPlungerTransform)
		{
			return;
		}
		Rigidbody attachedRigidbody = c.attachedRigidbody;
		if (triggerOnlyOnFall && (bool)attachedRigidbody && (attachedRigidbody.velocity.y >= 1f || attachedRigidbody.position.y < myTransform.position.y - 0.5f))
		{
			if (!waitingForFall)
			{
				waitingForFall = true;
				UpdateMgr.Inst.StartSequence(base.gameObject, DoWaitForFall(c));
			}
			return;
		}
		waitingForFall = false;
		switch (effect)
		{
		case EffectType.Spring:
			if ((bool)GlobalEmitters.Inst)
			{
				GlobalEmitters.Inst.EmitEx(GlobalEmitters.Inst.spring, myTransform.position + myTransform.up * 0.1f, myTransform.up, Vector3.zero);
			}
			if ((bool)Jukebox.Inst)
			{
				Jukebox.Inst.PlaySFX("SFX_spring", Random.Range(1f, 1.5f));
			}
			break;
		case EffectType.Spring2:
			if ((bool)GlobalEmitters.Inst)
			{
				GlobalEmitters.Inst.EmitEx(GlobalEmitters.Inst.bumper2, myTransform.position + myTransform.up * 0.3f, myTransform.up, Vector3.zero);
			}
			if ((bool)Jukebox.Inst)
			{
				Jukebox.Inst.PlaySFX("SFX_spring", Random.Range(1.25f, 1.75f));
			}
			break;
		case EffectType.Bumper:
			if ((bool)Jukebox.Inst)
			{
				Jukebox.Inst.PlaySFX("SFX_CS_Bumper", Random.Range(1f, 1.5f));
			}
			break;
		case EffectType.Bumper2:
			if ((bool)GlobalEmitters.Inst)
			{
				GlobalEmitters.Inst.EmitEx(GlobalEmitters.Inst.bumper2, myTransform.position + myTransform.up * 0.2f, myTransform.up, Vector3.zero);
			}
			if ((bool)Jukebox.Inst)
			{
				Jukebox.Inst.PlaySFX("SFX_bumper2", Random.Range(1f, 1.5f));
			}
			break;
		case EffectType.BumperBlue:
			if ((bool)GlobalEmitters.Inst)
			{
				GlobalEmitters.Inst.EmitEx(GlobalEmitters.Inst.bumperBlue, myTransform.position, myTransform.up, Vector3.zero);
			}
			if ((bool)Jukebox.Inst)
			{
				Jukebox.Inst.PlaySFX("SFX_CS_Bumper", Random.Range(1f, 1.5f));
			}
			break;
		}
		if ((bool)attachedRigidbody && !attachedRigidbody.isKinematic)
		{
			if (mParentRigidbody != null && !mParentRigidbody.isKinematic)
			{
				Launch(attachedRigidbody, power);
				Launch(mParentRigidbody, power * (selfPropelFactor * 0.5f));
			}
			else
			{
				Launch(attachedRigidbody, power);
			}
		}
		else if (mParentRigidbody != null && !mParentRigidbody.isKinematic)
		{
			Launch(mParentRigidbody, power * selfPropelFactor);
		}
	}

	private void OnTriggerExit(Collider c)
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
			if ((bool)rigidbody && rigidbody.position.y >= myTransform.position.y - 0.5f)
			{
				OnTriggerEnter(c);
			}
			waitingForFall = false;
		}
	}

	private void OnEnable()
	{
		if (mStarted)
		{
			OnAfterWake(false);
		}
	}

	private void OnAfterWake(bool firstTime)
	{
		if (!firstTime)
		{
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
		Vector3 up = mPlungerTransform.up;
		Vector3 velocity = launchee.velocity;
		if (stopBeforeLaunch)
		{
			Vector3 velocity2 = up * factor;
			launchee.velocity = velocity2;
			PlaneBody component = launchee.GetComponent<PlaneBody>();
			if ((bool)component)
			{
				component.HiddenVelocity = Vector3.zero;
				component.StoreVelocity(Vector3.zero);
			}
		}
		else
		{
			Vector3 velocity3 = launchee.velocity;
			if (up.y > 0.25f && velocity3.y < 0f)
			{
				velocity3.y = 0f;
			}
			else if (up.y < -0.25f && velocity3.y > 0f)
			{
				velocity3.y = 0f;
			}
			velocity3 += up * (factor - Vector3.Dot(velocity3, mPlungerTransform.up) * 0.5f + 0.5f);
			launchee.velocity = velocity3;
		}
		bool flag = launchee == Cordy.Inst.Body;
		if (flag)
		{
			if ((!Cordy.Inst.IsGrounded || Vector3.Dot(launchee.velocity, Cordy.Inst.Rig.Root.up) > 0.01f) && !(Cordy.Inst.CurrentController is CordySwing))
			{
				CordyJump controller = Cordy.Inst.GetController<CordyJump>();
				if (!(Cordy.Inst.CurrentController is CordyStunned))
				{
					controller.SuperJump(false, 1f, true, (!(power > 25f)) ? 1 : 2);
				}
				if (velocity.y < 3f)
				{
					controller.JumpAssists = 1;
				}
				if (Volt.Inst != null)
				{
					Volt.Inst.RefillFuel();
				}
				controller.DoubleJumps = ((launchee.velocity.y > 1f || Options.Inst.difficulty != Difficulty.Easy) ? 1 : 2);
				if (!triggerOnlyOnFall)
				{
					CordyInput.Inst.inputLockTime = Mathf.Min(CordyInput.Inst.inputLockTime + 0.2f, 0.4f);
				}
			}
		}
		else
		{
			CordyNpcAI component2 = launchee.GetComponent<CordyNpcAI>();
			if ((bool)component2 && (!component2.IsGrounded || Vector3.Dot(launchee.velocity, component2.Rig.Root.up) > 0.01f))
			{
				component2.SuperJump(1f, true, (!(power > 25f)) ? 1 : 2);
				if (velocity.y < 3f)
				{
					component2.JumpAssists = 1;
				}
				component2.DoubleJumps = 1;
			}
		}
		if (onSproing != null)
		{
			onSproing(this);
		}
		if (flag && onSproingCordy != null)
		{
			onSproingCordy(this);
		}
		if (!mAnimating && base.transform.gameObject.activeInHierarchy)
		{
			UpdateMgr.Inst.StartSequence(base.gameObject, AnimateSpring(), SequenceType.Normal, true);
		}
		else
		{
			mRestartAnimation = true;
		}
		if (factor > 0f)
		{
			UpdateMgr.Inst.StartSequence(null, DoHackEnforceNewVelocity(launchee, launchee.velocity));
		}
	}

	private static IEnumerator DoHackEnforceNewVelocity(Rigidbody launchee, Vector3 velocity)
	{
		if (!launchee)
		{
			yield break;
		}
		PlaneBody pb = launchee.GetComponent<PlaneBody>();
		float velMag = velocity.magnitude;
		Vector3 velDir = velocity / velMag;
		for (float t = 0f; t < 0.125f; t += Time.deltaTime)
		{
			yield return null;
			if (!launchee || launchee.isKinematic)
			{
				break;
			}
			Vector3 curVel = ((!pb) ? launchee.velocity : pb.FullVelocity);
			float dot = Vector3.Dot(curVel, velDir);
			if (dot < velMag * 0.4f)
			{
				launchee.velocity += velDir * (velMag - dot);
				if ((bool)pb)
				{
					pb.CapSpeed();
				}
			}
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
}
