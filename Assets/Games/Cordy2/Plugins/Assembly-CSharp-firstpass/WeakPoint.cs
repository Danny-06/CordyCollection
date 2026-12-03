using System;
using System.Collections;
using UnityEngine;

public class WeakPoint : Dispatcher
{
	public bool nonreactiveWeakpoint;

	public int hitPoints = 1;

	public bool vulnerable = true;

	public string hitSfxId = "SFX_C2_LandBadGuy";

	public string explodeSfxId = "SFX_SJ_Enemy2Explode";

	public float retractDuration = 0.25f;

	public float springPower = 10f;

	public bool stopBeforeLaunch;

	public bool springEnabled = true;

	[NonSerialized]
	public bool isDestroyed;

	private Transform root;

	private bool weakPointDestroyed;

	public static float lastWeakPointDestroyedTime;

	public event Delegates.Action onWeakPointCollided;

	public event Delegates.Action onWeakPointDamage;

	public event Delegates.Action onWeakPointDestroyed;

	public event Delegates.Action onWeakPointDestroyedFinal;

	private new void Awake()
	{
		base.Awake();
		root = base.transform;
	}

	private void OnTriggerEnter(Collider c)
	{
		if (vulnerable && !c.isTrigger && !weakPointDestroyed && c.CompareTag("Player"))
		{
			if (springEnabled)
			{
				Launch(c.attachedRigidbody, springPower);
			}
			if (!nonreactiveWeakpoint)
			{
				UpdateMgr.Inst.StartSequence(base.gameObject, DoGetHit(1), SequenceType.Normal, true);
			}
			else
			{
				UpdateMgr.Inst.StartSequence(base.gameObject, DoGetHitSpecial(), SequenceType.Normal, true);
			}
		}
	}

	private void Launch(Rigidbody launchee, float factor)
	{
		Vector3 up = root.up;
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
			velocity2 += up * (factor - Vector3.Dot(velocity2, up) * 0.5f + 0.5f);
			if (!launchee.isKinematic)
			{
				launchee.velocity = velocity2;
			}
		}
		if (launchee == Cordy.Inst.Body && (!Cordy.Inst.IsGrounded || launchee.velocity.y > 0.01f) && !(Cordy.Inst.CurrentController is CordySwing))
		{
			CordyJump controller = Cordy.Inst.GetController<CordyJump>();
			controller.SuperJump(false, 1f, true, (!(springPower > 25f)) ? 1 : 2);
			if (velocity.y < 3f)
			{
				controller.JumpAssists = 1;
			}
			controller.DoubleJumps = ((launchee.velocity.y > 1f || Options.Inst.difficulty != Difficulty.Easy) ? 1 : 2);
		}
		if (GlobalEmitters.Inst != null)
		{
			GlobalEmitters.Inst.EmitAt(GlobalEmitters.Inst.zapBurst, root.position);
			GlobalEmitters.Inst.EmitAt(GlobalEmitters.Inst.zapBurst, launchee.position);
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

	private IEnumerator DoGetHit(int damage)
	{
		if (hitPoints - damage <= 0)
		{
			if (onWeakPointDestroyed != null)
			{
				onWeakPointDestroyed();
			}
			weakPointDestroyed = true;
			Jukebox.Inst.PlaySFX(hitSfxId, UnityEngine.Random.Range(0.8f, 1.3f));
			UpdateMgr.Inst.StartSequence(base.gameObject, DoGetDestroyed(), SequenceType.Normal, true);
		}
		else
		{
			if (onWeakPointDamage != null)
			{
				onWeakPointDamage();
			}
			if (GlobalEmitters.Inst != null)
			{
				Collider c = root.GetComponent<Collider>();
				Vector3 pos = ((!(c != null)) ? root.position : c.transform.position);
				GlobalEmitters.Inst.EmitAt(GlobalEmitters.Inst.kaboom, pos);
				Jukebox.Inst.PlaySFX(hitSfxId);
			}
		}
		hitPoints -= damage;
		yield return null;
	}

	private IEnumerator DoGetHitSpecial()
	{
		if (onWeakPointCollided != null)
		{
			onWeakPointCollided();
		}
		yield return null;
	}

	private IEnumerator DoGetDestroyed()
	{
		float retractPerSecond = -0.5f / retractDuration;
		for (float t = 0f; t < retractDuration; t += Time.deltaTime)
		{
			root.localPosition += new Vector3(0f, retractPerSecond * Time.deltaTime, 0f);
			yield return null;
		}
		isDestroyed = true;
		Renderer[] componentsInChildren = root.GetComponentsInChildren<Renderer>();
		foreach (Renderer r in componentsInChildren)
		{
			r.enabled = false;
		}
		if (GlobalEmitters.Inst != null)
		{
			Collider c = root.GetComponent<Collider>();
			Vector3 pos = ((!(c != null)) ? root.position : c.transform.position);
			GlobalEmitters.Inst.EmitAt(GlobalEmitters.Inst.kaboom, pos);
			Jukebox.Inst.PlaySFX(explodeSfxId);
		}
		if (onWeakPointDestroyedFinal != null)
		{
			onWeakPointDestroyedFinal();
		}
		lastWeakPointDestroyedTime = Time.time;
	}
}
