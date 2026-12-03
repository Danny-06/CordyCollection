using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoogieBall : EnemyBody
{
	public enum PatrolType
	{
		StandGuard = 0,
		LeftRight = 1,
		RightLeft = 2,
		RightUnstoppable = 3,
		LeftUnstoppable = 4
	}

	private enum Status
	{
		Patrol = 0,
		Alert = 1,
		Engaging = 2,
		Calm = 3,
		ReturnToPost = 4,
		Prawl = 5,
		Unstoppable = 6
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

	private StunTrigger[] stunTriggers;

	private List<WeakPoint> weakPoints;

	private int numWeakPoints;

	private static string weakPointGameObjectName = "m_chr_energyDome";

	public Transform bodyJoint;

	public Transform wheelJoint;

	public Transform innerBall;

	private PatrolType currentPatrolType;

	public PatrolType nextPatrolType;

	private Status currentStatus;

	private Status nextStatus;

	private Movement currentMovement;

	private Movement nextMovement;

	public bool UnstoppableWaitOnAlert;

	public float alertCheckFrequency = 0.25f;

	public float alertRange = 8f;

	public float timeToCalm = 3f;

	public float groundParticleFrequency = 0.25f;

	public float cameraShakeRange = 16f;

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

	private float idleTimer;

	private float patrolTimer;

	private float alertCheckTimer;

	private float cordyStunnedWaitTimer;

	private float particleTimer;

	private float wheelRotationAngle;

	public bool engagingSurpriseShowJump;

	public float engagingSequenceTime;

	private bool surpriseJump;

	private float engagingSequenceTimer;

	public void TriggerUnstoppable(Dispatcher sender)
	{
		if ((nextPatrolType == PatrolType.RightUnstoppable || nextPatrolType == PatrolType.LeftUnstoppable) && UnstoppableWaitOnAlert)
		{
			nextStatus = Status.Unstoppable;
		}
	}

	private void Start()
	{
		root = base.transform;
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
		weakPoints = new List<WeakPoint>();
		weakPoints.Clear();
		Choice[] componentsInChildren = GetComponentsInChildren<Choice>();
		foreach (Choice choice in componentsInChildren)
		{
			if (choice.childToEnable.name == weakPointGameObjectName)
			{
				WeakPoint weakPoint = SceneHelper.FastGetComponentInChildren<WeakPoint>(choice);
				weakPoint.onWeakPointDestroyed += WeakPointDestroyed;
				weakPoints.Add(weakPoint);
			}
		}
		numWeakPoints = weakPoints.Count;
		SetPatrolType();
		turnAround = true;
		StartSequenceResumable(DoPatrol());
	}

	private void WeakPointDestroyed()
	{
		numWeakPoints--;
		if (numWeakPoints <= 0)
		{
			base.enabled = false;
			UpdateMgr.Inst.StartSequence(null, DoKillSequence(destroyByWeakpoint), SequenceType.Normal, true);
			StunTrigger[] array = stunTriggers;
			foreach (StunTrigger stunTrigger in array)
			{
				stunTrigger.transform.gameObject.SetActive(false);
			}
		}
	}

	private void onStunnedCordy(Dispatcher sender)
	{
		cordyStunnedWait = true;
	}

	private void SetPatrolType()
	{
		if (currentPatrolType == nextPatrolType)
		{
			return;
		}
		currentPatrolType = nextPatrolType;
		if (currentPatrolType == PatrolType.LeftRight)
		{
			nextMovement = Movement.GoLeft;
		}
		else if (currentPatrolType == PatrolType.RightLeft)
		{
			nextMovement = Movement.GoRight;
		}
		else if (nextPatrolType == PatrolType.LeftUnstoppable)
		{
			nextMovement = Movement.GoLeft;
			if (UnstoppableWaitOnAlert)
			{
				nextStatus = Status.Prawl;
			}
			else
			{
				nextStatus = Status.Unstoppable;
			}
		}
		else if (nextPatrolType == PatrolType.RightUnstoppable)
		{
			nextMovement = Movement.GoRight;
			if (UnstoppableWaitOnAlert)
			{
				nextStatus = Status.Prawl;
			}
			else
			{
				nextStatus = Status.Unstoppable;
			}
		}
	}

	protected override void FixedUpdate()
	{
		if (snapToPlane)
		{
			Snap();
		}
		if (currentPatrolType == PatrolType.LeftRight || currentPatrolType == PatrolType.RightLeft || currentStatus == Status.Alert || currentStatus == Status.ReturnToPost || currentStatus == Status.Unstoppable)
		{
			mBody.velocity = new Vector3(actualVelocity, mBody.velocity.y, 0f);
		}
		else if (currentPatrolType == PatrolType.StandGuard && currentStatus == Status.Engaging)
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
			if (currentMovement != Movement.Idle && currentStatus != Status.Unstoppable)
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
			if (targetIsInRange)
			{
				if (currentStatus == Status.Patrol)
				{
					engagingXPos = root.position.x;
					engagingNextMovement = nextMovement;
					engagingPatrolType = currentPatrolType;
					engagingPatrolTimer = patrolTimer;
					nextStatus = Status.Engaging;
				}
				else if (nextPatrolType == PatrolType.RightUnstoppable || nextPatrolType == PatrolType.LeftUnstoppable)
				{
					nextStatus = Status.Unstoppable;
				}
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
				else if (nextStatus == Status.Prawl)
				{
					currentStatus = Status.Prawl;
					actualVelocity = 0f;
					idleTimer = 0f;
					turnCondition = false;
				}
				else if (nextStatus == Status.Unstoppable)
				{
					currentStatus = Status.Unstoppable;
					actualVelocity = 0f;
					idleTimer = 0f;
					currentMovement = nextMovement;
					currentPatrolType = nextPatrolType;
					turnCondition = false;
					BoogieBall boogieBall = this;
					IEnumerator ienum;
					if (currentMovement == Movement.GoRight)
					{
						IEnumerator enumerator = DoGoRight();
						ienum = enumerator;
					}
					else
					{
						ienum = DoGoLeft();
					}
					boogieBall.StartSequenceResumable(ienum);
				}
			}
			yield return null;
		}
	}

	private bool TargetIsInRange(float range)
	{
		return (target.localPosition - root.position).sqrMagnitude < range * range;
	}

	private void SpinWheel(float spinSpeed)
	{
		wheelRotationAngle += spinSpeed * ((float)Math.PI * 12f) * Time.deltaTime;
		particleTimer += Time.deltaTime;
		if (particleTimer > groundParticleFrequency && (bool)GlobalEmitters.Inst && base.IsGrounded)
		{
			GlobalEmitters.Inst.EmitEx(GlobalEmitters.Inst.blockBreak, wheelJoint.position - new Vector3(0f, 3f, 0f), Vector3.up, new Vector3(0f - actualVelocity, 0f, 0f));
			particleTimer = 0f;
			if (TargetIsInRange(cameraShakeRange))
			{
				UpdateMgr.Inst.StartSequence(null, DoCameraShake(0.02f), SequenceType.RealTime);
			}
		}
		if (wheelRotationAngle > 360f)
		{
			wheelRotationAngle = 0f;
		}
		else if (wheelRotationAngle < 0f)
		{
			wheelRotationAngle = 360f;
		}
	}

	private IEnumerator DoCameraShake(float duration)
	{
		CordyCamera.cameraShake = true;
		yield return WaitTimer.Wait(duration);
		CordyCamera.cameraShake = false;
		yield return null;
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
					currentMovement = Movement.Idle;
					actualVelocity = 0f;
				}
			}
			else if (target.position.x < root.position.x && actualVelocity > 0f - alertVelocity)
			{
				currentMovement = Movement.GoLeft;
				actualVelocity -= alertAcceleration;
			}
			else if (target.position.x > root.position.x && actualVelocity < alertVelocity)
			{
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
		while (!turnCondition)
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
					currentMovement = Movement.Idle;
					actualVelocity = 0f;
				}
			}
			else if (actualVelocity > 0f - velocity)
			{
				actualVelocity -= acceleration;
				if (currentMovement != Movement.GoLeft)
				{
					currentMovement = Movement.GoLeft;
				}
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
		while (!turnCondition)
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
					currentMovement = Movement.Idle;
					actualVelocity = 0f;
				}
			}
			else if (actualVelocity < velocity)
			{
				actualVelocity += acceleration;
				if (currentMovement != Movement.GoRight)
				{
					currentMovement = Movement.GoRight;
				}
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
		if (destroyByWeakpoint)
		{
			if ((bool)innerBall)
			{
				innerBall.gameObject.SetActive(false);
			}
			if ((bool)root)
			{
				SceneHelper.FastGetComponentInChildren<EyeTrackUVFX>(root).transform.parent.gameObject.SetActive(false);
			}
			Choice[] componentsInChildren = GetComponentsInChildren<Choice>();
			foreach (Choice c in componentsInChildren)
			{
				c.gameObject.SetActive(false);
			}
			if ((bool)root)
			{
				SceneHelper.FastGetComponentInChildren<Ball>(root).enabled = true;
			}
			base.gameObject.GetComponent<Rigidbody>().mass = 5f;
			if (!innerBall)
			{
				UnityEngine.Object.Destroy(base.gameObject);
			}
			if (GlobalEmitters.Inst != null)
			{
				GlobalEmitters.Inst.EmitAt(GlobalEmitters.Inst.kaboom, root.position);
			}
		}
		yield return null;
	}
}
