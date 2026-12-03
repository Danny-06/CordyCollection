using System;
using System.Collections;
using UnityEngine;

public class TutorialTrigger : Dispatcher
{
	public enum TutorialType
	{
		None = 0,
		FlashLeftAndRight = 1,
		FlashJumpButton = 2,
		FlashSwingButton = 3,
		FlashPullButton = 4,
		FlashBattery = 5,
		FlashCordButton = 6,
		FlashDropButton = 7
	}

	public enum TutorialCondition
	{
		Always = 0,
		FullBattery = 1,
		NonFullBattery = 2,
		FullGamePurchased = 3,
		FullGameNotPurchased = 4
	}

	public string messageTextId = "amTutorial1";

	public string xperiaSpecificTextId;

	public string titleTextId = "atTutorial";

	public bool alertStyleMessageBox;

	public TutorialType type;

	public TutorialCondition condition;

	private static float lastDisplayTime;

	public event Callback onBeforeDisplayed;

	public event Callback onAfterDisplayed;

	public event Callback onSkippedDisplaying;

	public void DisplayTutorial(Dispatcher sender)
	{
		DisplayTutorialInternal(false, false, false, false);
	}

	public void ForceDisplayTutorial(Dispatcher sender)
	{
		DisplayTutorialInternal(true, false, false, false);
	}

	public void PretendDisplayedTutorial(Dispatcher sender)
	{
		DisplayTutorialInternal(false, true, false, false);
	}

	public void UnsaveDisplayedTutorial(Dispatcher sender)
	{
		DisplayTutorialInternal(false, true, true, false);
	}

	public void CloseTutorialBox(Dispatcher sender)
	{
		DisplayTutorialInternal(true, false, false, true);
	}

	public void CloseTutorialBoxAfterDelay(Dispatcher sender)
	{
		StartCoroutine(DoCloseTutorialBoxAfterDelay(1f));
	}

	public void DestroyTutorialTrigger(Dispatcher sender)
	{
		base.gameObject.active = false;
	}

	private void DisplayTutorialInternal(bool forced, bool pretend, bool unsave, bool close)
	{
		string empty = messageTextId;
		if (xperiaSpecificTextId != null && xperiaSpecificTextId != string.Empty && IsPlayerUsingXperiaPad())
		{
			empty = xperiaSpecificTextId;
		}
		if (empty == null)
		{
			empty = string.Empty;
		}
		string key = "TutorialShown_" + empty;
		if ((!forced && ScopedPrefs.HasKey(key) && ScopedPrefs.GetInt(key) == 1) || !CheckCondition())
		{
			if (onSkippedDisplaying != null)
			{
				onSkippedDisplaying(this);
			}
			return;
		}
		if (pretend || !forced)
		{
			ScopedPrefs.SetInt(key, (!unsave) ? 1 : 0);
		}
		if (pretend)
		{
			return;
		}
		if (onBeforeDisplayed != null)
		{
			onBeforeDisplayed(this);
		}
		if (close)
		{
			Dialog.KillTutorials((empty != null && !(empty == string.Empty)) ? Text.Inst[empty] : null);
		}
		else
		{
			string showIconName = null;
			Action callback;
			if (type == TutorialType.None)
			{
				callback = null;
			}
			else
			{
				callback = OnBoxClose;
				switch (type)
				{
				case TutorialType.FlashLeftAndRight:
					ControlUI.Inst.EnablePulse(ControlUI.PulseType.Movement);
					if (IsPlayerUsingXperiaPad())
					{
						showIconName = "icon_dpad";
					}
					break;
				case TutorialType.FlashJumpButton:
					ControlUI.Inst.EnablePulse(ControlUI.PulseType.Jump);
					break;
				case TutorialType.FlashSwingButton:
				case TutorialType.FlashPullButton:
				case TutorialType.FlashCordButton:
				case TutorialType.FlashDropButton:
					ControlUI.Inst.EnablePulse(ControlUI.PulseType.Action);
					break;
				}
			}
			if (alertStyleMessageBox)
			{
				Dialog.Alert(Text.Inst[titleTextId], Text.Inst[empty], Text.Inst["continue"], callback);
			}
			else
			{
				bool reshow = false;
				if (Mathf.Abs(lastDisplayTime - Time.time) > 0.5f)
				{
					Transform transform = base.transform;
					if (transform.parent != null && transform.parent.GetComponentInChildren<BumperFX>() != null)
					{
						reshow = true;
					}
				}
				Dialog.Tutorial(Text.Inst[empty], reshow, callback, showIconName);
			}
		}
		lastDisplayTime = Time.time;
		if (onAfterDisplayed != null)
		{
			onAfterDisplayed(this);
		}
	}

	private bool IsPlayerUsingXperiaPad()
	{
		return (JavaHelper.PhoneModel.ToLower().Contains("r800") || JavaHelper.PhoneModel.ToLower().Contains("z1i")) && JavaHelper.IsSlideOpen;
	}

	private bool CheckCondition()
	{
		if (condition == TutorialCondition.Always)
		{
			return true;
		}
		if (condition == TutorialCondition.FullBattery)
		{
			CordyStatus component = Cordy.Inst.GetComponent<CordyStatus>();
			if (component != null && component.chargeCount < 6)
			{
				return false;
			}
		}
		if (condition == TutorialCondition.NonFullBattery)
		{
			CordyStatus component2 = Cordy.Inst.GetComponent<CordyStatus>();
			if (component2 != null && component2.chargeCount >= 6)
			{
				return false;
			}
		}
		if (condition == TutorialCondition.FullGamePurchased)
		{
			return SaveManager.Inst.HasPurchasedFullGame();
		}
		if (condition == TutorialCondition.FullGameNotPurchased)
		{
			return !SaveManager.Inst.HasPurchasedFullGame();
		}
		return true;
	}

	private void OnBoxClose()
	{
		ControlUI.Inst.DisablePulse();
	}

	private IEnumerator DoCloseTutorialBoxAfterDelay(float delay)
	{
		yield return new WaitForSeconds(delay);
		CloseTutorialBox(null);
	}
}
