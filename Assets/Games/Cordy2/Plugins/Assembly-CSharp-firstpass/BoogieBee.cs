using System.Collections;
using UnityEngine;

public class BoogieBee : EnemyBody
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

	private Transform root;

	private AnimationPlayer animPlayer;

	public Transform target;

	protected EnemyIntroFX mEnemyIntroFX;

	public bool enemyIntro;

	private PatrolType currentPatrolType;

	public PatrolType nextPatrolType;

	private Status nextStatus;

	private Movement currentMovement;

	private Movement nextMovement;

	private bool turnAround;

	private bool turnCondition;

	private bool isTurning;

	private bool facingRight = true;

	private bool startPatrolTimer;

	private bool inIntro;

	private bool killSequenceInitiated;

	public float patrolTime = 3f;

	public float idleTime = 3f;

	public float acceleration = 0.2f;

	public float velocity = 3f;

	private float actualVelocity;

	private float patrolTimer;

	private float idleTimer;

	public Transform[] leftSideTransforms;

	public Transform[] rightSideTransforms;

	private void Start()
	{
		root = base.transform;
		animPlayer = SceneHelper.FastGetComponentInChildren<AnimationPlayer>(this);
		animPlayer.BlendTo("wiggle");
		WeakPoint weakPoint = SceneHelper.FastGetComponentInChildren<WeakPoint>(mRoot);
		weakPoint.onWeakPointDestroyed += WeakPointDestroyed;
		float y = base.transform.rotation.eulerAngles.y;
		bool flag = y > 90f && y <= 270f;
		ShowTransforms(!flag, flag);
		facingRight = flag;
		SetPatrolType();
		if (nextPatrolType == PatrolType.LeftRight && facingRight)
		{
			StartSequenceResumable(DoTurn180(0.25f));
		}
		turnAround = true;
		StartSequenceResumable(DoPatrol());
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
		if (!inIntro)
		{
			if (currentPatrolType == PatrolType.LeftRight || currentPatrolType == PatrolType.RightLeft)
			{
				root.position += new Vector3(actualVelocity * Time.deltaTime, 0f, 0f);
			}
			else if (currentPatrolType == PatrolType.UpDown || currentPatrolType == PatrolType.DownUp)
			{
				root.position += new Vector3(0f, actualVelocity * Time.deltaTime, 0f);
			}
		}
	}

	private IEnumerator DoPatrol()
	{
		CoroutineHandle movementProc = null;
		while (true)
		{
			if (currentPatrolType == PatrolType.LeftRight || currentPatrolType == PatrolType.RightLeft)
			{
				if (turnAround)
				{
					if (nextMovement == Movement.GoLeft)
					{
						currentMovement = Movement.GoLeft;
						movementProc = StartSequenceResumable(DoGoLeft());
						turnAround = false;
					}
					else if (nextMovement == Movement.GoRight)
					{
						currentMovement = Movement.GoRight;
						movementProc = StartSequenceResumable(DoGoRight());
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
						movementProc = StartSequenceResumable(DoGoUp());
						turnAround = false;
					}
					else if (nextMovement == Movement.GoDown)
					{
						currentMovement = Movement.GoDown;
						movementProc = StartSequenceResumable(DoGoDown());
						turnAround = false;
					}
				}
			}
			if (nextStatus == Status.Patrol && currentMovement == Movement.Idle && idleTimer > idleTime)
			{
				if ((nextMovement == Movement.GoLeft && facingRight) || (nextMovement == Movement.GoRight && !facingRight))
				{
					StartSequenceResumable(DoTurn180(0.25f));
				}
				SetPatrolType();
				turnAround = true;
				idleTimer = 0f;
				patrolTimer = 0f;
			}
			idleTimer += Time.deltaTime;
			if (patrolTimer > patrolTime)
			{
				turnCondition = true;
				patrolTimer = 0f;
			}
			if (startPatrolTimer)
			{
				patrolTimer += Time.deltaTime;
			}
			if (enemyIntro && TargetIsInRange(5f))
			{
				inIntro = true;
				Collider[] colliders = GetComponentsInChildren<Collider>();
				Collider[] array = colliders;
				foreach (Collider col in array)
				{
					col.enabled = false;
				}
				movementProc.Pause(true);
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
					ShowTransforms(true, true);
					root.Find("rotor/spinner/r_chr_boogieBee2/root/body/eyebrowL").gameObject.SetActive(true);
					root.Find("rotor/spinner/r_chr_boogieBee2/root/body/eyeL").gameObject.SetActive(true);
					for (float f = 0f; f < 0.75f; f += Time.deltaTime)
					{
						CordyInput.Inst.enabled = false;
						yield return null;
					}
					root.Find("rotor/spinner/r_chr_boogieBee2/root/body/eyebrowL").gameObject.SetActive(true);
					root.Find("rotor/spinner/r_chr_boogieBee2/root/body/eyeL").gameObject.SetActive(true);
					animPlayer.BlendTo("beeIntro");
					while (!introProc.IsDone)
					{
						CordyInput.Inst.enabled = false;
						yield return null;
					}
					float origYRot = base.transform.rotation.eulerAngles.y;
					bool isLeft = origYRot > 90f && origYRot <= 270f;
					ShowTransforms(!isLeft, isLeft);
					Collider[] array2 = colliders;
					foreach (Collider col2 in array2)
					{
						col2.enabled = true;
					}
					movementProc.Pause(false);
					CordyInput.Inst.enabled = true;
					Cordy.Inst.Body.isKinematic = false;
				}
				inIntro = false;
				enemyIntro = false;
			}
			if (!base.enabled)
			{
				break;
			}
			yield return null;
		}
	}

	private IEnumerator DoTurn180(float inSeconds)
	{
		if (isTurning)
		{
			yield break;
		}
		isTurning = true;
		float origYRot = base.transform.rotation.eulerAngles.y;
		float currentYRot = origYRot;
		float turnSpeed = 180f / inSeconds;
		facingRight = !facingRight;
		ShowTransforms(true, true);
		while (true)
		{
			currentYRot += turnSpeed * Time.deltaTime;
			if (currentYRot > origYRot + 180f)
			{
				break;
			}
			base.transform.localRotation = Quaternion.AngleAxis(currentYRot, Vector3.up);
			yield return null;
		}
		currentYRot = origYRot + 180f;
		base.transform.localRotation = Quaternion.AngleAxis(currentYRot, Vector3.up);
		isTurning = false;
		bool isLeft = origYRot > 90f && origYRot <= 270f;
		ShowTransforms(isLeft, !isLeft);
	}

	private void ShowTransforms(bool left, bool right)
	{
		Transform[] array = leftSideTransforms;
		foreach (Transform transform in array)
		{
			if (transform.gameObject.activeInHierarchy != left)
			{
				transform.gameObject.SetActive(left);
			}
		}
		Transform[] array2 = rightSideTransforms;
		foreach (Transform transform2 in array2)
		{
			if (transform2.gameObject.activeInHierarchy != right)
			{
				transform2.gameObject.SetActive(right);
			}
		}
	}

	private bool TargetIsInRange(float range)
	{
		if (!target)
		{
			return false;
		}
		return (target.localPosition - root.position).sqrMagnitude < range * range;
	}

	private IEnumerator DoGoLeft()
	{
		patrolTimer = 0f;
		startPatrolTimer = true;
		while (!turnCondition)
		{
			if (actualVelocity > 0f - velocity)
			{
				actualVelocity -= acceleration * (Time.deltaTime * 60f);
			}
			yield return null;
		}
		startPatrolTimer = false;
		actualVelocity = 0f;
		idleTimer = 0f;
		turnCondition = false;
		currentMovement = Movement.Idle;
		nextMovement = Movement.GoRight;
		yield return null;
	}

	private IEnumerator DoGoRight()
	{
		patrolTimer = 0f;
		startPatrolTimer = true;
		while (!turnCondition)
		{
			if (actualVelocity < velocity)
			{
				actualVelocity += acceleration * (Time.deltaTime * 60f);
			}
			yield return null;
		}
		startPatrolTimer = false;
		actualVelocity = 0f;
		idleTimer = 0f;
		turnCondition = false;
		currentMovement = Movement.Idle;
		nextMovement = Movement.GoLeft;
		yield return null;
	}

	private IEnumerator DoGoDown()
	{
		patrolTimer = 0f;
		startPatrolTimer = true;
		while (!turnCondition)
		{
			if (actualVelocity > 0f - velocity)
			{
				actualVelocity -= acceleration * (Time.deltaTime * 60f);
			}
			yield return null;
		}
		startPatrolTimer = false;
		actualVelocity = 0f;
		idleTimer = 0f;
		turnCondition = false;
		currentMovement = Movement.Idle;
		nextMovement = Movement.GoUp;
		yield return null;
	}

	private IEnumerator DoGoUp()
	{
		patrolTimer = 0f;
		startPatrolTimer = true;
		while (!turnCondition)
		{
			if (actualVelocity < velocity)
			{
				actualVelocity += acceleration * (Time.deltaTime * 60f);
			}
			yield return null;
		}
		startPatrolTimer = false;
		actualVelocity = 0f;
		idleTimer = 0f;
		turnCondition = false;
		currentMovement = Movement.Idle;
		nextMovement = Movement.GoDown;
		yield return null;
	}

	protected override IEnumerator DoKillSequence(bool destroyByWeakpoint)
	{
		if (killSequenceInitiated)
		{
			yield break;
		}
		killSequenceInitiated = true;
		animPlayer.BlendTo("shaking");
		if ((bool)Cordy.Inst && (bool)Achievement.Inst)
		{
			if (Cordy.Inst.CurrentController is CordySwing)
			{
				Achievement.Inst.Unlock("SwingStomp");
			}
			Achievement.Inst.HandleCheckCombo(base.name);
		}
		yield return WaitTimer.Wait(0.25f);
		if (destroyByWeakpoint && (bool)this)
		{
			Object.Destroy(base.gameObject);
			if (GlobalEmitters.Inst != null)
			{
				GlobalEmitters.Inst.EmitAt(GlobalEmitters.Inst.kaboom, root.position);
			}
		}
		yield return null;
	}

	public override void ApplyConstraint()
	{
		base.ApplyConstraint();
		mBody.constraints |= RigidbodyConstraints.FreezePosition;
	}
}
