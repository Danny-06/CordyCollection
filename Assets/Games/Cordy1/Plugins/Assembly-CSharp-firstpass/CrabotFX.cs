using UnityEngine;

public class CrabotFX : CharacterFX
{
	public Transform groundRotor;

	private SharedSoundFX stunSfx;

	private Crabot mBot;

	private AnimationState mIdleState;

	private MoveState mMoveState;

	private IAnimationState mFalling;

	private IAnimationState mLanding;

	private IAnimationState mScare;

	private IAnimationState mFlip;

	private Vector3 mSmoothedGroundNormal = Vector3.up;

	private bool mWasGrounded = true;

	private void OnCrabotStarted()
	{
		mBot = GetComponent<Crabot>();
		mMoveState = GetComponentInChildren<MoveState>();
		mFalling = mBot.Rig.Player.GetAnimation<IAnimationState>("jump");
		mLanding = mBot.Rig.Player.GetAnimation<IAnimationState>("land");
		mScare = mBot.Rig.Player.GetAnimation<IAnimationState>("scare");
		mFlip = mBot.Rig.Player.GetAnimation<IAnimationState>("enemyFlip");
		mIdleState = mBot.Rig.Anim["enemyIdle"];
		mBot.onStunned += OnStunned;
		mBot.onFlipped += OnFlipped;
		mBot.onUnflipped += OnUnflipped;
		stunSfx = base.gameObject.GetComponent<SharedSoundFX>();
	}

	private void OnStunned(Dispatcher sender)
	{
		SetIdleWeight(1f);
		mBot.Rig.Player.BlendTo(mScare);
		if ((bool)stunSfx)
		{
			stunSfx.Play(1f);
		}
	}

	private void OnFlipped(Dispatcher sender)
	{
		SetIdleWeight(1f);
		mBot.Rig.Player.BlendTo(mFlip);
		if ((bool)stunSfx)
		{
			stunSfx.Play(1f);
		}
	}

	private void OnUnflipped(Dispatcher sender)
	{
		if ((bool)stunSfx)
		{
			stunSfx.Play(1f);
		}
	}

	public void Hack()
	{
		if ((bool)mBot)
		{
			mBot.Rig.Player.BlendTo(mScare);
		}
	}

	private void Update()
	{
		if (PauseManager.Inst.IsPaused() || mBot.status != Crabot.Status.Moving)
		{
			return;
		}
		if (mBot.IsGrounded)
		{
			if (mWasGrounded != mBot.IsGrounded)
			{
				mBot.Rig.Player.BlendTo(mLanding);
			}
			mBot.Rig.Player.BlendTo(mMoveState);
			mSmoothedGroundNormal = Ease.Towards(mSmoothedGroundNormal, mBot.GroundNormal, 0.95f, 10f * Time.deltaTime);
			mMoveState.speed = ComputeMoveSpeed();
		}
		else
		{
			if (mWasGrounded != mBot.IsGrounded)
			{
				mBot.Rig.Player.BlendTo(mFalling);
			}
			mSmoothedGroundNormal = Ease.Towards(mSmoothedGroundNormal, Vector3.up, 0.95f, 10f * Time.deltaTime);
		}
		groundRotor.rotation = Quaternion.LookRotation(groundRotor.forward, mSmoothedGroundNormal);
		mWasGrounded = mBot.IsGrounded;
		SetIdleWeight(mIdleState.weight);
	}
}
