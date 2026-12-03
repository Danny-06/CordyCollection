using System.Collections;
using UnityEngine;

public class BoogieBonker : EnemyBody, IBreaker
{
	public enum PatrolType
	{
		StandGuard = 0,
		LeftRight = 1,
		RightLeft = 2,
		Stomping = 3
	}

	private enum Status
	{
		Patrol = 0,
		Engaging = 1,
		Alert = 2,
		Thump = 3,
		Retract = 4,
		Calm = 5,
		ReturnToPost = 6,
		PreThump = 7
	}

	private enum Movement
	{
		Idle = 0,
		GoLeft = 1,
		GoRight = 2
	}

	private const float thumpRange = 1.4f;

	public Transform target;

	private Transform root;

	public Transform rootJoint;

	public Transform bodyJoint;

	protected EnemyIntroFX mEnemyIntroFX;

	public bool enemyIntro;

	private AnimationPlayer animPlayer;

	private PatrolType currentPatrolType;

	public PatrolType nextPatrolType;

	private Status currentStatus;

	private Status nextStatus;

	private Movement currentMovement;

	private Movement nextMovement;

	public float alertRange = 10f;

	public float bonkYRange = 10f;

	public float timeToCalm = 1f;

	public float patrolTime = 3f;

	public float idleTime = 3f;

	public float timeBetweenStomps = 3f;

	public float acceleration = 0.2f;

	public float velocity = 3f;

	public float alertAcceleration = 0.3f;

	public float alertVelocity = 4f;

	public float returnToPostAcceleration = 0.4f;

	public float returnToPostVelocity = 5f;

	public float thumpAcceleration = 4f;

	public float preThumpAcceleration = 0.5f;

	public float preThumpTime = 0.25f;

	public float thumpVelocity = 20f;

	public float retractVelocity = 2f;

	public Transform spikeL;

	public Collider spikeLCollider;

	public Transform spikeR;

	public Collider spikeRCollider;

	private PatrolType engagingPatrolType;

	private Movement engagingNextMovement;

	private Vector3 engagingPos;

	private float engagingPatrolTimer;

	private bool targetIsInRange;

	private bool turnAround;

	private bool turnCondition;

	private bool hasHitSomething;

	private float actualVelocity;

	private float actualVerticalVelocity;

	private float idleTimer;

	private float patrolTimer;

	private bool thumpt = true;

	private bool checkingThumpt;

	private bool retractDone;

	bool IBreaker.CanBreak(Vector3? breakPos)
	{
		return currentStatus == Status.Thump;
	}

	void IBreaker.OnBreak()
	{
	}

	private void OnHitSomething(Collider c)
	{
		if (checkingThumpt && !c.isTrigger && c.GetComponents<Breakable2>().Length == 0 && c.GetComponents<CollectibleGear>().Length == 0 && c.gameObject.layer != 18)
		{
			thumpt = true;
		}
	}

	private void Start()
	{
		root = base.transform;
		animPlayer = SceneHelper.FastGetComponentInChildren<AnimationPlayer>(this);
		if (target == null)
		{
			target = Cordy.Inst.Root;
		}
		SceneHelper.FastGetComponentInChildren<WeakPoint>(mRoot).onWeakPointDestroyed += WeakPointDestroyed;
		SetPatrolType();
		turnAround = true;
		StartSequenceResumable(DoPatrol());
		OnTriggerEnterHelper onTriggerEnterHelper = SceneHelper.FastGetComponentInChildren<OnTriggerEnterHelper>(root);
		if ((bool)onTriggerEnterHelper)
		{
			onTriggerEnterHelper.onTriggerEnter += OnHitSomething;
		}
	}

	private void WeakPointDestroyed()
	{
		base.enabled = false;
		UpdateMgr.Inst.StartSequence(null, DoKillSequence(destroyByWeakpoint), SequenceType.Normal, true);
	}

	private void SetPatrolType()
	{
		if (currentPatrolType != nextPatrolType)
		{
			currentPatrolType = nextPatrolType;
			if (currentPatrolType == PatrolType.LeftRight)
			{
				nextMovement = Movement.GoLeft;
			}
			else if (currentPatrolType == PatrolType.RightLeft)
			{
				nextMovement = Movement.GoRight;
			}
			else if (currentPatrolType == PatrolType.Stomping)
			{
				nextMovement = Movement.Idle;
			}
		}
	}

