using System.Collections;
using UnityEngine;

public class MovementPatrol : EnemyBody
{
	public enum PatrolType
	{
		StandGuard = 0,
		LeftRight = 1,
		RightLeft = 2,
		UpDown = 3,
		DownUp = 4
	}

	private enum Status
	{
		Patrol = 0,
		Alert = 1,
		Engaging = 2,
		Calm = 3
	}

	private enum Movement
	{
		Idle = 0,
		GoLeft = 1,
		GoRight = 2,
		GoUp = 3,
		GoDown = 4
	}

	private PatrolType currentPatrolType;

	public PatrolType nextPatrolType;

	private Movement currentMovement;

	private Movement nextMovement;

	private bool turnAround;

	private bool turnCondition;

	public float patrolTime = 3f;

	public float idleTime = 3f;

	public float acceleration = 0.2f;

	public float velocity = 3f;

	private float actualVelocity;

	private void Start()
	{
		SceneHelper.FastGetComponentInChildren<WeakPoint>(mRoot).onWeakPointDestroyed += WeakPointDestroyed;
		SetPatrolType();
		turnAround = true;
		UpdateMgr.Inst.StartSequence(base.gameObject, DoPatrol());
	}

	private void WeakPointDestroyed()
	{
		base.enabled = false;
		if (destroyByWeakpoint)
		{
			Object.Destroy(base.gameObject);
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
			else if (currentPatrolType == PatrolType.UpDown)
			{
				nextMovement = Movement.GoUp;
			}
			else if (currentPatrolType == PatrolType.DownUp)
			{
				nextMovement = Movement.GoDown;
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
		if (currentPatrolType == PatrolType.LeftRight || currentPatrolType == PatrolType.RightLeft)
		{
			mBody.velocity = new Vector3(actualVelocity, mBody.velocity.y, 0f);
		}
		if (currentPatrolType == PatrolType.UpDown || currentPatrolType == PatrolType.DownUp)
		{
			mBody.velocity = new Vector3(0f, actualVelocity, 0f);
		}
	}

	private IEnumerator DoPatrol()
	{
		float patrolTimer = 0f;
		while (true)
		{
			if (currentPatrolType == PatrolType.LeftRight || currentPatrolType == PatrolType.RightLeft)
			{
				if (turnAround)
				{
					if (nextMovement == Movement.GoLeft)
					{
						currentMovement = Movement.GoLeft;
						UpdateMgr.Inst.StartSequence(base.gameObject, DoGoLeft(), SequenceType.RealTime);
						turnAround = false;
					}
					else if (nextMovement == Movement.GoRight)
					{
						currentMovement = Movement.GoRight;
						UpdateMgr.Inst.StartSequence(base.gameObject, DoGoRight(), SequenceType.RealTime);
						turnAround = false;
					}
				}
			}
			else if (currentPatrolType == PatrolType.UpDown || currentPatrolType == PatrolType.DownUp)
			{
				additionalGravityWhileFalling = Vector3.zero;
				if (turnAround)
				{
					if (nextMovement == Movement.GoUp)
					{
						currentMovement = Movement.GoUp;
						UpdateMgr.Inst.StartSequence(base.gameObject, DoGoUp(), SequenceType.RealTime);
						turnAround = false;
					}
					else if (nextMovement == Movement.GoDown)
					{
						currentMovement = Movement.GoDown;
						UpdateMgr.Inst.StartSequence(base.gameObject, DoGoDown(), SequenceType.RealTime);
						turnAround = false;
					}
				}
			}
			if (currentMovement == Movement.Idle)
			{
				actualVelocity = 0f;
				yield return WaitTimer.Wait(idleTime);
				SetPatrolType();
				turnAround = true;
			}
			if (patrolTimer > patrolTime)
			{
				turnCondition = true;
				patrolTimer = 0f;
			}
			patrolTimer += Time.deltaTime;
			if (!base.enabled)
			{
				break;
			}
			yield return null;
		}
	}

	private IEnumerator DoGoLeft()
	{
		while (!turnCondition)
		{
			if (actualVelocity > 0f - velocity)
			{
				actualVelocity -= acceleration;
			}
			yield return null;
		}
		turnCondition = false;
		currentMovement = Movement.Idle;
		nextMovement = Movement.GoRight;
		yield return null;
	}

	private IEnumerator DoGoRight()
	{
		while (!turnCondition)
		{
			if (actualVelocity < velocity)
			{
				actualVelocity += acceleration;
			}
			yield return null;
		}
		turnCondition = false;
		currentMovement = Movement.Idle;
		nextMovement = Movement.GoLeft;
		yield return null;
	}

	private IEnumerator DoGoDown()
	{
		while (!turnCondition)
		{
			if (actualVelocity > 0f - velocity)
			{
				actualVelocity -= acceleration;
			}
			yield return null;
		}
		turnCondition = false;
		currentMovement = Movement.Idle;
		nextMovement = Movement.GoUp;
		yield return null;
	}

	private IEnumerator DoGoUp()
	{
		while (!turnCondition)
		{
			if (actualVelocity < velocity)
			{
				actualVelocity += acceleration;
			}
			yield return null;
		}
		turnCondition = false;
		currentMovement = Movement.Idle;
		nextMovement = Movement.GoDown;
		yield return null;
	}
}
