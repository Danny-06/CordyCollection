using UnityEngine;

public class CordySFX : MonoBehaviour
{
	public AudioSource jump;

	public AudioSource doubleJump;

	public AudioSource jumpAssist;

	public AudioSource pullUp;

	public AudioSource turnLeft;

	public AudioSource turnRight;

	public AudioSource land;

	public AudioSource throwSound;

	public AudioSource connect;

	public AudioSource charge;

	public AudioSource chargeBlocked;

	public AudioSource throwBlocked;

	private void PlayJump()
	{
		if (!Jukebox.Inst.IsIPodMusicPlaying())
		{
			jump.Play();
		}
	}

	private void PlayDoubleJump()
	{
		if (!Jukebox.Inst.IsIPodMusicPlaying())
		{
			doubleJump.Play();
		}
	}

	private void PlayAssist()
	{
		if (!Jukebox.Inst.IsIPodMusicPlaying())
		{
			jumpAssist.Play();
		}
	}

	private void PlayTurnLeft()
	{
		if (!Jukebox.Inst.IsIPodMusicPlaying())
		{
			turnLeft.Play();
		}
	}

	private void PlayTurnRight()
	{
		if (!Jukebox.Inst.IsIPodMusicPlaying())
		{
			turnRight.Play();
		}
	}

	private void PlayThrow()
	{
		if (!Jukebox.Inst.IsIPodMusicPlaying())
		{
			throwSound.Play();
		}
	}

	private void PlayConnect()
	{
		if (!Jukebox.Inst.IsIPodMusicPlaying())
		{
			connect.Play();
		}
	}

	private void PlayCharge()
	{
		if (!Jukebox.Inst.IsIPodMusicPlaying())
		{
			charge.Play();
		}
	}

	private void PlayBlocked()
	{
		if (!Jukebox.Inst.IsIPodMusicPlaying())
		{
			chargeBlocked.Play();
		}
	}

	private void PlayThrowBlocked()
	{
		if (!Jukebox.Inst.IsIPodMusicPlaying())
		{
			throwBlocked.Play();
		}
	}

	private void OnCordySFXOn(Cordy cordy)
	{
		if ((bool)jump)
		{
			cordy.GetController<CordyJump>().onJump += PlayJump;
		}
		if ((bool)doubleJump)
		{
			cordy.GetController<CordyJump>().onDoubleJump += PlayDoubleJump;
		}
		if ((bool)jumpAssist)
		{
			cordy.GetController<CordyJump>().onJumpAssist += PlayAssist;
		}
		if ((bool)turnLeft)
		{
			cordy.onLeftTurn += PlayTurnLeft;
		}
		if ((bool)turnRight)
		{
			cordy.onRightTurn += PlayTurnRight;
		}
		cordy.onControllerDidChange += OnControllerDidChange;
		CordyThrow cordyThrow = cordy.Throw;
		if ((bool)throwSound)
		{
			cordyThrow.onThrow += PlayThrow;
		}
		if ((bool)connect)
		{
			cordyThrow.onPlugConnect += PlayConnect;
		}
		if ((bool)charge)
		{
			cordyThrow.onBeginCharge += PlayCharge;
		}
		if ((bool)chargeBlocked)
		{
			cordyThrow.onChargeBlocked += PlayBlocked;
		}
		if ((bool)throwBlocked)
		{
			cordyThrow.onPlugBlocked += PlayThrowBlocked;
		}
	}

	private void OnCordySFXOff(Cordy cordy)
	{
		if ((bool)jump)
		{
			cordy.GetController<CordyJump>().onJump -= PlayJump;
		}
		if ((bool)doubleJump)
		{
			cordy.GetController<CordyJump>().onDoubleJump -= PlayDoubleJump;
		}
		if ((bool)jumpAssist)
		{
			cordy.GetController<CordyJump>().onJumpAssist -= PlayAssist;
		}
		if ((bool)turnLeft)
		{
			cordy.onLeftTurn -= PlayTurnLeft;
		}
		if ((bool)turnRight)
		{
			cordy.onRightTurn -= PlayTurnRight;
		}
		cordy.onControllerDidChange -= OnControllerDidChange;
		CordyThrow cordyThrow = cordy.Throw;
		if ((bool)throwSound)
		{
			cordyThrow.onThrow -= PlayThrow;
		}
		if ((bool)connect)
		{
			cordyThrow.onPlugConnect -= PlayConnect;
		}
		if ((bool)charge)
		{
			cordyThrow.onBeginCharge -= PlayCharge;
		}
		if ((bool)chargeBlocked)
		{
			cordyThrow.onChargeBlocked -= PlayBlocked;
		}
		if ((bool)throwBlocked)
		{
			cordyThrow.onPlugBlocked -= PlayThrowBlocked;
		}
	}

	private void OnControllerDidChange(ICordyController prev, ICordyController next)
	{
		if (prev is CordyFreefall && next is CordyWalk && land != null && !Jukebox.Inst.IsIPodMusicPlaying())
		{
			land.Play();
		}
	}
}
