using System;
using System.Collections;
using UnityEngine;

public class BoogieBoogalooStageThree : EnemyBody
{
	protected class MeshInfo
	{
		public MeshRenderer mesh;

		public Material[] sharedMaterials;

		public MaterialInfo[] matInfos;
	}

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

	public Transform body;

	public Transform ship;

	public Transform chest;

	public Transform spawner;

	public Transform spawnPoint1;

	public Transform spawnPoint2;

	public Transform spawnFXPrefab;

	public Transform spawnPrefab2;

	public Transform explosionFXPrefab;

	public Transform arenaBoundriesPrefab;

	public Transform battleObjects;

	public Color damageFlashColor = Color.red;

	public int damageFlashCount = 3;

	public float damageFlashSpeed = 10f;

	protected MeshInfo[] meshInfos;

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

	public float spawnExtraWaveDelay;

	public float transitionMulti = 1f;

	public float summonDepthZ = 5f;

	public float idleDepthZ = 8f;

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
		MeshRenderer[] componentsInChildren = GetComponentsInChildren<MeshRenderer>();
		meshInfos = new MeshInfo[componentsInChildren.Length];
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			MeshRenderer meshRenderer = componentsInChildren[i];
			MeshInfo meshInfo = new MeshInfo();
			meshInfos[i] = meshInfo;
			meshInfo.mesh = meshRenderer;
			Material[] array = (meshInfo.sharedMaterials = meshRenderer.sharedMaterials);
			meshInfo.matInfos = new MaterialInfo[array.Length];
			for (int j = 0; j < array.Length; j++)
			{
				sharedMaterial = array[j];
				MaterialInfo materialInfo = new MaterialInfo();
				meshInfo.matInfos[j] = materialInfo;
				if (sharedMaterial != null && sharedMaterial.HasProperty("_Color"))
				{
					materialInfo.regularMat = sharedMaterial;
					materialInfo.curMat = sharedMaterial;
					Material blinkingMat = new Material(sharedMaterial);
					materialInfo.blinkingMat = blinkingMat;
					materialInfo.originalColor = sharedMaterial.color;
				}
			}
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

	private void OnTriggerEnter(Collider c)
	{
		if (currentHitPoint == 2 && c.name.StartsWith("EnemyBullet"))
		{
			spikes.gameObject.SetActive(false);
			currentHitPoint--;
			DamageFlash();
			ShieldExplosion();
		}
		else if (currentHitPoint == 1 && c.name.StartsWith("Sensor") && mWeakPoint.vulnerable && !(Cordy.Inst.CurrentController is CordyStunned) && Cordy.Inst.Body.position.y > base.transform.position.y + 3.3f)
		{
			mWeakPoint.vulnerable = false;
			StartSequenceResumable(_DoTriggerEnterHelper());
			Time.timeScale = 0.25f;
		}
	}

	private IEnumerator _DoTriggerEnterHelper()
	{
		spawner.gameObject.SetActive(false);
		CleanUpBullets();
		chest.GetComponent<Collider>().enabled = false;
		spikes.gameObject.SetActive(false);
		yield return null;
		SceneHelper.FastGetComponentInChildren<CordyStunned>(Cordy.Inst.gameObject).Stun("pushmedium", root);
		currentHitPoint--;
		yield return null;
		DamageFlash();
		mBoogalooTrigger.OnLastHit();
	}

