using System;
using UnityEngine;

internal class LevelSelectView
{
	private const int numLevels = 27;

	private LevelSlotView[] slots;

	private TextField txt_starNum;

	private AnimLayer continueLayer;

	private AnimLayer settingsLayer;

	private Sprite btn_buyFullGame;

	private Sprite btn_customize;

	private Sprite btn_introMovie;

	private AnimLayer buyButtonLayer;

	private AnimLayer costumeButtonLayer;

	private AnimLayer quitLayer;

	private Sprite[] map_star_complete_lvN;

	private Sprite[] map_star_empty_lvN;

	private Sprite[] map_planet_lvNLitUp;

	public SelectableButtonInfo[] selectInfos;

	public SelectableButtonInfo select_btn_continue;

	public SelectableButtonInfo select_btn_setting;

	public SelectableButtonInfo select_btn_buyFullGame;

	public SelectableButtonInfo select_btn_customize;

	public SelectableButtonInfo select_btn_introMovie;

	public SelectableButtonInfo select_btn_quit;

	public UIButtonInfo[] buttons;

	public UIButtonInfo uibtn_continue;

	public UIButtonInfo uibtn_setting;

	public UIButtonInfo uibtn_buyFullGame;

	public UIButtonInfo uibtn_customize;

	public UIButtonInfo uibtn_introMovie;

	public UIButtonInfo uibtn_quit;

