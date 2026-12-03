using System.Collections;
using UnityEngine;

public class BoogieBuddy : EnemyBody
{
	public enum PatrolType
	{
		StandGuard = 0,
		LeftRight = 1,
		RightLeft = 2
	}

	private enum Status
	{
		Patrol = 0,
		Alert = 1,
		Engaging = 2,
		Calm = 3,
		ReturnToPost = 4
	}

	private enum Movement
	{
		Idle = 0,
		GoLeft = 1,
		GoRight = 2
	}

	public Transform target;

	private Transform root;

	private CordyStunned cordyStunned;

	public Transform rootJoint;

	public Transform bodyJoint;

	public Ball buddyBall;

	protected EnemyIntroFX mEnemyIntroFX;

	public bool enemyIntro;

	private PatrolType currentPatrolType;

	public PatrolType nextPatrolType;

	private Status currentStatus;

	private Status nextStatus;

	private Movement currentMovement;

	private Movement nextMovement;

	public float alertCheckFrequency = 0.25f;

	public float alertRange = 8f;

	public float timeToCalm = 3f;

	public float patrolTime = 3f;

	public float idleTime = 3f;

	public float calmTime = 2f;

	public float lightningArcActiveTime = 5f;

	public float lightningArcInactiveTime = 1f;

	public float cordyStunnedWaitTime = 5f;

	public float acceleration = 0.2f;

	public float velocity = 3f;

	public float alertAcceleration = 0.3f;

	public float alertVelocity = 4f;

	public float returnToPostAcceleration = 0.4f;

	public float returnToPostVelocity = 5f;

	private AnimationPlayer animPlayer;

	private WeakPoint weakPoint;

	private GameObject lightningArcFX;

	private PatrolType engagingPatrolType;

	private Movement engagingNextMovement;

	private float engagingXPos;

	private float engagingPatrolTimer;

	private bool targetIsInRange;

	private bool turnAround;

	private bool turnCondition;

	private bool lightningArc;

	private bool cordyStunnedWait;

	private float actualVelocity;

	private float prevActualVelocity;

	private float idleTimer;

	private float patrolTimer;

	private float alertCheckTimer;

	private float lightningArcTimer;

	private float cordyStunnedWaitTimer;

	public bool engagingSurpriseShowJump;

	public float engagingSequenceTime;

	private bool surpriseJump;

	private float engagingSequenceTimer;

	private void Start()
	{
		root = base.transform;
		animPlayer = SceneHelper.FastGetComponentInChildren<AnimationPlayer>(this);
		if (target == null)
		{
			target = Cordy.Inst.Root;
		}
		weakPoint = SceneHelper.FastGetComponentInChildren<WeakPoint>(this);
		if ((bool)weakPoint)
		{
			weakPoint.onWeakPointDestroyed += WeakPointDestroyed;
		}
		LightningArc lightningArc = SceneHelper.FastGetComponentInChildren<LightningArc>(this);
		if ((bool)lightningArc)
		{
			Transform parent = lightningArc.transform.parent;
			if ((bool)parent)
			{
				lightningArcFX = parent.gameObject;
				if ((bool)lightningArcFX)
				{
					lightningArcFX.SetActive(true);
				}
			}
		}
		cordyStunned = Cordy.Inst.GetController<CordyStunned>();
		if ((bool)cordyStunned)
		{
			cordyStunned.onStunned += onStunnedCordy;
		}
		buddyBall.gameObject.SetActive(false);
		SetPatrolType();
		turnAround = true;
		this.lightningArc = true;
		StartSequenceResumable(DoPatrol());
	}

	private void WeakPointDestroyed()
	{
		base.enabled = false;
		UpdateMgr.Inst.StartSequence(null, DoKillSequence(destroyByWeakpoint), SequenceType.Normal, true);
	}

