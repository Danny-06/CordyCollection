using System;
using System.Collections;
using UnityEngine;

public class PurchaseUI : MonoBehaviour
{
	public delegate bool PurchaseHookCallback(BillingMgr.Result result);

	private const float kPurchaseTimeoutSeconds = 20f;

	public Anim purchasePrefab;

	public bool force;

	public Color bkgColor;

	private static PurchaseUI sInst;

	private int mDisableCount = 1;

	private PurchaseHookCallback mPurchaseHook;

	private Action<BillingMgr.Result> mInterruptionHook;

	private bool mFullGamePurchaseAnnounceEnabled = true;

	private bool mFinishPurchase;

	private bool mBuyTablet;

	private bool mBuyPhone;

	private bool mRestore;

	private Anim mPurchaseUI;

	public static Color kTintPress = new Color(0.611f, 0.686f, 0.843f);

	public static PurchaseUI Inst
	{
		get
		{
			return sInst;
		}
	}

	public void Enable(bool flag)
	{
		if (flag)
		{
			if (mDisableCount > 0)
			{
				mDisableCount--;
			}
		}
		else
		{
			mDisableCount++;
		}
	}

	private void Awake()
	{
		sInst = this;
		mDisableCount = 1;
	}

	private IEnumerator Start()
	{
		while (true)
		{
			yield return null;
			while ((Dialog.IsShowing || !MetagameHelper.Inst || (MetagameHelper.Inst.Status != MetagameHelper.FlowStatus.Gameplay && MetagameHelper.Inst.Status != MetagameHelper.FlowStatus.CustomOutro) || mDisableCount > 0) && !force && !InventoryUI.IsShowing)
			{
				yield return null;
			}
			BillingMgr.Result result = null;
			if (BillingMgr.Inst.GetNextResult(out result))
			{
				switch (result.mType)
				{
				case BillingMgr.ResultType.PURCHASE_STATE_CHANGED:
					yield return HandleStateChanged(result);
					break;
				case BillingMgr.ResultType.PURCHASE_REQUEST_RECEIVED:
					HandleRequestReceived(result);
					break;
				}
			}
		}
	}

	private void OnDestroy()
	{
		sInst = null;
	}

	private void HandleRequestReceived(BillingMgr.Result result)
	{
		if (result.mCode != BillingMgr.ResultCode.RESULT_OK && mInterruptionHook != null)
		{
			mInterruptionHook(result);
		}
	}

	private Coroutine HandleStateChanged(BillingMgr.Result result)
	{
		if (result.mCode == BillingMgr.ResultCode.PURCHASED || result.mCode == BillingMgr.ResultCode.RESULT_ITEM_ALREADY_OWNED)
		{
			if (mPurchaseHook == null || mPurchaseHook(result))
			{
				if (result.InventoryRecord != null)
				{
					return StartCoroutine(DoAnnounceInventoryPurchase(result.InventoryRecord.asset));
				}
				if (result.FullGameRecord != null)
				{
					if (result.FullGameRecord.PurchaseID == "fullgame_phone")
					{
						if (JavaHelper.IsTablet)
						{
							if (SaveManager.Inst.HasPurchasedFullGame())
							{
								return StartCoroutine(DoAnnounceFullGamePurchase());
							}
							return null;
						}
						return StartCoroutine(DoAnnounceFullGamePurchase());
					}
					if (result.FullGameRecord.PurchaseID == "fullgame_upgrade" && SaveManager.Inst.HasPurchasedFullGame())
					{
						if (JavaHelper.IsTablet)
						{
							return StartCoroutine(DoAnnounceFullGamePurchase());
						}
						return null;
					}
					return StartCoroutine(DoAnnounceFullGamePurchase());
				}
				return StartCoroutine(DoAnnounceFullGamePurchase());
			}
		}
		else if (result.InventoryRecord != null)
		{
			if (InventoryUI.IsShowing && result.InventoryRecord.asset == InventoryUI.Inst.Record)
			{
				InventoryUI.Inst.OnRedactCurrentRecord();
			}
			if (EquipMgr.Inst.PropId == result.InventoryRecord.asset.id)
			{
				EquipMgr.Inst.SetProp(null);
			}
			else if (EquipMgr.Inst.MaterialId == result.InventoryRecord.asset.id)
			{
				EquipMgr.Inst.SetMaterial(null);
			}
		}
		else
		{
			LevelData levelData = LevelDatabase.Inst[MetagameHelper.loadedLevelName];
			if (levelData != null)
			{
				SaveManager.DataV2.LevelRecord levelRecord = SaveManager.Inst.GetLevelRecord(MetagameHelper.loadedLevelName);
				if (levelRecord != null && !levelRecord.IsPurchased())
				{
					MetagameHelper.Inst.JumpToLevel("Title");
				}
			}
		}
		return null;
	}

