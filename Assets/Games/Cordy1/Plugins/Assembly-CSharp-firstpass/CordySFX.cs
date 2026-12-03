using UnityEngine;

public class CordySFX : MonoBehaviour
{
	public AudioSource jump;

	public AudioSource pullUp;

	public AudioSource turnLeft;

	public AudioSource turnRight;

	public AudioSource land;

	public AudioSource throwSound;

	public AudioSource connect;

	public AudioSource charge;

	public AudioSource chargeBlocked;

	public AudioSource throwBlocked;

	private void OnCordyStarted(Cordy cordy)
	{
		cordy.GetController<CordyJump>().onJump += jump.Play;
		cordy.onLeftTurn += turnLeft.Play;
		cordy.onRightTurn += turnRight.Play;
		cordy.onControllerDidChange += OnControllerDidChange;
		CordyThrow cordyThrow = cordy.Throw;
		cordyThrow.onThrow += throwSound.Play;
		cordyThrow.onPlugConnect += connect.Play;
		cordyThrow.onBeginCharge += charge.Play;
		cordyThrow.onChargeBlocked += chargeBlocked.Play;
		cordyThrow.onPlugBlocked += throwBlocked.Play;
	}

	private void OnControllerDidChange(ICordyController prev, ICordyController next)
	{
		if (prev is CordyFreefall && next is CordyWalk)
		{
			land.Play();
		}
	}
}