	protected override void FixedUpdate()
	{
		base.FixedUpdate();
		if ((thumpt && checkingThumpt) || (enemyIntro && EnemyIntroFX.IsEnemyIntroFXOn()))
		{
			return;
		}
		if (snapToPlane)
		{
			Snap();
		}
		if (currentPatrolType == PatrolType.LeftRight || currentPatrolType == PatrolType.RightLeft || currentStatus == Status.Alert || currentStatus == Status.ReturnToPost)
		{
			if (!MathUtil.NearZero(actualVelocity))
			{
				root.position += actualVelocity * Time.deltaTime * root.right;
			}
		}
		else if (!MathUtil.NearZero(actualVerticalVelocity))
		{
			root.position += actualVerticalVelocity * Time.deltaTime * root.up;
		}
	}

	private IEnumerator DoPatrol()
	{
		while (base.enabled)
		{
			if ((currentPatrolType == PatrolType.LeftRight || currentPatrolType == PatrolType.RightLeft) && turnAround)
			{
				if (nextMovement == Movement.GoLeft)
				{
					currentMovement = Movement.GoLeft;
					StartSequenceResumable(DoGoLeft());
					turnAround = false;
				}
				else if (nextMovement == Movement.GoRight)
				{
					currentMovement = Movement.GoRight;
					StartSequenceResumable(DoGoRight());
					turnAround = false;
				}
			}
			if (nextStatus == Status.Patrol && currentMovement == Movement.Idle && idleTimer > idleTime)
			{
				SetPatrolType();
				turnAround = true;
				idleTimer = 0f;
				patrolTimer = 0f;
			}
			idleTimer += Time.deltaTime;
			if (currentMovement != Movement.Idle)
			{
				patrolTimer += Time.deltaTime;
				if (patrolTimer > patrolTime)
				{
					turnCondition = true;
					patrolTimer = 0f;
				}
			}
			targetIsInRange = TargetIsInRange(alertRange) || (TargetIsInThumpRange(1.4f) && TargetIsInRange(bonkYRange));
			if (enemyIntro && TargetIsInRange(8f))
			{
				mEnemyIntroFX = GetComponent<EnemyIntroFX>();
				if (mEnemyIntroFX != null)
				{
					Vector3 tempCordyVelocity = Cordy.Inst.Body.velocity;
					Vector3 tempCordyAngularVelocity = Cordy.Inst.Body.angularVelocity;
					Vector3 tempCordyPos = Cordy.Inst.Body.position;
					Cordy.Inst.Body.isKinematic = true;
					CordyInput.Inst.enabled = false;
					Collider[] colliders = GetComponentsInChildren<Collider>();
					Collider[] array = colliders;
					foreach (Collider col in array)
					{
						col.enabled = false;
					}
					CoroutineHandle introProc = UpdateMgr.Inst.StartSequence(null, mEnemyIntroFX.DoIntro(), SequenceType.RealTime, true);
					for (float f = 0f; f < 0.75f; f += Time.deltaTime)
					{
						CordyInput.Inst.enabled = false;
						yield return null;
					}
					animPlayer.BlendTo("bonkerIntro");
					while (!introProc.IsDone)
					{
						CordyInput.Inst.enabled = false;
						yield return null;
					}
					Collider[] array2 = colliders;
					foreach (Collider col2 in array2)
					{
						col2.enabled = true;
					}
					Cordy.Inst.Body.position = tempCordyPos;
					Cordy.Inst.Body.isKinematic = false;
					CordyInput.Inst.enabled = true;
					Cordy.Inst.Body.velocity = tempCordyVelocity;
					Cordy.Inst.Body.angularVelocity = tempCordyAngularVelocity;
				}
				enemyIntro = false;
			}
			if (targetIsInRange && currentStatus == Status.Patrol)
			{
				engagingPos = root.position;
				engagingNextMovement = nextMovement;
				engagingPatrolType = currentPatrolType;
				engagingPatrolTimer = patrolTimer;
				nextStatus = Status.Engaging;
			}
			else if ((!targetIsInRange || (currentMovement == Movement.Idle && TargetIsInThumpRange(1.4f))) && currentStatus == Status.Alert)
			{
				nextStatus = Status.Calm;
			}
			if (currentStatus != nextStatus)
			{
				if (nextStatus == Status.Engaging)
				{
					currentStatus = Status.Engaging;
					actualVelocity = 0f;
					currentMovement = Movement.Idle;
					nextMovement = Movement.Idle;
					if (nextPatrolType == PatrolType.Stomping && TargetIsInThumpRange(1.4f))
					{
						nextStatus = Status.PreThump;
					}
					else
					{
						currentPatrolType = PatrolType.StandGuard;
						StartSequenceResumable(DoEngaging());
					}
				}
				else if (nextStatus == Status.Alert)
				{
					currentStatus = Status.Alert;
					StartSequenceResumable(DoAlertPursuit());
				}
				else if (nextStatus == Status.PreThump)
				{
					currentStatus = Status.PreThump;
					actualVelocity = 0f;
					currentMovement = Movement.Idle;
					nextMovement = Movement.Idle;
					currentPatrolType = PatrolType.StandGuard;
					StartSequenceResumable(DoPreThump());
				}
				else if (nextStatus == Status.Thump)
				{
					currentStatus = Status.Thump;
					actualVelocity = 0f;
					currentMovement = Movement.Idle;
					nextMovement = Movement.Idle;
					currentPatrolType = PatrolType.StandGuard;
					StartSequenceResumable(DoThump());
				}
				else if (nextStatus == Status.Retract)
				{
					currentStatus = Status.Retract;
					actualVerticalVelocity = 0f;
					currentMovement = Movement.Idle;
					nextMovement = Movement.Idle;
					currentPatrolType = PatrolType.StandGuard;
					StartSequenceResumable(DoRetract());
				}
				else if (nextStatus == Status.Calm)
				{
					currentStatus = Status.Calm;
					actualVelocity = 0f;
					StartSequenceResumable(DoCalm());
				}
				else if (nextStatus == Status.ReturnToPost)
				{
					currentStatus = Status.ReturnToPost;
					StartSequenceResumable(ReturnToPost());
				}
				else if (nextStatus == Status.Patrol)
				{
					currentStatus = Status.Patrol;
					actualVelocity = 0f;
					idleTimer = 0f;
					currentMovement = Movement.Idle;
					nextMovement = engagingNextMovement;
					currentPatrolType = engagingPatrolType;
					patrolTimer = engagingPatrolTimer;
					turnCondition = false;
				}
			}
			yield return null;
		}
	}