	public LevelSelectView(Anim ui)
	{
		slots = new LevelSlotView[27];
		for (int i = 0; i < 26; i++)
		{
			string strIndex = string.Format("{0:00}", i + 1);
			slots[i] = new LevelSlotView(ui, strIndex);
		}
		slots[26] = new LevelSlotView(ui, "Final");
		txt_starNum = ui["txt_starNum"].KeyTextField;
		settingsLayer = ui["UI_setting"];
		continueLayer = ui["UI_continue"];
		buyButtonLayer = ui["btn_buyFullGame"];
		btn_buyFullGame = buyButtonLayer.KeySprite;
		costumeButtonLayer = ui["btn_customize"];
		btn_customize = costumeButtonLayer.KeySprite;
		btn_introMovie = ui["btn_cordyIntroAnim"].KeySprite;
		quitLayer = ui["UI_quit"];
		ui["UI_setting1"].KeySprite.visible = false;
		AnimLayer animLayer = ui["map_wholePlanet"];
		map_star_complete_lvN = new Sprite[4]
		{
			animLayer.FindSprite("map_star_complete_lv1"),
			animLayer.FindSprite("map_star_complete_lv2"),
			animLayer.FindSprite("map_star_complete_lv3"),
			animLayer.FindSprite("map_star_complete_lv4")
		};
		map_planet_lvNLitUp = new Sprite[4]
		{
			animLayer.FindSprite("map_planet_lv1LitUp"),
			animLayer.FindSprite("map_planet_lv2LitUp"),
			animLayer.FindSprite("map_planet_lv3LitUp"),
			animLayer.FindSprite("map_planet_lv4LitUp")
		};
		map_star_empty_lvN = new Sprite[4]
		{
			animLayer.FindSprite("map_star_empty_lv1"),
			animLayer.FindSprite("map_star_empty_lv2"),
			animLayer.FindSprite("map_star_empty_lv3"),
			animLayer.FindSprite("map_star_empty_lv4")
		};
		uibtn_continue = new UIButtonInfo(continueLayer, 0.25f, 0.4f);
		uibtn_setting = new UIButtonInfo(settingsLayer, 0.25f, 0.4f);
		uibtn_buyFullGame = new UIButtonInfo(buyButtonLayer, 0f, 0.1f);
		uibtn_customize = new UIButtonInfo(costumeButtonLayer, 0.1f, 0.1f);
		uibtn_introMovie = new UIButtonInfo(ui["btn_cordyIntroAnim"], 0f, 0f);
		uibtn_quit = new UIButtonInfo(quitLayer, 0.25f, 0.25f);
		UIButtonInfo[] array = new UIButtonInfo[6] { uibtn_setting, uibtn_continue, uibtn_buyFullGame, uibtn_customize, uibtn_introMovie, uibtn_quit };
		UIButtonInfo[] array2 = new UIButtonInfo[27];
		for (int j = 0; j < 27; j++)
		{
			array2[j] = slots[j].uiButton;
		}
		buttons = new UIButtonInfo[array.Length + array2.Length];
		Array.Copy(array, 0, buttons, 0, array.Length);
		Array.Copy(array2, 0, buttons, array.Length, array2.Length);
		select_btn_continue = uibtn_continue.CreateSelectableInfoFromUIInfo();
		select_btn_setting = uibtn_setting.CreateSelectableInfoFromUIInfo();
		select_btn_buyFullGame = uibtn_buyFullGame.CreateSelectableInfoFromUIInfo();
		select_btn_customize = uibtn_customize.CreateSelectableInfoFromUIInfo();
		select_btn_introMovie = uibtn_introMovie.CreateSelectableInfoFromUIInfo();
		select_btn_quit = uibtn_quit.CreateSelectableInfoFromUIInfo();
		SelectableButtonInfo[] array3 = new SelectableButtonInfo[6] { select_btn_continue, select_btn_setting, select_btn_buyFullGame, select_btn_customize, select_btn_introMovie, select_btn_quit };
		SelectableButtonInfo[] array4 = new SelectableButtonInfo[27];
		for (int k = 0; k < 27; k++)
		{
			array4[k] = array2[k].CreateSelectableInfoFromUIInfo();
			array4[k].excludeSprite = array4[k].layer.FindSprite("map_blueLine");
		}
		select_btn_continue.right = select_btn_quit;
		select_btn_continue.right2 = select_btn_setting;
		select_btn_continue.left = array4[18];
		select_btn_continue.up = array4[15];
		select_btn_customize.left = array4[11];
		select_btn_customize.down = array4[13];
		select_btn_buyFullGame.left = array4[11];
		select_btn_buyFullGame.down = array4[13];
		select_btn_setting.right = array4[25];
		select_btn_setting.left = select_btn_quit;
		select_btn_setting.left2 = select_btn_continue;
		select_btn_setting.up = select_btn_quit;
		select_btn_setting.up2 = array4[2];
		select_btn_quit.left = select_btn_continue;
		select_btn_quit.right = select_btn_setting;
		select_btn_quit.up = array4[2];
		select_btn_quit.down = select_btn_setting;
		select_btn_introMovie.left = array4[5];
		select_btn_introMovie.up = array4[6];
		select_btn_introMovie.down = array4[26];
		select_btn_introMovie.down2 = array4[23];
		select_btn_introMovie.right = array4[26];
		select_btn_introMovie.right2 = array4[12];
		array4[0].left = array4[13];
		array4[0].down = array4[1];
		array4[0].right = array4[5];
		array4[1].left = array4[14];
		array4[1].down = array4[2];
		array4[1].right = array4[4];
		array4[1].up = array4[0];
		array4[2].left = array4[15];
		array4[2].down = select_btn_quit;
		array4[2].down2 = select_btn_setting;
		array4[2].right = array4[3];
		array4[2].up = array4[1];
		array4[3].left = array4[2];
		array4[3].down = array4[25];
		array4[3].right = array4[16];
		array4[3].up = array4[4];
		array4[4].left = array4[1];
		array4[4].down = array4[3];
		array4[4].right = select_btn_introMovie;
		array4[4].up = array4[5];
		array4[5].left = array4[0];
		array4[5].down = array4[4];
		array4[5].right = select_btn_introMovie;
		array4[5].up = array4[6];
		array4[6].left = array4[5];
		array4[6].down = select_btn_introMovie;
		array4[6].right = array4[7];
		array4[7].left = array4[6];
		array4[7].down = select_btn_introMovie;
		array4[7].right = array4[8];
		array4[8].left = array4[7];
		array4[8].down = array4[26];
		array4[8].down2 = array4[22];
		array4[8].right = array4[9];
		array4[9].left = array4[8];
		array4[9].down = array4[26];
		array4[9].down2 = array4[21];
		array4[9].right = array4[10];
		array4[10].left = array4[9];
		array4[10].down = array4[20];
		array4[10].right = array4[11];
		array4[11].left = array4[10];
		array4[11].down = array4[12];
		array4[11].right = array4[12];
		array4[11].up = select_btn_customize;
		array4[11].up2 = select_btn_buyFullGame;
		array4[12].left = array4[11];
		array4[12].down = array4[17];
		array4[12].right = array4[13];
		array4[12].up = array4[11];
		array4[13].left = array4[12];
		array4[13].down = array4[14];
		array4[13].right = array4[0];
		array4[13].up = select_btn_customize;
		array4[13].up2 = select_btn_buyFullGame;
		array4[14].left = array4[17];
		array4[14].down = array4[15];
		array4[14].right = array4[1];
		array4[14].up = array4[13];
		array4[15].left = array4[16];
		array4[15].down = select_btn_continue;
		array4[15].right = array4[2];
		array4[15].up = array4[14];
		array4[16].left = array4[17];
		array4[16].down = array4[18];
		array4[16].right = array4[15];
		array4[16].up = array4[17];
		array4[17].left = array4[26];
		array4[17].left2 = array4[18];
		array4[17].down = array4[16];
		array4[17].right = array4[14];
		array4[17].up = array4[12];
		array4[18].left = array4[19];
		array4[18].down = select_btn_continue;
		array4[18].right = select_btn_continue;
		array4[18].up = array4[16];
		array4[19].left = array4[20];
		array4[19].right = array4[18];
		array4[19].up = array4[16];
		array4[20].left = array4[21];
		array4[20].right = array4[19];
		array4[20].up = array4[10];
		array4[21].left = array4[22];
		array4[21].right = array4[20];
		array4[21].up = array4[26];
		array4[21].up2 = array4[9];
		array4[22].left = array4[23];
		array4[22].right = array4[21];
		array4[22].up = array4[26];
		array4[22].up2 = array4[8];
		array4[23].left = array4[24];
		array4[23].right = array4[22];
		array4[23].up = select_btn_introMovie;
		array4[24].left = array4[25];
		array4[24].right = array4[23];
		array4[24].up = select_btn_introMovie;
		array4[25].left = select_btn_setting;
		array4[25].down = select_btn_setting;
		array4[25].right = array4[24];
		array4[25].up = array4[26];
		array4[25].up2 = array4[3];
		array4[26].left = select_btn_introMovie;
		array4[26].right = array4[17];
		array4[26].up = select_btn_introMovie;
		array4[26].down = array4[25];
		selectInfos = new SelectableButtonInfo[array3.Length + array4.Length];
		Array.Copy(array3, 0, selectInfos, 0, array3.Length);
		Array.Copy(array4, 0, selectInfos, array3.Length, array4.Length);
	}