	public IEnumerator DoAnnounceInventoryPurchase(InventoryMgr.Record invItem, string title = "ctPurchase", string msg = "cmPurchase")
	{
		if ((EquipMgr.Inst.PropId == invItem.id || EquipMgr.Inst.MaterialId == invItem.id) && (bool)BillingMgr.Inst && !BillingMgr.Inst.forceNotify)
		{
			yield break;
		}
		bool confirmed = false;
		yield return Dialog.Confirm(Text.Inst["ctPurchase"], string.Format(Text.Inst["cmPurchase"], invItem.description), Text.Inst["yes"], Text.Inst["no"], (bool confirmation) =>
		{
			confirmed = confirmation;
		});
		if (!confirmed)
		{
			yield break;
		}
		if (InventoryUI.IsShowing)
		{
			InventoryUI.Inst.Enqueue(invItem);
			yield break;
		}
		if (!invItem.HasResource)
		{
			if (InventoryMgr.Inst.IsProp(invItem))
			{
				EquipMgr.Inst.SetProp(null);
			}
			else
			{
				EquipMgr.Inst.SetMaterial(null);
			}
			CordyEquip cordyDressUp = SceneHelper.Find<CordyEquip>();
			if ((bool)cordyDressUp)
			{
				cordyDressUp.EnterInventoryUI();
			}
			yield break;
		}
		Resource res = invItem.Resource;
		if (res.IsUnloaded)
		{
			res.Retain();
			while (res.IsPending)
			{
				yield return null;
			}
		}
		if (res.IsLoaded)
		{
			if (res is AssetResource<GameObject>)
			{
				InventoryUI.SetInitialCategory(InventoryMgr.Inst.Props);
				EquipMgr.Inst.SetProp(((AssetResource<GameObject>)res).Asset);
			}
			else if (res is AssetResource<Material>)
			{
				InventoryUI.SetInitialCategory(InventoryMgr.Inst.Materials);
				EquipMgr.Inst.SetMaterial(((AssetResource<Material>)res).Asset);
				EquipMgr.Inst.SetMaterial(((AssetResource<Material>)res).Asset);
			}
			CordyEquip cordyDressUp2 = SceneHelper.Find<CordyEquip>();
			if ((bool)cordyDressUp2)
			{
				cordyDressUp2.EnterInventoryUI();
			}
		}
		yield return null;
	}

	private IEnumerator DoAnnounceLevelPurchase(ListingMgr.LevelRecord lvl)
	{
		bool confirmed = false;
		LevelData levelData = LevelDatabase.Inst[lvl.data.name];
		yield return Dialog.Confirm(Text.Inst["ctPurchase"], string.Format(Text.Inst["cmPurchaseLevel"], levelData.levelDisplayName), Text.Inst["yes"], Text.Inst["no"], (bool confirmation) =>
		{
			confirmed = confirmation;
		});
		if (confirmed)
		{
			MetagameHelper.Inst.JumpToLevel(lvl.data.name);
		}
	}

	private IEnumerator DoAnnounceHubPurchase(ListingMgr.HubRecord hub)
	{
		bool confirmed = false;
		HubData hubData = LevelDatabase.Inst.FindHubByLevelName(hub.data.id);
		yield return Dialog.Confirm(Text.Inst["ctPurchase"], string.Format(Text.Inst["cmPurchaseHub"], hubData.name), Text.Inst["yes"], Text.Inst["no"], (bool confirmation) =>
		{
			confirmed = confirmation;
		});
		if (confirmed)
		{
			MetagameHelper.Inst.JumpToLevel(hubData.hubLevel);
		}
	}

	private IEnumerator DoAnnounceFullGamePurchase()
	{
		if (mFullGamePurchaseAnnounceEnabled)
		{
			yield return Dialog.Alert(Text.Inst["ctPurchase"], Text.Inst["cmPurchaseFullGame"], Text.Inst["ok"]);
		}
	}

