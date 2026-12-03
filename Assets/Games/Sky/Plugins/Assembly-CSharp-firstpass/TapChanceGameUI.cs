using System;
using System.Collections;
using UnityEngine;

public class TapChanceGameUI : MonoBehaviour
{
	private enum tapChanceRewards
	{
		bigBagofGears = 0,
		bumperBlaster = 1,
		bumperBooster = 2,
		emergencyBubble = 3,
		oneGear = 4,
		smallBagofGears = 5,
		tapToken = 6,
		numTapChanceRewards = 7
	}

	[Serializable]
	public class Reward
	{
		public string name;

		public string rewardTextID;

		public float rewardChance;
	}

	private const int kTokenNumberTrackAppear = 0;

	private const int kTokenNumberTrackTap = 1;

	private const int kTokenNumberTrackRelease = 2;

	private const int kTapChanceGameTrackAppear = 0;

	private const int kTapChanceGameTrackLoop = 1;

	private const int kTapChanceGameYouWon = 2;

	private const int kTapToWinTrackAppear = 0;

	private const int kTapToWinTrackLoop = 1;

	private const int kTapToWinTrackVanish = 2;

	public Anim tapTokenNumberPrefab;

	public Anim tapChanceGamePrefab;

	public Anim tapToWinPrefab;

	public float baseRewardFlipSpeed = 0.1f;

	public float suspenseRewardFlipModifier = 0.1f;

	public int[] smallPileOfGearsAmount;

	public int[] bigPileOfGearsAmount;

	public Reward[] tapGameRewards;

	private float[] rouletteSFX = new float[8];

	private bool mVisible;

	private static TapChanceGameUI sInst;

	public static TapChanceGameUI Inst
	{
		get
		{
			return sInst;
		}
	}

	public bool IsActive
	{
		get
		{
			return mVisible;
		}
	}

	public CoroutineHandle Show(Dispatcher sender = null)
	{
		if (!mVisible)
		{
			return UpdateMgr.Inst.StartSequence(null, DoShow(null), SequenceType.RealTime, true);
		}
		return null;
	}

	private void Awake()
	{
		sInst = this;
	}

	private void Start()
	{
	}

	private void OnDestroy()
	{
		if (sInst == this)
		{
			sInst = null;
		}
	}

