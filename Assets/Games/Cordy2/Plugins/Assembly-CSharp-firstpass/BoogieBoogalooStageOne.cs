using System;
using System.Collections;
using UnityEngine;

public class BoogieBoogalooStageOne : EnemyBody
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

	public Transform arenaBoundriesPrefab;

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

	public float idleDepthZ = 7.5f;

	private bool introPlayed;

	private bool turnAround;

	private bool hasHitSomething;

	private bool curArenaPosLeft;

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
	}

	private void WeakPointDamaged()
	{
		if (mWeakPoint.vulnerable && !(Cordy.Inst.CurrentController is CordyStunned))
		{
			mWeakPoint.vulnerable = false;
			spikes.gameObject.SetActive(false);
			currentHitPoint--;
			DamageFlash();
			if (currentHitPoint <= 0)
			{
				mBoogalooTrigger.OnLastHit();
			}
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

	private void stunCordySpecial()
	{
		SceneHelper.FastGetComponentInChildren<CordyStunned>(Cordy.Inst.gameObject).Stun("pushspecial", root);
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
			if (hasHitSomething && currentHitPoint > 0)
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
		yield return WaitTimer.Wait(animPlayer.CurrentAnimState.GetLength() * 0.5f);
		while (animPlayer.CurrentAnimState.GetNormalizedTime() < 0.99999f)
		{
			yield return null;
		}
		CordyCamera.Inst.PushAttribs(mBoogalooTrigger);
		CordyCamera.Inst.SetAttrib(SceneHelper.FastGetComponentInChildren<CameraTrigger>(this).attribs);
		animPlayer.BlendTo("boogalooLaugh");
		Jukebox.Inst.PlaySFX("C2_boogalooLaugh");
		yield return WaitTimer.Wait(animPlayer.CurrentAnimState.GetLength() * 0.5f);
		while (animPlayer.CurrentAnimState.GetNormalizedTime() < 0.99999f)
		{
			yield return null;
		}
		CordyCamera.Inst.PopAttribs(mBoogalooTrigger);
		animPlayer.BlendTo("boogalooBasicMonologue");
		Vector3 origPos = mBody.position;
		Quaternion origRot = mBody.rotation;
		Vector3 targetPos = new Vector3(origPos.x, origPos.y, idleDepthZ);
		float lerpTime = 0f;
		while (lerpTime < (float)Math.PI / 2f)
		{
			mBody.position = new Vector3(Mathf.Lerp(origPos.x, targetPos.x, Mathf.Sin(lerpTime)), Mathf.Lerp(origPos.y, targetPos.y, Mathf.Sin(lerpTime)), Mathf.Lerp(origPos.z, targetPos.z, Mathf.Sin(lerpTime)));
			lerpTime += Time.deltaTime * 1f;
			yield return null;
		}
		mBody.position = new Vector3(targetPos.x, targetPos.y, targetPos.z);
		mBody.rotation = origRot;
		CordyInput.Inst.enabled = true;
		yield return null;
		StartSequenceResumable(DoLogic());
		rootJoint.localRotation = Quaternion.identity;
		rootJoint.localPosition = new Vector3(0f, 0.4625405f, 0f);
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
		float origX = mBody.position.x;
		float origY = mBody.position.y;
		float targetX = origX + ((!curArenaPosLeft) ? (0f - RoundVar[fullHitPoint - currentHitPoint].sweepWidth) : RoundVar[fullHitPoint - currentHitPoint].sweepWidth);
		float targetY = origY - RoundVar[fullHitPoint - currentHitPoint].sweepDepth;
		float lerpTime = -(float)Math.PI / 2f;
		float roundSweepSpeed = RoundVar[fullHitPoint - currentHitPoint].sweepSpeed;
		hasHitSomething = false;
		mWeakPoint.vulnerable = true;
		mWeakPoint.nonreactiveWeakpoint = true;
		mWeakPoint.onWeakPointCollided += stunCordySpecial;
		float lerpTimeMulti = 1f;
		bool startedPreAttackAnim = false;
		while (lerpTime < 0f)
		{
			if (hitPointBeforeSweep != currentHitPoint)
			{
				yield break;
			}
			if (!startedPreAttackAnim && 1f + Mathf.Sin(lerpTime) > 0.055f)
			{
				startedPreAttackAnim = true;
				animPlayer.BlendTo("boogalooPreAttack");
				lerpTimeMulti = 2f;
			}
			mBody.position = new Vector3(mBody.position.x, mBody.position.y, Mathf.Lerp(mBody.position.z, 0f, 1f + Mathf.Sin(lerpTime)));
			lerpTime += Time.deltaTime * lerpTimeMulti;
			yield return null;
		}
		mBody.position = new Vector3(mBody.position.x, mBody.position.y, Mathf.Lerp(mBody.position.z, 0f, 1f));
		if (hitPointBeforeSweep != currentHitPoint)
		{
			yield break;
		}
		if (curArenaPosLeft)
		{
			animPlayer.BlendTo("boogalooSweepR");
		}
		else
		{
			animPlayer.BlendTo("boogalooSweepL");
		}
		mWeakPoint.nonreactiveWeakpoint = false;
		mWeakPoint.onWeakPointCollided -= stunCordySpecial;
		lerpTime = 4.712389f;
		while (lerpTime < (float)Math.PI * 2f)
		{
			if (hitPointBeforeSweep != currentHitPoint)
			{
				yield break;
			}
			mBody.position = new Vector3(Mathf.Lerp(origX, targetX, 1f + Mathf.Sin(lerpTime)), Mathf.Lerp(origY, targetY, Mathf.Sin((float)Math.PI / 2f + lerpTime)), mBody.position.z);
			lerpTime += Time.deltaTime * roundSweepSpeed;
			yield return null;
		}
		mBody.position = new Vector3(Mathf.Lerp(origX, targetX, 1f), Mathf.Lerp(origY, targetY, 1f), mBody.position.z);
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
			mBody.position = new Vector3(Mathf.Lerp(origX, targetX, Mathf.Sin(lerpTime)), Mathf.Lerp(origY, targetY, 1f + Mathf.Sin(-(float)Math.PI / 2f + lerpTime)), mBody.position.z);
			lerpTime += Time.deltaTime * roundSweepSpeed;
			yield return null;
		}
		mBody.position = new Vector3(Mathf.Lerp(origX, targetX, 1f), Mathf.Lerp(origY, targetY, 1f), mBody.position.z);
		if (hitPointBeforeSweep == currentHitPoint)
		{
			animPlayer.BlendTo("boogalooBasicMonologue");
			lerpTime = -(float)Math.PI / 2f;
			while (lerpTime < 0f)
			{
				mBody.position = new Vector3(mBody.position.x, mBody.position.y, Mathf.Lerp(mBody.position.z, idleDepthZ, 1f + Mathf.Sin(lerpTime)));
				lerpTime += Time.deltaTime * 0.75f;
				yield return null;
			}
			mBody.position = new Vector3(mBody.position.x, mBody.position.y, Mathf.Lerp(mBody.position.z, idleDepthZ, 1f));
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
		if (currentHitPoint > 0)
		{
			CordyCamera.Inst.PopAttribs(mBoogalooTrigger);
		}
		animPlayer.BlendTo("boogalooBasicMonologue");
		float origX = mBody.position.x;
		float origY = mBody.position.y;
		float origZ = mBody.position.z;
		float retreatDepth = ((currentHitPoint > 0) ? idleDepthZ : origZ);
		float lerpTime = 0f;
		while (lerpTime < (float)Math.PI / 2f)
		{
			mBody.position = new Vector3(Mathf.Lerp(origX, (!curArenaPosLeft) ? leftHoverPos.x : rightHoverPos.x, Mathf.Sin(lerpTime)), Mathf.Lerp(origY, (!curArenaPosLeft) ? leftHoverPos.y : rightHoverPos.y, Mathf.Sin(lerpTime)), Mathf.Lerp(origZ, retreatDepth, Mathf.Sin(lerpTime)));
			lerpTime += Time.deltaTime;
			yield return null;
		}
		mBody.position = new Vector3(Mathf.Lerp(origX, (!curArenaPosLeft) ? leftHoverPos.x : rightHoverPos.x, 1f), Mathf.Lerp(origY, (!curArenaPosLeft) ? leftHoverPos.y : rightHoverPos.y, 1f), Mathf.Lerp(origZ, retreatDepth, Mathf.Sin(lerpTime)));
		curArenaPosLeft = !curArenaPosLeft;
		animPlayer.BlendTo("boogalooStruggle");
		Jukebox.Inst.PlaySFX("C2_boogalooStruggle");
		yield return WaitTimer.Wait(animPlayer.CurrentAnimState.GetLength());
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
	}

	private IEnumerator DoSpawnBoogie()
	{
		float origX = mBody.position.x;
		float origY = mBody.position.y;
		float origZ = mBody.position.z;
		float targetX = leftHoverPos.x + (rightHoverPos.x - leftHoverPos.x) * 0.5f;
		float targetY = origY;
		float targetZ = summonDepthZ;
		float lerpTime = 0f;
		while (lerpTime < (float)Math.PI / 2f)
		{
			mBody.position = new Vector3(Mathf.Lerp(origX, targetX, Mathf.Sin(lerpTime)), origY, Mathf.Lerp(origZ, targetZ, Mathf.Sin(lerpTime)));
			lerpTime += Time.deltaTime * 1f;
			yield return null;
		}
		mBody.position = new Vector3(Mathf.Lerp(origX, targetX, 1f), Mathf.Lerp(origY, targetY, 1f), Mathf.Lerp(origZ, targetZ, 1f));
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
				yield return WaitTimer.Wait(0.5f);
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
			mBody.position = new Vector3(Mathf.Lerp(origX, targetX, 1f + Mathf.Sin(lerpTime)), targetY, Mathf.Lerp(origZ, targetZ, 1f + Mathf.Sin(lerpTime)));
			lerpTime += Time.deltaTime * 1f;
			yield return null;
		}
		mBody.position = new Vector3(Mathf.Lerp(origX, targetX, 1f), Mathf.Lerp(origY, targetY, 1f), Mathf.Lerp(origZ, targetZ, 1f));
		curArenaPosLeft = !curArenaPosLeft;
		mWeakPoint.vulnerable = false;
	}

	private IEnumerator DoOutro()
	{
		mBoogalooTrigger.Outro();
		SpewGears();
		CordyCamera.Inst.PopAttribs(mBoogalooTrigger);
		animPlayer.BlendTo("boogalooRetreat");
		yield return WaitTimer.Wait(animPlayer.CurrentAnimState.GetLength());
		CordyInput.Inst.enabled = true;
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
		float origX = mBody.position.x;
		float origY = mBody.position.y;
		float targetX = ((!curArenaPosLeft) ? leftHoverPos.x : rightHoverPos.x);
		float targetY = origY;
		float lerpTime = -(float)Math.PI / 2f;
		while (lerpTime < 0f)
		{
			mBody.position = new Vector3(Mathf.Lerp(origX, targetX, 1f + Mathf.Sin(lerpTime)), Mathf.Lerp(origY, targetY, 1f + Mathf.Sin(lerpTime)), mBody.position.z);
			lerpTime += Time.deltaTime * RoundVar[fullHitPoint - currentHitPoint].hoverSpeed;
			yield return null;
		}
		mBody.position = new Vector3(Mathf.Lerp(origX, targetX, 1f), Mathf.Lerp(origY, targetY, 1f), mBody.position.z);
		hoverIdleTimer = 0f;
		currentMovement = Movement.Idle;
		nextMovement = Movement.GoRight;
		yield return null;
	}

	private IEnumerator DoGoRight()
	{
		float origX = mBody.position.x;
		float origY = mBody.position.y;
		float targetX = ((!curArenaPosLeft) ? leftHoverPos.x : rightHoverPos.x);
		float targetY = origY;
		float lerpTime = -(float)Math.PI / 2f;
		while (lerpTime < 0f)
		{
			mBody.position = new Vector3(Mathf.Lerp(origX, targetX, 1f + Mathf.Sin(lerpTime)), Mathf.Lerp(origY, targetY, 1f + Mathf.Sin(lerpTime)), mBody.position.z);
			lerpTime += Time.deltaTime * RoundVar[fullHitPoint - currentHitPoint].hoverSpeed;
			yield return null;
		}
		mBody.position = new Vector3(Mathf.Lerp(origX, targetX, 1f), Mathf.Lerp(origY, targetY, 1f), mBody.position.z);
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
}
