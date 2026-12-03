using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BillingMgr : MonoBehaviour
{
	public enum Status
	{
		UNKNOWN = 0,
		SUPPORTED = 1,
		UNSUPPORTED = 2
	}

	public enum ResultType
	{
		PURCHASE_REQUEST_RECEIVED = 0,
		RESTORE_REQUEST_RECEIVED = 1,
		PURCHASE_STATE_CHANGED = 2,
		NONE = 3
	}

	public enum ResultCode
	{
		RESULT_ERROR = 0,
		RESULT_SILENT = 1,
		RESULT_OK = 2,
		RESULT_USER_CANCELED = 3,
		RESULT_SERVICE_UNAVAILABLE = 4,
		RESULT_BILLING_UNAVAILABLE = 5,
		RESULT_ITEM_UNAVAILABLE = 6,
		RESULT_DEVELOPER_ERROR = 7,
		RESULT_ITEM_ALREADY_OWNED = 8,
		RESULT_ITEM_NOT_OWNED = 9,
		PURCHASED = 10,
		CANCELED = 11,
		REFUNDED = 12
	}

	public enum PurchaseChangeResult
	{
		None = 0,
		Inventory = 1,
		Level = 2
	}

	public class Result
	{
		public ResultType mType;

		public ListingMgr.Record mRecord;

		public ResultCode mCode;

		public ListingMgr.InventoryRecord InventoryRecord
		{
			get
			{
				return mRecord as ListingMgr.InventoryRecord;
			}
		}

		public ListingMgr.HubRecord HubRecord
		{
			get
			{
				return mRecord as ListingMgr.HubRecord;
			}
		}

		public ListingMgr.LevelRecord LevelRecord
		{
			get
			{
				return mRecord as ListingMgr.LevelRecord;
			}
		}

		public ListingMgr.FullGameRecord FullGameRecord
		{
			get
			{
				return mRecord as ListingMgr.FullGameRecord;
			}
		}

		public Result(ResultType type, ListingMgr.Record record, string code)
		{
			mType = type;
			mRecord = record;
			if (Enum.IsDefined(typeof(ResultCode), code))
			{
				mCode = (ResultCode)(int)Enum.Parse(typeof(ResultCode), code);
				return;
			}
			Debug.LogError("unknown result code: " + code);
			mCode = ResultCode.RESULT_ERROR;
		}

		public void Print()
		{
			if (mRecord != null)
			{
				DebugLog(string.Concat("[Result] type: ", mType, " productID: ", mRecord.PurchaseID, " code: ", mCode));
			}
			else
			{
				DebugLog(string.Concat("[Result] type: ", mType, " productID: null code: ", mCode));
			}
		}
	}

	private const float WAIT_FOR_NEW_MESSAGE_TIME = 20f;

	public bool DBGBillingSupported = true;

	public float DBGResponseDelayInSec = 1f;

	public float DBGPurchaseStateChangeDelayInSec = 1f;

	public ResultCode DBGResponseCode = ResultCode.RESULT_OK;

	public ResultCode DBGPurchaseState = ResultCode.PURCHASED;

	public string DBGProductID = "cos_balloon_hat";

	public bool forceNotify;

	public bool forceHide;

	private static BillingMgr sInst;

	private Status mStatus;

	private Result mNone = new Result(ResultType.NONE, null, ResultCode.RESULT_ERROR.ToString());

	private AndroidJavaClass mBillingClass;

	private AndroidJavaObject mBilling;

	private bool checkPending = true;

	private List<Result> mResults = new List<Result>();

	private float mLastCheckedTime;

	private int mRestoreCount;

	public static BillingMgr Inst
	{
		get
		{
			if (sInst == null)
			{
				if (MetagameHelper.loadedLevelName == "Bootstrap" || Application.isEditor)
				{
					sInst = SceneHelper.Find<BillingMgr>();
					if ((bool)sInst)
					{
						goto IL_0073;
					}
				}
				sInst = new GameObject("BillingMgr", typeof(BillingMgr)).GetComponent<BillingMgr>();
				goto IL_0073;
			}
			goto IL_0082;
			IL_0073:
			UnityEngine.Object.DontDestroyOnLoad(sInst.gameObject);
			goto IL_0082;
			IL_0082:
			return sInst;
		}
	}

	public Status GetStatus
	{
		get
		{
			return mStatus;
		}
	}

	public int RestoreCount
	{
		get
		{
			return mRestoreCount;
		}
	}

	private static void DebugLog(string msg)
	{
	}

	public void Shutdown()
	{
		if (PortCompat.HasAndroidBridge && mStatus == Status.SUPPORTED)
		{
			mBilling.Call("Unbind");
		}
	}

	public bool RequestPurchase(string itemID)
	{
		if (PortCompat.HasAndroidBridge && mStatus == Status.SUPPORTED)
		{
			return mBilling.Call<bool>("RequestPurchase", new object[2]
			{
				itemID.ToLower(),
				string.Empty
			});
		}
		if (!PortCompat.HasAndroidBridge && PortCompat.FreeStore)
		{
			// Port: there is no billing service. Report the request as accepted and completed, so the
			// game's own unlock code runs (see PortCompat.FreeStore).
			HandlePurchaseResponse(itemID, ResultCode.RESULT_OK.ToString());
			PurchaseChangeResult change = HandlePurchaseStateChange(itemID, "PURCHASED");
			if (change == PurchaseChangeResult.Inventory)
			{
				IEnumerator save = InventoryMgr.Inst.Save();
				while (save.MoveNext())
				{
				}
			}
			SaveManager.Inst.SaveDataSync();
			return true;
		}
		return false;
	}

	public bool RequestPurchase(ListingMgr.Record record)
	{
		return RequestPurchase(record.PurchaseID);
	}

	public bool RestoreTransactions()
	{
		mRestoreCount = 0;
		if (PortCompat.HasAndroidBridge && mStatus == Status.SUPPORTED)
		{
			try
			{
				return mBilling.Call<bool>("RequestRestoreTransactions", new object[0]);
			}
			catch (AndroidJavaException)
			{
				return false;
			}
		}
		return false;
	}

	public bool IsRestoring()
	{
		return false;
	}

	public int GetResultCount()
	{
		return mResults.Count;
	}

	public bool GetNextResult(out Result result)
	{
		if (mResults.Count > 0)
		{
			result = mResults[0];
			mResults.RemoveAt(0);
			DebugLog(string.Concat("Res0: ", result.mType, " code: ", result.mCode));
			return true;
		}
		result = mNone;
		return false;
	}

	private void Start()
	{
		if (sInst != null && sInst != this)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		if (PortCompat.HasAndroidBridge)
		{
			mBillingClass = new AndroidJavaClass("com.silvertree.cordy.Billing");
			mBilling = mBillingClass.CallStatic<AndroidJavaObject>("Inst", new object[0]);
			if (!mBilling.Call<bool>("RequestCheckBillingSupport", new object[0]))
			{
				mStatus = Status.UNSUPPORTED;
			}
		}
		else
		{
			// Port: no billing service exists; store items are simply granted when FreeStore is on.
			mStatus = PortCompat.FreeStore ? Status.SUPPORTED : Status.UNSUPPORTED;
		}
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		sInst = this;
	}

	private void HandlePurchaseResponse(string productID, string responseCode)
	{
		DebugLog("Server Received Purchase Request: " + productID + " : " + responseCode);
		ListingMgr.Record listingFor = ListingMgr.Inst.GetListingFor(productID);
		mResults.Add(new Result(ResultType.PURCHASE_REQUEST_RECEIVED, listingFor, responseCode));
	}

	private void HandleRestoreResponse(string responseCode)
	{
		DebugLog("Server Received Restore Request: " + responseCode);
		mResults.Add(new Result(ResultType.RESTORE_REQUEST_RECEIVED, null, responseCode));
	}

	public PurchaseChangeResult HandlePurchaseStateChange(string productID, string purchaseState)
	{
		DebugLog("Purchase State Changed: " + productID + " : " + purchaseState);
		ListingMgr.Record record = ListingMgr.Inst.GetListingFor(productID);
		if (record == null)
		{
			InventoryMgr.Record recordById = InventoryMgr.Inst.GetRecordById(productID);
			if (recordById != null)
			{
				ListingMgr.InventoryRecord inventoryRecord = new ListingMgr.InventoryRecord();
				inventoryRecord.asset = recordById;
				inventoryRecord.price.numberOfPennies = 0;
				record = inventoryRecord;
				ListingMgr.Inst.PostListing(record);
			}
			else
			{
				SaveManager.DataV2.LevelRecord levelRecord = SaveManager.Inst.GetLevelRecord(productID);
				if (levelRecord != null)
				{
					ListingMgr.LevelRecord levelRecord2 = new ListingMgr.LevelRecord();
					levelRecord2.data = levelRecord;
					levelRecord2.price.numberOfPennies = 0;
					record = levelRecord2;
					ListingMgr.Inst.PostListing(record);
				}
				else
				{
					SaveManager.DataV2.HubRecord hubRecord = SaveManager.Inst.GetHubRecord(productID);
					if (hubRecord != null)
					{
						ListingMgr.HubRecord hubRecord2 = new ListingMgr.HubRecord();
						hubRecord2.data = hubRecord;
						hubRecord2.price.numberOfPennies = 0;
						record = hubRecord2;
						ListingMgr.Inst.PostListing(record);
					}
					else
					{
						SaveManager.DataV2.FullGameRecord fullGameRecord = SaveManager.Inst.GetFullGameRecord(productID);
						if (fullGameRecord != null)
						{
							ListingMgr.FullGameRecord fullGameRecord2 = new ListingMgr.FullGameRecord();
							fullGameRecord2.data = fullGameRecord;
							fullGameRecord2.price.numberOfPennies = 0;
							record = fullGameRecord2;
							ListingMgr.Inst.PostListing(record);
						}
					}
				}
			}
		}
		if (record != null)
		{
			if (purchaseState == "PURCHASED")
			{
				if (!forceHide && ((!record.announced && !record.GetUnlockState()) || forceNotify))
				{
					DebugLog("you bought: " + record.PurchaseID);
					record.announced = true;
					AddPSC(new Result(ResultType.PURCHASE_STATE_CHANGED, record, purchaseState));
					if (!SaveManager.Inst.data.hasBoughtSomething)
					{
						Analytics.Inst.FirstTimePurchaseEvent(record.PurchaseID);
						SaveManager.Inst.data.hasBoughtSomething = true;
					}
					Analytics.Inst.PurchaseEvent(record.PurchaseID);
				}
				record.SetUnlockState(true);
				mRestoreCount++;
			}
			else
			{
				if (record.GetUnlockState())
				{
					AddPSC(new Result(ResultType.PURCHASE_STATE_CHANGED, record, purchaseState));
					DebugLog("not purchased: " + productID + " was " + purchaseState);
				}
				record.SetUnlockState(false);
			}
			if (record is ListingMgr.InventoryRecord)
			{
				DebugLog("inventory");
				return PurchaseChangeResult.Inventory;
			}
			DebugLog("level");
			return PurchaseChangeResult.Level;
		}
		DebugLog("null:" + productID);
		return PurchaseChangeResult.None;
	}

	private void AddPSC(Result result)
	{
		mResults.RemoveAll((Result item) => item.mType == ResultType.PURCHASE_STATE_CHANGED && item.mRecord.PurchaseID == result.mRecord.PurchaseID);
		mResults.Add(result);
	}

	private void Update()
	{
		if (!PortCompat.HasAndroidBridge || MetagameHelper.loadedLevelName == "Bootstrap" || (MetagameHelper.Inst.Status != MetagameHelper.FlowStatus.Gameplay && MetagameHelper.Inst.Status != MetagameHelper.FlowStatus.CustomOutro))
		{
			return;
		}
		float num = Time.realtimeSinceStartup - mLastCheckedTime;
		if (!(num > 3f))
		{
			return;
		}
		mLastCheckedTime = Time.realtimeSinceStartup;
		string text = mBillingClass.CallStatic<string>("PopMessage", new object[0]);
		while (text != null && text != string.Empty)
		{
			Hashtable hashtable = JSON.JsonDecode(text) as Hashtable;
			string text2 = hashtable["type"] as string;
			Hashtable hashtable2 = hashtable["data"] as Hashtable;
			switch (text2)
			{
			case "DebugLog":
			{
				string text3 = hashtable2["msg"] as string;
				DebugLog("[LOG] " + text3);
				break;
			}
			case "RequestCheckBillingSupportResult":
			{
				string text4 = hashtable2["ResponseCode"] as string;
				if (text4 == "RESULT_OK")
				{
					mStatus = Status.SUPPORTED;
					DebugLog("billing supported");
				}
				else
				{
					mStatus = Status.UNSUPPORTED;
					DebugLog("billing NOT supported");
				}
				break;
			}
			case "PurchaseRequestResult":
			{
				string responseCode2 = hashtable2["ResponseCode"] as string;
				string productID2 = hashtable2["productID"] as string;
				HandlePurchaseResponse(productID2, responseCode2);
				break;
			}
			case "RestoreTransactionsResult":
			{
				string responseCode = hashtable2["ResponseCode"] as string;
				HandleRestoreResponse(responseCode);
				break;
			}
			case "PurchaseStateChanged":
			{
				ArrayList arrayList = hashtable2["items"] as ArrayList;
				List<string> list = new List<string>();
				bool flag = false;
				for (int i = 0; i < arrayList.Count; i++)
				{
					Hashtable hashtable3 = arrayList[i] as Hashtable;
					string productID = hashtable3["productId"] as string;
					string purchaseState = hashtable3["purchaseState"] as string;
					string item = hashtable3["notificationId"] as string;
					switch (HandlePurchaseStateChange(productID, purchaseState))
					{
					case PurchaseChangeResult.Inventory:
						flag = true;
						break;
					}
					list.Add(item);
				}
				if (flag)
				{
					IEnumerator enumerator = InventoryMgr.Inst.Save();
					while (enumerator.MoveNext())
					{
					}
				}
				SaveManager.Inst.SaveDataSync();
				for (int j = 0; j < list.Count; j++)
				{
					mBilling.Call<bool>("ConfirmNotification", new object[1] { list[j] });
				}
				break;
			}
			}
			text = mBillingClass.CallStatic<string>("PopMessage", new object[0]);
		}
	}
}
