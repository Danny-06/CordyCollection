using UnityEngine;

public class KeystrokeEvent : Dispatcher
{
	public KeyCode key;

	public event Callback onKeyDown;
}
