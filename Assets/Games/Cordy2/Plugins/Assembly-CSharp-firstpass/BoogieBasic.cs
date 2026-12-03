using System.Collections;
using UnityEngine;

public class BoogieBasic : EnemyBody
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

	protected EnemyIntroFX mEnemyIntroFX;

	public bool enemyIntro;

	private CordyStunned cordyStunned;

	private StunTrigger[] stunTriggers;

	public Transform rootJoint;

	public Transform bodyJoint;

	public Transform wheelJoint;

	private AnimationPlayer animPlayer;

	private PatrolType currentPatrolType;

	public PatrolType nextPatrolType;

	private Status currentStatus;

	private Status nextStatus;

	private Movement currentMovement;

	private Movement nextMovement;

	public Vector3 alertCube = new Vector3(4f, 2f, 1f);

	public float alertCheckFrequency = 0.25f;

	public float timeToCalm = 3f;

	public float patrolTime = 3f;

	public float idleTime = 3f;

	public float calmTime = 2f;

	public float cordyStunnedWaitTime = 5f;

	public float acceleration = 0.2f;

	public float velocity = 3f;

	public float alertAcceleration = 0.3f;

	public float alertVelocity = 4f;

	public float returnToPostAcceleration = 0.4f;

	public float returnToPostVelocity = 5f;

	private PatrolType engagingPatrolType;

	private Movement engagingNextMovement;

	private float engagingXPos;

	private float engagingPatrolTimer;

	private bool targetIsInRange;

	private bool turnAround;

	private bool turnCondition;

	private bool cordyStunnedWait;

	private float actualVelocity;

	private float prevActualVelocity;

	private float idleTimer;

	private float patrolTimer;

	private float alertCheckTimer;

	private float cordyStunnedWaitTimer;

	private float wheelRotationAngle;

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
		cordyStunned = Cordy.Inst.GetController<CordyStunned>();
		if ((bool)cordyStunned)
		{
			cordyStunned.onStunned += onStunnedCordy;
		}
		stunTriggers = root.GetComponentsInChildren<StunTrigger>();
		SceneHelper.FastGetComponentInChildren<WeakPoint>(mRoot).onWeakPointDestroyed += WeakPointDestroyed;
		SetPatrolType();
		turnAround = true;
		StartSequenceResumable(DoPatrol());
	}

	private void WeakPointDestroyed()
	{
		base.enabled = false;
		UpdateMgr.Inst.StartSequence(null, DoKillSequence(destroyByWeakpoint), SequenceType.Normal, true);
		StunTrigger[] array = stunTriggers;
		foreach (StunTrigger stunTrigger in array)
		{
			stunTrigger.transform.gameObject.SetActive(false);
		}
	}

	private void onStunnedCordy(Dispatcher sender)
	{
		cordyStunnedWait = true;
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

	private void Update()
	{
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

	private void LateUpdate()
	{
		if (currentMovement == Movement.GoRight || currentMovement == Movement.GoLeft)
		{
			SpinWheel(actualVelocity);
		}
		wheelJoint.localRotation = Quaternion.AngleAxis(wheelRotationAngle, Vector3.forward);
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
				targetIsInRange = TargetIsInRange();
				alertCheckTimer = 0f;
			}
			alertCheckTimer += Time.deltaTime;
			if (targetIsInRange && currentStatus == Status.Patrol)
			{
				if (enemyIntro)
				{
					mEnemyIntroFX = GetComponent<EnemyIntroFX>();
					if (mEnemyIntroFX != null)
					{
						CordyInput.Inst.enabled = false;
						animPlayer.BlendTo("boogieBasicIntro");
						CoroutineHandle introProc = UpdateMgr.Inst.StartSequence(null, mEnemyIntroFX.DoIntro(), SequenceType.RealTime, true);
						while (!introProc.IsDone)
						{
							CordyInput.Inst.enabled = false;
							yield return null;
						}
						CordyInput.Inst.enabled = true;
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
			if (currentStatus != nextStatus)
			{
				if (nextStatus == Status.Engaging)
				{
					currentStatus = Status.Engaging;
					animPlayer.BlendTo("idle");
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
					animPlayer.BlendTo("idle");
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

	private bool TargetIsInRange()
	{
		Bounds bounds = new Bounds(base.transform.position, alertCube);
		if (!target)
		{
			return false;
		}
		Bounds bounds2 = new Bounds(target.position + new Vector3(0f, 0.5f, 0f), new Vector3(0.5f, 1f, 1f));
		return bounds.Intersects(bounds2);
	}

	private void SpinWheel(float spinSpeed)
	{
		wheelRotationAngle += spinSpeed;
		if (wheelRotationAngle > 360f)
		{
			wheelRotationAngle = 0f;
		}
		else if (wheelRotationAngle < 0f)
		{
			wheelRotationAngle = 360f;
		}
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
				else
				{
					animPlayer.BlendTo("idle");
					currentMovement = Movement.Idle;
					actualVelocity = 0f;
				}
			}
			else if (target.position.x < root.position.x && actualVelocity > 0f - alertVelocity)
			{
				animPlayer.BlendTo("leaningL");
				currentMovement = Movement.GoLeft;
				actualVelocity -= alertAcceleration * Time.deltaTime;
			}
			else if (target.position.x > root.position.x && actualVelocity < alertVelocity)
			{
				animPlayer.BlendTo("leaningR");
				currentMovement = Movement.GoRight;
				actualVelocity += alertAcceleration * Time.deltaTime;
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
				animPlayer.BlendTo("leaningL");
				actualVelocity -= returnToPostAcceleration * Time.deltaTime;
			}
			else if (engagingXPos > root.position.x && actualVelocity < returnToPostVelocity && currentMovement == Movement.GoRight)
			{
				animPlayer.BlendTo("leaningR");
				actualVelocity += returnToPostAcceleration * Time.deltaTime;
			}
			if ((currentMovement == Movement.GoLeft && engagingXPos > root.position.x) || (currentMovement == Movement.GoRight && engagingXPos <= root.position.x))
			{
				animPlayer.BlendTo("idle");
				nextStatus = Status.Patrol;
				break;
			}
			yield return null;
		}
		yield return null;
	}

	private IEnumerator DoGoLeft()
	{
		animPlayer.BlendTo("leaningL");
		while (!turnCondition)
		{
			if (actualVelocity > 0f - velocity)
			{
				actualVelocity -= acceleration * Time.deltaTime;
			}
			if (currentStatus == Status.Engaging)
			{
				yield break;
			}
			yield return null;
		}
		animPlayer.BlendTo("idle");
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
		animPlayer.BlendTo("leaningR");
		while (!turnCondition)
		{
			if (actualVelocity < velocity)
			{
				actualVelocity += acceleration * Time.deltaTime;
			}
			if (currentStatus == Status.Engaging)
			{
				yield break;
			}
			yield return null;
		}
		animPlayer.BlendTo("idle");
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
		animPlayer.BlendTo("explode");
		if ((bool)Cordy.Inst && (bool)Achievement.Inst)
		{
			if (Cordy.Inst.CurrentController is CordySwing)
			{
				Achievement.Inst.Unlock("SwingStomp");
			}
			Achievement.Inst.HandleCheckCombo(base.name);
		}
		yield return WaitTimer.Wait(animPlayer.CurrentAnimState.GetLength());
		if (!this || !base.gameObject)
		{
			yield break;
		}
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
