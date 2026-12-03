using System.Collections;
using UnityEngine;

public class AchievementList : MonoBehaviour
{
	private const int kAchievementTrackAppear = 0;

	private const int kAchievementTrackLoop = 1;

	private const int kAchievementTrackPress = 2;

	private const int kAchievementTrackRelease = 3;

	private const int kAchievementTrackVanish = 4;

	private const float kSlotOffset = 230f;

	public Anim achievementPrefab;

	public Anim iconPrefab;

	public Color tintAchievementIcon = new Color32(32, 77, 141, 109);

	public Color tintAchievementBackground = new Color32(92, 102, 118, byte.MaxValue);

	public Color tintAchievementBackgroundDisabled = new Color32(32, 77, 141, byte.MaxValue);

	public CoroutineHandle ShowAchievements()
	{
		return UpdateMgr.Inst.StartSequence(null, DoAchievements(), SequenceType.RealTime, true);
	}

	private IEnumerator DoAchievements()
	{
		Memory.ReleaseUnused();
		NewDialog.EnableSpinner(true);
		Anim anim = SceneHelper.Duplicate(achievementPrefab);
		anim.EnableRendering(false);
		AnimLayer slot0Layer = anim["panel_achievement"];
		Transform template = slot0Layer.Root;
		GameObject sliderGO = new GameObject("slider");
		Transform slider = sliderGO.transform;
		slider.parent = template.parent;
		slider.localPosition = Vector3.zero;
		slider.localRotation = Quaternion.identity;
		slider.localScale = Vector3.one;
		template.parent = slider;
		Anim icons = SceneHelper.Duplicate(iconPrefab);
		icons.EnableRendering(false);
		RescaleScreenFX scaler = icons.GetComponentInChildren<RescaleScreenFX>();
		scaler.xAnchor = RescaleScreenFX.XAnchor.Center;
		scaler.yAnchor = RescaleScreenFX.YAnchor.Center;
		GameObject goFollower = new GameObject("Follower");
		Follower follower = goFollower.AddComponent<Follower>();
		Transform transFollower = goFollower.transform;
		transFollower.parent = scaler.transform;
		transFollower.localPosition = Vector3.zero;
		transFollower.localRotation = Quaternion.identity;
		transFollower.localScale = Vector3.one;
		icons["base"].transform.parent = transFollower;
		Achievement.Data[] data = Achievement.Inst.DB;
		AchievementSlot[] slots = new AchievementSlot[data.Length];
		for (int i = 0; i < data.Length; i++)
		{
			if (i == 0)
			{
				GameObject go = new GameObject("slot0");
				Transform trans = go.transform;
				trans.parent = template.parent;
				trans.localPosition = Vector3.zero;
				trans.localRotation = Quaternion.identity;
				trans.localScale = Vector3.one;
				template.parent = trans;
				slots[0] = go.AddComponent<AchievementSlot>();
				slots[0].description = slot0Layer.FindTextField("txt_achievementDiscription");
				slots[0].title = slot0Layer.FindTextField("txt_achievementTitle");
				follower.target = slider;
				follower.offset = new Vector3(264.65f, -222f - 230f * (float)i, 0f);
				follower.doNotFollow = true;
				slots[0].icons = follower.GetComponentsInChildren<Sprite>();
				slots[0].follower = follower;
				slots[0].panel = slots[0].GetComponentInChildren<Sprite>();
			}
			else
			{
				Transform trans2 = SceneHelper.Duplicate(slots[0].transform);
				trans2.gameObject.name = "slot" + i;
				trans2.parent = slider;
				trans2.localPosition = new Vector3(0f, -230f * (float)i, 0f);
				trans2.localRotation = Quaternion.identity;
				trans2.localScale = Vector3.one;
				slots[i] = trans2.GetComponent<AchievementSlot>();
				Transform dupFollower = SceneHelper.Duplicate(transFollower);
				dupFollower.gameObject.name = "Follower" + i;
				dupFollower.parent = transFollower.parent;
				dupFollower.localPosition = Vector3.zero;
				dupFollower.localRotation = Quaternion.identity;
				dupFollower.localScale = Vector3.one;
				Follower follower2 = dupFollower.GetComponent<Follower>();
				follower2.target = slider;
				follower2.offset = new Vector3(264.65f, -222f - 230f * (float)i, 0f);
				follower2.doNotFollow = true;
				slots[i].icons = dupFollower.GetComponentsInChildren<Sprite>();
				slots[i].follower = follower2;
				slots[i].panel = slots[i].GetComponentInChildren<Sprite>();
			}
			yield return null;
			yield return null;
			yield return null;
		}
		for (int j = 0; j < slots.Length; j++)
		{
			if (slots[j].panel != null && data[j].state == Achievement.State.Locked)
			{
				slots[j].panel.modColor = tintAchievementBackgroundDisabled;
				slots[j].title.modColor = tintAchievementBackgroundDisabled;
				slots[j].description.modColor = tintAchievementBackgroundDisabled;
			}
		}
		anim.Batch.Reinitialize();
		icons.Batch.Reinitialize();
		anim.EnableRendering(false);
		icons.EnableRendering(false);
		yield return null;
		for (int k = 0; k < slots.Length; k++)
		{
			slots[k].title.maxWidth = 300f;
			slots[k].title.ForceTextOutlineColor();
			slots[k].title.DrawLocalizedText(data[k].Title);
			slots[k].description.maxLines = 3;
			slots[k].description.width = 300f;
			slots[k].description.ForceTextOutlineColor();
			slots[k].description.DrawLocalizedText(data[k].Description);
			yield return null;
		}
		NewDialog.EnableSpinner(false);
		while (NewDialog.IsShowingSpin)
		{
			yield return null;
		}
		yield return null;
		anim.PlayTrack(0, 1f, LoopType.Clamp);
		anim.EnableRendering(true);
		while (!anim.AtEnd)
		{
			yield return null;
		}
		icons.PlayTrack(0, 1f, LoopType.Clamp);
		yield return null;
		icons.EnableRendering(true);
		for (int l = 0; l < slots.Length; l++)
		{
			for (int m = 0; m < slots[l].icons.Length; m++)
			{
				if (slots[l].icons[m].gameObject.name != "base")
				{
					if (slots[l].icons[m].gameObject.name != data[l].InGameImage.ToString())
					{
						slots[l].icons[m].visible = false;
					}
					else if (data[l].state == Achievement.State.Locked)
					{
						slots[l].icons[m].modColor = tintAchievementIcon;
					}
				}
				else if (data[l].state == Achievement.State.Locked)
				{
					slots[l].icons[m].modColor = tintAchievementBackground;
				}
			}
		}
		anim.PlayTrack(1, 1f, LoopType.Loop);
		UIButtonInfo btn_back = new UIButtonInfo(anim["btn_back"], 2, 3, 0.2f, 0.4f, 0.2f, 0.1f);
		UIButtonInfo[] buttons = new UIButtonInfo[1] { btn_back };
		SelectableButtonInfo select_btn_back = UIButtonInfo.CreateSelectableInfo(btn_back);
		SelectableButtonInfo[] selectInfos = new SelectableButtonInfo[1] { select_btn_back };
		SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_back);
		float slideSpeed = 0f;
		ChainOfCommand.Callback touchCb = UIButtonInfo.MakeTouchCallback(buttons);
		ChainOfCommand.Callback customTouchCb = (TouchRef touchRef) =>
		{
			Vector2 normalizedPosition = touchRef.NormalizedPosition;
			float slidePrevY = normalizedPosition.y;
			if (0.15f < normalizedPosition.x && normalizedPosition.x < 0.85f)
			{
				touchRef.onMove += (TouchRef touchRef2) =>
				{
					Vector2 normalizedPosition2 = touchRef2.NormalizedPosition;
					float num = normalizedPosition2.y - slidePrevY;
					slidePrevY = normalizedPosition2.y;
					slideSpeed = num * anim.Batch.canvasHeight / RealTime.DeltaTime;
				};
				return false;
			}
			return true;
		};
		InputMgr.Inst.onTouchBegin.Subscribe(touchCb, 20048, string.Empty);
		InputMgr.Inst.onTouchBegin.Subscribe(customTouchCb, 20047, string.Empty);
		float slidePos = 0f;
		float slidePosMax = 230f * (float)(slots.Length - 2);
		float slideCurrentSpeed = 0f;
		if (slidePosMax < 0f)
		{
			slidePosMax = 0f;
		}
		while (true)
		{
			slideSpeed = 0f;
			yield return null;
			if (ButtonMgr.Inst.pauseButton.IsJustPressed || ButtonMgr.Inst.cancelButton.IsJustPressed)
			{
				btn_back.clicked = true;
				yield return UpdateMgr.Inst.StartSequence(base.gameObject, btn_back.DoFakePress(), SequenceType.RealTime, true);
			}
			if (btn_back.clicked)
			{
				break;
			}
			if (ButtonMgr.Inst.downButton.IsPressed)
			{
				slideSpeed = 400f;
			}
			else if (ButtonMgr.Inst.upButton.IsPressed)
			{
				slideSpeed = -400f;
			}
			slideCurrentSpeed = Ease.Towards(slideCurrentSpeed, slideSpeed * 2f, 0.9f, RealTime.DeltaTime);
			if (slideCurrentSpeed < 0f && slidePos < 230f)
			{
				slideCurrentSpeed *= 0.98f;
			}
			if (slideCurrentSpeed > 0f && slidePos > slidePosMax - 230f)
			{
				slideCurrentSpeed *= 0.98f;
			}
			if (MathUtil.Abs(slideCurrentSpeed) > 0.0001f)
			{
				slidePos += slideCurrentSpeed * RealTime.DeltaTime;
				if (slidePos < 0f)
				{
					slidePos = 0f;
				}
				if (slidePos > slidePosMax)
				{
					slidePos = slidePosMax;
				}
				Vector3 localPosition = (slider.localPosition = new Vector3(0f, slidePos, 0f));
				anim.Batch.MarkDirty();
				icons.Batch.MarkDirty();
				for (int i2 = 0; i2 < slots.Length; i2++)
				{
					slots[i2].follower.Set(localPosition);
				}
			}
			if (!FlurryHelper.Inst.achievementsScrolled && slideSpeed > 0f)
			{
				FlurryHelper.Inst.achievementsScrolled = true;
			}
		}
		FlurryHelper.Inst.flurryLogEvent("Achievements_Back", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.CurrentHeight(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.AchievementsEarned(), FlurryHelper.Inst.AchievementsScrolled()));
		Jukebox.Inst.PlaySFX("SFX_CS_ButtonBack");
		InputMgr.Inst.onTouchBegin.Unsubscribe(customTouchCb);
		InputMgr.Inst.onTouchBegin.Unsubscribe(touchCb);
		anim.PlayTrack(4, 1f, LoopType.Clamp);
		icons.PlayTrack(0, -1f, LoopType.Clamp);
		while (!anim.AtEnd)
		{
			yield return null;
		}
		Object.Destroy(anim.gameObject);
		Object.Destroy(icons.gameObject);
		Memory.ReleaseUnused();
	}
}
