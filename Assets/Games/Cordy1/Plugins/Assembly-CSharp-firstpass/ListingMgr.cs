using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class ListingMgr
{
	public abstract class Record
	{
		public Price price;

		public bool announced;

		public abstract string PurchaseID { get; }

		public abstract bool GetUnlockState();

		public abstract void SetUnlockState(bool unlock);
	}

	public class InventoryRecord : Record
	{
		public InventoryMgr.Record asset;

		public override string PurchaseID
		{
			get
			{
				return ProductId.From(asset.id);
			}
		}

		public override bool GetUnlockState()
		{
			return asset.isUnlocked;
		}

		public override void SetUnlockState(bool unlock)
		{
			asset.isUnlocked = unlock;
		}
	}

	public class FullGameRecord : Record
	{
		public SaveManager.DataV2.FullGameRecord data;

		public override string PurchaseID
		{
			get
			{
				return ProductId.From(data.id);
			}
		}

		public override bool GetUnlockState()
		{
			return data.unlocked;
		}

		public override void SetUnlockState(bool unlock)
		{
			data.unlocked = unlock;
			if (!JavaHelper.IsTablet || !(data.id == "fullgame_phone"))
			{
				SaveManager.Inst.UnlockLevelsOnPurchase(unlock);
			}
		}
	}

	public class LevelRecord : Record
	{
		public SaveManager.DataV2.LevelRecord data;

		public override string PurchaseID
		{
			get
			{
				return ProductId.From(data.name);
			}
		}

		public override bool GetUnlockState()
		{
			return data._unlocked;
		}

		public override void SetUnlockState(bool unlock)
		{
			data._unlocked = unlock;
			SaveManager.Inst.UnlockLevelsOnPurchase(unlock);
			if (!unlock && !Application.isEditor)
			{
				SaveManager.Inst.data.needsToRestoreTransactions = true;
			}
		}
	}

	public class HubRecord : Record
	{
		public SaveManager.DataV2.HubRecord data;

		public override string PurchaseID
		{
			get
			{
				return ProductId.From(data.id);
			}
		}

		public override bool GetUnlockState()
		{
			return data.unlocked;
		}

		public override void SetUnlockState(bool unlock)
		{
			data.unlocked = unlock;
			SaveManager.Inst.UnlockLevelsOnPurchase(unlock);
			if (!unlock && !Application.isEditor)
			{
				SaveManager.Inst.data.needsToRestoreTransactions = true;
			}
		}
	}

	public readonly List<Record> Listings = new List<Record>();

	private Dictionary<string, Record> mIdToRecord = new Dictionary<string, Record>();

	private static bool sIsDataLoaded;

	private static ListingMgr sInst;

	private int mTriedCount;

	public static ListingMgr Inst
	{
		get
		{
			if (sInst == null)
			{
				sInst = new ListingMgr();
			}
			if (MetagameHelper.loadedLevelName != "Bootstrap" && !sIsDataLoaded)
			{
				IEnumerator enumerator = sInst.Load();
				while (enumerator.MoveNext())
				{
				}
			}
			return sInst;
		}
	}

	private ListingMgr()
	{
	}

	public void ClearPurchases()
	{
		for (int i = 0; i < Listings.Count; i++)
		{
			Listings[i].SetUnlockState(false);
		}
	}

	public void PostListing(Record record)
	{
		if (!mIdToRecord.ContainsKey(record.PurchaseID))
		{
			mIdToRecord.Add(record.PurchaseID, record);
			Listings.Add(record);
		}
	}

	public bool IsListed(string id)
	{
		if (SettingsMgr.Inst.PurchaseMode == PurchasesMode.Disallow)
		{
			return false;
		}
		return mIdToRecord.ContainsKey(ProductId.From(id));
	}

	public Record GetListingFor(string id)
	{
		if (SettingsMgr.Inst.PurchaseMode == PurchasesMode.Disallow)
		{
			return null;
		}
		id = ProductId.From(id);
		if (mIdToRecord.ContainsKey(id))
		{
			return mIdToRecord[id];
		}
		return null;
	}

	public Record GetListingForFullGame()
	{
		if (JavaHelper.IsTablet)
		{
			if (mIdToRecord.ContainsKey("fullgame_tablet"))
			{
				return mIdToRecord["fullgame_tablet"];
			}
			return null;
		}
		if (mIdToRecord.ContainsKey("fullgame_phone"))
		{
			return mIdToRecord["fullgame_phone"];
		}
		return null;
	}

	public Record GetListingForFullGamePhone()
	{
		if (mIdToRecord.ContainsKey("fullgame_phone"))
		{
			return mIdToRecord["fullgame_phone"];
		}
		return null;
	}

	public Record GetListingForFullGameTablet()
	{
		if (mIdToRecord.ContainsKey("fullgame_tablet"))
		{
			return mIdToRecord["fullgame_tablet"];
		}
		return null;
	}

	public Record GetListingForUpgradeFullGame()
	{
		if (mIdToRecord.ContainsKey("fullgame_upgrade"))
		{
			return mIdToRecord["fullgame_upgrade"];
		}
		return null;
	}

	public IEnumerator Load()
	{
		float MaxWaitSec = 15f;
		if (mTriedCount < 3)
		{
			MaxWaitSec += 15f * (float)mTriedCount;
		}
		mTriedCount++;
		sIsDataLoaded = true;
		// Port: the list of store items and their prices used to be downloaded at every start from
		// http://cordygame.appspot.com/etc/listing.csv. A copy of that file is now part of the project
		// (Assets/Resources/Bootstrap/listing.csv), so the store does not depend on that server.
		string listingText = Encoding.UTF8.GetString(PortCompat.ReadBundledFile("listing.csv"));
		// Port: there is no store (see PortCompat.GameUnlocked), so nothing is listed and nothing has a price.
		if (PortCompat.GameUnlocked || listingText.Length == 0)
		{
			yield break;
		}
		Dictionary<string, Record> records = new Dictionary<string, Record>();
		CsvReader reader = new CsvReader(Encoding.UTF8, listingText);
		using (reader)
		{
			Price price = default(Price);
			while (reader.ReadNextRecord())
			{
				if (reader.Fields.Count < 3)
				{
					yield break;
				}
				string type = reader.Fields[0];
				string id = reader.Fields[1];
				price.ReadableText = string.Empty;
				price.numberOfPennies = (int)Convert.ToDecimal(reader.Fields[2]);
				if (PortCompat.FreeStore && !PortCompat.HasAndroidBridge)
				{
					// Port: nothing is charged for store items (see PortCompat.FreeStore), so they are
					// shown at no cost instead of at their original prices.
					price.numberOfPennies = 0;
				}
				Record record = null;
				switch (type)
				{
				case "p":
				case "m":
				{
					InventoryMgr.Record invRecord = InventoryMgr.Inst.GetRecordById(id);
					if (invRecord != null)
					{
						record = new InventoryRecord
						{
							asset = invRecord,
							price = price
						};
					}
					break;
				}
				case "l":
					if (SaveManager.Inst.HasBoughtAnyIndivisualLevel())
					{
						SaveManager.DataV2.LevelRecord lvl = SaveManager.Inst.GetLevelRecord(id);
						if (lvl != null)
						{
							record = new LevelRecord
							{
								data = lvl,
								price = price
							};
						}
					}
					break;
				case "h":
				{
					SaveManager.DataV2.HubRecord hub = SaveManager.Inst.GetHubRecord(id);
					if (hub != null)
					{
						record = new HubRecord
						{
							data = hub,
							price = price
						};
					}
					break;
				}
				case "f":
				{
					SaveManager.DataV2.FullGameRecord full = SaveManager.Inst.GetFullGameRecord(id);
					if (full != null)
					{
						record = new FullGameRecord
						{
							data = full,
							price = price
						};
					}
					break;
				}
				}
				if (record != null)
				{
					records.Add(record.PurchaseID, record);
				}
			}
			foreach (KeyValuePair<string, Record> item in records)
			{
				PostListing(item.Value);
			}
		}
	}
}
