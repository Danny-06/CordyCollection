using System;
using System.Collections;
using UnityEngine;

public class StoreItem : MonoBehaviour
{
	public TextField itemName;

	public TextField itemDescription;

	public TextField iconNumber;

	public TextField buyText;

	public TextField price;

	public Sprite iconGear;

	public Sprite[] levelBg;

	public Sprite[] levelNormal;

	public Sprite[] levelUpgraded;

	public Sprite[] lightActive;

	public Sprite checkMark;

	public Sprite iconNumberBg;

	public Sprite iconBg;

	public Sprite buyBtn;

	public Sprite equipBtn;

	public AnimLayer panel;

	public AnimLayer btn;

	public AnimLayer icons;

	[NonSerialized]
	public Transform root;

	public Purchase.ItemData item;

	[NonSerialized]
	public bool expanded;

	public int index;

	[NonSerialized]
	public StoreUI storeUI;

	[NonSerialized]
	public UIButtonInfo btnIcon;

	[NonSerialized]
	public UIButtonInfo btnAction;

	[NonSerialized]
	public SelectableButtonInfo select_icon;

	[NonSerialized]
	public SelectableButtonInfo select_action;

	[NonSerialized]
	public SpriteBatch batch;

	private AnimLayer[] layers;

	private float mOriginalY;

	private bool mStopIcon;

	private int currentIconNum = -1;

	private static string referralCategory;

	private static string referralEvent;

	public static void SetSpecificReferral(string cat, string ev)
	{
		referralCategory = cat;
		referralEvent = ev;
	}

	public static void ClearSpecificReferral()
	{
		referralCategory = null;
		referralEvent = null;
	}

	private void Awake()
	{
		root = base.transform;
	}

	public void EnableRendering(bool enable)
	{
		for (int i = 0; i < layers.Length; i++)
		{
			layers[i].EnableRendering(enable);
		}
	}

