using UnityEngine;

public class VoltArrowFlash : MonoBehaviour
{
	public void StartFlashArrow(Dispatcher sender)
	{
		HUD.Inst.ArrowFlash(4f, true);
	}
}