	private IEnumerator DoShow(Anim animB)
	{
		if (tapChanceGamePrefab == null || tapTokenNumberPrefab == null)
		{
			yield break;
		}
		FlurryHelper.Inst.flurryLogEvent("FunnelPostGame_TapGameStarts", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.TotalPowerUps(), FlurryHelper.Inst.Boosters(), FlurryHelper.Inst.Blasters(), FlurryHelper.Inst.Bubbles(), FlurryHelper.Inst.CurrentMaxHeight("FellFromHeight"), FlurryHelper.Inst.FirstTime()), true);
		MetagameHelper.Inst.Menu = MetagameHelper.MenuStatus.TapGameMenu;
		GameObject tapGameCameraRegion = null;
		CameraTrigger[] array = (CameraTrigger[])UnityEngine.Object.FindObjectsOfType(typeof(CameraTrigger));
		foreach (CameraTrigger obj in array)
		{
			if (obj.name == "CameraRegion_tapGame")
			{
				tapGameCameraRegion = obj.gameObject;
				break;
			}
		}
		CoroutineHandle proc = UpdateMgr.Inst.StartSequence(null, DoCordyWalkLeft(), SequenceType.RealTime, true);
		while (!proc.IsDone)
		{
			yield return null;
		}
		Anim tapTokenNumberAnim = UnityEngine.Object.Instantiate(tapTokenNumberPrefab) as Anim;
		tapTokenNumberAnim.speed = 0f;
		tapTokenNumberAnim.EnableRendering(false);
		Anim tapChanceGameAnim = UnityEngine.Object.Instantiate(tapChanceGamePrefab) as Anim;
		tapChanceGameAnim.speed = 0f;
		tapChanceGameAnim.EnableRendering(false);
		Anim tapToWinAnim = UnityEngine.Object.Instantiate(tapToWinPrefab) as Anim;
		tapToWinAnim.speed = 0f;
		tapToWinAnim.EnableRendering(false);
		tapTokenNumberAnim.EnableRendering(true);
		tapTokenNumberAnim["gearReward"].KeyTextField.DrawLocalizedText(CordyStatus.Inst.tapChanceGameTokenCount.ToString());
		tapTokenNumberAnim.PlayTrack(0, 1f, LoopType.Clamp);
		while (!tapTokenNumberAnim.AtEnd)
		{
			yield return null;
		}
		bool screenTouched = false;
		ChainOfCommand.Callback customTouchCb = (TouchRef touchRef) =>
		{
			Vector2 normalizedPosition = touchRef.NormalizedPosition;
			if (0.15f < normalizedPosition.x && normalizedPosition.x > 0.85f && 0.25f < normalizedPosition.y && normalizedPosition.y > 0.75f)
			{
				screenTouched = false;
				return false;
			}
			screenTouched = true;
			return true;
		};
		InputMgr.Inst.onTouchBegin.Subscribe(customTouchCb, 19984, string.Empty);
		tapChanceGameAnim.EnableRendering(true);
		for (int i2 = 0; i2 < tapChanceGameAnim["icon_tapChanceGame"].Sprites.Length; i2++)
		{
			tapChanceGameAnim["icon_tapChanceGame"].Sprites[i2].EnableRendering(false);
		}
		tapChanceGameAnim.PlayTrack(1, 1f, LoopType.Loop);
		tapToWinAnim["tapTokens"].KeyTextField.DrawLocalizedText(Text.Inst["TAP_TO_WIN"]);
		tapToWinAnim.EnableRendering(true);
		tapToWinAnim.PlayTrack(0, 1f, LoopType.Clamp);
		bool rigged = false;
		int riggedExtraAmount = 0;
		if (Purchase.Inst.MagneticTouch == Purchase.Level.None && Options.Inst != null)
		{
			Purchase.ItemData info = Purchase.Inst.GetMagneticTouchLevel1Info();
			if (info != null)
			{
				int shouldGet = info.Price;
				int alreadyGot = Options.Inst.gaveRiggedBonus;
				if (shouldGet > alreadyGot)
				{
					rigged = true;
					riggedExtraAmount = shouldGet - alreadyGot;
					Options.Inst.gaveRiggedBonus = shouldGet;
				}
			}
		}
		if ((bool)tapGameCameraRegion)
		{
			tapGameCameraRegion.active = true;
		}
		int currentRewardIconIndex = 0;
		int actualRewardIndex = -1;
		float waitTimer = baseRewardFlipSpeed;
		float rouletteSoundPitch = 1f;
		CoroutineHandle cordyDanceProc = null;
		FlurryHelper.Inst.tapGameTotalRounds = 0;
		FlurryHelper.Inst.tapGameGearsEarned = 0;
		FlurryHelper.Inst.tapGameBlastersEarned = 0;
		FlurryHelper.Inst.tapGameBoostersEarned = 0;
		FlurryHelper.Inst.tapGameBubblesEarned = 0;
		FlurryHelper.Inst.tapGameTokensEarned = 0;
		while (CordyStatus.Inst.tapChanceGameTokenCount != 0)
		{
			if (currentRewardIconIndex + 1 >= 7)
			{
				tapChanceGameAnim["icon_tapChanceGame"].Sprites[currentRewardIconIndex].EnableRendering(false);
				tapChanceGameAnim["icon_tapChanceGame"].Sprites[0].EnableRendering(true);
				currentRewardIconIndex = 0;
			}
			else
			{
				tapChanceGameAnim["icon_tapChanceGame"].Sprites[currentRewardIconIndex].EnableRendering(false);
				tapChanceGameAnim["icon_tapChanceGame"].Sprites[currentRewardIconIndex + 1].EnableRendering(true);
				currentRewardIconIndex++;
				MetagameHelper.Inst.Menu = MetagameHelper.MenuStatus.TapGameMenu;
			}
			yield return WaitTimer.Wait(waitTimer);
			if (actualRewardIndex != -1)
			{
				waitTimer += suspenseRewardFlipModifier;
			}
			Jukebox.Inst.PlaySFX("SFX_CS_TapGameRoulette", rouletteSoundPitch);
			rouletteSoundPitch = ((!(rouletteSoundPitch >= 2.5f)) ? (rouletteSoundPitch + 0.5f) : 1f);
			bool riggedNow = rigged && CordyStatus.Inst.tapChanceGameTokenCount == 1;
			if (screenTouched || ButtonMgr.Inst.confirmButton.IsJustPressed)
			{
				InputMgr.Inst.onTouchBegin.Unsubscribe(customTouchCb);
				screenTouched = false;
				actualRewardIndex = ((!riggedNow) ? RandomizeReward() : 0);
				tapToWinAnim.PlayTrack(2, 1f, LoopType.Clamp);
				while (!tapToWinAnim.AtEnd)
				{
					yield return null;
				}
				tapChanceGameAnim["icon_tapChanceGame"].Sprites[currentRewardIconIndex].EnableRendering(false);
				currentRewardIconIndex = ((actualRewardIndex - 1 >= 0) ? (actualRewardIndex - 1) : 6);
			}
			if (actualRewardIndex == currentRewardIconIndex)
			{
				if (actualRewardIndex == -1)
				{
					Debug.LogError("Randomize Tap Chance Game Reward Failed!");
					break;
				}
				CollisionHelper.SetLayerRecursively(Cordy.Inst, 13);
				yield return WaitTimer.Wait(0.5f);
				VignetteFX.Enable(true);
				PauseManager.Inst.Unpause();
				bool excitingPrize = currentRewardIconIndex != 4 && currentRewardIconIndex != 6;
				cordyDanceProc = UpdateMgr.Inst.StartSequence(null, DoCordyForwardDance(excitingPrize), SequenceType.RealTime, true);
				int riggedExtra = (riggedNow ? riggedExtraAmount : 0);
				int pileOfGearIndex = 0;
				tapChanceGameAnim["txt_youWon"].KeyTextField.DrawLocalizedText(Text.Inst["tapGameDialog_Title"]);
				tapChanceGameAnim["powerRing"].OverlayPlay(2);
				tapChanceGameAnim["txt_youWon"].OverlayPlay(2);
				tapChanceGameAnim["txt_wonItems"].OverlayPlay(2);
				switch (currentRewardIconIndex)
				{
				case 5:
					pileOfGearIndex = UnityEngine.Random.Range(0, smallPileOfGearsAmount.Length);
					tapChanceGameAnim["txt_wonItems"].KeyTextField.DrawLocalizedText(string.Format(Text.Inst[tapGameRewards[currentRewardIconIndex].rewardTextID], (smallPileOfGearsAmount[pileOfGearIndex] + riggedExtra).ToString()));
					break;
				case 0:
					pileOfGearIndex = UnityEngine.Random.Range(0, bigPileOfGearsAmount.Length);
					tapChanceGameAnim["txt_wonItems"].KeyTextField.DrawLocalizedText(string.Format(Text.Inst[tapGameRewards[currentRewardIconIndex].rewardTextID], (bigPileOfGearsAmount[pileOfGearIndex] + riggedExtra).ToString()));
					break;
				default:
					tapChanceGameAnim["txt_wonItems"].KeyTextField.DrawLocalizedText(Text.Inst[tapGameRewards[currentRewardIconIndex].rewardTextID]);
					break;
				}
				Jukebox.Inst.PlaySFX("SFX_CS_TapGameWin");
				yield return WaitTimer.Wait(3f);
				CordyStatus.Inst.tapChanceGameTokenCount--;
				GiveReward(currentRewardIconIndex, riggedExtra, pileOfGearIndex);
				tapTokenNumberAnim["gearReward"].KeyTextField.DrawLocalizedText(CordyStatus.Inst.tapChanceGameTokenCount.ToString());
				if (CordyStatus.Inst.tapChanceGameTokenCount != 0)
				{
					tapChanceGameAnim["powerRing"].OverlayPlay(1);
					tapChanceGameAnim["txt_youWon"].OverlayPlay(1);
					tapChanceGameAnim["txt_wonItems"].OverlayPlay(1);
					tapChanceGameAnim.PlayTrack(1, 1f, LoopType.Clamp);
					tapChanceGameAnim["icon_tapChanceGame"].Sprites[currentRewardIconIndex].EnableRendering(false);
				}
				else
				{
					tapChanceGameAnim["powerRing"].RemoveOverlays();
					tapChanceGameAnim["txt_youWon"].RemoveOverlays();
					tapChanceGameAnim["txt_wonItems"].RemoveOverlays();
					tapChanceGameAnim.PlayTrack(0, -1f, LoopType.Clamp);
				}
				PauseManager.Inst.Pause();
				VignetteFX.Enable(false);
				screenTouched = false;
				if (CordyStatus.Inst.tapChanceGameTokenCount != 0)
				{
					tapToWinAnim.PlayTrack(0, 1f, LoopType.Clamp);
				}
				RandomizeRouletteSFX();
				InputMgr.Inst.onTouchBegin.Subscribe(customTouchCb, 19984, string.Empty);
				actualRewardIndex = -1;
				waitTimer = baseRewardFlipSpeed;
				FlurryHelper.Inst.tapGameTotalRounds++;
			}
			tapChanceGameAnim.Batch.MarkDirty();
			tapTokenNumberAnim.Batch.MarkDirty();
			tapToWinAnim.Batch.MarkDirty();
		}
		CollisionHelper.SetLayerRecursively(Cordy.Inst, 11);
		if (rigged)
		{
			Options.Inst.Save();
		}
		InputMgr.Inst.onTouchBegin.Unsubscribe(customTouchCb);
		SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
		if (cordyDanceProc != null)
		{
			UpdateMgr.Inst.StopSequence(cordyDanceProc);
		}
		Cordy.Inst.GetComponentInChildren<CordyFX>().UnlockTurn();
		Cordy.Inst.Rig.SetRotorTarget(Vector3.zero, Quaternion.identity);
		if ((bool)tapGameCameraRegion)
		{
			tapGameCameraRegion.active = false;
		}
		if (tapChanceGameAnim.IsRenderingEnabled())
		{
			tapChanceGameAnim.PlayTrack(0, -1f, LoopType.Clamp);
			while (!tapChanceGameAnim.AtStart)
			{
				yield return null;
			}
			tapChanceGameAnim.EnableRendering(false);
		}
		if (tapTokenNumberAnim.IsRenderingEnabled())
		{
			tapTokenNumberAnim.PlayTrack(0, -1f, LoopType.Clamp);
			while (!tapTokenNumberAnim.AtStart)
			{
				yield return null;
			}
			tapTokenNumberAnim.EnableRendering(false);
		}
		Flurry.Inst.endTimedEvent("FunnelPostGame_TapGameStarts");
		FlurryHelper.Inst.flurryLogEvent("FunnelPostGame_TapGameEnds", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.TotalPowerUps(), FlurryHelper.Inst.Boosters(), FlurryHelper.Inst.Blasters(), FlurryHelper.Inst.Bubbles(), FlurryHelper.Inst.CurrentMaxHeight("FellFromHeight"), FlurryHelper.Inst.FirstTime()), true);
		FlurryHelper.Inst.flurryLogEvent("TapGame_Results", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.TotalPowerUps(), FlurryHelper.Inst.TapGameTotalRounds(), FlurryHelper.Inst.TapGameGears(), FlurryHelper.Inst.TapGameBoosters(), FlurryHelper.Inst.TapGameBlasters(), FlurryHelper.Inst.TapGameBubbles(), FlurryHelper.Inst.TapGameTokens(), FlurryHelper.Inst.CurrentMaxHeight("FellFromHeight")));
		FlurryHelper.Inst.tapGameTotalRounds = 0;
		FlurryHelper.Inst.tapGameGearsEarned = 0;
		FlurryHelper.Inst.tapGameBlastersEarned = 0;
		FlurryHelper.Inst.tapGameBoostersEarned = 0;
		FlurryHelper.Inst.tapGameBubblesEarned = 0;
		FlurryHelper.Inst.tapGameTokensEarned = 0;
		mVisible = false;
		tapToWinAnim.Dispose();
		tapChanceGameAnim.Dispose();
		tapTokenNumberAnim.Dispose();
		MetagameHelper.Inst.Menu = MetagameHelper.MenuStatus.NotInMenu;
		yield return null;
	}

	private void GiveReward(int rewardIndex, int riggedExtraAmount, int pileOfGearIndex)
	{
		switch (rewardIndex)
		{
		case 3:
			Purchase.Inst.EmergencyBoosters++;
			FlurryHelper.Inst.tapGameBubblesEarned++;
			break;
		case 0:
			Purchase.Inst.EarnGears(bigPileOfGearsAmount[pileOfGearIndex] + riggedExtraAmount, true, false, false, false);
			FlurryHelper.Inst.tapGameGearsEarned += bigPileOfGearsAmount[pileOfGearIndex];
			break;
		case 1:
			Purchase.Inst.BumperBlaster++;
			FlurryHelper.Inst.tapGameBlastersEarned++;
			break;
		case 2:
			Purchase.Inst.BumperBooster++;
			FlurryHelper.Inst.tapGameBoostersEarned++;
			break;
		case 4:
			Purchase.Inst.EarnGears(1, true, false, false, false);
			FlurryHelper.Inst.tapGameGearsEarned++;
			break;
		case 5:
			Purchase.Inst.EarnGears(smallPileOfGearsAmount[pileOfGearIndex], true, false, false, false);
			FlurryHelper.Inst.tapGameGearsEarned += smallPileOfGearsAmount[pileOfGearIndex];
			break;
		case 6:
			CordyStatus.Inst.EarnTapChanceGameToken(1);
			FlurryHelper.Inst.tapGameTokensEarned++;
			break;
		}
	}

	private int RandomizeReward()
	{
		if (tapGameRewards != null && tapGameRewards.Length > 0)
		{
			float num = UnityEngine.Random.Range(0f, 100f);
			float num2 = 0f;
			float num3 = 0f;
			for (int i = 0; i < tapGameRewards.Length; i++)
			{
				num3 += tapGameRewards[i].rewardChance;
				if (num >= num2 && num <= num3)
				{
					return i;
				}
				num2 += tapGameRewards[i].rewardChance;
			}
		}
		return -1;
	}

	private void RandomizeRouletteSFX()
	{
		for (int i = 0; i < rouletteSFX.Length; i++)
		{
			rouletteSFX[i] = Mathf.Floor(UnityEngine.Random.Range(1f, 2f) * 4f) / 4f;
		}
	}

	private IEnumerator DoCordyWalkLeft()
	{
		MetagameHelper.Inst.Menu = MetagameHelper.MenuStatus.TapGameMenu;
		yield return WaitTimer.Wait(1f);
		CordyFX cordyfx = Cordy.Inst.GetComponentInChildren<CordyFX>();
		Cordy.Inst.Body.isKinematic = false;
		while (Cordy.Inst.Body.position.x + Cordy.Inst.Body.velocity.x * 0.125f > -1.5f)
		{
			if (Cordy.Inst.Body.position.x < -1.5f)
			{
				Cordy.Inst.Body.position = new Vector3(-1.5f, 0f, 0f);
				Cordy.Inst.Root.position = new Vector3(-1.5f, 0f, 0f);
			}
			Cordy.Inst.inputDirection = Cordy.InputDirection.Left;
			Cordy.Inst.inputDirectionAnalog = -1f;
			yield return null;
		}
		Cordy.Inst.inputDirection = Cordy.InputDirection.None;
		Cordy.Inst.inputDirectionAnalog = 0f;
		while (Cordy.Inst.Body.velocity.x > 0.1f && Cordy.Inst.Body.position.x < -1.5f)
		{
			if (Cordy.Inst.Body.position.x < -1.5f)
			{
				Cordy.Inst.Body.position = new Vector3(-1.5f, 0f, 0f);
				Cordy.Inst.Root.position = new Vector3(-1.5f, 0f, 0f);
			}
			yield return null;
		}
		Vector3 targetPos = new Vector3(0f, 0f, 2.2f);
		Vector3 localDiff = Cordy.Inst.Root.InverseTransformDirection(targetPos - Cordy.Inst.Root.position);
		localDiff.y = 0f;
		Cordy.Inst.Rig.SetRotorTarget(Vector3.zero, Quaternion.LookRotation(localDiff));
		yield return WaitTimer.Wait(2f);
		Cordy.Inst.Rig.Player.BlendTo("amazed");
	}

	private IEnumerator DoCordyForwardDance(bool excitingPrize)
	{
		Vector3 targetPos = new Vector3(0f, 0f, Camera.main.transform.position.z);
		Vector3 localDiff = Cordy.Inst.Root.InverseTransformDirection(targetPos - Cordy.Inst.Root.position);
		localDiff.y = 0f;
		if (excitingPrize)
		{
			Cordy.Inst.Rig.SetRotorTarget(Vector3.zero, Quaternion.LookRotation(localDiff));
		}
		yield return WaitTimer.Wait(0.5f);
		string danceAnim = "dance";
		danceAnim += UnityEngine.Random.Range(1, 3);
		if (!excitingPrize)
		{
			danceAnim = "Move";
		}
		Cordy.Inst.Rig.Player.BlendTo(danceAnim);
		yield return WaitTimer.Wait(2f);
		targetPos = new Vector3(0f, 0f, 2.2f);
		localDiff = Cordy.Inst.Root.InverseTransformDirection(targetPos - Cordy.Inst.Root.position);
		localDiff.y = 0f;
		Cordy.Inst.Rig.SetRotorTarget(Vector3.zero, Quaternion.LookRotation(localDiff));
		yield return WaitTimer.Wait(1f);
		Cordy.Inst.Rig.Player.BlendTo("amazed");
	}
}