	public void Expand(bool expand)
	{
		if (!expanded)
		{
			if (item.SubCategory == Purchase.ItemSubCategory.Magnet)
			{
				Analytics.Inst.Track1stRun("funnel_1st_magneticTouch_lvl01_open");
			}
			if (item.Category == Purchase.ItemCategory.PowerUps)
			{
				if (item.SubCategory == Purchase.ItemSubCategory.Magnet || item.SubCategory == Purchase.ItemSubCategory.VoltPowerUp || item.SubCategory == Purchase.ItemSubCategory.VoltMagnet || item.SubCategory == Purchase.ItemSubCategory.VoltTokenUpgrade)
				{
					FlurryHelper.Inst.flurryLogEvent("PowerUp_Open", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.DrivenFrom(), FlurryHelper.Inst.TotalPowerUps(), FlurryHelper.Inst.CustomParam("ItemName", item.ID)));
				}
				else
				{
					FlurryHelper.Inst.flurryLogEvent("Consumable_Open", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.DrivenFrom(), FlurryHelper.Inst.TotalPowerUps(), FlurryHelper.Inst.CustomParam("ItemName", item.ID)));
				}
			}
			else if (item.Category == Purchase.ItemCategory.Outfits)
			{
				FlurryHelper.Inst.flurryLogEvent("CostumeColor_Open", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.DrivenFrom(), FlurryHelper.Inst.HeightLastOrCurrentGame(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.LifetimeGames(), FlurryHelper.Inst.ColorsPurchased(), FlurryHelper.Inst.CostumesPurchased(), FlurryHelper.Inst.TotalPowerUps(), FlurryHelper.Inst.GameStartsThisSession(), FlurryHelper.Inst.CustomParam("ItemName", item.ID)));
			}
			else if (item.Category == Purchase.ItemCategory.Gear)
			{
				FlurryHelper.Inst.flurryLogEvent("GetGears_Open", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.DrivenFrom(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.ColorsPurchased(), FlurryHelper.Inst.CostumesPurchased(), FlurryHelper.Inst.TotalPowerUps(), FlurryHelper.Inst.ConsumablesPurchased(), FlurryHelper.Inst.LifetimeGames(), FlurryHelper.Inst.GameStartsThisSession(), FlurryHelper.Inst.CustomParam("ItemName", item.ID)));
			}
			for (int i = 0; i < layers.Length; i++)
			{
				layers[i].trackOverride = 0;
				layers[i].timeOverride = 0f;
				layers[i].OverridePlay();
			}
			expanded = true;
			if (buyBtn.visible || equipBtn.visible)
			{
				UpdateMgr.Inst.StartSequence(base.gameObject, DoButton(), SequenceType.RealTime, true);
			}
		}
		else
		{
			for (int j = 0; j < layers.Length; j++)
			{
				layers[j].trackOverride = 0;
				layers[j].OverrideRewind();
			}
			expanded = false;
		}
	}

	private void Refresh()
	{
		Init();
		GenerateText();
		batch.MarkDirty();
	}

	private IEnumerator DoIconButton()
	{
		btnAction = new UIButtonInfo(btn, 1, 2, 0.1f, 0.2f);
		btnAction.collisionSprite = null;
		select_action = btnAction.CreateSelectableInfo();
		btnIcon = new UIButtonInfo(icons, 1, 1, 0.1f, 0.1f);
		btnIcon.collisionSprite = iconBg;
		select_icon = btnIcon.CreateSelectableInfo();
		select_action.left = select_icon;
		select_icon.right = select_action;
		if (Purchase.Inst.HasCostume(item.ID))
		{
			select_action.collisionSprite = equipBtn;
		}
		UIButtonInfo[] buttons = new UIButtonInfo[1] { btnIcon };
		ChainOfCommand.Callback touchCb = UIButtonInfo.MakeTouchCallback(buttons);
		InputMgr.Inst.onTouchBegin.Subscribe(touchCb, 20030, string.Empty);
		while (!mStopIcon)
		{
			if (btnIcon.clicked)
			{
				btnIcon.clicked = false;
				float y = 0f - iconBg.root.position.y;
				if (y > 180f && y < storeUI.ScreenHeight - 80f)
				{
					storeUI.Expand(index, y);
				}
			}
			yield return null;
		}
		InputMgr.Inst.onTouchBegin.Unsubscribe(touchCb);
	}

	private IEnumerator DoButton()
	{
		UIButtonInfo[] buttons = new UIButtonInfo[1] { btnAction };
		ChainOfCommand.Callback touchCb = UIButtonInfo.MakeTouchCallback(buttons);
		InputMgr.Inst.onTouchBegin.Subscribe(touchCb, 20041, string.Empty);
		bool exit = false;
		while (expanded && !exit)
		{
			if (btnAction.clicked)
			{
				storeUI.waitForStoreItem = true;
				float y = 0f - buyBtn.root.position.y;
				if (y > 160f && y < storeUI.ScreenHeight - 60f)
				{
					if (item.Category == Purchase.ItemCategory.PowerUps)
					{
						Purchase.ItemData currentLevelItem = GetCurrentLevelItem(item);
						if (currentLevelItem.Price > Purchase.Inst.gearCount)
						{
							SetSpecificReferral("prizesPowerups", item.ID + "_getGears");
							bool confirm = false;
							NewDialog.Confirm(Text.Inst["tNotEnoughGears"], Text.Inst["mNotEnoughGears"], Text.Inst["yes"], Text.Inst["no"], DialogIcon.Gear, (bool aconfirm) =>
							{
								confirm = aconfirm;
							});
							while (NewDialog.IsShowing)
							{
								yield return null;
							}
							if (confirm)
							{
								FlurryHelper.Inst.drivenFromNotEnoughGears = item.ID;
								FlurryHelper.Inst.flurryLogEvent("NotEnoughGearDialog", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.CustomParam("Response", "Yes"), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.TotalPowerUps(), FlurryHelper.Inst.Spender(), FlurryHelper.Inst.CostumesPurchased(), FlurryHelper.Inst.ColorsPurchased()));
								storeUI.wantsBuyMoreGears = currentLevelItem.Price - Purchase.Inst.gearCount;
								exit = true;
							}
							else
							{
								FlurryHelper.Inst.flurryLogEvent("NotEnoughGearDialog", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.CustomParam("Response", "No"), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.TotalPowerUps(), FlurryHelper.Inst.Spender(), FlurryHelper.Inst.CostumesPurchased(), FlurryHelper.Inst.ColorsPurchased()));
							}
						}
						else
						{
							Purchase.Inst.EarnGears(-currentLevelItem.Price, true, true, false, true);
							if (item.SubCategory == Purchase.ItemSubCategory.Magnet)
							{
								Purchase.Inst.MagneticTouch = Purchase.Inst.MagneticTouch + 1;
								FlurryHelper.Inst.flurryLogEvent("PowerUps_" + item.ID + "_" + Purchase.Inst.MagneticTouch.ToString() + "_Purchased", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.DrivenFrom()));
							}
							else if (item.SubCategory == Purchase.ItemSubCategory.VoltMagnet)
							{
								Purchase.Inst.VoltMagneticTouch = Purchase.Inst.VoltMagneticTouch + 1;
								FlurryHelper.Inst.flurryLogEvent("PowerUps_" + item.ID + "_" + Purchase.Inst.VoltMagneticTouch.ToString() + "_Purchased", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.DrivenFrom()));
							}
							else if (item.SubCategory == Purchase.ItemSubCategory.VoltPowerUp)
							{
								Purchase.Inst.VoltPowerUp = Purchase.Inst.VoltPowerUp + 1;
								FlurryHelper.Inst.flurryLogEvent("PowerUps_" + item.ID + "_" + Purchase.Inst.VoltPowerUp.ToString() + "_Purchased", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.DrivenFrom()));
							}
							else if (item.SubCategory == Purchase.ItemSubCategory.VoltTokenUpgrade)
							{
								Purchase.Inst.VoltToken = Purchase.Inst.VoltToken + 1;
								FlurryHelper.Inst.flurryLogEvent("PowerUps_" + item.ID + "_" + Purchase.Inst.VoltToken.ToString() + "_Purchased", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.DrivenFrom()));
							}
							else
							{
								if (item.SubCategory == Purchase.ItemSubCategory.BumperBooster)
								{
									Purchase.Inst.BumperBooster += item.Amount;
									if (item.Amount == 1)
									{
										FlurryHelper.Inst.savedData.timesBoosterPurchased++;
									}
									else
									{
										FlurryHelper.Inst.savedData.timesBoosterPackPurchased++;
									}
								}
								else if (item.SubCategory == Purchase.ItemSubCategory.BumperBlaster)
								{
									Purchase.Inst.BumperBlaster += item.Amount;
									if (item.Amount == 1)
									{
										FlurryHelper.Inst.savedData.timesBlasterPurchased++;
									}
									else
									{
										FlurryHelper.Inst.savedData.timesBlasterPackPurchased++;
									}
								}
								else if (item.SubCategory == Purchase.ItemSubCategory.EmergencyBooster)
								{
									Purchase.Inst.EmergencyBoosters += item.Amount;
									if (item.Amount == 1)
									{
										FlurryHelper.Inst.savedData.timesBubblePurchased++;
									}
									else
									{
										FlurryHelper.Inst.savedData.timesBubblePackPurchased++;
									}
								}
								FlurryHelper.Inst.flurryLogEvent("Consumable_" + item.ID + "_Purchased", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.DrivenFrom(), FlurryHelper.Inst.ConsumablesPurchased(), FlurryHelper.Inst.ConsumablesInInventory(), FlurryHelper.Inst.ConsumablesUsedLifetime(), FlurryHelper.Inst.ConsumablesUsedSession(), FlurryHelper.Inst.GameStartsThisSession(), FlurryHelper.Inst.HeightLastOrCurrentGame(), FlurryHelper.Inst.CurrentGears()));
							}
						}
					}
					if (item.Category == Purchase.ItemCategory.Gear)
					{
						if (item.SubCategory == Purchase.ItemSubCategory.LikeUsOnFacebook)
						{
							if (!Purchase.Inst.DidLikeUsOnFacebook)
							{
								Purchase.Inst.DidLikeUsOnFacebook = true;
								Purchase.Inst.EarnGears(item.Amount, true, false, true, false);
								FlurryHelper.Inst.flurryLogEvent("GetGears_LikeUsOnFaceBook_Go", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.DrivenFrom(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.ColorsPurchased(), FlurryHelper.Inst.CostumesPurchased(), FlurryHelper.Inst.TotalPowerUps(), FlurryHelper.Inst.ConsumablesPurchased(), FlurryHelper.Inst.LifetimeGames(), FlurryHelper.Inst.GameStartsThisSession()), true);
							}
							else
							{
								FlurryHelper.Inst.flurryLogEvent("GetGears_LikeUsOnFaceBook_GoAgain", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.DrivenFrom(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.ColorsPurchased(), FlurryHelper.Inst.CostumesPurchased(), FlurryHelper.Inst.TotalPowerUps(), FlurryHelper.Inst.ConsumablesPurchased(), FlurryHelper.Inst.LifetimeGames(), FlurryHelper.Inst.GameStartsThisSession()));
							}
							FlurryHelper.Inst.atFreeGearLink = "LikeUsOnFaceBook";
							Link.GoToFacebook();
						}
						else if (item.SubCategory == Purchase.ItemSubCategory.FreeGearCordy2)
						{
							if (!Purchase.Inst.DidGetFreeGearCordy2)
							{
								Purchase.Inst.DidGetFreeGearCordy2 = true;
								Purchase.Inst.EarnGears(item.Amount, true, false, true, false);
								FlurryHelper.Inst.flurryLogEvent("GetGears_Cordy2_Go", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.DrivenFrom(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.ColorsPurchased(), FlurryHelper.Inst.CostumesPurchased(), FlurryHelper.Inst.TotalPowerUps(), FlurryHelper.Inst.ConsumablesPurchased(), FlurryHelper.Inst.LifetimeGames(), FlurryHelper.Inst.GameStartsThisSession()), true);
							}
							else
							{
								FlurryHelper.Inst.flurryLogEvent("GetGears_Cordy2_GoAgain", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.DrivenFrom(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.ColorsPurchased(), FlurryHelper.Inst.CostumesPurchased(), FlurryHelper.Inst.TotalPowerUps(), FlurryHelper.Inst.ConsumablesPurchased(), FlurryHelper.Inst.LifetimeGames(), FlurryHelper.Inst.GameStartsThisSession()));
							}
							FlurryHelper.Inst.atFreeGearLink = "Cordy2";
							Link.GoToCordy2();
						}
						else if (item.SubCategory == Purchase.ItemSubCategory.FreeGearCordy)
						{
							if (!Purchase.Inst.DidGetFreeGearCordy)
							{
								Purchase.Inst.DidGetFreeGearCordy = true;
								Purchase.Inst.EarnGears(item.Amount, true, false, true, false);
								FlurryHelper.Inst.flurryLogEvent("GetGears_Cordy_Go", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.DrivenFrom(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.ColorsPurchased(), FlurryHelper.Inst.CostumesPurchased(), FlurryHelper.Inst.TotalPowerUps(), FlurryHelper.Inst.ConsumablesPurchased(), FlurryHelper.Inst.LifetimeGames(), FlurryHelper.Inst.GameStartsThisSession()), true);
							}
							else
							{
								FlurryHelper.Inst.flurryLogEvent("GetGears_Cordy_GoAgain", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.DrivenFrom(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.ColorsPurchased(), FlurryHelper.Inst.CostumesPurchased(), FlurryHelper.Inst.TotalPowerUps(), FlurryHelper.Inst.ConsumablesPurchased(), FlurryHelper.Inst.LifetimeGames(), FlurryHelper.Inst.GameStartsThisSession()));
							}
							FlurryHelper.Inst.atFreeGearLink = "Cordy";
							Link.GoToCordy();
						}
						else if (item.SubCategory == Purchase.ItemSubCategory.FreeGearSleepyJack)
						{
							if (!Purchase.Inst.DidGetFreeGearSleepyJack)
							{
								Purchase.Inst.DidGetFreeGearSleepyJack = true;
								Purchase.Inst.EarnGears(item.Amount, true, false, true, false);
								FlurryHelper.Inst.flurryLogEvent("GetGears_SleepyJack_Go", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.DrivenFrom(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.ColorsPurchased(), FlurryHelper.Inst.CostumesPurchased(), FlurryHelper.Inst.TotalPowerUps(), FlurryHelper.Inst.ConsumablesPurchased(), FlurryHelper.Inst.LifetimeGames(), FlurryHelper.Inst.GameStartsThisSession()), true);
							}
							else
							{
								FlurryHelper.Inst.flurryLogEvent("GetGears_SleepyJack_GoAgain", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.DrivenFrom(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.ColorsPurchased(), FlurryHelper.Inst.CostumesPurchased(), FlurryHelper.Inst.TotalPowerUps(), FlurryHelper.Inst.ConsumablesPurchased(), FlurryHelper.Inst.LifetimeGames(), FlurryHelper.Inst.GameStartsThisSession()));
							}
							FlurryHelper.Inst.atFreeGearLink = "SleepyJack";
							Link.GoToSleepyJack();
						}
						else
						{
							FlurryHelper.Inst.flurryLogEvent("GetGears_Buy", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.DrivenFrom(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.ColorsPurchased(), FlurryHelper.Inst.CostumesPurchased(), FlurryHelper.Inst.TotalPowerUps(), FlurryHelper.Inst.ConsumablesPurchased(), FlurryHelper.Inst.LifetimeGames(), FlurryHelper.Inst.GameStartsThisSession(), FlurryHelper.Inst.CustomParam("ItemName", item.ID)));
							bool isPurchaseDone = false;
							bool isPurchased = false;
							int gearCountBeforePurchase = Purchase.Inst.gearCount;
							Delegates.Action<bool> onResult = (bool aresult) =>
							{
								isPurchaseDone = true;
								isPurchased = aresult;
							};
							Purchase.Inst.Buy(item.ID, onResult);
							while (!isPurchaseDone)
							{
								yield return null;
							}
							if (isPurchased)
							{
								FlurryHelper.Inst.RecordGearPackPurchase(item.ID);
								FlurryHelper.Inst.flurryLogEvent("GetGears_" + item.ID + "_Purchased", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.DrivenFrom(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.ColorsPurchased(), FlurryHelper.Inst.CostumesPurchased(), FlurryHelper.Inst.TotalPowerUps(), FlurryHelper.Inst.ConsumablesPurchased(), FlurryHelper.Inst.LifetimeGames(), FlurryHelper.Inst.GameStartsThisSession()));
								Purchase.Inst.SpendMoney(item.Price);
								Purchase.Inst.hasPurchasedAnything = true;
							}
						}
					}
					if (item.Category == Purchase.ItemCategory.Outfits)
					{
						if (Purchase.Inst.HasCostume(item.ID))
						{
							if (item.SubCategory == Purchase.ItemSubCategory.Color)
							{
								if (Purchase.Inst.CurrentColor == item.ID)
								{
									Purchase.Inst.CurrentColor = string.Empty;
								}
								else
								{
									Purchase.Inst.CurrentColor = item.ID;
								}
							}
							else if (Purchase.Inst.CurrentHat == item.ID)
							{
								Purchase.Inst.CurrentHat = string.Empty;
							}
							else
							{
								Purchase.Inst.CurrentHat = item.ID;
							}
						}
						else
						{
							FlurryHelper.Inst.flurryLogEvent("CostumeColor_Buy", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.DrivenFrom(), FlurryHelper.Inst.HeightLastOrCurrentGame(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.LifetimeGames(), FlurryHelper.Inst.ColorsPurchased(), FlurryHelper.Inst.CostumesPurchased(), FlurryHelper.Inst.TotalPowerUps(), FlurryHelper.Inst.GameStartsThisSession(), FlurryHelper.Inst.CustomParam("ItemName", item.ID)));
							if (item.Price > Purchase.Inst.gearCount)
							{
								if (item.SubCategory == Purchase.ItemSubCategory.Color)
								{
									SetSpecificReferral("prizesColors", item.ID + "_getGears");
								}
								else
								{
									SetSpecificReferral("prizesCostumes", item.ID + "_getGears");
								}
								bool confirm2 = false;
								NewDialog.Confirm(Text.Inst["tNotEnoughGears"], Text.Inst["mNotEnoughGears"], Text.Inst["yes"], Text.Inst["no"], DialogIcon.Gear, (bool aconfirm) =>
								{
									confirm2 = aconfirm;
								});
								while (NewDialog.IsShowing)
								{
									yield return null;
								}
								if (confirm2)
								{
									FlurryHelper.Inst.drivenFromNotEnoughGears = item.ID;
									FlurryHelper.Inst.flurryLogEvent("NotEnoughGearDialog", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.CustomParam("Response", "Yes"), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.TotalPowerUps(), FlurryHelper.Inst.Spender(), FlurryHelper.Inst.CostumesPurchased(), FlurryHelper.Inst.ColorsPurchased()));
									storeUI.wantsBuyMoreGears = item.Price - Purchase.Inst.gearCount;
									exit = true;
								}
								else
								{
									FlurryHelper.Inst.flurryLogEvent("NotEnoughGearDialog", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.CustomParam("Response", "No"), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.TotalPowerUps(), FlurryHelper.Inst.Spender(), FlurryHelper.Inst.CostumesPurchased(), FlurryHelper.Inst.ColorsPurchased()));
								}
							}
							else
							{
								Purchase.Inst.EarnGears(-item.Price, true, true, false, true);
								if (item.SubCategory == Purchase.ItemSubCategory.Color)
								{
									FlurryHelper.Inst.flurryLogEvent("Colors_" + item.ID + "_Purchased", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.DrivenFrom(), FlurryHelper.Inst.HeightLastOrCurrentGame(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.LifetimeGames(), FlurryHelper.Inst.ColorsPurchased(), FlurryHelper.Inst.CostumesPurchased(), FlurryHelper.Inst.TotalPowerUps(), FlurryHelper.Inst.GameStartsThisSession()));
									Purchase.Inst.BuyColor(item.ID);
									Purchase.Inst.CurrentColor = item.ID;
								}
								else
								{
									FlurryHelper.Inst.flurryLogEvent("Costumes_" + item.ID + "_Purchased", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.DrivenFrom(), FlurryHelper.Inst.HeightLastOrCurrentGame(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.LifetimeGames(), FlurryHelper.Inst.ColorsPurchased(), FlurryHelper.Inst.CostumesPurchased(), FlurryHelper.Inst.TotalPowerUps(), FlurryHelper.Inst.GameStartsThisSession()));
									Purchase.Inst.BuyHat(item.ID);
									Purchase.Inst.CurrentHat = item.ID;
								}
							}
						}
					}
				}
				Purchase.Inst.Save(true);
				storeUI.waitForStoreItem = false;
				btnAction.clicked = false;
				Refresh();
			}
			yield return null;
		}
		InputMgr.Inst.onTouchBegin.Unsubscribe(touchCb);
	}

	public void Deactivate()
	{
		for (int i = 0; i < layers.Length; i++)
		{
			layers[i].DeactivateOverrides();
		}
		storeUI = null;
		mStopIcon = true;
	}

	public void AfterCreated()
	{
		Sprite[] componentsInChildren = GetComponentsInChildren<Sprite>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].EnableRendering(true);
		}
		Sprite[] componentsInChildren2 = GetComponentsInChildren<Sprite>();
		for (int j = 0; j < componentsInChildren2.Length; j++)
		{
			componentsInChildren2[j].EnableRendering(true);
		}
		mOriginalY = root.localPosition.y;
		layers = GetComponentsInChildren<AnimLayer>();
		for (int k = 0; k < layers.Length; k++)
		{
			if (layers[k].gameObject.name == "txt_itemDescription")
			{
				TextField[] componentsInChildren3 = layers[k].GetComponentsInChildren<TextField>();
				itemDescription = componentsInChildren3[0];
				itemDescription.maxLines = 4;
				itemDescription.ResetShouldHideCounter();
				if (itemDescription.IsHidden)
				{
					itemDescription.Hide(false);
				}
			}
			else if (layers[k].gameObject.name == "panel_itemBkg")
			{
				panel = layers[k];
			}
			else if (layers[k].gameObject.name == "btn_buyEquip")
			{
				btn = layers[k];
				Sprite[] componentsInChildren4 = layers[k].GetComponentsInChildren<Sprite>();
				for (int l = 0; l < componentsInChildren4.Length; l++)
				{
					if (componentsInChildren4[l].gameObject.name == "btn_buy_bkg")
					{
						buyBtn = componentsInChildren4[l];
					}
					else if (componentsInChildren4[l].gameObject.name == "btn_equip_bkg")
					{
						equipBtn = componentsInChildren4[l];
					}
				}
				buyText = layers[k].GetComponentInChildren<TextField>();
				buyText.forceSingleLine = true;
				buyText.maxWidth = 110f;
				buyText.ResetShouldHideCounter();
			}
			else if (layers[k].gameObject.name == "panel_itemContents")
			{
				levelBg = new Sprite[3];
				levelNormal = new Sprite[3];
				levelUpgraded = new Sprite[3];
				lightActive = new Sprite[2];
				Sprite[] componentsInChildren5 = layers[k].GetComponentsInChildren<Sprite>();
				for (int m = 0; m < componentsInChildren5.Length; m++)
				{
					if (componentsInChildren5[m].gameObject.name == "icon_gear")
					{
						iconGear = componentsInChildren5[m];
					}
					else if (componentsInChildren5[m].gameObject.name == "itemLevel_bkgL")
					{
						levelBg[0] = componentsInChildren5[m];
					}
					else if (componentsInChildren5[m].gameObject.name == "itemLevel_bkgC")
					{
						levelBg[1] = componentsInChildren5[m];
					}
					else if (componentsInChildren5[m].gameObject.name == "itemLevel_bkgR")
					{
						levelBg[2] = componentsInChildren5[m];
					}
					else if (componentsInChildren5[m].gameObject.name == "itemlevel_normal1")
					{
						levelNormal[0] = componentsInChildren5[m];
					}
					else if (componentsInChildren5[m].gameObject.name == "itemlevel_normal2")
					{
						levelNormal[1] = componentsInChildren5[m];
					}
					else if (componentsInChildren5[m].gameObject.name == "itemlevel_normal3")
					{
						levelNormal[2] = componentsInChildren5[m];
					}
					else if (componentsInChildren5[m].gameObject.name == "itemlevel_up1")
					{
						levelUpgraded[0] = componentsInChildren5[m];
					}
					else if (componentsInChildren5[m].gameObject.name == "itemlevel_up2")
					{
						levelUpgraded[1] = componentsInChildren5[m];
					}
					else if (componentsInChildren5[m].gameObject.name == "itemlevel_up3")
					{
						levelUpgraded[2] = componentsInChildren5[m];
					}
					else if (componentsInChildren5[m].gameObject.name == "light_unactivate")
					{
						lightActive[0] = componentsInChildren5[m];
					}
					else if (componentsInChildren5[m].gameObject.name == "light_activate")
					{
						lightActive[1] = componentsInChildren5[m];
					}
				}
				TextField[] componentsInChildren6 = layers[k].GetComponentsInChildren<TextField>();
				for (int n = 0; n < componentsInChildren6.Length; n++)
				{
					string text = componentsInChildren6[n].gameObject.name;
					if (text == "txt_itemName")
					{
						itemName = componentsInChildren6[n];
						itemName.maxLines = 2;
					}
					else if (text == "txt_gearNumber")
					{
						price = componentsInChildren6[n];
						price.ResetShouldHideCounter();
						if (price.IsHidden)
						{
							price.Hide(false);
						}
					}
				}
			}
			else
			{
				if (!(layers[k].gameObject.name == "icon_items"))
				{
					continue;
				}
				icons = layers[k];
				TextField[] componentsInChildren7 = icons.GetComponentsInChildren<TextField>();
				for (int num = 0; num < componentsInChildren7.Length; num++)
				{
					if (componentsInChildren7[num].gameObject.name == "txt_number")
					{
						iconNumber = componentsInChildren7[num];
					}
				}
				Sprite[] componentsInChildren8 = layers[k].GetComponentsInChildren<Sprite>();
				for (int num2 = 0; num2 < componentsInChildren8.Length; num2++)
				{
					if (componentsInChildren8[num2].gameObject.name == "checkMark")
					{
						checkMark = componentsInChildren8[num2];
					}
					else if (componentsInChildren8[num2].gameObject.name == "icon_bkg")
					{
						iconBg = componentsInChildren8[num2];
					}
					else if (componentsInChildren8[num2].gameObject.name == "number_bkg")
					{
						iconNumberBg = componentsInChildren8[num2];
					}
				}
			}
		}
		Init();
		UpdateMgr.Inst.StartSequence(base.gameObject, DoIconButton(), SequenceType.RealTime);
	}

	private void Init()
	{
		Purchase.ItemData currentLevelItem = GetCurrentLevelItem(item);
		Sprite[] componentsInChildren = icons.GetComponentsInChildren<Sprite>();
		string text = "icon_" + currentLevelItem.Icon;
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i].gameObject.name != "checkMark" && componentsInChildren[i].gameObject.name != "icon_bkg" && componentsInChildren[i].gameObject.name != "number_bkg" && componentsInChildren[i].gameObject.name != text)
			{
				UnityEngine.Object.Destroy(componentsInChildren[i]);
			}
		}
		if (item.Category == Purchase.ItemCategory.PowerUps)
		{
			SetButton(true);
		}
		if (item.NextLevel == null || item.SubCategory == Purchase.ItemSubCategory.DoubleGear || item.SubCategory == Purchase.ItemSubCategory.LikeUsOnFacebook || item.SubCategory == Purchase.ItemSubCategory.FreeGearCordy || item.SubCategory == Purchase.ItemSubCategory.FreeGearCordy2 || item.SubCategory == Purchase.ItemSubCategory.FreeGearSleepyJack)
		{
			HideLevel();
			if (item.SubCategory == Purchase.ItemSubCategory.BumperBooster)
			{
				SetLight(Purchase.Inst.BumperBooster);
				DeleteCheckMark();
			}
			else if (item.SubCategory == Purchase.ItemSubCategory.BumperBlaster)
			{
				SetLight(Purchase.Inst.BumperBlaster);
				DeleteCheckMark();
			}
			else if (item.SubCategory == Purchase.ItemSubCategory.EmergencyBooster)
			{
				SetLight(Purchase.Inst.EmergencyBoosters);
				DeleteCheckMark();
			}
			if (item.Category == Purchase.ItemCategory.Outfits)
			{
				iconNumber.Hide(true);
				iconNumberBg.Hide(true);
				if (Purchase.Inst.HasCostume(item.ID))
				{
					SetLight(1);
					SetButton(false);
					if (iconGear != null)
					{
						iconGear.Hide(true);
					}
					price.Hide(true);
					if (select_action != null)
					{
						select_action.collisionSprite = equipBtn;
					}
				}
				else
				{
					SetLight(0);
					SetButton(true);
				}
				if (item.SubCategory == Purchase.ItemSubCategory.Color)
				{
					SetCheckMark(item.ID == Purchase.Inst.CurrentColor);
				}
				if (item.SubCategory == Purchase.ItemSubCategory.Hat)
				{
					SetCheckMark(item.ID == Purchase.Inst.CurrentHat);
				}
			}
			if (item.Category == Purchase.ItemCategory.Gear)
			{
				if (iconGear != null)
				{
					UnityEngine.Object.Destroy(iconGear.gameObject);
					iconGear = null;
				}
				iconNumber.Hide(true);
				iconNumberBg.Hide(true);
				lightActive[0].Hide(true);
				lightActive[1].Hide(true);
				if (item.SubCategory == Purchase.ItemSubCategory.DoubleGear)
				{
					SetCheckMark(Purchase.Inst.IsDoubleGearPurchased());
					if (Purchase.Inst.IsDoubleGearPurchased())
					{
						HideButton();
						price.Hide(true);
					}
					else
					{
						SetButton(true);
					}
				}
				else if (item.SubCategory == Purchase.ItemSubCategory.LikeUsOnFacebook)
				{
					SetCheckMark(Purchase.Inst.DidLikeUsOnFacebook);
					SetButton(true);
					if (Purchase.Inst.DidLikeUsOnFacebook)
					{
						price.Hide(true);
					}
				}
				else if (item.SubCategory == Purchase.ItemSubCategory.FreeGearCordy)
				{
					SetCheckMark(Purchase.Inst.DidGetFreeGearCordy);
					SetButton(true);
					if (Purchase.Inst.DidGetFreeGearCordy)
					{
						price.Hide(true);
					}
				}
				else if (item.SubCategory == Purchase.ItemSubCategory.FreeGearCordy2)
				{
					SetCheckMark(Purchase.Inst.DidGetFreeGearCordy2);
					SetButton(true);
					if (Purchase.Inst.DidGetFreeGearCordy2)
					{
						price.Hide(true);
					}
				}
				else if (item.SubCategory == Purchase.ItemSubCategory.FreeGearSleepyJack)
				{
					SetCheckMark(Purchase.Inst.DidGetFreeGearSleepyJack);
					SetButton(true);
					if (Purchase.Inst.DidGetFreeGearSleepyJack)
					{
						price.Hide(true);
					}
				}
				else
				{
					SetButton(true);
					DeleteCheckMark();
				}
			}
		}
		else
		{
			int level = GetLevel(item);
			SetLight(level);
			SetLevel(level);
			DeleteCheckMark();
			iconNumberBg.Hide(true);
			iconNumber.Hide(true);
			if (level == 3)
			{
				iconGear.Hide(true);
				if (iconGear != null)
				{
					UnityEngine.Object.Destroy(iconGear.gameObject);
					iconGear = null;
				}
				HideButton();
				price.Hide(true);
			}
		}
		batch.MarkDirty();
	}

	public void GenerateText()
	{
		int level = GetLevel(item);
		Purchase.ItemData currentLevelItem = GetCurrentLevelItem(item);
		if (item.SubCategory == Purchase.ItemSubCategory.LikeUsOnFacebook)
		{
			buyText.DrawLocalizedText(Text.Inst["GO"]);
			if (!Purchase.Inst.DidLikeUsOnFacebook)
			{
				itemDescription.DrawLocalizedText(string.Format(currentLevelItem.Description, currentLevelItem.Amount));
				itemName.DrawLocalizedText(string.Format(currentLevelItem.Title, currentLevelItem.Amount));
			}
			else
			{
				itemName.DrawLocalizedText(currentLevelItem.Title);
				itemDescription.DrawLocalizedText(currentLevelItem.Description);
			}
		}
		else if (item.SubCategory == Purchase.ItemSubCategory.FreeGearCordy)
		{
			buyText.DrawLocalizedText(Text.Inst["GO"]);
			if (!Purchase.Inst.DidGetFreeGearCordy)
			{
				itemDescription.DrawLocalizedText(string.Format(currentLevelItem.Description, currentLevelItem.Amount));
				itemName.DrawLocalizedText(string.Format(currentLevelItem.Title, currentLevelItem.Amount));
			}
			else
			{
				itemName.DrawLocalizedText(currentLevelItem.Title);
				itemDescription.DrawLocalizedText(currentLevelItem.Description);
			}
		}
		else if (item.SubCategory == Purchase.ItemSubCategory.FreeGearCordy2)
		{
			buyText.DrawLocalizedText(Text.Inst["GO"]);
			if (!Purchase.Inst.DidGetFreeGearCordy2)
			{
				itemDescription.DrawLocalizedText(string.Format(currentLevelItem.Description, currentLevelItem.Amount));
				itemName.DrawLocalizedText(string.Format(currentLevelItem.Title, currentLevelItem.Amount));
			}
			else
			{
				itemName.DrawLocalizedText(currentLevelItem.Title);
				itemDescription.DrawLocalizedText(currentLevelItem.Description);
			}
		}
		else if (item.SubCategory == Purchase.ItemSubCategory.FreeGearSleepyJack)
		{
			buyText.DrawLocalizedText(Text.Inst["GO"]);
			if (!Purchase.Inst.DidGetFreeGearSleepyJack)
			{
				itemDescription.DrawLocalizedText(string.Format(currentLevelItem.Description, currentLevelItem.Amount));
				itemName.DrawLocalizedText(string.Format(currentLevelItem.Title, currentLevelItem.Amount));
			}
			else
			{
				itemName.DrawLocalizedText(currentLevelItem.Title);
				itemDescription.DrawLocalizedText(currentLevelItem.Description);
			}
		}
		else
		{
			itemName.DrawLocalizedText(currentLevelItem.Title);
			itemDescription.DrawLocalizedText(currentLevelItem.Description);
		}
		if (currentLevelItem.CurrencyType == Purchase.ItemCurrencyType.Gears)
		{
			if (currentLevelItem.Price != 0 && level != 3)
			{
				price.DrawLocalizedText(currentLevelItem.Price.ToString());
			}
		}
		else if (currentLevelItem.Price == 0)
		{
			price.DrawLocalizedText(Text.Inst["FREE"]);
		}
		else if (currentLevelItem.Price == -1)
		{
			price.DrawLocalizedText(string.Empty);
		}
		else
		{
			price.DrawLocalizedText(item.RealPrice);
		}
		if (item.SubCategory == Purchase.ItemSubCategory.BumperBooster)
		{
			DrawIconNum(Purchase.Inst.BumperBooster);
		}
		else if (item.SubCategory == Purchase.ItemSubCategory.BumperBlaster)
		{
			DrawIconNum(Purchase.Inst.BumperBlaster);
		}
		else if (item.SubCategory == Purchase.ItemSubCategory.EmergencyBooster)
		{
			DrawIconNum(Purchase.Inst.EmergencyBoosters);
		}
		if (item.Category != Purchase.ItemCategory.Outfits)
		{
			return;
		}
		if (Purchase.Inst.HasCostume(item.ID))
		{
			if (item.SubCategory == Purchase.ItemSubCategory.Color && item.ID == Purchase.Inst.CurrentColor)
			{
				buyText.DrawLocalizedText(Text.Inst["UNEQUIP"]);
			}
			else if (item.SubCategory == Purchase.ItemSubCategory.Hat && item.ID == Purchase.Inst.CurrentHat)
			{
				buyText.DrawLocalizedText(Text.Inst["UNEQUIP"]);
			}
			else
			{
				buyText.DrawLocalizedText(Text.Inst["EQUIP"]);
			}
		}
		else
		{
			buyText.DrawLocalizedText(Text.Inst["BUY"]);
		}
	}

	public int GetItemLevel()
	{
		return GetLevel(item);
	}

	private int GetLevel(Purchase.ItemData item)
	{
		int result = 0;
		if (item.SubCategory == Purchase.ItemSubCategory.DoubleGear)
		{
			if (Purchase.Inst.IsDoubleGearPurchased())
			{
				result = 1;
			}
		}
		else if (item.SubCategory == Purchase.ItemSubCategory.LikeUsOnFacebook)
		{
			if (Purchase.Inst.DidLikeUsOnFacebook)
			{
				result = 1;
			}
		}
		else if (item.SubCategory == Purchase.ItemSubCategory.FreeGearCordy)
		{
			if (Purchase.Inst.DidGetFreeGearCordy)
			{
				result = 1;
			}
		}
		else if (item.SubCategory == Purchase.ItemSubCategory.FreeGearCordy2)
		{
			if (Purchase.Inst.DidGetFreeGearCordy2)
			{
				result = 1;
			}
		}
		else if (item.SubCategory == Purchase.ItemSubCategory.FreeGearSleepyJack)
		{
			if (Purchase.Inst.DidGetFreeGearSleepyJack)
			{
				result = 1;
			}
		}
		else if (item.SubCategory == Purchase.ItemSubCategory.Magnet)
		{
			result = (int)Purchase.Inst.MagneticTouch;
		}
		else if (item.SubCategory == Purchase.ItemSubCategory.VoltMagnet)
		{
			result = (int)Purchase.Inst.VoltMagneticTouch;
		}
		else if (item.SubCategory == Purchase.ItemSubCategory.VoltPowerUp)
		{
			result = (int)Purchase.Inst.VoltPowerUp;
		}
		else if (item.SubCategory == Purchase.ItemSubCategory.VoltTokenUpgrade)
		{
			result = (int)Purchase.Inst.VoltToken;
		}
		return result;
	}

	private Purchase.ItemData GetCurrentLevelItem(Purchase.ItemData item)
	{
		int level = GetLevel(item);
		Purchase.ItemData itemData = item;
		for (int i = 0; i < level; i++)
		{
			itemData = itemData.NextLevel;
		}
		return itemData;
	}

	private void Update()
	{
		if (storeUI != null)
		{
			float num = root.localPosition.y;
			float num2 = num;
			if (storeUI.expandedSlot == -1 || storeUI.expandedSlot >= index)
			{
				if (num < mOriginalY - 0.001f)
				{
					num += 925.9259f * RealTime.DeltaTime;
					if (num > mOriginalY)
					{
						num = mOriginalY;
					}
				}
			}
			else if (num > mOriginalY - 125f + 0.001f)
			{
				num -= 925.9259f * RealTime.DeltaTime;
				if (num < mOriginalY - 125f)
				{
					num = mOriginalY - 125f;
				}
			}
			if (MathUtil.Abs(num - num2) > 0.0001f)
			{
				root.localPosition = new Vector3(0f, num, 0f);
				batch.MarkDirty();
			}
		}
		if (item.Category == Purchase.ItemCategory.Outfits)
		{
			if (item.SubCategory == Purchase.ItemSubCategory.Color && item.ID != Purchase.Inst.CurrentColor && checkMark != null && checkMark.visible)
			{
				checkMark.Hide(true);
				GenerateText();
				batch.MarkDirty();
			}
			if (item.SubCategory == Purchase.ItemSubCategory.Hat && item.ID != Purchase.Inst.CurrentHat && checkMark != null && checkMark.visible)
			{
				checkMark.Hide(true);
				GenerateText();
				batch.MarkDirty();
			}
		}
		if (item.SubCategory == Purchase.ItemSubCategory.BumperBooster)
		{
			DrawIconNum(Purchase.Inst.BumperBooster / item.Amount);
			SetLight(Purchase.Inst.BumperBooster / item.Amount);
		}
		else if (item.SubCategory == Purchase.ItemSubCategory.BumperBlaster)
		{
			DrawIconNum(Purchase.Inst.BumperBlaster / item.Amount);
			SetLight(Purchase.Inst.BumperBlaster / item.Amount);
		}
		else if (item.SubCategory == Purchase.ItemSubCategory.EmergencyBooster)
		{
			DrawIconNum(Purchase.Inst.EmergencyBoosters / item.Amount);
			SetLight(Purchase.Inst.EmergencyBoosters / item.Amount);
		}
	}

	private void DrawIconNum(int num)
	{
		if (num == currentIconNum)
		{
			return;
		}
		currentIconNum = num;
		iconNumber.DrawLocalizedText(num.ToString());
		if (num == 0)
		{
			if (!iconNumber.IsHidden)
			{
				iconNumber.Hide(true);
			}
			if (iconNumberBg.HideCount == 0)
			{
				iconNumberBg.Hide(true);
				batch.MarkDirty();
			}
		}
		else
		{
			if (iconNumber.IsHidden)
			{
				iconNumber.Hide(false);
			}
			if (iconNumberBg.HideCount > 0)
			{
				iconNumberBg.Hide(false);
				batch.MarkDirty();
			}
		}
	}

	private void DeleteButton()
	{
		if (!buyText.IsHidden)
		{
			buyText.Hide(true);
		}
		if (buyBtn != null)
		{
			UnityEngine.Object.Destroy(buyBtn.gameObject);
			buyBtn = null;
		}
		if (equipBtn != null)
		{
			UnityEngine.Object.Destroy(equipBtn.gameObject);
			equipBtn = null;
		}
	}

	private void HideButton()
	{
		if (!buyText.IsHidden)
		{
			buyText.Hide(true);
		}
		if (buyBtn != null && buyBtn.HideCount == 0)
		{
			buyBtn.Hide(true);
			batch.MarkDirty();
		}
		if (equipBtn != null && equipBtn.HideCount == 0)
		{
			equipBtn.Hide(true);
			batch.MarkDirty();
		}
	}

	private void SetButton(bool buy)
	{
		if (buyText.IsHidden)
		{
			buyText.Hide(false);
		}
		if (buy)
		{
			if (buyBtn != null && buyBtn.HideCount > 0)
			{
				buyBtn.Hide(false);
				batch.MarkDirty();
			}
			if (equipBtn != null && equipBtn.HideCount == 0)
			{
				equipBtn.Hide(true);
				batch.MarkDirty();
			}
		}
		else
		{
			if (buyBtn != null && buyBtn.HideCount == 0)
			{
				buyBtn.Hide(true);
				batch.MarkDirty();
			}
			if (equipBtn != null && equipBtn.HideCount > 0)
			{
				equipBtn.Hide(false);
				batch.MarkDirty();
			}
		}
	}

	private void DeleteCheckMark()
	{
		if (checkMark != null)
		{
			UnityEngine.Object.Destroy(checkMark.gameObject);
			checkMark = null;
		}
	}

	private void SetCheckMark(bool check)
	{
		if (!(checkMark != null))
		{
			return;
		}
		if (check)
		{
			if (checkMark.HideCount > 0)
			{
				checkMark.Hide(false);
				batch.MarkDirty();
			}
		}
		else if (checkMark.HideCount == 0)
		{
			checkMark.Hide(true);
			batch.MarkDirty();
		}
	}

	private void SetLevel(int lvl)
	{
		bool flag = false;
		for (int i = 0; i < 3; i++)
		{
			if (levelBg[i] != null && levelBg[i].HideCount > 0)
			{
				levelBg[i].Hide(false);
				flag = true;
			}
			if (i < lvl)
			{
				if (levelNormal[i] != null && levelNormal[i].HideCount == 0)
				{
					levelNormal[i].Hide(true);
					flag = true;
				}
				if (levelUpgraded[i] != null && levelUpgraded[i].HideCount > 0)
				{
					levelUpgraded[i].Hide(false);
					flag = true;
				}
			}
			else
			{
				if (levelNormal[i] != null && levelNormal[i].HideCount > 0)
				{
					levelNormal[i].Hide(false);
					flag = true;
				}
				if (levelUpgraded[i] != null && levelUpgraded[i].HideCount == 0)
				{
					levelUpgraded[i].Hide(true);
					flag = true;
				}
			}
		}
		if (flag)
		{
			batch.MarkDirty();
		}
	}

	private void HideLevel()
	{
		for (int i = 0; i < 3; i++)
		{
			if (levelBg[i] != null)
			{
				UnityEngine.Object.Destroy(levelBg[i].gameObject);
				levelBg[i] = null;
			}
			if (levelNormal[i] != null)
			{
				UnityEngine.Object.Destroy(levelNormal[i].gameObject);
				levelNormal[i] = null;
			}
			if (levelUpgraded[i] != null)
			{
				UnityEngine.Object.Destroy(levelUpgraded[i].gameObject);
				levelUpgraded[i] = null;
			}
		}
	}

	private void SetLight(int count)
	{
		if (count == 0)
		{
			if (lightActive[0].HideCount > 0)
			{
				lightActive[0].Hide(false);
				batch.MarkDirty();
			}
			if (lightActive[1].HideCount == 0)
			{
				lightActive[1].Hide(true);
				batch.MarkDirty();
			}
		}
		else
		{
			if (lightActive[0].HideCount == 0)
			{
				lightActive[0].Hide(true);
				batch.MarkDirty();
			}
			if (lightActive[1].HideCount > 0)
			{
				lightActive[1].Hide(false);
				batch.MarkDirty();
			}
		}
	}
}