	public Coroutine RequestPurchase(ListingMgr.Record listing, Action<bool> onResult)
	{
		if (SettingsMgr.Inst.PurchaseMode != PurchasesMode.Allow)
		{
			if (onResult != null)
			{
				onResult(false);
			}
			return Dialog.Alert(Text.Inst["atPurchaseSettingsDisabled"], Text.Inst["amPurchaseSettingsDisabled"], Text.Inst["continue"]);
		}
		if (BillingMgr.Inst.GetStatus != BillingMgr.Status.SUPPORTED)
		{
			if (onResult != null)
			{
				onResult(false);
			}
			return Dialog.Alert(Text.Inst["atSorry"], Text.Inst["amBillingProblemNotSupported"], Text.Inst["continue"]);
		}
		if (BillingMgr.Inst.RequestPurchase(listing))
		{
			return StartCoroutine(DoWaitForPurchase(listing, onResult));
		}
		if (onResult != null)
		{
			onResult(false);
		}
		return Dialog.Alert(Text.Inst["atSorry"], Text.Inst["amBillingProblem"], Text.Inst["continue"]);
	}

	private IEnumerator DoWaitForPurchase(ListingMgr.Record listing, Action<bool> onResult)
	{
		BillingMgr.Result result = null;
		ListingMgr.Record listing2 = listing;
		mPurchaseHook = (BillingMgr.Result aresult) =>
		{
			if (aresult.mRecord == listing2)
			{
				result = aresult;
				if (listing2 is ListingMgr.FullGameRecord || listing2 is ListingMgr.LevelRecord || listing2 is ListingMgr.HubRecord)
				{
					return true;
				}
				return false;
			}
			return true;
		};
		mInterruptionHook = (BillingMgr.Result aresult) =>
		{
			if (aresult.mRecord == listing2)
			{
				result = aresult;
			}
		};
		float t = 0f;
		while (true)
		{
			if (t < 20f)
			{
				if (result != null)
				{
					if (result.mCode == BillingMgr.ResultCode.PURCHASED || result.mCode == BillingMgr.ResultCode.RESULT_ITEM_ALREADY_OWNED)
					{
						if (onResult != null)
						{
							onResult(true);
						}
					}
					else if (result.mCode == BillingMgr.ResultCode.RESULT_SILENT)
					{
						if (onResult != null)
						{
							onResult(false);
						}
					}
					else if (result.mCode != BillingMgr.ResultCode.RESULT_USER_CANCELED)
					{
						yield return Dialog.Alert(Text.Inst["atsorry"], Text.Inst["amBillingProblem"], Text.Inst["continue"]);
						if (onResult != null)
						{
							onResult(false);
						}
					}
					else
					{
						yield return Dialog.Alert(Text.Inst["atCancel"], Text.Inst["amCancel"], Text.Inst["continue"]);
						if (onResult != null)
						{
							onResult(false);
						}
					}
					break;
				}
				yield return null;
				t += RealTime.DeltaTime;
				continue;
			}
			yield return Dialog.Alert(Text.Inst["atsorry"], Text.Inst["amtimeout"], Text.Inst["continue"]);
			if (onResult != null)
			{
				onResult(false);
			}
			break;
		}
		mPurchaseHook = null;
		mInterruptionHook = null;
	}

	public IEnumerator PurchaseFullGameFlowOld(bool showDialog, Action onFullgamePurchased = null)
	{
		ListingMgr.Record listing = ListingMgr.Inst.GetListingForFullGame();
		if (listing == null)
		{
			Dialog.EnableSpinner(true);
			IEnumerator process = ListingMgr.Inst.Load();
			while (process.MoveNext())
			{
				yield return null;
			}
			listing = ListingMgr.Inst.GetListingForFullGame();
			Dialog.EnableSpinner(false);
		}
		if (listing == null)
		{
			Dialog.Alert(Text.Inst["atSorry"], Text.Inst["cmPurchaseNoNetwork"], Text.Inst["continue"]);
			while (Dialog.IsShowing)
			{
				yield return null;
			}
			yield break;
		}
		bool confirm = false;
		if (showDialog)
		{
			if (JavaHelper.IsTablet)
			{
				Dialog.Confirm(Text.Inst["ctBuyFullGame"], Text.Inst["cmBuyFullGameTablet"], Text.Inst["yes"], Text.Inst["no"], (bool aconfirm) =>
				{
					confirm = aconfirm;
				});
			}
			else
			{
				Dialog.Confirm(Text.Inst["ctBuyFullGame"], Text.Inst["cmBuyFullGame"], Text.Inst["yes"], Text.Inst["no"], (bool aconfirm) =>
				{
					confirm = aconfirm;
				});
			}
		}
		else
		{
			confirm = true;
		}
		while (Dialog.IsShowing)
		{
			yield return null;
		}
		if (confirm)
		{
			Inst.Enable(true);
			Dialog.EnableSpinner(true);
			bool didActuallyPurchase = false;
			bool done = false;
			RequestPurchase(listing, (bool aresult) =>
			{
				didActuallyPurchase = aresult;
				done = true;
			});
			while (!done)
			{
				yield return null;
			}
			Dialog.EnableSpinner(false);
			Inst.Enable(false);
			if (didActuallyPurchase && onFullgamePurchased != null)
			{
				onFullgamePurchased();
			}
		}
	}

