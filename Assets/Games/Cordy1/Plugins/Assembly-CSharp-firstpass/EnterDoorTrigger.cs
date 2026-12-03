using UnityEngine;

[RequireComponent(typeof(PlayerTrigger))]
public class EnterDoorTrigger : MonoBehaviour
{
	public Door door;

	private CordyEnterDoor mHook;

	public PlayerTrigger GetTrigger()
	{
		return GetComponent<PlayerTrigger>();
	}

	private void Start()
	{
		PlayerTrigger component = GetComponent<PlayerTrigger>();
		component.onPlayerEnter += OnPlayerEnter;
		component.onPlayerExit += OnPlayerExit;
		mHook = Cordy.Inst.GetComponent<CordyEnterDoor>();
	}

	private void OnPlayerEnter(Dispatcher sender)
	{
		mHook.Focus(door);
	}

	private void OnPlayerExit(Dispatcher sender)
	{
		mHook.Unfocus(door);
	}
}
