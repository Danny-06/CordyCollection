using System;
using System.Collections;
using UnityEngine;

public class BoogieBoogalooStageTwo : EnemyBody
{
	protected class MaterialInfo
	{
		public Material blinkingMat;

		public Material regularMat;

		public Material curMat;

		public Color originalColor;
	}

	private enum Movement
	{
		Idle = 0,
		GoLeft = 1,
		GoRight = 2
	}

	[Serializable]
	public class RoundVariables
	{
		public int spawnBoogieCount;

		public int maxBoogieCount = 2;

		public int minRandTrip = 2;

		public int maxRandTrip = 3;

		public float hoverSpeed = 2f;

		public float hoverIdleTime = 1f;

		public float sweepSpeed = 2f;

		public float sweepWidth = 5f;

		public float sweepDepth = 5f;
	}

	public Transform target;

	private Transform root;

	private CordyStunned cordyStunned;

	public Transform rootJoint;

	public Transform bodyJoint;

	public Transform spikes;

	public Transform leftHoverMarker;

	public Transform rightHoverMarker;

	public Transform shield;

	public Transform spawner;

	public Transform spawnPoint1;

	public Transform spawnPoint2;

	public Transform spawnFXPrefab;

	public Transform BreakableRingTop;

	public Transform BreakableRingMid;

	public Transform BreakableRingLow;

	public Transform Ship;

	public Color damageFlashColor = Color.red;

	public int damageFlashCount = 3;

	public float damageFlashSpeed = 10f;

	private MaterialInfo mMatInfo;

	private Vector3 leftHoverPos;

	private Vector3 rightHoverPos;

	private AnimationPlayer animPlayer;

	private Spawner mSpawner;

	private BoogalooTrigger mBoogalooTrigger;

	public int fullHitPoint = 3;

	private int currentHitPoint;

	private Movement currentMovement;

	private Movement nextMovement;

	private WeakPoint mWeakPoint;

	public RoundVariables[] RoundVar;

	public float cordyStunnedWaitTime;

	public float timeBetweenSweeps = 3f;

	public float acceleration = 0.2f;

	public float velocity = 4f;

	public float summonDepthZ = 5f;

	public float multiSummonIntervalDelay = 0.5f;

	public float idleDepthZ = 7.5f;

	private bool introPlayed;

	private bool turnAround;

	private bool hasHitSomething;

	private bool curArenaPosLeft;

	private bool inBreakableRange;

	private float hoverIdleTimer;

	private void Start()
	{
		root = base.transform;
		currentHitPoint = fullHitPoint;
		introPlayed = false;
		Material sharedMaterial = SceneHelper.FastGetComponentInChildren<MeshRenderer>(shield).sharedMaterial;
		mMatInfo = new MaterialInfo();
		if (sharedMaterial != null && sharedMaterial.HasProperty("_Color"))
		{
			mMatInfo.regularMat = sharedMaterial;
			mMatInfo.curMat = sharedMaterial;
			mMatInfo.blinkingMat = new Material(sharedMaterial);
			mMatInfo.originalColor = sharedMaterial.color;
		}
		if (leftHoverMarker != null)
		{
			leftHoverPos = leftHoverMarker.position;
		}
		if (rightHoverMarker != null)
		{
			rightHoverPos = rightHoverMarker.position;
		}
		animPlayer = SceneHelper.FastGetComponentInChildren<AnimationPlayer>(this);
		mSpawner = SceneHelper.FastGetComponentInChildren<Spawner>(this);
		mBoogalooTrigger = SceneHelper.FastGetComponentInChildren<BoogalooTrigger>(this);
		if (target == null)
		{
			target = Cordy.Inst.Root;
		}
		cordyStunned = Cordy.Inst.GetController<CordyStunned>();
		if ((bool)cordyStunned)
		{
			cordyStunned.onStunned += onStunnedCordy;
		}
		mWeakPoint = SceneHelper.FastGetComponentInChildren<WeakPoint>(this);
		if (mWeakPoint != null)
		{
			mWeakPoint.onWeakPointDamage += WeakPointDamaged;
			mWeakPoint.vulnerable = false;
		}
		base.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeAll;
		animPlayer.BlendTo("boogalooBasicMonologue");
	}