	private bool OnTouchBegin(TouchRef touch)
	{
		Vector2 normalizedScreenPoint = new Vector2(touch.position.x / (float)PortScreen.width, touch.position.y / (float)PortScreen.height);
		if (mPurchaseUI["btn_ipadPrice"].KeySprite.Clicked(normalizedScreenPoint, 0.05f, 0.2f) || mPurchaseUI["btn_ipadPrice1"].KeySprite.Clicked(normalizedScreenPoint, 0.05f, 0.2f))
		{
			mPurchaseUI["btn_ipadPrice"].KeySprite.modColor = kTintPress;
			mPurchaseUI["btn_ipadPrice1"].KeySprite.modColor = kTintPress;
			mBuyTablet = true;
			mFinishPurchase = true;
			return false;
		}
		if (mPurchaseUI["btn_iphonePrice"].KeySprite.Clicked(normalizedScreenPoint, 0.05f, 0.2f))
		{
			mPurchaseUI["btn_iphonePrice"].KeySprite.modColor = kTintPress;
			mBuyPhone = true;
			mFinishPurchase = true;
			return false;
		}
		if (mPurchaseUI["btn_restore"].KeySprite.Clicked(normalizedScreenPoint, 0.05f, 0.2f))
		{
			mRestore = true;
			return false;
		}
		if (mPurchaseUI["btn_NoThanks"].KeySprite.Clicked(normalizedScreenPoint, 0.05f, 0.2f))
		{
			mPurchaseUI["btn_NoThanks"].KeySprite.modColor = kTintPress;
			mFinishPurchase = true;
			return false;
		}
		return true;
	}

	private GameObject CreateBackground()
	{
		Vector3[] array = new Vector3[4];
		Color[] array2 = new Color[4];
		Vector2[] array3 = new Vector2[4];
		int[] array4 = new int[6];
		array[0] = new Vector3(0f, 0f, 0f);
		array[1] = new Vector3(0f, -752f, 0f);
		array[2] = new Vector3(1280f, 0f, 0f);
		array[3] = new Vector3(1280f, -752f, 0f);
		array3[0] = new Vector2(0f, 0f);
		array3[1] = new Vector2(0f, 1f);
		array3[2] = new Vector2(1f, 0f);
		array3[3] = new Vector2(1f, 1f);
		for (int i = 0; i < 4; i++)
		{
			array2[i] = Color.white;
		}
		array4[0] = 0;
		array4[1] = 1;
		array4[2] = 2;
		array4[3] = 1;
		array4[4] = 3;
		array4[5] = 2;
		Mesh mesh = new Mesh();
		mesh.name = "BKG";
		mesh.vertices = array;
		mesh.uv = array3;
		mesh.colors = array2;
		mesh.triangles = array4;
		mesh.bounds = new Bounds(Vector3.zero, new Vector3(float.MaxValue, float.MaxValue, float.MaxValue));
		Material material = new Material(GameScope.FindShader("SilverTree/Screen Space"));
		material.renderQueue += 4;
		material.SetColor("_Color", bkgColor);
		GameObject gameObject = new GameObject();
		gameObject.layer = 13;
		gameObject.transform.parent = base.transform;
		gameObject.name = "background";
		MeshFilter meshFilter = gameObject.AddComponent<MeshFilter>();
		meshFilter.sharedMesh = mesh;
		MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
		meshRenderer.sharedMaterial = material;
		return gameObject;
	}

	public IEnumerator PurchaseFullGameFlow(bool showDialog, Action onFullgamePurchased = null)
	{
		IEnumerator oldFullGame = PurchaseFullGameFlowOld(showDialog);
		while (oldFullGame.MoveNext())
		{
			yield return null;
		}
	}

