using System;
using System.Collections;
using UnityEngine;

public class AndroidSystemCallHandler : MonoBehaviour
{
	public Action onBackButton;

	public Action onMenuButton;

	private static AndroidSystemCallHandler sInst;

	public static AndroidSystemCallHandler FindInst()
	{
		return SceneHelper.Find<AndroidSystemCallHandler>();
	}

	private bool IsInGameplay()
	{
		if (MetagameHelper.Inst == null || PauseUI.Inst == null)
		{
			return false;
		}
		if (MetagameHelper.Inst.Status != MetagameHelper.FlowStatus.Gameplay)
		{
			return false;
		}
		if (PauseUI.Inst.IsActive)
		{
			return false;
		}
		if (InventoryUI.IsShowing)
		{
			return false;
		}
		if (Dialog.IsShowing)
		{
			return false;
		}
		return true;
	}

	private void Update()
	{
		if (Dialog.IsShowing)
		{
			return;
		}
		bool flag = GameInput.GetKeyUp(GameScope.BackKey) || GameInput.GetKeyUp(KeyCode.Alpha2);
		if (flag || GameInput.GetKeyUp(KeyCode.Return) || (GameInput.GetKeyUp((KeyCode)10) && (!UpdateMgr.Inst.ConfirmedHasNavigationKeyboard || IsInGameplay())))
		{
			if ((bool)MetagameHelper.Inst && (MetagameHelper.Inst.Status == MetagameHelper.FlowStatus.CustomIntro || MetagameHelper.Inst.Status == MetagameHelper.FlowStatus.IrisOpening || MetagameHelper.Inst.Status == MetagameHelper.FlowStatus.IrisClosing || MetagameHelper.Inst.Status == MetagameHelper.FlowStatus.CustomOutro))
			{
				return;
			}
			if (onBackButton != null)
			{
				onBackButton();
			}
			else if (flag)
			{
				GameScope.Quit();
			}
		}
		if ((GameInput.GetKeyDown(KeyCode.Menu) || GameInput.GetKeyDown(KeyCode.Pause)) && onMenuButton != null)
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