	private void WeakPointDamaged()
	{
		if (mWeakPoint.vulnerable && !(Cordy.Inst.CurrentController is CordyStunned))
		{
			inBreakableRange = false;
			mWeakPoint.vulnerable = false;
			spikes.gameObject.SetActive(false);
			currentHitPoint--;
			DamageFlash();
		}
	}

	private void WeakPointDestroyed()
	{
		base.enabled = false;
		UpdateMgr.Inst.StartSequence(null, DoKillSequence(destroyByWeakpoint), SequenceType.Normal, true);
	}

	private void onStunnedCordy(Dispatcher sender)
	{
		hasHitSomething = true;
	}

	private IEnumerator DoLogic()
	{
		animPlayer.BlendTo("boogalooBasicMonologue");
		yield return WaitTimer.Wait(animPlayer.CurrentAnimState.GetLength());
		mBoogalooTrigger.OnRound1();
		int sequenceStartHitPoint = 0;
		while (currentHitPoint > 0)
		{
			sequenceStartHitPoint = currentHitPoint;
			if (RoundVar[fullHitPoint - currentHitPoint].spawnBoogieCount > 0 && RoundVar[fullHitPoint - currentHitPoint].maxBoogieCount > mSpawner.GetSpawnObjectCount())
			{
				CoroutineHandle spawnProc = StartSequenceResumable(DoSpawnBoogie());
				while (!spawnProc.IsDone)
				{
					yield return null;
				}
			}
			CoroutineHandle hoverProc = StartSequenceResumable(DoHover(UnityEngine.Random.Range(RoundVar[fullHitPoint - currentHitPoint].minRandTrip, RoundVar[fullHitPoint - currentHitPoint].maxRandTrip + 1)));
			while (!hoverProc.IsDone)
			{
				yield return null;
			}
			while (mSpawner.GetSpawnObjectCount() > 0)
			{
				hoverProc = StartSequenceResumable(DoHover(UnityEngine.Random.Range(RoundVar[fullHitPoint - currentHitPoint].minRandTrip, RoundVar[fullHitPoint - currentHitPoint].maxRandTrip + 1)));
				while (!hoverProc.IsDone)
				{
					yield return null;
				}
			}
			CoroutineHandle sweepProc = StartSequenceResumable(DoSweep());
			while (!sweepProc.IsDone)
			{
				yield return null;
			}
			if (hasHitSomething)
			{
				CoroutineHandle laughProc = StartSequenceResumable(DoLaugh());
				while (!laughProc.IsDone)
				{
					yield return null;
				}
			}
			if (sequenceStartHitPoint != currentHitPoint)
			{
				CoroutineHandle damageProc = StartSequenceResumable(DoDamaged());
				while (!damageProc.IsDone)
				{
					yield return null;
				}
			}
			yield return null;
		}
		CoroutineHandle retreatProc = StartSequenceResumable(DoOutro());
		while (!retreatProc.IsDone)
		{
			yield return null;
		}
		yield return null;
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

	public void Intro(Dispatcher d)
	{
		if (!introPlayed)
		{
			StartSequenceResumable(DoIntro());
			introPlayed = true;
		}
	}

	private IEnumerator DoIntro()
	{
		mBoogalooTrigger.Intro();
		CordyInput.Inst.enabled = false;
		animPlayer.BlendTo("boogalooIntro");
		Jukebox.Inst.PlaySFX("C2_boogalooIntro");
		yield return null;
		Ship.gameObject.SetActive(true);
		SceneHelper.FastGetComponentInChildren<MeshRenderer>(shield).enabled = true;
		yield return WaitTimer.Wait(animPlayer.CurrentAnimState.GetLength());
		while (animPlayer.CurrentAnimState.GetNormalizedTime() < 0.99999f)
		{
			yield return null;
		}
		CordyCamera.Inst.PushAttribs(mBoogalooTrigger);
		CordyCamera.Inst.SetAttrib(SceneHelper.FastGetComponentInChildren<CameraTrigger>(this).attribs);
		animPlayer.BlendTo("boogalooLaugh");
		Jukebox.Inst.PlaySFX("C2_boogalooLaugh");
		yield return WaitTimer.Wait(animPlayer.CurrentAnimState.GetLength());
		while (animPlayer.CurrentAnimState.GetNormalizedTime() < 0.99999f)
		{
			yield return null;
		}
		StartSequenceResumable(DoSummonBreakableRings());
		rootJoint.localRotation = Quaternion.identity;
		rootJoint.localPosition = new Vector3(0f, 0.4625405f, 0f);
	}

	private IEnumerator DoSummonBreakableRings()
	{
		animPlayer.BlendTo("boogalooSummonOuterShell");
		Jukebox.Inst.PlaySFX("C2_boogalooSpawn");
		float[] tempPos = new float[7] { -2f, -2.5f, -3f, -3.5f, -3f, -2.5f, -2f };
		if (spawnFXPrefab != null)
		{
			for (int i = 3; i >= -3; i--)
			{
				SceneHelper.Duplicate(spawnFXPrefab, BreakableRingLow.position + new Vector3(i, 0f, tempPos[i + 3]), BreakableRingLow.rotation);
				yield return WaitTimer.Wait(0.1f);
			}
		}
		BreakableRingLow.gameObject.SetActive(true);
		yield return WaitTimer.Wait(0.5f);
		animPlayer.SetTo("boogalooSummonOuterShell");
		Jukebox.Inst.PlaySFX("C2_boogalooSpawn");
		if (spawnFXPrefab != null)
		{
			for (int j = -3; j <= 3; j++)
			{
				SceneHelper.Duplicate(spawnFXPrefab, BreakableRingMid.position + new Vector3(j, 0f, tempPos[j + 3] + 0.15f), BreakableRingMid.rotation);
				yield return WaitTimer.Wait(0.1f);
			}
		}
		BreakableRingMid.gameObject.SetActive(true);
		yield return WaitTimer.Wait(0.5f);
		animPlayer.SetTo("boogalooSummonOuterShell");
		Jukebox.Inst.PlaySFX("C2_boogalooSpawn");
		if (spawnFXPrefab != null)
		{
			for (int i2 = 3; i2 >= -3; i2--)
			{
				SceneHelper.Duplicate(spawnFXPrefab, BreakableRingTop.position + new Vector3(i2, 0f, tempPos[i2 + 3] + 0.5f), BreakableRingTop.rotation);
				yield return WaitTimer.Wait(0.1f);
			}
		}
		BreakableRingTop.gameObject.SetActive(true);
		yield return WaitTimer.Wait(0.5f);
		animPlayer.BlendTo("boogalooBasicMonologue");
		CordyCamera.Inst.PopAttribs(mBoogalooTrigger);
		Vector3 origPos = base.transform.position;
		Vector3 targetPos = base.transform.position + new Vector3(0f, 0f, idleDepthZ);
		float lerpTime = 0f;
		while (lerpTime < (float)Math.PI / 2f)
		{
			base.transform.position = new Vector3(Mathf.Lerp(origPos.x, targetPos.x, Mathf.Sin(lerpTime)), Mathf.Lerp(origPos.y, targetPos.y, Mathf.Sin(lerpTime)), Mathf.Lerp(origPos.z, targetPos.z, Mathf.Sin(lerpTime)));
			lerpTime += Time.deltaTime * 1f;
			yield return null;
		}
		base.transform.position = new Vector3(Mathf.Lerp(origPos.x, targetPos.x, 1f), Mathf.Lerp(origPos.y, targetPos.y, 1f), Mathf.Lerp(origPos.z, targetPos.z, 1f));
		CordyInput.Inst.enabled = true;
		yield return null;
		StartSequenceResumable(DoLogic());
	}

	private IEnumerator DoHover(int numTrips = 3)
	{
		int tripsToGo = numTrips;
		if (curArenaPosLeft)
		{
			nextMovement = Movement.GoRight;
		}
		else
		{
			nextMovement = Movement.GoLeft;
		}
		turnAround = true;
		while (tripsToGo > 0)
		{
			if (turnAround)
			{
				if (nextMovement == Movement.GoLeft)
				{
					currentMovement = Movement.GoLeft;
					StartSequenceResumable(DoGoLeft());
				}
				else if (nextMovement == Movement.GoRight)
				{
					currentMovement = Movement.GoRight;
					StartSequenceResumable(DoGoRight());
				}
				turnAround = false;
			}
			if (currentMovement == Movement.Idle && hoverIdleTimer > RoundVar[fullHitPoint - currentHitPoint].hoverIdleTime)
			{
				turnAround = true;
				curArenaPosLeft = !curArenaPosLeft;
				hoverIdleTimer = 0f;
				tripsToGo--;
			}
			hoverIdleTimer += Time.deltaTime;
			yield return null;
		}
	}

	private IEnumerator DoSweep()
	{
		int hitPointBeforeSweep = currentHitPoint;
		float origX = base.transform.position.x;
		float origY = base.transform.position.y;
		float targetX = origX + ((!curArenaPosLeft) ? (0f - RoundVar[fullHitPoint - currentHitPoint].sweepWidth) : RoundVar[fullHitPoint - currentHitPoint].sweepWidth);
		float targetY = origY - RoundVar[fullHitPoint - currentHitPoint].sweepDepth;
		float lerpTime = -(float)Math.PI / 2f;
		float roundSweepSpeed = RoundVar[fullHitPoint - currentHitPoint].sweepSpeed;
		if (SmashBot.Inst != null)
		{
			SmashBot.Inst.onSmashAction += OnBreakerCollided;
		}
		mWeakPoint.vulnerable = true;
		while (lerpTime < 0f)
		{
			base.transform.position = new Vector3(origX, origY, Mathf.Lerp(base.transform.position.z, 0f, 1f + Mathf.Sin(lerpTime)));
			lerpTime += Time.deltaTime * 0.5f;
			yield return null;
		}
		base.transform.position = new Vector3(origX, origY, Mathf.Lerp(base.transform.position.z, 0f, 1f));
		if (curArenaPosLeft)
		{
			animPlayer.BlendTo("boogalooSweepR");
		}
		else
		{
			animPlayer.BlendTo("boogalooSweepL");
		}
		lerpTime = 4.712389f;
		while (lerpTime < (float)Math.PI * 2f)
		{
			if (hitPointBeforeSweep != currentHitPoint)
			{
				yield break;
			}
			base.transform.position = new Vector3(Mathf.Lerp(origX, targetX, 1f + Mathf.Sin(lerpTime)), Mathf.Lerp(origY, targetY, Mathf.Sin((float)Math.PI / 2f + lerpTime)), base.transform.position.z);
			lerpTime += Time.deltaTime * roundSweepSpeed;
			yield return null;
		}
		base.transform.position = new Vector3(Mathf.Lerp(origX, targetX, 1f), Mathf.Lerp(origY, targetY, 1f), base.transform.position.z);
		if (hitPointBeforeSweep != currentHitPoint)
		{
			yield break;
		}
		origX = targetX;
		origY = targetY;
		targetX = ((!curArenaPosLeft) ? leftHoverPos.x : rightHoverPos.x);
		targetY = ((!curArenaPosLeft) ? leftHoverPos.y : rightHoverPos.y);
		while (lerpTime < 7.853982f)
		{
			if (hitPointBeforeSweep != currentHitPoint)
			{
				yield break;
			}
			base.transform.position = new Vector3(Mathf.Lerp(origX, targetX, Mathf.Sin(lerpTime)), Mathf.Lerp(origY, targetY, 1f + Mathf.Sin(-(float)Math.PI / 2f + lerpTime)), base.transform.position.z);
			lerpTime += Time.deltaTime * roundSweepSpeed;
			yield return null;
		}
		base.transform.position = new Vector3(Mathf.Lerp(origX, targetX, 1f), Mathf.Lerp(origY, targetY, 1f), base.transform.position.z);
		if (hitPointBeforeSweep == currentHitPoint)
		{
			animPlayer.BlendTo("boogalooBasicMonologue");
			lerpTime = -(float)Math.PI / 2f;
			while (lerpTime < 0f)
			{
				base.transform.position = new Vector3(base.transform.position.x, base.transform.position.y, Mathf.Lerp(base.transform.position.z, idleDepthZ, 1f + Mathf.Sin(lerpTime)));
				lerpTime += Time.deltaTime * 0.5f;
				yield return null;
			}
			base.transform.position = new Vector3(base.transform.position.x, base.transform.position.y, Mathf.Lerp(base.transform.position.z, idleDepthZ, 1f));
			curArenaPosLeft = !curArenaPosLeft;
			mWeakPoint.vulnerable = false;
		}
	}

	private IEnumerator DoLaugh()
	{
		animPlayer.BlendTo("boogalooLaugh");
		Jukebox.Inst.PlaySFX("C2_boogalooLaugh");
		yield return WaitTimer.Wait(animPlayer.CurrentAnimState.GetLength());
		hasHitSomething = false;
		spikes.gameObject.SetActive(true);
		animPlayer.BlendTo("boogalooBasicMonologue");
	}

	private IEnumerator DoDamaged()
	{
		if (currentHitPoint <= 0)
		{
			CordyInput.Inst.enabled = false;
		}
		mBoogalooTrigger.OnHit();
		CordyCamera.Inst.PushAttribs(mBoogalooTrigger);
		CordyCamera.Inst.SetAttrib(SceneHelper.FastGetComponentInChildren<CameraTrigger>(this).attribs);
		animPlayer.BlendTo("boogalooHitReaction");
		yield return WaitTimer.Wait(animPlayer.CurrentAnimState.GetLength());
		animPlayer.BlendTo("boogalooBasicMonologue");
		float origX = base.transform.position.x;
		float origY = base.transform.position.y;
		float lerpTime = 0f;
		while (lerpTime < (float)Math.PI / 2f)
		{
			base.transform.position = new Vector3(Mathf.Lerp(origX, (!curArenaPosLeft) ? leftHoverPos.x : rightHoverPos.x, Mathf.Sin(lerpTime)), Mathf.Lerp(origY, (!curArenaPosLeft) ? leftHoverPos.y : rightHoverPos.y, Mathf.Sin(lerpTime)), base.transform.position.z);
			lerpTime += Time.deltaTime;
			yield return null;
		}
		base.transform.position = new Vector3(Mathf.Lerp(origX, (!curArenaPosLeft) ? leftHoverPos.x : rightHoverPos.x, 1f), Mathf.Lerp(origY, (!curArenaPosLeft) ? leftHoverPos.y : rightHoverPos.y, 1f), base.transform.position.z);
		curArenaPosLeft = !curArenaPosLeft;
		animPlayer.BlendTo("boogalooStruggle");
		Jukebox.Inst.PlaySFX("C2_boogalooStruggle");
		yield return WaitTimer.Wait(animPlayer.CurrentAnimState.GetLength());
		SceneHelper.FastGetComponentInChildren<SphereCollider>(Ship).enabled = true;
		if (currentHitPoint == 2)
		{
			animPlayer.BlendTo("boogalooBasicMonologue");
			spikes.gameObject.SetActive(true);
			mBoogalooTrigger.OnRound2();
		}
		else if (currentHitPoint == 1)
		{
			animPlayer.BlendTo("boogalooBasicMonologue");
			spikes.gameObject.SetActive(true);
			mBoogalooTrigger.OnRound3();
		}
		CordyCamera.Inst.PopAttribs(mBoogalooTrigger);
	}

	private IEnumerator DoSpawnBoogie()
	{
		float origX = base.transform.position.x;
		float origY = base.transform.position.y;
		float origZ = base.transform.position.z;
		float targetX = leftHoverPos.x + (rightHoverPos.x - leftHoverPos.x) * 0.5f;
		float targetY = origY;
		float targetZ = summonDepthZ;
		float lerpTime = 0f;
		while (lerpTime < (float)Math.PI / 2f)
		{
			base.transform.position = new Vector3(Mathf.Lerp(origX, targetX, Mathf.Sin(lerpTime)), origY, Mathf.Lerp(origZ, targetZ, Mathf.Sin(lerpTime)));
			lerpTime += Time.deltaTime * 1f;
			yield return null;
		}
		base.transform.position = new Vector3(Mathf.Lerp(origX, targetX, 1f), Mathf.Lerp(origY, targetY, 1f), Mathf.Lerp(origZ, targetZ, 1f));
		int spawnPositionRand = UnityEngine.Random.Range(0, 2);
		int currentBoogieCount = mSpawner.GetSpawnObjectCount();
		int boogieSpawnCount = ((RoundVar[fullHitPoint - currentHitPoint].maxBoogieCount - currentBoogieCount < RoundVar[fullHitPoint - currentHitPoint].spawnBoogieCount) ? (RoundVar[fullHitPoint - currentHitPoint].maxBoogieCount - currentBoogieCount) : RoundVar[fullHitPoint - currentHitPoint].spawnBoogieCount);
		while (boogieSpawnCount > 0)
		{
			mBoogalooTrigger.Spawn();
			animPlayer.BlendTo("boogalooSummonOuterShell");
			Jukebox.Inst.PlaySFX("C2_boogalooSpawn");
			yield return WaitTimer.Wait(animPlayer.CurrentAnimState.GetLength() - 0.75f);
			if (spawnPositionRand == 0)
			{
				spawner.position = new Vector3(spawnPoint1.position.x, spawnPoint1.position.y, 0f);
				spawnPositionRand = 1;
			}
			else
			{
				spawner.position = new Vector3(spawnPoint2.position.x, spawnPoint2.position.y, 0f);
				spawnPositionRand = 0;
			}
			yield return null;
			if (spawnFXPrefab != null)
			{
				SceneHelper.Duplicate(spawnFXPrefab, spawner.position, spawner.rotation);
			}
			mSpawner.Spawn(mBoogalooTrigger);
			boogieSpawnCount--;
			animPlayer.BlendTo("boogalooBasicMonologue");
			if (boogieSpawnCount > 0)
			{
				yield return WaitTimer.Wait(multiSummonIntervalDelay);
			}
		}
		origX = targetX;
		origY = targetY;
		origZ = targetZ;
		targetX = ((!curArenaPosLeft) ? leftHoverPos.x : rightHoverPos.x);
		targetY = ((!curArenaPosLeft) ? leftHoverPos.y : rightHoverPos.y);
		targetZ = idleDepthZ;
		lerpTime = -(float)Math.PI / 2f;
		while (lerpTime < 0f)
		{
			base.transform.position = new Vector3(Mathf.Lerp(origX, targetX, 1f + Mathf.Sin(lerpTime)), targetY, Mathf.Lerp(origZ, targetZ, 1f + Mathf.Sin(lerpTime)));
			lerpTime += Time.deltaTime * 1f;
			yield return null;
		}
		base.transform.position = new Vector3(Mathf.Lerp(origX, targetX, 1f), Mathf.Lerp(origY, targetY, 1f), Mathf.Lerp(origZ, targetZ, 1f));
		curArenaPosLeft = !curArenaPosLeft;
		mWeakPoint.vulnerable = false;
	}

	private IEnumerator DoOutro()
	{
		mBoogalooTrigger.Outro();
		SpewGears();
		CordyInput.Inst.enabled = true;
		animPlayer.BlendTo("boogalooRetreat");
		yield return WaitTimer.Wait(animPlayer.CurrentAnimState.GetLength());
		UnityEngine.Object.Destroy(base.gameObject);
	}

	private IEnumerator DoCameraShake(float duration)
	{
		CordyCamera.cameraShake = true;
		yield return WaitTimer.Wait(duration);
		CordyCamera.cameraShake = false;
		yield return null;
	}

	private IEnumerator DoGoLeft()
	{
		float origX = base.transform.position.x;
		float origY = base.transform.position.y;
		float targetX = ((!curArenaPosLeft) ? leftHoverPos.x : rightHoverPos.x);
		float targetY = origY;
		float lerpTime = -(float)Math.PI / 2f;
		while (lerpTime < 0f)
		{
			base.transform.position = new Vector3(Mathf.Lerp(origX, targetX, 1f + Mathf.Sin(lerpTime)), Mathf.Lerp(origY, targetY, 1f + Mathf.Sin(lerpTime)), base.transform.position.z);
			lerpTime += Time.deltaTime * RoundVar[fullHitPoint - currentHitPoint].hoverSpeed;
			yield return null;
		}
		base.transform.position = new Vector3(Mathf.Lerp(origX, targetX, 1f), Mathf.Lerp(origY, targetY, 1f), base.transform.position.z);
		hoverIdleTimer = 0f;
		currentMovement = Movement.Idle;
		nextMovement = Movement.GoRight;
		yield return null;
	}

	private IEnumerator DoGoRight()
	{
		float origX = base.transform.position.x;
		float origY = base.transform.position.y;
		float targetX = ((!curArenaPosLeft) ? leftHoverPos.x : rightHoverPos.x);
		float targetY = origY;
		float lerpTime = -(float)Math.PI / 2f;
		while (lerpTime < 0f)
		{
			base.transform.position = new Vector3(Mathf.Lerp(origX, targetX, 1f + Mathf.Sin(lerpTime)), Mathf.Lerp(origY, targetY, 1f + Mathf.Sin(lerpTime)), base.transform.position.z);
			lerpTime += Time.deltaTime * RoundVar[fullHitPoint - currentHitPoint].hoverSpeed;
			yield return null;
		}
		base.transform.position = new Vector3(Mathf.Lerp(origX, targetX, 1f), Mathf.Lerp(origY, targetY, 1f), base.transform.position.z);
		hoverIdleTimer = 0f;
		currentMovement = Movement.Idle;
		nextMovement = Movement.GoLeft;
		yield return null;
	}

	protected override IEnumerator DoKillSequence(bool destroyByWeakpoint)
	{
		animPlayer.BlendTo("boogalooFinalHit");
		Jukebox.Inst.PlaySFX("C2_boogalooFinalHit");
		CordyCamera.cameraShake = false;
		yield return WaitTimer.Wait(0.25f);
		if (destroyByWeakpoint)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			if (GlobalEmitters.Inst != null)
			{
				GlobalEmitters.Inst.EmitAt(GlobalEmitters.Inst.kaboom, root.position);
			}
		}
		yield return null;
	}