	public IEnumerator UpgradeFullGameFlow(Action onFullgamePurchased = null)
	{
		ListingMgr.Record listing = ListingMgr.Inst.GetListingForUpgradeFullGame();
		if (listing == null)
		{
			Dialog.EnableSpinner(true);
			IEnumerator process = ListingMgr.Inst.Load();
			while (process.MoveNext())
			{
				yield return null;
			}
			listing = ListingMgr.Inst.GetListingForUpgradeFullGame();
			Dialog.EnableSpinner(false);
		}
		if (listing == null)
		{
			Dialog.Alert(Text.Inst["atSorry"], Text.Inst["cmPurchaseNoNetwork"], Text.Inst["continue"]);
			while (Dialog.IsShowing)
			{
				yield return null;
			}
			yield break;
		}
		bool confirm = false;
		Dialog.Confirm(Text.Inst["ctUpgradeFullGame"], string.Format(Text.Inst["cmUpgradeFullGame"], listing.price.ReadableText), Text.Inst["yes"], Text.Inst["no"], (bool aconfirm) =>
		{
			confirm = aconfirm;
		});
		while (Dialog.IsShowing)
		{
			yield return null;
		}
		if (!confirm)
		{
			yield break;
		}
		Inst.Enable(true);
		Dialog.EnableSpinner(true);
		bool didActuallyPurchase = false;
		bool done = false;
		RequestPurchase(listing, (bool aresult) =>
		{
			didActuallyPurchase = aresult;
			done = true;
		});
		while (!done)
		{
			yield return null;
		}
		Dialog.EnableSpinner(false);
		Inst.Enable(false);
		if (!JavaHelper.IsTablet && listing.GetUnlockState())
		{
			Dialog.Alert(Text.Inst["atPurchaseUpgraded"], Text.Inst["amPurchaseUpgraded"], Text.Inst["ok"]);
			while (Dialog.IsShowing)
			{
				yield return null;
			}
		}
		if (didActuallyPurchase && onFullgamePurchased != null)
		{
			onFullgamePurchased();
		}
	}

	public IEnumerator RestorePurchasesFlow(bool showNortify)
	{
		ListingMgr.Record listing = ListingMgr.Inst.GetListingForFullGame();
		if (listing == null)
		{
			Dialog.EnableSpinner(true);
			IEnumerator process = ListingMgr.Inst.Load();
			while (process.MoveNext())
			{
				yield return null;
			}
			listing = ListingMgr.Inst.GetListingForFullGame();
			Dialog.EnableSpinner(false);
		}
		if (listing == null)
		{
			Dialog.Alert(Text.Inst["atSorry"], Text.Inst["cmPurchaseNoNetwork"], Text.Inst["ok"]);
			while (Dialog.IsShowing)
			{
				yield return null;
			}
		}
		else
		{
			if (!BillingMgr.Inst.RestoreTransactions())
			{
				yield break;
			}
			Dialog.EnableSpinner(true);
			if (showNortify)
			{
				BillingMgr.Inst.forceNotify = true;
			}
			else
			{
				BillingMgr.Inst.forceHide = true;
			}
			mFullGamePurchaseAnnounceEnabled = false;
			yield return null;
			while (BillingMgr.Inst.IsRestoring())
			{
				yield return null;
			}
			float time = 0f;
			int count = 0;
			while (time < 3f || BillingMgr.Inst.GetResultCount() > 0)
			{
				yield return null;
				time += RealTime.DeltaTime;
				count++;
				if (count > 270)
				{
					break;
				}
			}
			if (showNortify)
			{
				time = 0f;
				count = 0;
				while (time < 2f)
				{
					yield return null;
					time += RealTime.DeltaTime;
					count++;
					if (count > 180)
					{
						break;
					}
				}
			}
			while (Dialog.IsShowing)
			{
				yield return null;
			}
			Dialog.EnableSpinner(false);
			BillingMgr.Inst.forceNotify = false;
			BillingMgr.Inst.forceHide = false;
			mFullGamePurchaseAnnounceEnabled = true;
			if (!showNortify)
			{
				yield break;
			}
			if (BillingMgr.Inst.RestoreCount == 0)
			{
				yield return Dialog.Alert(Text.Inst["atNoPurchaseHistory"], Text.Inst["amNoPurchaseHistory"], Text.Inst["ok"]);
			}
			else if (SaveManager.Inst.HasPurchasedFullGame())
			{
				IEnumerator announce = DoAnnounceFullGamePurchase();
				while (announce.MoveNext())
				{
					yield return null;
				}
			}
			else if (SaveManager.Inst.NeedsToUpgradeLicense())
			{
				IEnumerator upgradeFullGame = UpgradeFullGameFlow();
				while (upgradeFullGame.MoveNext())
				{
					yield return null;
				}
			}
		}
	}
}