	public LevelData GetDataIfClickedAndSetToUnclicked()
	{
		for (int i = 0; i < slots.Length; i++)
		{
			if (slots[i].uiButton.clicked)
			{
				slots[i].uiButton.clicked = false;
				if (slots[i].interactible)
				{
					slots[i].OnClicked();
					return slots[i].levelData;
				}
			}
		}
		return null;
	}

	public void AnimateTouchedContinue()
	{
		continueLayer.trackOverride = 1;
		continueLayer.OverridePlay();
	}

	public void AnimateTouchedSettings()
	{
		settingsLayer.trackOverride = 1;
		settingsLayer.OverridePlay();
	}

	public void AnimateTouchedQuit()
	{
		quitLayer.trackOverride = 1;
		quitLayer.OverridePlay();
	}

	public void AnimateTouchedBuy()
	{
		buyButtonLayer.trackOverride = 1;
		buyButtonLayer.OverridePlay();
	}

	public void AnimateTouchedCostume()
	{
		costumeButtonLayer.trackOverride = 1;
		costumeButtonLayer.OverridePlay();
	}

	public void RefreshHub()
	{
		LevelDatabase inst = LevelDatabase.Inst;
		if (inst == null || inst.hubData == null)
		{
			return;
		}
		LevelData currentLevelData = MetagameHelper.Inst.GetCurrentLevelData();
		LevelData levelData = LevelDatabase.GetNextLevelData();
		bool flag = false;
		if (levelData != null)
		{
			SaveManager.DataV2.LevelRecord levelRecord = SaveManager.Inst.GetLevelRecord(levelData.levelName);
			if (levelRecord != null && levelRecord.completed)
			{
				flag = true;
			}
		}
		bool flag2 = !(MetagameHelper.loadedLevelName == "Title") && MetagameHelper.Inst.Status != MetagameHelper.FlowStatus.CustomOutro;
		if (levelData == currentLevelData || flag)
		{
			levelData = null;
		}
		int num = 0;
		int num2 = slots.Length;
		int num3 = 0;
		int num4 = 0;
		bool flag3 = true;
		int num5 = inst.hubData.Length;
		for (int i = 0; i < num5; i++)
		{
			if (num >= num2)
			{
				break;
			}
			HubData hubData = inst.hubData[i];
			bool flag4 = false;
			int num6 = hubData.innerLevels.Length;
			int num7 = 0;
			int num8 = 0;
			bool visible = false;
			for (int j = 0; j < num6; j++)
			{
				if (num >= num2)
				{
					break;
				}
				string text = hubData.innerLevels[j];
				if (levelData != null && text == levelData.levelName)
				{
					flag4 = true;
					flag3 = false;
				}
				int num9 = slots[num++].SetLevel(text, levelData, currentLevelData);
				num3 += num9;
				num7 += num9;
				num4 += 3;
				num8 += 3;
				visible = num9 != 0;
			}
			if (i < map_planet_lvNLitUp.Length && map_planet_lvNLitUp[i] != null)
			{
				map_planet_lvNLitUp[i].visible = visible;
			}
			if (i < map_star_complete_lvN.Length)
			{
				if (map_star_complete_lvN[i] != null)
				{
					map_star_complete_lvN[i].visible = num7 == num8;
				}
				if (map_star_empty_lvN[i] != null)
				{
					map_star_empty_lvN[i].modColor = ((!flag4 && !flag3) ? new Color(0.5f, 0.5f, 0.5f) : Color.white);
				}
				if (num7 == num8)
				{
					num3++;
				}
				num4++;
			}
		}
		if (txt_starNum != null)
		{
			txt_starNum.DrawText(string.Format("{0} / {1}", num3, num4));
		}
		if ((flag2 && levelData == null) || (!flag && !flag2))
		{
			continueLayer.trackOverride = 2;
			continueLayer.OverrideLoopForever();
		}
		bool flag5 = SaveManager.Inst.HasPurchasedFullGame();
		btn_buyFullGame.visible = !flag5;
		btn_customize.visible = flag5;
	}

	public void Update()
	{
		for (int i = 0; i < slots.Length; i++)
		{
			slots[i].Update();
		}
	}
}