	private bool TargetIsInRange(float range)
	{
		return (target.position - root.position).sqrMagnitude < range * range;
	}

	private bool TargetIsInThumpRange(float range)
	{
		Vector3 rhs = target.position - root.position;
		float x = Vector3.Dot(root.right, rhs);
		if (MathUtil.Abs(x) >= range)
		{
			return false;
		}
		float num = Vector3.Dot(root.up, rhs);
		return num < 0f;
	}

	private IEnumerator DoAlertPursuit()
	{
		actualVelocity = 0f;
		thumpt = false;
		checkingThumpt = true;
		while (base.enabled && currentStatus == Status.Alert)
		{
			bool flipt = false;
			if (nextPatrolType != PatrolType.Stomping)
			{
				Vector3 diff = target.position - root.position;
				float xdiff = Vector3.Dot(root.right, diff);
				float ydiff = Vector3.Dot(root.up, diff);
				if (ydiff >= 0f)
				{
					xdiff = 0f - xdiff;
				}
				if (xdiff < 0f && actualVelocity > 0f - alertVelocity)
				{
					animPlayer.BlendTo("bonkerleaningL");
					flipt = currentMovement != Movement.GoLeft;
					currentMovement = Movement.GoLeft;
					actualVelocity -= alertAcceleration;
				}
				else if (xdiff > 0f && actualVelocity < alertVelocity)
				{
					animPlayer.BlendTo("bonkerleaningR");
					flipt = currentMovement != Movement.GoRight;
					currentMovement = Movement.GoRight;
					actualVelocity += alertAcceleration;
				}
			}
			if (flipt)
			{
				flipt = false;
				if (TargetIsInThumpRange(1.4f))
				{
					nextStatus = Status.PreThump;
					animPlayer.Stop(AnimationPlayer.Layer.Base);
					root.Find("r_chr_boogieBonker/root/body").localRotation = Quaternion.identity;
					yield break;
				}
			}
			if (thumpt)
			{
				thumpt = false;
				actualVelocity = -2f * actualVelocity;
			}
			yield return null;
		}
		checkingThumpt = false;
		animPlayer.Stop(AnimationPlayer.Layer.Base);
		root.Find("r_chr_boogieBonker/root/body").localRotation = Quaternion.identity;
		yield return null;
	}

