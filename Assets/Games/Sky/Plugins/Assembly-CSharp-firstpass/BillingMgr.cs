using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BillingMgr : MonoBehaviour
{
	public class SavedData : IStorable
	{
		public int pendingCount;

		public bool hasBoughtSomething;

		public bool isFirstTime = true;

		public object Clone()
		{
			return MemberwiseClone();
		}
	}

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

	public class Result
	{
		public ResultType mType;

		public ResultCode mCode;

		public string mId = string.Empty;

		public string mTransactionId = string.Empty;

		public Result(ResultType type, string id, string transactionId, string code)
		{
			mType = type;
			mId = id;
			mTransactionId = transactionId;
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
			DebugLog(string.Concat("[Result] type: ", mType, " productID: ", mId, " notification: ", mTransactionId, " code: ", mCode));
		}
	}

	private const float WAIT_FOR_NEW_MESSAGE_TIME = 20f;

	public const string KEY = "BillingMgr";

	public bool DBGBillingSupported = true;

	public float DBGResponseDelayInSec = 1f;

	public float DBGPurchaseStateChangeDelayInSec = 1f;

	public ResultCode DBGResponseCode = ResultCode.RESULT_OK;

	public ResultCode DBGPurchaseState = ResultCode.PURCHASED;

	public string DBGProductID = "cos_balloon_hat";

	private static BillingMgr sInst;

	private Status mStatus;

	private Result mNone = new Result(ResultType.NONE, string.Empty, string.Empty, ResultCode.RESULT_ERROR.ToString());

	private AndroidJavaClass mBillingClass;

	private AndroidJavaObject mBilling;

	private List<Result> mResults = new List<Result>();

	private float mLastCheckedTime;

	private int mRestoreCount;

	private SavedData mSavedData;

	public static BillingMgr Inst
	{
		get
		{
			if (!sInst)
			{
				new GameObject("BillingMgr(Clone)").AddComponent<BillingMgr>();
			}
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

	public void Dummy()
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
			// Port: report the request as accepted and completed, so the game's own reward code runs.
			HandlePurchaseResponse(itemID, ResultCode.RESULT_OK.ToString());
			HandlePurchaseStateChange(itemID, "port-free-store", "PURCHASED");
			return true;
		}
		return false;
	}

	public bool RestoreTransactions()
	{
		mRestoreCount = 0;
		if (PortCompat.HasAndroidBridge && mStatus == Status.SUPPORTED)
		{
			return mBilling.Call<bool>("RequestRestoreTransactions", new object[0]);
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

	private void Awake()
	{
		if (sInst != null)
		{
			Debug.LogError("multiple instance");
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		sInst = this;
		if (PortCompat.HasAndroidBridge)
		{
			mBillingClass = new AndroidJavaClass("com.silvertree.framework.Billing");
			mBilling = mBillingClass.CallStatic<AndroidJavaObject>("Inst", new object[0]);
			if (!mBilling.Call<bool>("RequestCheckBillingSupport", new object[0]))
			{
				DebugLog("Error Request Market check");
				mStatus = Status.UNSUPPORTED;
			}
		}
		else if (PortCompat.FreeStore)
		{
			// Port: no billing service exists, store items are simply granted (see PortCompat.FreeStore).
			mStatus = Status.SUPPORTED;
		}
		mSavedData = GamePrefs.Get("BillingMgr", new SavedData());
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	public void Save()
	{
		GamePrefs.Set("BillingMgr", mSavedData);
		GamePrefs.SaveForce();
	}

	private void HandlePurchaseResponse(string productID, string responseCode)
	{
		DebugLog("Server Received Purchase Request: " + productID + " : " + responseCode);
		mResults.Add(new Result(ResultType.PURCHASE_REQUEST_RECEIVED, productID, string.Empty, responseCode));
		if (responseCode == ResultCode.RESULT_OK.ToString())
		{
			mSavedData.pendingCount++;
			DebugLog("inc: " + mSavedData.pendingCount);
			Save();
		}
	}

	private void HandleRestoreResponse(string responseCode)
	{
		DebugLog("Server Received Restore Request: " + responseCode);
		mResults.Add(new Result(ResultType.RESTORE_REQUEST_RECEIVED, string.Empty, string.Empty, responseCode));
	}

	public void HandlePurchaseStateChange(string productID, string notificationID, string purchaseState)
	{
		DebugLog("Purchase State Changed: " + productID + " : " + purchaseState);
		if (purchaseState == "PURCHASED")
		{
			if (mSavedData.pendingCount > 0)
			{
				mSavedData.pendingCount--;
				DebugLog("dec: " + mSavedData.pendingCount);
			}
			AddPSC(new Result(ResultType.PURCHASE_STATE_CHANGED, productID, notificationID, purchaseState));
			if (!mSavedData.hasBoughtSomething)
			{
				Analytics.Inst.FirstTimePurchaseEvent(productID);
				mSavedData.hasBoughtSomething = true;
			}
			Analytics.Inst.PurchaseEvent(productID);
			mRestoreCount++;
		}
		else
		{
			AddPSC(new Result(ResultType.PURCHASE_STATE_CHANGED, productID, notificationID, purchaseState));
			DebugLog("not purchased: " + productID + " was " + purchaseState);
		}
		Save();
	}

	private void AddPSC(Result result)
	{
		mResults.Add(result);
	}

	private void Update()
	{
		if (!PortCompat.HasAndroidBridge || Application.loadedLevelName == "Opening")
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
				for (int i = 0; i < arrayList.Count; i++)
				{
					Hashtable hashtable3 = arrayList[i] as Hashtable;
					string productID = hashtable3["productId"] as string;
					string purchaseState = hashtable3["purchaseState"] as string;
					string notificationID = hashtable3["notificationId"] as string;
					HandlePurchaseStateChange(productID, notificationID, purchaseState);
				}
				break;
			}
			}
			text = mBillingClass.CallStatic<string>("PopMessage", new object[0]);
		}
	}

	public void ConfirmTransaction(string transactionID)
	{
		if (!PortCompat.HasAndroidBridge)
		{
			return;
		}
		mBilling.Call<bool>("ConfirmNotification", new object[1] { transactionID });
	}
}
