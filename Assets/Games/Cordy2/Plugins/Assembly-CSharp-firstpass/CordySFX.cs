public class CordySFX : ReloadableMonoBehaviour
{
	private void PlayJump()
	{
		Jukebox.Inst.PlaySFX("SFX_C2_Jump");
	}

	private void PlayDoubleJump()
	{
		Jukebox.Inst.PlaySFX("SFX_C2_DoubleJump");
	}

	private void PlayJumpAssist()
	{
		Jukebox.Inst.PlaySFX("SFX_C2_JumpAssist", 2f);
	}

	private void PlayConnect()
	{
		Jukebox.Inst.PlaySFX("SFX_C2_Connect");
	}

	private void PlayChargeBlocked()
	{
		PlayThrowBlocked();
	}

	private void PlayThrow()
	{
		Jukebox.Inst.PlaySFX("SFX_C2_Throw");
	}

	private void PlayThrowBlocked()
	{
		Jukebox.Inst.PlaySFX("SFX_C1_ThrowBlocked");
	}

	private void OnCordySFXOn(Cordy cordy)
	{
		if ((bool)Jukebox.Inst)
		{
			cordy.GetController<CordyJump>().onJump += PlayJump;
			cordy.GetController<CordyJump>().onDoubleJump += PlayDoubleJump;
			cordy.GetController<CordyJump>().onJumpAssist += PlayJumpAssist;
			CordyThrow cordyThrow = cordy.Throw;
			cordyThrow.onThrow += PlayThrow;
			cordyThrow.onShoot += PlayThrow;
			cordyThrow.onPlugConnect += PlayConnect;
			cordyThrow.onChargeBlocked += PlayChargeBlocked;
			cordyThrow.onPlugBlocked += PlayThrowBlocked;
		}
	}

	private void OnCordySFXOff(Cordy cordy)
	{
		cordy.GetController<CordyJump>().onJump -= PlayJump;
		cordy.GetController<CordyJump>().onDoubleJump -= PlayDoubleJump;
		cordy.GetController<CordyJump>().onJumpAssist -= PlayJumpAssist;
		CordyThrow cordyThrow = cordy.Throw;
		cordyThrow.onThrow -= PlayThrow;
		cordyThrow.onPlugConnect -= PlayConnect;
		cordyThrow.onChargeBlocked -= PlayChargeBlocked;
		cordyThrow.onPlugBlocked -= PlayThrowBlocked;
	}
}
