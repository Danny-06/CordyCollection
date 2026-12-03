using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CordyStunned : Dispatcher, ICordyController
{
	public enum RespawnType
	{
		No = 0,
		Yes = 1,
		IfHasBot = 2
	}

	[Serializable]
	public class StunLevelData
	{
		public string name = "light";

		public string animName = "electrifiedReaction1";

		public string soundId = "SFX_Hit";

		public float soundPitch = 2f;

		public int cost = 25;

		public float duration = 1.2f;

		public float cooldown = 3f;

		public Vector2 velocity = new Vector2(-5f, 10f);

		public RespawnType respawn;
	}

	public StunLevelData[] stunLevels;

	private StunLevelData curStunData;

	[NonSerialized]
	public IAnimationState stunnedState;

	private float stunDuration = 1.2f;

	private float stunCooldown = 3f;

	private Transform stunTriggerRoot;

	private Cordy mCordy;

	private CordyFX fx;

	private float mTick;

	private float mLastTimeStunned;

	private bool mLostGears;

	private List<CollectibleGear> lastSpewedGears;

	public MonoBehaviour AsBehaviour
	{
		get
		{
			return this;
		}
	}

	public event Callback onStunned;

	public void Stun(string name, Transform stunnerRoot)
	{
		if (DemoRecorder.playbackOrRecordingActive > 0)
		{
			return;
		}
		fx.CancelNearbyLandFX();
		StunLevelData[] array = stunLevels;
		foreach (StunLevelData stunLevelData in array)
		{
			if (!(stunLevelData.name == name))
			{
				continue;
			}
			float num = mLastTimeStunned + stunDuration;
			float num2 = Time.time + stunLevelData.duration;
			if (num2 > num || (!IsLethal() && IsLethal(stunLevelData)))
			{
				curStunData = stunLevelData;
				stunDuration = stunLevelData.duration;
				stunCooldown = stunLevelData.cooldown;
				object obj;
				if (stunLevelData.animName.Length != 0)
				{
					IAnimationState animationState = mCordy.Rig.Player.GetAnimation<IAnimationState>(stunLevelData.animName);
					obj = animationState;
				}
				else
				{
					obj = null;
				}
				stunnedState = (IAnimationState)obj;
				stunTriggerRoot = stunnerRoot;
				Bullet component = stunTriggerRoot.GetComponent<Bullet>();
				if ((bool)component && (bool)component.lastOwner)
				{
					stunTriggerRoot = component.lastOwner.transform;
				}
				if (stunnedState != null || stunDuration > 0.001f || Cordy.Inst.IsGrounded)
				{
					mCordy.RequestController<CordyStunned>();
				}
				else
				{
					ApplyCurrentStunVelocity(IsLethal());
				}
			}
			break;
		}
	}

	public void InitializeController(Cordy cordy)
	{
		mCordy = cordy;
		fx = cordy.GetComponent<CordyFX>();
		mLastTimeStunned = -1f;
		lastSpewedGears = new List<CollectibleGear>();
	}

	public bool CanEnterController(ICordyController previousController)
	{
		float num = Time.time - mLastTimeStunned;
		if (mLastTimeStunned >= 0f && num <= stunCooldown)
		{
			return false;
		}
		return true;
	}

	public bool CanLeaveController(ICordyController nextController)
	{
		if (mTick >= stunDuration)
		{
			return true;
		}
		return false;
	}

	private static int GetGearCount()
	{
		if (DemoRecorder.playbackOrRecordingActive > 0)
		{
			return 999999;
		}
		return GameStatus.Inst.gearCount;
	}

	public void EnterController(ICordyController previousController)
	{
		if (onStunned != null)
		{
			onStunned(this);
		}
		bool flag = IsLethal();
		mTick = 0f;
		ApplyCurrentStunVelocity(flag);
		if (curStunData.cost > 0)
		{
			CordyJump controller = mCordy.GetController<CordyJump>();
			controller.DoubleJumps = 0;
			controller.JumpAssists = 0;
			bool flag2 = mCordy.DetachRobots(false, true);
			int gearCount = GetGearCount();
			int num = MathUtil.Min(curStunData.cost, gearCount + 1 >> 1);
			if (flag2)
			{
				num = num + 1 >> 1;
			}
			if (num > 0)
			{
				GameStatus.Inst.EarnGear(-num);
				Purchase.Inst.EarnGears(-num, true, false, false, false);
				SpewGears(num, flag ? 2 : 0);
				mLostGears = true;
			}
			mCordy.Rig.SetFacialExpression(CordyRig.FacialExpression.Sad);
		}
		mLastTimeStunned = Time.time;
		if (flag)
		{
			Cordy.Inst.Respawn();
		}
		if (curStunData.soundId != null && curStunData.soundId.Length != 0)
		{
			Jukebox.Inst.PlaySFX(curStunData.soundId, curStunData.soundPitch);
		}
	}

	public bool GetHadLostGears()
	{
		return mLostGears;
	}

	private bool IsLethal(StunLevelData sld = null)
	{
		if (sld == null)
		{
			sld = curStunData;
		}
		if (sld == null)
		{
			return false;
		}
		switch (curStunData.respawn)
		{
		case RespawnType.Yes:
			return Cordy.Inst.hitSpawnPoint;
		case RespawnType.IfHasBot:
			return Cordy.Inst.hitSpawnPoint && Cordy.Inst.HasRobot();
		default:
			return false;
		}
	}

	private void ApplyCurrentStunVelocity(bool lethal)
	{
		Vector3 velocity = mCordy.Body.velocity;
		Vector2 velocity2 = curStunData.velocity;
		if (Cordy.Inst.IsGrounded && velocity2.y < 4f)
		{
			velocity2.x *= 2f;
		}
		float num = ((!stunTriggerRoot) ? Mathf.Sign(velocity.x) : Mathf.Sign(stunTriggerRoot.position.x - mCordy.Body.position.x));
		velocity.x = num * velocity2.x;
		velocity.y = MathUtil.Max(velocity.y, velocity2.y);
		if (lethal && velocity.x < 0f != mCordy.GetSpawnPos().x < mCordy.Root.position.x)
		{
			velocity.x = 0f - velocity.x;
		}
		if (!mCordy.Body.isKinematic)
		{
			mCordy.Body.velocity = velocity;
		}
		mCordy.HiddenVelocity = Vector3.zero;
		mCordy.StoreVelocity(Vector3.zero);
		mCordy.CapSpeed();
	}

	private IEnumerator DoEatGears(Transform stunTrigger)
	{
		yield return WaitTimer.Wait(0.5f);
		if ((bool)stunTrigger)
		{
			int count = lastSpewedGears.Count;
			for (int i = 0; i < count; i++)
			{
				lastSpewedGears[i].SetCollector(stunTrigger);
			}
		}
	}

	public void SpewGears(int gearsToDrop, int unrecoverable = 0, bool incoming = false)
	{
		if (gearsToDrop > 0 && !incoming && unrecoverable == 0)
		{
			ClearLastSpewed();
		}
		if ((bool)Globals.Inst)
		{
			Quaternion gearRotation = Quaternion.AngleAxis(180f, Vector3.up);
			Vector3 position = mCordy.Body.position;
			int i = 0;
			gearsToDrop -= 4;
			SpewGear(Globals.Inst.collectibleGearRewardGigantic, position, gearRotation, ref i, gearsToDrop, unrecoverable, incoming);
			SpewGear(Globals.Inst.collectibleGearRewardHuge, position, gearRotation, ref i, gearsToDrop, unrecoverable, incoming);
			SpewGear(Globals.Inst.collectibleGearRewardBig, position, gearRotation, ref i, gearsToDrop, unrecoverable, incoming);
			gearsToDrop += 4;
			SpewGear(Globals.Inst.collectibleGearReward, position, gearRotation, ref i, gearsToDrop, unrecoverable, incoming);
			if ((bool)stunTriggerRoot && lastSpewedGears.Count != 0)
			{
				UpdateMgr.Inst.StartSequence(null, DoEatGears(stunTriggerRoot), SequenceType.Normal, true);
			}
		}
	}

	protected void SpewGear(CollectibleGear gearPrefab, Vector3 pos, Quaternion gearRotation, ref int i, int gearRewardCount, int unrecoverable, bool incoming)
	{
		if (!gearPrefab)
		{
			return;
		}
		int gearEarnAmount = gearPrefab.gearEarnAmount;
		while (i <= gearRewardCount - gearEarnAmount)
		{
			float f = UnityEngine.Random.Range(0f, (float)Math.PI);
			Vector3 vector = new Vector3(Mathf.Cos(f), Mathf.Sin(f), 0f);
			Vector3 position = pos + new Vector3(0f, 0.5f, 0f);
			if (incoming)
			{
				position += vector * 5f;
			}
			CollectibleGear collectibleGear = SceneHelper.Duplicate(gearPrefab, position, gearRotation);
			Rigidbody component = collectibleGear.GetComponent<Rigidbody>();
			component.velocity = vector * ((!incoming) ? 10f : (-10f));
			if (unrecoverable != 0)
			{
				MakeUnrecoverable(collectibleGear, unrecoverable);
			}
			else
			{
				lastSpewedGears.Add(collectibleGear);
			}
			i += gearEarnAmount;
		}
	}

	private static void MakeUnrecoverable(CollectibleGear gear, int unrecoverable)
	{
		SelfDestruct orAddComponent = SceneHelper.GetOrAddComponent<SelfDestruct>(gear.gameObject);
		float num = UnityEngine.Random.Range(0.33749998f, 0.4375f);
		if (unrecoverable == 2)
		{
			num -= 0.15f;
		}
		orAddComponent.timeToLive = num + orAddComponent.timeElapsed;
		gear.enabled = false;
	}

	private void ClearLastSpewed()
	{
		int count = lastSpewedGears.Count;
		for (int i = 0; i < count; i++)
		{
			CollectibleGear collectibleGear = lastSpewedGears[i];
			if ((bool)collectibleGear)
			{
				MakeUnrecoverable(collectibleGear, 1);
			}
		}
		lastSpewedGears.Clear();
	}

	public void FixedUpdateController()
	{
		float x = mCordy.Body.velocity.x;
		if (mCordy.IsGrounded)
		{
			fx.LockTurnAt(Mathf.Clamp(x, -2f, 2f) * -0.25f);
			if (!mCordy.Body.isKinematic)
			{
				mCordy.Body.velocity = Ease.Towards(mCordy.Body.velocity, Vector3.zero, 0.99f);
			}
		}
		else if (!MathUtil.NearZero(x))
		{
			fx.LockTurnAt(Mathf.Sign(x) * -0.6f);
		}
		else
		{
			fx.LockTurnAt(0f);
		}
		mTick += Time.deltaTime;
		if (mTick >= stunDuration)
		{
			if (mCordy.IsGrounded)
			{
				mCordy.RequestController<CordyWalk>();
			}
			else
			{
				mCordy.RequestController<CordyFreefall>();
			}
		}
	}

	public void LeaveController(ICordyController nextController)
	{
		fx.UnlockTurn();
		if (!mCordy.Body.isKinematic)
		{
			Vector3 velocity = mCordy.Body.velocity;
			velocity.x = 0f;
			mCordy.Body.velocity = velocity;
		}
		mLastTimeStunned = -1f;
		CordyJump controller = mCordy.GetController<CordyJump>();
		controller.RenewDoubleJump();
	}
}
