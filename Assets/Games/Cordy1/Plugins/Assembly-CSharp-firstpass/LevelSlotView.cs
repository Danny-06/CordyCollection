using UnityEngine;

internal struct LevelSlotView
{
	public LevelData levelData;

	public AnimLayer doorLayer;

	private Sprite map_levelDoor;

	private Sprite map_Locked;

	private Sprite map_doorNumber;

	private Sprite map_cordyHead;

	private Sprite map_blueLine;

	private Sprite map_star1;

	private Sprite map_star2;

	private Sprite map_star3;

	public UIButtonInfo uiButton;

	public bool interactible;

	private bool purchased;

	public LevelSlotView(Anim ui, string strIndex)
	{
		doorLayer = ui["icon_door" + strIndex];
		map_levelDoor = doorLayer.FindSprite("map_levelDoor");
		map_Locked = doorLayer.FindSprite("map_Locked");
		map_doorNumber = doorLayer.FindSprite("map_doorNumber");
		map_cordyHead = doorLayer.FindSprite("map_cordyHead");
		map_blueLine = doorLayer.FindSprite("map_blueLine");
		map_star1 = doorLayer.FindSprite("map_star_completion");
		map_star2 = doorLayer.FindSprite("map_star_collection");
		map_star3 = doorLayer.FindSprite("map_star_speed");
		if (map_levelDoor == null)
		{
			map_levelDoor = doorLayer.FindSprite("map_planetCore");
		}
		interactible = false;
		purchased = false;
		levelData = null;
		uiButton = new UIButtonInfo(doorLayer, 0f, 0f);
		SetNone();
	}

	public void OnClicked()
	{
		if (!doorLayer.trackOverride.HasValue || (int)doorLayer.trackOverride != 2)
		{
			doorLayer.trackOverride = 2;
			doorLayer.OverridePlayAtRate(1.5f);
		}
	}

	public void RefreshVisibility(bool star1 = false, bool star2 = false, bool star3 = false, bool isCurrent = false)
	{
		Color modColor = ((!interactible) ? new Color(0.5f, 0.5f, 0.5f) : Color.white);
		bool flag = !interactible && map_Locked == null;
		if (map_levelDoor != null)
		{
			map_levelDoor.visible = purchased && !flag;
			map_levelDoor.modColor = modColor;
		}
		if (map_doorNumber != null)
		{
			map_doorNumber.visible = purchased && !flag;
			map_doorNumber.modColor = modColor;
		}
		if (map_Locked != null)
		{
			map_Locked.visible = !purchased;
			map_Locked.modColor = modColor;
		}
		if (map_cordyHead != null)
		{
			map_cordyHead.visible = isCurrent;
		}
		if (map_blueLine != null)
		{
			map_blueLine.visible = star1;
		}
		if (map_star1 != null)
		{
			map_star1.visible = star1;
		}
		if (map_star2 != null)
		{
			map_star2.visible = star2;
		}
		if (map_star3 != null)
		{
			map_star3.visible = star3;
		}
		uiButton.nonLayer = ((!(map_levelDoor == null) && (map_levelDoor.visible || !(map_Locked != null) || !map_Locked.visible)) ? map_levelDoor : map_Locked);
	}

	public void SetNone()
	{
		interactible = false;
		purchased = false;
		levelData = null;
		RefreshVisibility();
	}

	public int SetLevel(string levelId, LevelData highlightLevel = null, LevelData currentLevel = null)
	{
		purchased = true;
		interactible = true;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		if (levelId != null)
		{
			levelData = LevelDatabase.Inst[levelId];
			if (levelData != null)
			{
				if (levelData == highlightLevel)
				{
					doorLayer.trackOverride = 2;
					doorLayer.OverrideLoopForever();
				}
				if (levelData == currentLevel)
				{
					flag4 = true;
				}
				SaveManager.DataV2.LevelRecord levelRecord = SaveManager.Inst.GetLevelRecord(levelId);
				if (levelRecord != null)
				{
					purchased = levelRecord.IsPurchased();
					interactible = levelRecord.IsReached() || flag4;
					if (interactible)
					{
						flag = levelRecord.completed;
						flag2 = levelRecord.gearBeated;
						flag3 = levelRecord.timeBeated;
					}
				}
			}
		}
		RefreshVisibility(flag, flag2, flag3, flag4);
		return (flag ? 1 : 0) + (flag2 ? 1 : 0) + (flag3 ? 1 : 0);
	}

	public void Update()
	{
		if (map_cordyHead != null && map_cordyHead.visible)
		{
			map_cordyHead.mRoot.localRotation = Quaternion.AngleAxis(Mathf.Sin(Time.realtimeSinceStartup * 7f) * 20f, new Vector3(0f, 0f, 1f));
		}
	}
}