	private void WeakPointDamaged()
	{
		if (currentHitPoint > 2 && mWeakPoint.vulnerable && !(Cordy.Inst.CurrentController is CordyStunned))
		{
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
		if (currentHitPoint > 1)
		{
			hasHitSomething = true;
		}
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
			if (currentHitPoint > 0)
			{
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
			}
			if (sequenceStartHitPoint != currentHitPoint)
			{
				if (currentHitPoint > 0)
				{
					CoroutineHandle damageProc = StartSequenceResumable(DoDamaged());
					while (!damageProc.IsDone)
					{
						yield return null;
					}
				}
				else
				{
					CoroutineHandle lastHitProc = StartSequenceResumable(DoLastHit());
					while (!lastHitProc.IsDone)
					{
						yield return null;
					}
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
		animPlayer.BlendTo("boogalooIntro_battle2");
		Jukebox.Inst.PlaySFX("C2_boogalooIntro");
		yield return null;
		MeshRenderer[] componentsInChildren = root.GetComponentsInChildren<MeshRenderer>(true);
		foreach (MeshRenderer mr in componentsInChildren)
		{
			mr.enabled = true;
		}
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
		CordyCamera.Inst.PopAttribs(mBoogalooTrigger);
		animPlayer.BlendTo("boogalooBasicMonologue");
		Vector3 origPos = mBody.position;
		Vector3 targetPos = mBody.position + new Vector3(0f, 0f, idleDepthZ);
		float lerpTime = 0f;
		while (lerpTime < (float)Math.PI / 2f)
		{
			mBody.position = new Vector3(Mathf.Lerp(origPos.x, targetPos.x, Mathf.Sin(lerpTime)), Mathf.Lerp(origPos.y, targetPos.y, Mathf.Sin(lerpTime)), Mathf.Lerp(origPos.z, targetPos.z, Mathf.Sin(lerpTime)));
			lerpTime += Time.deltaTime * 1f;
			yield return null;
		}
		mBody.position = new Vector3(Mathf.Lerp(origPos.x, targetPos.x, 1f), Mathf.Lerp(origPos.y, targetPos.y, 1f), Mathf.Lerp(origPos.z, targetPos.z, 1f));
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
		if (currentHitPoint != 2)
		{
			mWeakPoint.vulnerable = true;
		}
		while (lerpTime < 0f)
		{
			if (hitPointBeforeSweep != currentHitPoint)
			{
				yield break;
			}
			mBody.position = new Vector3(mBody.position.x, mBody.position.y, Mathf.Lerp(mBody.position.z, 0f, 1f + Mathf.Sin(lerpTime)));
			lerpTime += Time.deltaTime * 0.5f;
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
				lerpTime += Time.deltaTime * 0.5f;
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
		mBoogalooTrigger.OnHit();
		CordyCamera.Inst.PushAttribs(mBoogalooTrigger);
		CordyCamera.Inst.SetAttrib(SceneHelper.FastGetComponentInChildren<CameraTrigger>(this).attribs);
		if (currentHitPoint == 1)
		{
			Cordy.Inst.GetController<CordyFreezed>().Freeze(null);
		}
		Jukebox.Inst.PlaySFX("C2_boogalooFinalHit");
		animPlayer.BlendTo("boogalooHitReaction");
		yield return WaitTimer.Wait(animPlayer.CurrentAnimState.GetLength());
		if (currentHitPoint > 0)
		{
			CordyCamera.Inst.PopAttribs(mBoogalooTrigger);
		}
		yield return null;
		if (currentHitPoint == 1)
		{
			Cordy.Inst.GetController<CordyFreezed>().Unfreeze(null);
		}
		animPlayer.BlendTo("boogalooBasicMonologue");
		float origX = mBody.position.x;
		float origY = mBody.position.y;
		float origZ = mBody.position.z;
		float lerpTime = 0f;
		while (lerpTime < (float)Math.PI / 2f)
		{
			mBody.position = new Vector3(Mathf.Lerp(origX, (!curArenaPosLeft) ? leftHoverPos.x : rightHoverPos.x, Mathf.Sin(lerpTime)), Mathf.Lerp(origY, (!curArenaPosLeft) ? leftHoverPos.y : rightHoverPos.y, Mathf.Sin(lerpTime)), Mathf.Lerp(origZ, idleDepthZ, Mathf.Sin(lerpTime)));
			lerpTime += Time.deltaTime;
			yield return null;
		}
		mBody.position = new Vector3(Mathf.Lerp(origX, (!curArenaPosLeft) ? leftHoverPos.x : rightHoverPos.x, 1f), Mathf.Lerp(origY, (!curArenaPosLeft) ? leftHoverPos.y : rightHoverPos.y, 1f), Mathf.Lerp(origZ, idleDepthZ, 1f));
		curArenaPosLeft = !curArenaPosLeft;
		animPlayer.BlendTo("boogalooStruggle");
		Jukebox.Inst.PlaySFX("C2_boogalooStruggle");
		if (currentHitPoint == 2)
		{
			CordyCamera.Inst.PushAttribs(mBoogalooTrigger);
			CordyCamera.Inst.SetAttrib(SceneHelper.FastGetComponentInChildren<CameraTrigger>(this).attribs);
			CordyInput.Inst.enabled = false;
			Cordy.Inst.GetController<CordyFreezed>().Freeze(null);
			Time.timeScale = 0.5f;
			Color shieldMainColor = shield.GetComponent<Renderer>().material.GetColor("_Color");
			Color shieldRimColor = shield.GetComponent<Renderer>().material.GetColor("_RimColor");
			lerpTime = 0f;
			while (lerpTime < 1.66f)
			{
				shield.GetComponent<Renderer>().material.SetColor("_Color", Color.Lerp(shieldMainColor, new Color(1f, 0f, 0f, 1f), lerpTime / 1.66f));
				shield.GetComponent<Renderer>().material.SetColor("_RimColor", Color.Lerp(shieldRimColor, new Color(1f, 0f, 0f, 0.8f), lerpTime / 1.66f));
				lerpTime += Time.deltaTime;
				yield return null;
			}
			shield.GetComponent<Renderer>().material.SetColor("_Color", Color.Lerp(shieldMainColor, new Color(1f, 0f, 0f, 1f), 1f));
			shield.GetComponent<Renderer>().material.SetColor("_RimColor", Color.Lerp(shieldRimColor, new Color(1f, 0f, 0f, 0.8f), 1f));
			CordyCamera.Inst.PopAttribs(mBoogalooTrigger);
			Time.timeScale = 1f;
			Cordy.Inst.GetController<CordyFreezed>().Unfreeze(null);
			CordyInput.Inst.enabled = true;
		}
		else
		{
			yield return WaitTimer.Wait(animPlayer.CurrentAnimState.GetLength());
		}
		if (currentHitPoint == 2)
		{
			animPlayer.BlendTo("boogalooBasicMonologue");
			spikes.gameObject.SetActive(true);
			mBoogalooTrigger.OnRound2();
			rightHoverPos -= new Vector3(2f, 0f, 0f);
			leftHoverPos += new Vector3(2f, 0f, 0f);
			StunTrigger newStunTrigger = shield.gameObject.AddComponent<StunTrigger>();
			newStunTrigger.stunName = "lethal";
			TagTrigger newTagTrigger = shield.gameObject.AddComponent<TagTrigger>();
			newTagTrigger.tagFilter = "Player";
			newTagTrigger.onTriggered += newStunTrigger.StunCordy;
		}
		else
		{
			if (currentHitPoint != 1)
			{
				yield break;
			}
			animPlayer.BlendTo("boogalooBasicMonologue");
			spikes.gameObject.SetActive(true);
			mBoogalooTrigger.OnRound3();
			rightHoverPos -= new Vector3(0f, 30f, 0f);
			leftHoverPos += new Vector3(0f, 30f, 0f);
			idleDepthZ = 0f;
			summonDepthZ = 0f;
			mSpawner.prefab = spawnPrefab2.gameObject;
			mSpawner.maxObjects = 9999;
			origX = mBody.position.x;
			origY = mBody.position.y;
			origZ = mBody.position.z;
			lerpTime = 0f;
			transitionMulti = 0.75f;
			float targetY = origY + 37f;
			while (lerpTime < (float)Math.PI / 2f)
			{
				mBody.position = new Vector3(origX, Mathf.Lerp(origY, targetY, Mathf.Sin(lerpTime)), Mathf.Lerp(origZ, summonDepthZ, Mathf.Sin(lerpTime)));
				if (lerpTime > 0.5f)
				{
					transitionMulti = 10f;
				}
				lerpTime += Time.deltaTime * transitionMulti;
				yield return null;
			}
			mBody.position = new Vector3(origX, Mathf.Lerp(origY, targetY, 1f), Mathf.Lerp(origZ, summonDepthZ, 1f));
			chest.GetComponent<Collider>().enabled = true;
			((SphereCollider)base.GetComponent<Collider>()).radius = 0.7f;
			((SphereCollider)base.GetComponent<Collider>()).center = new Vector3(0f, 4f, 0f);
			spawnExtraWaveDelay = 1f;
			transitionMulti = 10f;
			mWeakPoint.vulnerable = true;
			yield return null;
		}
	}

	private IEnumerator DoLastHit()
	{
		CoroutineHandle freezeProc = StartSequenceResumable(_FreezeCordy());
		CordyCamera.Inst.PushAttribs(mBoogalooTrigger);
		CordyCamera.Inst.SetAttrib(SceneHelper.FastGetComponentInChildren<CameraTrigger>(this).attribs);
		CleanUpBullets();
		Jukebox.Inst.PlaySFX("C2_boogalooFinalHit");
		animPlayer.BlendTo("boogalooFinalHit");
		yield return WaitTimer.Wait(animPlayer.CurrentAnimState.GetLength());
		Time.timeScale = 1f;
		CleanUpBullets();
		Jukebox.Inst.PlaySFX("C2_boogalooFinalHit");
		animPlayer.BlendTo("boogalooDefeat");
		yield return WaitTimer.Wait(animPlayer.CurrentAnimState.GetLength());
		Jukebox.Inst.PlaySFX("C2_boogalooFinalHit");
		if (!freezeProc.IsDone)
		{
			UpdateMgr.Inst.StopSequence(freezeProc);
		}
		Cordy.Inst.EnableFreezePosition(false);
		CordyInput.Inst.enabled = true;
		yield return null;
		CordyCamera.Inst.PopAttribs(mBoogalooTrigger);
		CleanUpBullets();
	}

	private IEnumerator DoSpawnBoogie()
	{
		int hitPointBeforeSpawn = currentHitPoint;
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
			lerpTime += Time.deltaTime * transitionMulti;
			yield return null;
		}
		mBody.position = new Vector3(Mathf.Lerp(origX, targetX, 1f), Mathf.Lerp(origY, targetY, 1f), Mathf.Lerp(origZ, targetZ, 1f));
		int spawnPositionRand = UnityEngine.Random.Range(0, 2);
		int currentBoogieCount = mSpawner.GetSpawnObjectCount();
		int boogieSpawnCount = ((RoundVar[fullHitPoint - currentHitPoint].maxBoogieCount - currentBoogieCount < RoundVar[fullHitPoint - currentHitPoint].spawnBoogieCount) ? (RoundVar[fullHitPoint - currentHitPoint].maxBoogieCount - currentBoogieCount) : RoundVar[fullHitPoint - currentHitPoint].spawnBoogieCount);
		while (boogieSpawnCount > 0)
		{
			if (hitPointBeforeSpawn != currentHitPoint)
			{
				yield break;
			}
			mBoogalooTrigger.Spawn();
			animPlayer.BlendTo("boogalooSummonOuterShell");
			Jukebox.Inst.PlaySFX("C2_boogalooSpawn");
			yield return WaitTimer.Wait(animPlayer.CurrentAnimState.GetLength() - 0.75f);
			if (hitPointBeforeSpawn != currentHitPoint)
			{
				yield break;
			}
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
			if (hitPointBeforeSpawn != currentHitPoint)
			{
				yield break;
			}
			animPlayer.BlendTo("boogalooBasicMonologue");
			if (boogieSpawnCount > 0)
			{
				yield return WaitTimer.Wait(0.5f + spawnExtraWaveDelay);
			}
			if (hitPointBeforeSpawn != currentHitPoint)
			{
				yield break;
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
		PlanarStream.DisableAutomaticDespawn(arenaBoundriesPrefab.transform);
		arenaBoundriesPrefab.gameObject.SetActive(false);
		animPlayer.BlendTo("boogalooFall");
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

	private IEnumerator _FreezeCordy()
	{
		while (!(Cordy.Inst.Body.transform.position.y < mBody.position.y - 10f))
		{
			yield return null;
		}
		Cordy.Inst.EnableFreezePosition(true);
	}

	public void ShieldExplosion()
	{
		if (explosionFXPrefab != null)
		{
			StartSequenceResumable(_DoShieldExplosion());
		}
		Jukebox.Inst.PlaySFX("C2_boogalooFinalHit");
	}

	private IEnumerator _DoShieldExplosion()
	{
		int numPlayFX = 5;
		float fxDelayInbetween = 0.1f;
		float randPosXRange = 2f;
		float randPosYRange = 2f;
		float randPosZRange = 2f;
		float timer = 0f;
		while (numPlayFX > 0)
		{
			if (timer >= fxDelayInbetween)
			{
				SceneHelper.Duplicate(explosionFXPrefab, new Vector3(UnityEngine.Random.Range(body.transform.position.x - randPosXRange, body.transform.position.x + randPosXRange), UnityEngine.Random.Range(body.transform.position.y - randPosYRange, body.transform.position.y + randPosYRange), UnityEngine.Random.Range(body.transform.position.z - randPosZRange, body.transform.position.z + randPosZRange)), body.transform.rotation);
				numPlayFX--;
				timer = 0f;
			}
			timer += Time.deltaTime;
			yield return null;
		}
		shield.gameObject.SetActive(false);
		Cordy.Inst.DetachRobots();
	}

	public void DamageFlash()
	{
		if (shield.gameObject.activeInHierarchy)
		{
			StartSequenceResumable(_DamageFlash(shield));
		}
		else
		{
			StartSequenceResumable(_DamageFlash());
		}
	}

	private void CleanUpBullets()
	{
		UnityEngine.Object[] array = UnityEngine.Object.FindObjectsOfType(typeof(Bullet));
		for (int i = 0; i < array.Length; i++)
		{
			Bullet bullet = (Bullet)array[i];
			if (bullet.gameObject.activeInHierarchy && bullet.enabled)
			{
				bullet.duration = 0f;
			}
		}
	}

	private IEnumerator _DamageFlash(Transform target)
	{
		float ratio = 0f;
		for (int i = 0; i < damageFlashCount; i++)
		{
			while (ratio < 1f)
			{
				SetMaterialColor(ratio, target);
				ratio += damageFlashSpeed * Time.deltaTime;
				yield return null;
			}
			ratio = 1f;
			while (ratio > 0f)
			{
				SetMaterialColor(ratio, target);
				ratio -= damageFlashSpeed * Time.deltaTime;
				yield return null;
			}
			ratio = 0f;
		}
		SetMaterialColor(ratio, target);
		yield return null;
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

	private void SetMaterialColor(float ratio, Transform target)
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
			if (target.gameObject.activeInHierarchy)
			{
				SceneHelper.FastGetComponentInChildren<MeshRenderer>(target).sharedMaterial = material;
			}
		}
	}

	private void SetMaterialColor(float ratio)
	{
		for (int i = 0; i < meshInfos.Length; i++)
		{
			MeshInfo meshInfo = meshInfos[i];
			bool flag = false;
			for (int j = 0; j < meshInfo.matInfos.Length; j++)
			{
				MaterialInfo materialInfo = meshInfo.matInfos[j];
				Material material;
				if (ratio > 0.0001f)
				{
					material = materialInfo.blinkingMat;
					if (material != null)
					{
						material.color = MathUtil.Lerp(materialInfo.originalColor, damageFlashColor, ratio);
					}
				}
				else
				{
					material = materialInfo.regularMat;
				}
				if (materialInfo.curMat != material)
				{
					materialInfo.curMat = material;
					meshInfo.sharedMaterials[j] = material;
					flag = true;
				}
			}
			if (flag)
			{
				meshInfo.mesh.sharedMaterials = meshInfo.sharedMaterials;
			}
		}
	}
}