	private IEnumerator DoEngaging()
	{
		nextStatus = Status.Alert;
		yield return null;
	}

	private IEnumerator DoCalm()
	{
		if (nextPatrolType == PatrolType.Stomping)
		{
			nextStatus = Status.Patrol;
		}
		else
		{
			nextStatus = Status.ReturnToPost;
		}
		yield return null;
	}

	private IEnumerator DoPreThump()
	{
		for (float t = 0f; t < preThumpTime; t += Time.deltaTime)
		{
			actualVerticalVelocity += preThumpAcceleration * 30f * Time.deltaTime;
			yield return null;
		}
		actualVerticalVelocity = 0f;
		nextStatus = Status.Thump;
	}

	private IEnumerator DoThump()
	{
		float timeoutTimer = 0f;
		hasHitSomething = false;
		thumpt = false;
		checkingThumpt = true;
		while (!hasHitSomething)
		{
			if (actualVerticalVelocity > 0f - thumpVelocity)
			{
				actualVerticalVelocity -= thumpAcceleration * 30f * Time.deltaTime;
			}
			if ((actualVerticalVelocity <= 0f - thumpVelocity || timeoutTimer > 3f) && (thumpt || timeoutTimer > 3f))
			{
				hasHitSomething = true;
				if (GlobalEmitters.Inst != null)
				{
					GlobalEmitters.Inst.EmitAt(GlobalEmitters.Inst.blockBreak, root.position);
				}
			}
			timeoutTimer += Time.deltaTime;
			yield return null;
		}
		checkingThumpt = false;
		thumpt = true;
		UpdateMgr.Inst.StartSequence(null, DoCameraShake(0.5f), SequenceType.RealTime);
		actualVerticalVelocity = 0f;
		retractDone = false;
		StartSequenceResumable(DoSpikeRetract());
		yield return WaitTimer.Wait(timeToCalm);
		retractDone = true;
		nextStatus = Status.Retract;
		yield return null;
	}

	private IEnumerator DoSpikeRetract()
	{
		if ((bool)spikeLCollider)
		{
			spikeLCollider.enabled = false;
		}
		if ((bool)spikeRCollider)
		{
			spikeRCollider.enabled = false;
		}
		Vector3 spikeLStart = Vector3.zero;
		Vector3 spikeRStart = Vector3.zero;
		if ((bool)spikeL)
		{
			spikeLStart = spikeL.localPosition;
		}
		if ((bool)spikeR)
		{
			spikeRStart = spikeR.localPosition;
		}
		Vector3 spikeLEnd = spikeLStart + new Vector3(0.5f, -0.5f, 0f);
		Vector3 spikeREnd = spikeRStart + new Vector3(-0.5f, -0.5f, 0f);
		for (float t = 0f; t < 0.15f; t += Time.deltaTime)
		{
			float f = t * 6.6666665f;
			if ((bool)spikeL)
			{
				spikeL.localPosition = MathUtil.Lerp(spikeLStart, spikeLEnd, f);
			}
			if ((bool)spikeR)
			{
				spikeR.localPosition = MathUtil.Lerp(spikeRStart, spikeREnd, f);
			}
			yield return null;
		}
		while (!retractDone)
		{
			yield return null;
		}
		for (float t2 = 0f; t2 < 0.5f; t2 += Time.deltaTime)
		{
			yield return null;
		}
		for (float t3 = 0f; t3 < 0.5f; t3 += Time.deltaTime)
		{
			float f2 = 1f - t3 * 2f;
			if ((bool)spikeL)
			{
				spikeL.localPosition = MathUtil.Lerp(spikeLStart, spikeLEnd, f2);
			}
			if ((bool)spikeR)
			{
				spikeR.localPosition = MathUtil.Lerp(spikeRStart, spikeREnd, f2);
			}
			yield return null;
		}
		if ((bool)spikeLCollider)
		{
			spikeLCollider.enabled = true;
		}
		if ((bool)spikeRCollider)
		{
			spikeRCollider.enabled = true;
		}
		if ((bool)spikeL)
		{
			spikeL.localPosition = spikeLStart;
		}
		if ((bool)spikeR)
		{
			spikeR.localPosition = spikeRStart;
		}
	}