	public void DamageFlash()
	{
		StartSequenceResumable(_DamageFlash());
	}

	private IEnumerator _DamageFlash()
	{
		float ratio = 0f;
		for (int i = 0; i < damageFlashCount; i++)
		{
			while (ratio < 1f)
			{
				SetMaterialColor(ratio);
				ratio += damageFlashSpeed * Time.deltaTime;
				yield return null;
			}
			ratio = 1f;
			while (ratio > 0f)
			{
				SetMaterialColor(ratio);
				ratio -= damageFlashSpeed * Time.deltaTime;
				yield return null;
			}
			ratio = 0f;
		}
		SetMaterialColor(ratio);
		yield return null;
	}

	private void SetMaterialColor(float ratio)
	{
		Material material;
		if ((double)ratio > 0.0001)
		{
			material = mMatInfo.blinkingMat;
			if (material != null)
			{
				material.color = MathUtil.Lerp(mMatInfo.originalColor, damageFlashColor, ratio);
			}
		}
		else
		{
			material = mMatInfo.regularMat;
		}
		if (mMatInfo.curMat != material)
		{
			mMatInfo.curMat = material;
			SceneHelper.FastGetComponentInChildren<MeshRenderer>(shield).sharedMaterial = material;
		}
	}

	private void OnTriggerEnter(Collider c)
	{
		if (!(c.name != "Sensor") && !(Cordy.Inst.CurrentController is CordyStunned))
		{
			inBreakableRange = true;
		}
	}

