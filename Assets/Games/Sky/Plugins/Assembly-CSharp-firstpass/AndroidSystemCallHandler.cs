using System.Collections;
using UnityEngine;

public class AndroidSystemCallHandler : MonoBehaviour
{
	public Delegates.Action onBackButton;

	public Delegates.Action onMenuButton;

	private static AndroidSystemCallHandler sInst;

	public static AndroidSystemCallHandler FindInst()
	{
		return SceneHelper.Find<AndroidSystemCallHandler>();
	}

	private void Update()
	{
		if (Dialog.IsShowing)
		{
			return;
		}
		if (ButtonMgr.Inst.cancelButton.IsJustPressed)
		{
			if ((bool)MetagameHelper.Inst && (MetagameHelper.Inst.Status == MetagameHelper.FlowStatus.CustomIntro || MetagameHelper.Inst.Status == MetagameHelper.FlowStatus.IrisOpening || MetagameHelper.Inst.Status == MetagameHelper.FlowStatus.IrisClosing || MetagameHelper.Inst.Status == MetagameHelper.FlowStatus.CustomOutro))
			{
				return;
			}
			if (onBackButton != null)
			{
				onBackButton();
			}
		}
		if (ButtonMgr.Inst.pauseButton.IsJustPressed && onMenuButton != null)
		{
			onMenuButton();
		}
	}

	private IEnumerator WaitForGameplayAndPause()
	{
		while (MetagameHelper.Inst.Status != MetagameHelper.FlowStatus.Gameplay)
		{
			yield return null;
		}
		yield return null;
		yield return null;
		yield return null;
		if (onBackButton != null)
		{
			onBackButton();
		}
	}
}