	private IEnumerator DoRetract()
	{
		actualVerticalVelocity = retractVelocity;
		float diff = 0f;
		do
		{
			yield return null;
			diff = Vector3.Dot(root.up, engagingPos - root.position);
		}
		while (diff > 0f);
		root.position += root.up * diff;
		actualVerticalVelocity = 0f;
		hasHitSomething = false;
		if (nextPatrolType == PatrolType.Stomping)
		{
			nextStatus = Status.Calm;
		}
		else
		{
			nextStatus = Status.Alert;
		}
		yield return null;
	}

	private IEnumerator DoCameraShake(float duration)
	{
		CordyCamera.cameraShake = true;
		yield return WaitTimer.Wait(duration);
		CordyCamera.cameraShake = false;
		yield return null;
	}

	private IEnumerator ReturnToPost()
	{
		float diff = Vector3.Dot(root.right, engagingPos - root.position);
		if (diff < 0f)
		{
			currentMovement = Movement.GoLeft;
		}
		else
		{
			currentMovement = Movement.GoRight;
		}
		while (currentStatus == Status.ReturnToPost)
		{
			diff = Vector3.Dot(root.right, engagingPos - root.position);
			if (diff < 0f && actualVelocity > 0f - returnToPostVelocity && currentMovement == Movement.GoLeft)
			{
				actualVelocity -= returnToPostAcceleration;
			}
			else if (diff > 0f && actualVelocity < returnToPostVelocity && currentMovement == Movement.GoRight)
			{
				actualVelocity += returnToPostAcceleration;
			}
			if ((currentMovement == Movement.GoLeft && diff > 0f) || (currentMovement == Movement.GoRight && diff < 0f))
			{
				nextStatus = Status.Patrol;
				break;
			}
			yield return null;
		}
		yield return null;
	}

	private IEnumerator DoGoLeft()
	{
		animPlayer.BlendTo("bonkerleaningL");
		while (!turnCondition)
		{
			if (actualVelocity > 0f - velocity)
			{
				actualVelocity -= acceleration;
			}
			if (currentStatus == Status.Engaging)
			{
				yield break;
			}
			yield return null;
		}
		actualVelocity = 0f;
		idleTimer = 0f;
		turnCondition = false;
		currentMovement = Movement.Idle;
		nextMovement = Movement.GoRight;
		nextStatus = Status.Patrol;
		yield return null;
	}

	private IEnumerator DoGoRight()
	{
		animPlayer.BlendTo("bonkerleaningR");
		while (!turnCondition)
		{
			if (actualVelocity < velocity)
			{
				actualVelocity += acceleration;
			}
			if (currentStatus == Status.Engaging)
			{
				yield break;
			}
			yield return null;
		}
		actualVelocity = 0f;
		idleTimer = 0f;
		turnCondition = false;
		currentMovement = Movement.Idle;
		nextMovement = Movement.GoLeft;
		nextStatus = Status.Patrol;
		yield return null;
	}

	protected override IEnumerator DoKillSequence(bool destroyByWeakpoint)
	{
		animPlayer.BlendTo("bonkerShaking");
		CordyCamera.cameraShake = false;
		if ((bool)Cordy.Inst && (bool)Achievement.Inst)
		{
			if (Cordy.Inst.CurrentController is CordySwing)
			{
				Achievement.Inst.Unlock("SwingStomp");
			}
			Achievement.Inst.HandleCheckCombo(base.name);
		}
		yield return WaitTimer.Wait(0.25f);
		if (destroyByWeakpoint)
		{
			Object.Destroy(base.gameObject);
			if (GlobalEmitters.Inst != null)
			{
				GlobalEmitters.Inst.EmitAt(GlobalEmitters.Inst.kaboom, root.position);
			}
		}
		yield return null;
	}
}
