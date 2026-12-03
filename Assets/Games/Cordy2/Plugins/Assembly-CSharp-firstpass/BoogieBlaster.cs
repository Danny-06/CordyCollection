using System.Collections;
using UnityEngine;

public class BoogieBlaster : EnemyBody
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
		Engaging = 1,
		MouthOpen = 2,
		Shooting = 3,
		MouthClose = 4,
		Calm = 5,
		ReturnToPost = 6
	}

	private enum Movement
	{
		Idle = 0,
		GoLeft = 1,
		GoRight = 2
	}

	public Transform target;

	private Transform root;

	public Transform rootJoint;

	public Transform bodyJoint;

	protected EnemyIntroFX mEnemyIntroFX;

	public bool enemyIntro;

	public Bullet bulletPrefab;

	public ParticleSystem chargingFXPrefab;

	private AnimationPlayer animPlayer;

	private PatrolType currentPatrolType;

	public PatrolType nextPatrolType;

	private Status currentStatus;

	private Status nextStatus;

	private Movement currentMovement;

	private Movement nextMovement;

	public float alertCheckFrequency = 0.25f;

	public float alertRange = 8f;

	public float timeToCalm = 3f;

	public float particleFrequency = 0.25f;

	public float patrolTime = 3f;

	public float idleTime = 3f;

	public float calmTime = 2f;

	public float acceleration = 0.2f;

	public float velocity = 3f;

	public float alertAcceleration = 0.3f;

	public float alertVelocity = 4f;

	public float returnToPostAcceleration = 0.4f;

	public float returnToPostVelocity = 5f;

	public float shootCooldown = 3f;

	public float firingDelay = 0.25f;

	public float[] bulletHorSpeed = new float[3] { 5f, 5f, 5f };

	public float[] bulletVerSpeed = new float[3] { 1f, 0f, -1f };

	public bool canTurn = true;

	private PatrolType engagingPatrolType;

	private Movement engagingNextMovement;

	private float engagingPatrolTimer;

	private bool facingRight;

	private bool targetIsInRange;

	private bool turnAround;

	private bool isTurning;

	private bool turnCondition;

	private float actualVelocity;

	private float idleTimer;

	private float patrolTimer;

	private float alertCheckTimer;

	private float particleTimer;

	public bool engagingSurpriseShowJump;

	public float engagingSequenceTime;

	private bool surpriseJump;

	private float engagingSequenceTimer;

	public Transform[] leftSideTransforms;

	public Transform[] rightSideTransforms;

	private void Start()
	{
		root = base.transform;
		animPlayer = SceneHelper.FastGetComponentInChildren<AnimationPlayer>(this);
		if (target == null)
		{
			target = Cordy.Inst.Root;
		}
		SceneHelper.FastGetComponentInChildren<WeakPoint>(mRoot).onWeakPointDestroyed += WeakPointDestroyed;
		EyeTrackUVFX[] componentsInChildren = GetComponentsInChildren<EyeTrackUVFX>();
		foreach (EyeTrackUVFX eyeTrackUVFX in componentsInChildren)
		{
			eyeTrackUVFX.maxDist = alertRange;
			eyeTrackUVFX.maxYLookDir = 0f;
		}
		additionalGravityWhileFalling = Vector3.zero;
		float y = base.transform.rotation.eulerAngles.y;
		bool flag = y > 90f && y <= 270f;
		ShowTransforms(!flag, flag);
		facingRight = flag;
		SetPatrolType();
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
		}
	}

	protected override void FixedUpdate()
	{
		base.FixedUpdate();
		if (snapToPlane)
		{
			Snap();
		}
		if (currentPatrolType == PatrolType.LeftRight || currentPatrolType == PatrolType.RightLeft || currentStatus == Status.ReturnToPost)
		{
			mBody.velocity = new Vector3(actualVelocity, mBody.velocity.y, 0f);
		}
		else if (currentPatrolType == PatrolType.StandGuard && currentStatus == Status.Engaging)
		{
			if (surpriseJump)
			{
				mBody.velocity = new Vector3(0f, 8f, 0f);
				surpriseJump = false;
			}
			if (engagingSequenceTimer > engagingSequenceTime)
			{
				engagingSequenceTimer = 0f;
				nextStatus = Status.MouthOpen;
			}
			engagingSequenceTimer += Time.deltaTime;
		}
		float num = Mathf.Abs(actualVelocity);
		float num2 = ((!(num > 1f)) ? particleFrequency : (particleFrequency * (1f / num)));
		if (particleTimer > num2 && (bool)GlobalEmitters.Inst)
		{
			GlobalEmitters.Inst.EmitEx(GlobalEmitters.Inst.land, bodyJoint.position + new Vector3(0f, -1.4f, 0f), Vector3.up, base.transform.right * num);
			particleTimer = 0f;
		}
		particleTimer += Time.deltaTime;
	}

	private IEnumerator DoPatrol()
	{
		while (true)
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
				if ((nextMovement == Movement.GoLeft && facingRight) || (nextMovement == Movement.GoRight && !facingRight))
				{
					StartSequenceResumable(DoTurn180(0.5f));
				}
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
				engagingNextMovement = nextMovement;
				engagingPatrolType = currentPatrolType;
				engagingPatrolTimer = patrolTimer;
				nextStatus = Status.Engaging;
			}
			else if (!targetIsInRange && currentStatus == Status.Shooting)
			{
				nextStatus = Status.MouthClose;
			}
			if (currentStatus != nextStatus)
			{
				if (nextStatus == Status.Engaging)
				{
					currentStatus = Status.Engaging;
					currentMovement = Movement.Idle;
					nextMovement = Movement.Idle;
					currentPatrolType = PatrolType.StandGuard;
					StartSequenceResumable(DoEngaging());
				}
				else if (nextStatus == Status.MouthOpen)
				{
					currentStatus = Status.MouthOpen;
					StartSequenceResumable(DoMouthOpen());
				}
				else if (nextStatus == Status.Shooting)
				{
					currentStatus = Status.Shooting;
					StartSequenceResumable(DoShoot());
				}
				else if (nextStatus == Status.MouthClose)
				{
					currentStatus = Status.MouthClose;
					StartSequenceResumable(DoMouthClose());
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
			if (!base.enabled)
			{
				break;
			}
			yield return null;
		}
	}

	private bool TargetIsInRange(float range)
	{
		return (target.localPosition - root.position).sqrMagnitude < range * range;
	}

	private bool facingTarget()
	{
		return (target.position.x > base.transform.position.x && facingRight) || (target.position.x < base.transform.position.x && !facingRight);
	}

	private void faceTravelDirection()
	{
		if (currentMovement == Movement.GoRight && !facingRight)
		{
			StartSequenceResumable(DoTurn180(0.5f));
		}
		else if (currentMovement == Movement.GoLeft && facingRight)
		{
			StartSequenceResumable(DoTurn180(0.5f));
		}
	}

	private IEnumerator DoEngaging()
	{
		if (!facingTarget())
		{
			StartSequenceResumable(DoTurn180(0.5f));
		}
		surpriseJump = engagingSurpriseShowJump;
		yield return null;
	}

	private IEnumerator DoMouthOpen()
	{
		yield return WaitTimer.Wait(1f);
		nextStatus = Status.Shooting;
		yield return null;
	}

	private IEnumerator DoMouthClose()
	{
		yield return WaitTimer.Wait(1f);
		nextStatus = Status.Calm;
		yield return null;
	}

	private IEnumerator DoShoot()
	{
		float shootTimer = shootCooldown - 1f;
		float chargingTimeBeforeShoot = 1f;
		float quickTurnTime = 0.5f;
		bool charging = false;
		ParticleSystem chargingFX = SceneHelper.Duplicate(chargingFXPrefab);
		Transform chargingFXRoot = chargingFX.transform;
		chargingFXRoot.parent = root;
		while (currentStatus == Status.Shooting)
		{
			if (enemyIntro && TargetIsInRange(10f))
			{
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
					CordyInput.Inst.enabled = false;
					CoroutineHandle introProc = UpdateMgr.Inst.StartSequence(null, mEnemyIntroFX.DoIntro(), SequenceType.RealTime, true);
					ShowTransforms(true, true);
					Transform tEyebrowL = null;
					while (true)
					{
						tEyebrowL = root.Find("rotor/spinner/r_chr_boogieBlaster2/root/wholeBody/upperJaw/eyebrowL");
						if ((bool)tEyebrowL)
						{
							break;
						}
						yield return null;
					}
					Transform tEyeL = root.Find("rotor/spinner/r_chr_boogieBlaster2/root/wholeBody/upperJaw/eyeL");
					tEyebrowL.gameObject.SetActive(true);
					tEyeL.gameObject.SetActive(true);
					for (float f = 0f; f < 0.75f; f += Time.deltaTime)
					{
						CordyInput.Inst.enabled = false;
						yield return null;
					}
					tEyebrowL.gameObject.SetActive(true);
					tEyeL.gameObject.SetActive(true);
					animPlayer.BlendTo("blasterIntro");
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
					Cordy.Inst.Body.isKinematic = false;
					CordyInput.Inst.enabled = true;
				}
				enemyIntro = false;
			}
			if (!facingTarget() && shootTimer > quickTurnTime && shootTimer < shootCooldown - chargingTimeBeforeShoot - quickTurnTime)
			{
				StartSequenceResumable(DoTurn180(quickTurnTime));
			}
			if (charging)
			{
				chargingFXRoot.position = root.position - root.right + new Vector3(0f, 0.5f, 0f);
				animPlayer.BlendTo("blasterCharging");
			}
			else if (shootTimer > shootCooldown - chargingTimeBeforeShoot)
			{
				chargingFXRoot.position = root.position - root.right + new Vector3(0f, 0.5f, 0f);
				chargingFX.Play();
				charging = true;
			}
			if (shootTimer > shootCooldown && (bool)bulletPrefab)
			{
				Vector3 offset = new Vector3(-0.3f * root.right.x, 1.35f, 0f);
				int bulletFired = 0;
				float firingTimer = firingDelay;
				while (bulletFired < 3)
				{
					if (firingTimer >= firingDelay)
					{
						if (bulletFired == 0)
						{
							animPlayer.BlendTo("blasterShooting_open");
						}
						else
						{
							animPlayer.SetTo("blasterShooting_fire");
						}
						Bullet bullet = SceneHelper.Duplicate(bulletPrefab);
						if ((bool)Jukebox.Inst)
						{
							Jukebox.Inst.PlaySFX("SFX_Shoot", 0.875f);
						}
						bullet.IgnoreCollisionWith(base.gameObject);
						Transform t = bullet.root;
						t.position = base.Root.position + offset;
						if (facingRight)
						{
							t.rotation = Quaternion.AngleAxis(180f, Vector3.up);
						}
						bullet.velocity = new Vector3((!facingRight) ? (0f - bulletHorSpeed[bulletFired]) : bulletHorSpeed[bulletFired], bulletVerSpeed[bulletFired], 0f);
						bulletFired++;
						firingTimer = 0f;
					}
					firingTimer += Time.deltaTime;
					yield return null;
				}
				shootTimer = 0f;
				charging = false;
				yield return WaitTimer.Wait(0.25f);
				animPlayer.BlendTo("blasterShooting_close");
			}
			shootTimer += Time.deltaTime;
			yield return null;
		}
		Object.Destroy(chargingFX);
		nextStatus = Status.MouthClose;
		yield return null;
	}

	private IEnumerator DoTurn180(float inSeconds)
	{
		if (isTurning || !canTurn)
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
		nextStatus = Status.Patrol;
		yield return null;
	}

	private IEnumerator DoGoLeft()
	{
		faceTravelDirection();
		currentMovement = Movement.GoLeft;
		animPlayer.BlendTo("blasterLeaningForward");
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
		faceTravelDirection();
		currentMovement = Movement.GoRight;
		animPlayer.BlendTo("blasterLeaningForward");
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
		animPlayer.BlendTo("blasterShaking");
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
