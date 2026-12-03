using System.Collections;
using UnityEngine;

public class ResultsSequence : Dispatcher
{
	private const int kTrackFaceIdle = 0;

	private const int kTrackFaceDisappear = 1;

	private const int kTrackResults1Appear = 2;

	private const int kTrackResults2Appear = 3;

	private const int kTrackLevelCompleted = 4;

	private const int kTrackResults3Appear = 5;

	private const int kTrackTutorialGears = 6;

	private const int kTrackTutorialJump = 7;

	private const int kTrackTutorialDoubleJump = 8;

	private const int kTrackTutorialMagnetic = 9;

	private const int kTrackTutorialVolt = 10;

	private const int kTrackTutorialPushBlock = 11;

	private const int kTrackTutorialMove4 = 12;

	private const int kTrackTutorialMove3 = 13;

	private const int kTrackTextDisappear = 14;

	private const int kTrackFaceReturn = 15;

	public LauncherButton enterLaunchPad;

	private LauncherButton exitLaunchPad;

	private bool moveScreen;

	private Transform screenTransform;

	private ConfettiFX[] confettis;

	private Animation[] flowerAnims;

	private int number;

	private bool isActive;

	private bool isFlowerActive;

	public event Callback onEnd;

	private IEnumerator Start()
	{
		while (base.transform.childCount == 0)
		{
			yield return null;
		}
		Transform child = base.transform.GetChild(0);
		Transform parent = base.transform.parent;
		if (child != null)
		{
			int.TryParse(child.gameObject.name, out number);
			if (enterLaunchPad != null)
			{
				enterLaunchPad.launchTarget = child.Find("launchpad_enter_landing");
			}
			Transform exitLaunchPadTransform = child.Find("launchpad_exit");
			if (exitLaunchPadTransform != null)
			{
				exitLaunchPad = exitLaunchPadTransform.GetComponent<LauncherButton>();
				if (exitLaunchPad != null)
				{
					exitLaunchPad.launchTarget = parent.Find("launchpad_exit_landing");
				}
			}
			Transform flowerRoot = child.Find("prop_giantAntiGravity");
			if (flowerRoot != null)
			{
				flowerAnims = flowerRoot.GetComponentsInChildren<Animation>();
			}
			else
			{
				flowerAnims = new Animation[0];
			}
			screenTransform = child.Find("resultsScreen");
			moveScreen = screenTransform != null && number == 5;
		}
		confettis = parent.GetComponentsInChildren<ConfettiFX>();
	}

	public void TriggerFlower(Dispatcher sender)
	{
		if (!isFlowerActive)
		{
			StartCoroutine(DoFlowerSequence());
		}
	}

	private IEnumerator DoFlowerSequence()
	{
		isFlowerActive = true;
		Jukebox.Inst.PlaySFX("SFX_CS_FuelCellOpens");
		Animation[] array = flowerAnims;
		foreach (Animation anim in array)
		{
			anim.Rewind();
			foreach (AnimationState state in anim)
			{
				state.normalizedTime = 0f;
				state.speed = 1f;
				state.wrapMode = WrapMode.ClampForever;
			}
			anim.Play();
			yield return new WaitForSeconds(0.1f);
		}
	}

	public void Trigger(Dispatcher sender)
	{
		if (!isActive)
		{
			StartCoroutine(DoResultsSequence());
		}
	}