	private void OnTriggerExit(Collider c)
	{
		if (!(c.tag != "Sensor"))
		{
			inBreakableRange = false;
		}
	}

	private void OnBreakerCollided()
	{
		if (!inBreakableRange || !mWeakPoint.vulnerable || Cordy.Inst.CurrentController is CordyStunned)
		{
			return;
		}
		if (currentHitPoint == 3)
		{
			Breakable2[] componentsInChildren = BreakableRingTop.gameObject.GetComponentsInChildren<Breakable2>();
			foreach (Breakable2 breakable in componentsInChildren)
			{
				breakable.Dislodge(mBoogalooTrigger);
			}
		}
		else if (currentHitPoint == 2)
		{
			Breakable2[] componentsInChildren2 = BreakableRingMid.gameObject.GetComponentsInChildren<Breakable2>();
			foreach (Breakable2 breakable2 in componentsInChildren2)
			{
				breakable2.Dislodge(mBoogalooTrigger);
			}
		}
		else if (currentHitPoint == 1)
		{
			Breakable2[] componentsInChildren3 = BreakableRingLow.gameObject.GetComponentsInChildren<Breakable2>();
			foreach (Breakable2 breakable3 in componentsInChildren3)
			{
				breakable3.Dislodge(mBoogalooTrigger);
			}
		}
		WeakPointDamaged();
		Cordy.Inst.GetController<CordyJump>().Jump(false, true);
		SceneHelper.FastGetComponentInChildren<SphereCollider>(Ship).enabled = false;
	}
}