	private void onStunnedCordy(Dispatcher sender)
	{
		if (TargetIsInRange(alertRange))
		{
			cordyStunnedWait = true;
			StartSequenceResumable(DoBackOff());
		}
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
		}
	}

	protected override void FixedUpdate()
	{
		base.FixedUpdate();
		if (snapToPlane)
		{
			Snap();
		}
		Vector3 vector = mBody.velocity;
		float num = vector.x - prevActualVelocity;
		if (MathUtil.Abs(num) > 1f)
		{
			actualVelocity += num;
		}
		if (currentPatrolType == PatrolType.LeftRight || currentPatrolType == PatrolType.RightLeft || currentStatus == Status.Alert || currentStatus == Status.ReturnToPost)
		{
			mBody.velocity = new Vector3(actualVelocity, vector.y, 0f);
		}
		else
		{
			actualVelocity = vector.x;
			if (currentPatrolType == PatrolType.StandGuard && currentStatus == Status.Engaging)
			{
				if (surpriseJump)
				{
					actualVelocity = 0f;
					mBody.velocity = new Vector3(0f, 8f, 0f);
					surpriseJump = false;
				}
				if (engagingSequenceTimer > engagingSequenceTime)
				{
					engagingSequenceTimer = 0f;
					nextStatus = Status.Alert;
				}
				engagingSequenceTimer += Time.deltaTime;
			}
		}
		prevActualVelocity = actualVelocity;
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
			if (alertCheckTimer > alertCheckFrequency)
			{
				targetIsInRange = TargetIsInRange(alertRange);
				alertCheckTimer = 0f;
			}
			alertCheckTimer += Time.deltaTime;
			if (targetIsInRange && currentStatus == Status.Patrol)
			{
				if (enemyIntro)
				{
					base.GetComponent<Rigidbody>().isKinematic = true;
					Collider[] colliders = GetComponentsInChildren<Collider>();
					Collider[] array = colliders;
					foreach (Collider col in array)
					{
						col.enabled = false;
					}
					if (!Cordy.Inst.Body.isKinematic)
					{
						Cordy.Inst.Body.velocity = Vector3.zero;
						Cordy.Inst.HiddenVelocity = Vector3.zero;
						Cordy.Inst.Body.isKinematic = true;
					}
					mEnemyIntroFX = GetComponent<EnemyIntroFX>();
					if (mEnemyIntroFX != null)
					{
						CoroutineHandle introProc = UpdateMgr.Inst.StartSequence(null, mEnemyIntroFX.DoIntro(), SequenceType.RealTime, true);
						for (float f = 0f; f < 0.75f; f += Time.deltaTime)
						{
							CordyInput.Inst.enabled = false;
							yield return null;
						}
						animPlayer.BlendTo("buddyIntro");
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
						CordyInput.Inst.enabled = true;
						Cordy.Inst.Body.isKinematic = false;
						base.GetComponent<Rigidbody>().isKinematic = false;
					}
					enemyIntro = false;
				}
				engagingXPos = root.position.x;
				engagingNextMovement = nextMovement;
				engagingPatrolType = currentPatrolType;
				engagingPatrolTimer = patrolTimer;
				nextStatus = Status.Engaging;
			}
			else if (!targetIsInRange && currentStatus == Status.Alert)
			{
				nextStatus = Status.Calm;
			}
			if (lightningArc)
			{
				if (lightningArcTimer > lightningArcActiveTime)
				{
					lightningArc = false;
					lightningArcFX.SetActive(false);
					weakPoint.vulnerable = true;
					lightningArcTimer = 0f;
				}
			}
			else if (lightningArcTimer > lightningArcInactiveTime)
			{
				animPlayer.BlendTo("buddyElectrify");
				lightningArc = true;
				lightningArcFX.SetActive(true);
				weakPoint.vulnerable = false;
				lightningArcTimer = 0f;
			}
			lightningArcTimer += Time.deltaTime;
			if (currentStatus != nextStatus)
			{
				if (nextStatus == Status.Engaging)
				{
					currentStatus = Status.Engaging;
					actualVelocity = 0f;
					currentMovement = Movement.Idle;
					nextMovement = Movement.Idle;
					currentPatrolType = PatrolType.StandGuard;
					StartSequenceResumable(DoEngaging());
				}
				else if (nextStatus == Status.Alert)
				{
					currentStatus = Status.Alert;
					StartSequenceResumable(DoAlertPursuit());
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
		if (!target || !root)
		{
			return false;
		}
		return (target.localPosition - root.position).sqrMagnitude < range * range;
	}

	private IEnumerator DoAlertPursuit()
	{
		actualVelocity = 0f;
		while (base.enabled && currentStatus == Status.Alert)
		{
			if (cordyStunnedWait)
			{
				cordyStunnedWaitTimer += Time.deltaTime;
				if (cordyStunnedWaitTimer > cordyStunnedWaitTime)
				{
					cordyStunnedWait = false;
					cordyStunnedWaitTimer = 0f;
				}
			}
			else if (target.position.x < root.position.x && actualVelocity > 0f - alertVelocity)
			{
				animPlayer.BlendTo("buddyWalkingL");
				currentMovement = Movement.GoLeft;
				actualVelocity -= alertAcceleration;
			}
			else if (target.position.x > root.position.x && actualVelocity < alertVelocity)
			{
				animPlayer.BlendTo("buddyWalkingR");
				currentMovement = Movement.GoRight;
				actualVelocity += alertAcceleration;
			}
			yield return null;
		}
		yield return null;
	}

	private IEnumerator DoEngaging()
	{
		surpriseJump = engagingSurpriseShowJump;
		yield return null;
	}

	private IEnumerator DoCalm()
	{
		float calmTimer = 0f;
		while (calmTimer < calmTime)
		{
			calmTimer += Time.deltaTime;
			yield return null;
		}
		nextStatus = Status.ReturnToPost;
		yield return null;
	}

	private IEnumerator DoBackOff()
	{
		float backOffTimer = 0f;
		float backOffTime = ((!(calmTime < 1f)) ? 1f : calmTime);
		while (backOffTimer < backOffTime)
		{
			if (target.position.x < root.position.x && actualVelocity < alertVelocity)
			{
				animPlayer.BlendTo("buddyWalkingR");
				currentMovement = Movement.GoRight;
				actualVelocity += alertAcceleration;
			}
			else if (target.position.x > root.position.x && actualVelocity > 0f - alertVelocity)
			{
				animPlayer.BlendTo("buddyWalkingL");
				currentMovement = Movement.GoLeft;
				actualVelocity -= alertAcceleration;
			}
			backOffTimer += Time.deltaTime;
			yield return null;
		}
		animPlayer.Stop(AnimationPlayer.Layer.Base);
		actualVelocity = 0f;
		currentMovement = Movement.Idle;
	}

	private IEnumerator ReturnToPost()
	{
		if (engagingXPos < root.position.x)
		{
			currentMovement = Movement.GoLeft;
		}
		else
		{
			currentMovement = Movement.GoRight;
		}
		while (currentStatus == Status.ReturnToPost)
		{
			if (engagingXPos < root.position.x && actualVelocity > 0f - returnToPostVelocity && currentMovement == Movement.GoLeft)
			{
				actualVelocity -= returnToPostAcceleration;
			}
			else if (engagingXPos > root.position.x && actualVelocity < returnToPostVelocity && currentMovement == Movement.GoRight)
			{
				actualVelocity += returnToPostAcceleration;
			}
			if ((currentMovement == Movement.GoLeft && engagingXPos > root.position.x) || (currentMovement == Movement.GoRight && engagingXPos < root.position.x))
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
		animPlayer.BlendTo("buddyWalkingL");
		while (!turnCondition)
		{
			if (actualVelocity > 0f - velocity)
			{
				actualVelocity -= acceleration;
			}
			if (currentStatus == Status.Engaging)
			{
				animPlayer.Stop(AnimationPlayer.Layer.Base);
				yield break;
			}
			yield return null;
		}
		animPlayer.Stop(AnimationPlayer.Layer.Base);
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
		animPlayer.BlendTo("buddyWalkingR");
		while (!turnCondition)
		{
			if (actualVelocity < velocity)
			{
				actualVelocity += acceleration;
			}
			if (currentStatus == Status.Engaging)
			{
				animPlayer.Stop(AnimationPlayer.Layer.Base);
				yield break;
			}
			yield return null;
		}
		animPlayer.Stop(AnimationPlayer.Layer.Base);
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
		animPlayer.BlendTo("buddyShaking");
		if ((bool)Cordy.Inst && (bool)Achievement.Inst)
		{
			if (Cordy.Inst.CurrentController is CordySwing)
			{
				Achievement.Inst.Unlock("SwingStomp");
			}
			Achievement.Inst.HandleCheckCombo(base.name);
		}
		yield return WaitTimer.Wait(animPlayer.CurrentAnimState.GetLength());
		if (destroyByWeakpoint)
		{
			Transform buddyBallTransform = buddyBall.transform;
			buddyBallTransform.parent = null;
			buddyBallTransform.position = root.position + new Vector3(0f, 0.2f, 0f);
			buddyBallTransform.rotation = Quaternion.AngleAxis(180f, Vector3.up);
			buddyBallTransform.localScale = Vector3.one;
			buddyBall.gameObject.SetActive(true);
			Object.Destroy(base.gameObject);
			if (GlobalEmitters.Inst != null)
			{
				GlobalEmitters.Inst.EmitAt(GlobalEmitters.Inst.kaboom, root.position);
			}
		}
		yield return null;
	}
}