	private IEnumerator DoResultsSequence()
	{
		isActive = true;
		CordyStatus.Inst.OnReachedGoal(number == 5);
		if (number == 1)
		{
			Achievement.Inst.GoalHandler(LevelSection.Level_1000);
		}
		else if (number == 2)
		{
			Achievement.Inst.GoalHandler(LevelSection.Level_2000);
		}
		else if (number == 3)
		{
			Achievement.Inst.GoalHandler(LevelSection.Level_3000);
		}
		else if (number == 4)
		{
			Achievement.Inst.GoalHandler(LevelSection.Level_4000);
		}
		else if (number == 5)
		{
			Achievement.Inst.GoalHandler(LevelSection.Level_5000);
		}
		HUD.Inst.Hide();
		CordyInput.Inst.enabled = false;
		yield return StartCoroutine(DoALittleDance());
		Anim anim = null;
		while (anim == null)
		{
			anim = SceneHelper.FastGetComponentInChildren<Anim>(base.transform);
			yield return null;
		}
		anim["txt_gears"].KeyTextField.SetMaxWidth(250f);
		anim["txt_lifetimeHeight"].KeyTextField.SetMaxWidth(300f);
		anim["txt_lifetimeGears"].KeyTextField.SetMaxWidth(350f);
		anim["txt_youCompleted"].KeyTextField.SetMaxWidth(500f);
		if (Text.Inst.currentLanguage == Language.French)
		{
			anim["txt_nameOfLevel"].KeyTextField.fontSize = 50;
		}
		anim["txt_nameOfLevel"].KeyTextField.DrawNonLocalizedText("ZONE" + number);
		anim["lvl1_greenArena"].EnableRendering(number == 1);
		anim["lvl2_gearMountaineer"].EnableRendering(number == 2);
		anim["lvl3_cordyCloud"].EnableRendering(number == 3);
		anim["lvl4_satelliteStratosphere"].EnableRendering(number == 4);
		anim["lvl5_cordySpace"].EnableRendering(number == 5);
		anim["5LevelsBackground"].FindSprite("lvl1_greenArena").EnableRendering(number > 1);
		anim["5LevelsBackground"].FindSprite("lvl2_gearMountaineer").EnableRendering(number > 2);
		anim["5LevelsBackground"].FindSprite("lvl3_cordyCloud").EnableRendering(number > 3);
		anim["5LevelsBackground"].FindSprite("lvl4_satelliteStratosphere").EnableRendering(number > 4);
		anim["5LevelsBackground"].FindSprite("lvl5_cordySpace").EnableRendering(number > 5);
		anim["num_gears"].KeyTextField.DrawLocalizedText(CordyStatus.Inst.displaySessionGearCount.ToString());
		anim["num_lifetimeGears"].KeyTextField.DrawLocalizedText(Purchase.Inst.gearCount.ToString());
		anim["num_lifetimeHeight"].KeyTextField.DrawLocalizedText(((int)CordyStatus.Inst.cordyHeight).ToString());
		anim["txt_tut04_tapToJump"].KeyTextField.DrawNonLocalizedText("jumpToContinue");
		anim.PlayTrack(1, 1f, LoopType.Clamp);
		while (!anim.AtEnd)
		{
			yield return null;
		}
		anim.PlayTrack(2, 1f, LoopType.Clamp);
		while (!anim.AtEnd)
		{
			yield return null;
		}
		anim.PlayTrack(3, 1f, LoopType.Clamp);
		while (!anim.AtEnd)
		{
			yield return null;
		}
		anim.PlayTrack(4, 1f, LoopType.Clamp);
		while (!anim.AtEnd)
		{
			yield return null;
		}
		anim["5LevelsBackground"].FindSprite("lvl1_greenArena").EnableRendering(number >= 1);
		anim["5LevelsBackground"].FindSprite("lvl2_gearMountaineer").EnableRendering(number >= 2);
		anim["5LevelsBackground"].FindSprite("lvl3_cordyCloud").EnableRendering(number >= 3);
		anim["5LevelsBackground"].FindSprite("lvl4_satelliteStratosphere").EnableRendering(number >= 4);
		anim["5LevelsBackground"].FindSprite("lvl5_cordySpace").EnableRendering(number >= 5);
		anim.PlayTrack(3, -1.5f, LoopType.Clamp);
		while (!anim.AtStart)
		{
			yield return null;
		}
		anim.PlayTrack(5, 1f, LoopType.Clamp);
		while (!anim.AtEnd)
		{
			yield return null;
		}
		yield return new WaitForSeconds(5f);
		ConfettiFX[] array = confettis;
		foreach (ConfettiFX confetti in array)
		{
			confetti.Stop();
		}
		anim.PlayTrack(5, -1f, LoopType.Clamp);
		while (!anim.AtStart)
		{
			yield return null;
		}
		if (onEnd != null)
		{
			onEnd(this);
		}
		if (moveScreen)
		{
			StartCoroutine(DoMoveTransform(screenTransform, new Vector3(0f, -11.75f, 0f), 1f));
		}
		do
		{
			yield return null;
		}
		while (!CordyInput.Inst.enabled);
		if (RateMe.DidSignificantEvent())
		{
			yield return null;
			while (RateMe.IsRating())
			{
				yield return null;
			}
		}
		CordyFX fx = Cordy.Inst.GetComponent<CordyFX>();
		fx.disableAllFX = false;
		fx.UnlockTurn();
		CordyInput.Inst.enabled = true;
		HUD.Inst.Show();
		anim.PlayTrack(7, 1f, LoopType.Clamp);
		while (Cordy.Inst.IsGrounded)
		{
			yield return null;
		}
		if (exitLaunchPad != null)
		{
			exitLaunchPad.InitiateLaunch();
		}
		anim.PlayTrack(7, -1f, LoopType.Clamp);
		while (!anim.AtStart)
		{
			yield return null;
		}
		CordyStatus.Inst.StartCountingTime();
		while (true)
		{
			anim.PlayTrack(15, 1f, LoopType.Clamp);
			while (!anim.AtEnd)
			{
				yield return null;
			}
			anim.PlayTrack(0, 1f, LoopType.Loop);
			yield return new WaitForSeconds(3f);
			anim.PlayTrack(1, 1f, LoopType.Clamp);
			while (!anim.AtEnd)
			{
				yield return null;
			}
			anim.PlayTrack(5, 1f, LoopType.Clamp);
			yield return new WaitForSeconds(4f);
			anim.PlayTrack(5, -1f, LoopType.Clamp);
			while (!anim.AtStart)
			{
				yield return null;
			}
		}
	}

	private IEnumerator DoMoveTransform(Transform transform, Vector3 diff, float duration)
	{
		for (float t = 0f; t < duration; t += Time.deltaTime)
		{
			transform.position += diff * Time.deltaTime / duration;
			yield return null;
		}
	}

	private IEnumerator DoALittleDance()
	{
		while (Cordy.Inst.Body.isKinematic)
		{
			yield return null;
		}
		Cordy.Inst.Body.velocity = Vector3.zero;
		CordyFX fx = Cordy.Inst.GetComponent<CordyFX>();
		fx.LockTurnForward();
		fx.moveSpeed = 0f;
		while (!Cordy.Inst.IsGrounded)
		{
			CordyInput.Inst.enabled = false;
			yield return null;
		}
		fx.disableAllFX = true;
		Jukebox.Inst.PlaySFX("SFX_CS_Reward");
		for (float t = 0f; t < 2f; t += RealTime.DeltaTime)
		{
			Cordy.Inst.Rig.SetBaseScreenImage(fx.faces.walk);
			CordyInput.Inst.enabled = false;
			Cordy.Inst.Rig.Player.BlendTo("getCell");
			yield return null;
		}
		fx.disableAllFX = false;
	}
}
