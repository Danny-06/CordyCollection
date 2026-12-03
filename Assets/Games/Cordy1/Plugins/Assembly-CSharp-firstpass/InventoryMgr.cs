using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class InventoryMgr
{
	public class Record : IStorable
	{
		public string id;

		public string description = string.Empty;

		public bool isUnlocked;

		public int sortIndex;

		public bool IsListed
		{
			get
			{
				return ListingMgr.Inst.IsListed(id);
			}
		}

		public ListingMgr.Record Listing
		{
			get
			{
				return ListingMgr.Inst.GetListingFor(id);
			}
		}

		public bool HasResource
		{
			get
			{
				return id != null && ResourceMgr.Inst.Find<Resource>(id) != null;
			}
		}

		public Resource Resource
		{
			get
			{
				return ResourceMgr.Inst.Find<Resource>(id);
			}
		}

		public bool ShouldDisplay
		{
			get
			{
				return isUnlocked || (SettingsMgr.Inst.PurchaseMode != PurchasesMode.Disallow && IsListed);
			}
		}

		public void CopyFrom(Record src)
		{
			id = src.id;
			description = src.description;
			isUnlocked = src.isUnlocked;
		}

		public void InitializeData(object userdata, int arrayIndex)
		{
			id = null;
			description = string.Empty;
			isUnlocked = false;
		}
	}

	public class DataV1 : IStorable
	{
		public IStorable[] props;

		public IStorable[] materials;

		public void InitializeData(object userdata, int arrayIndex)
		{
			InventoryMgr inventoryMgr = (InventoryMgr)userdata;
			props = new Record[inventoryMgr.Props.Count];
			materials = new Record[inventoryMgr.Materials.Count];
			for (int i = 0; i < props.Length; i++)
			{
				props[i] = new Record();
				((Record)props[i]).CopyFrom(inventoryMgr.Props[i]);
			}
			for (int j = 0; j < materials.Length; j++)
			{
				materials[j] = new Record();
				((Record)materials[j]).CopyFrom(inventoryMgr.Materials[j]);
			}
		}
	}

	private const string kFileName = "inventory.bin";

	public readonly List<Record> Materials = new List<Record>();

	public readonly List<Record> Props = new List<Record>();

	private static InventoryMgr sInst;

	private static bool sIsDataLoaded;

	private StorageHandle mHandle;

	private Dictionary<string, Record> mIdToRecord = new Dictionary<string, Record>();

	public bool IsDataLoaded
	{
		get
		{
			return sIsDataLoaded;
		}
	}

	public static InventoryMgr Inst
	{
		get
		{
			if (sInst == null)
			{
				sInst = new InventoryMgr();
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

	public Record NoneProp
	{
		get
		{
			return Props[0];
		}
	}

	public Record NoneMaterial
	{
		get
		{
			return Materials[0];
		}
	}

	private InventoryMgr()
	{
		Props.Add(new Record
		{
			description = Text.Inst["noprops"],
			isUnlocked = true
		});
		Materials.Add(new Record
		{
			description = Text.Inst["defmat"],
			isUnlocked = true
		});
	}

	public Record GetRecordById(string id)
	{
		id = ProductId.From(id);
		if (mIdToRecord.ContainsKey(id))
		{
			return mIdToRecord[id];
		}
		return null;
	}

	public bool IsProp(Record r)
	{
		return Props.Contains(r);
	}

	public bool IsMaterial(Record r)
	{
		return Materials.Contains(r);
	}

	public IEnumerator Load()
	{
		if (sIsDataLoaded)
		{
			yield break;
		}
		LoadFile("resources.csv");
		while (mHandle != null)
		{
			yield return null;
		}
		for (int i = 0; i < Props.Count; i++)
		{
			if (Props[i].id != null && Props[i].id != string.Empty)
			{
				mIdToRecord.Add(ProductId.From(Props[i].id), Props[i]);
			}
		}
		for (int j = 0; j < Materials.Count; j++)
		{
			if (Materials[j].id != null && Materials[j].id != string.Empty)
			{
				mIdToRecord.Add(ProductId.From(Materials[j].id), Materials[j]);
			}
		}
		if (Storage<DataV1, EncryptedIO<DataV1>>.DoesFileExist("inventory.bin"))
		{
			DataV1 data = new DataV1();
			mHandle = Storage<DataV1, EncryptedIO<DataV1>>.StartRead("inventory.bin", data);
			while (mHandle.MoveNext())
			{
				yield return null;
			}
			if (mHandle.GetResult() == StorageHandle.Result.OK)
			{
				for (int k = 0; k < data.props.Length; k++)
				{
					Record saved = (Record)data.props[k];
					if (saved.id != null && saved.id != string.Empty)
					{
						Record record = GetRecordById(saved.id);
						if (record != null)
						{
							record.isUnlocked = saved.isUnlocked;
						}
					}
				}
				for (int l = 0; l < data.materials.Length; l++)
				{
					Record saved2 = (Record)data.materials[l];
					if (saved2.id != null && saved2.id != string.Empty)
					{
						Record record2 = GetRecordById(saved2.id);
						if (record2 != null)
						{
							record2.isUnlocked = saved2.isUnlocked;
						}
					}
				}
			}
			mHandle = null;
		}
		// Port: there is no store (see PortCompat.GameUnlocked): what it sold is simply owned.
		if (PortCompat.GameUnlocked)
		{
			foreach (Record item in Props)
			{
				if (PortCompat.IsStoreItem(item.id))
				{
					item.isUnlocked = true;
				}
			}
			foreach (Record item2 in Materials)
			{
				if (PortCompat.IsStoreItem(item2.id))
				{
					item2.isUnlocked = true;
				}
			}
		}
		sIsDataLoaded = true;
	}

	public IEnumerator Save()
	{
		DataV1 data = new DataV1();
		data.InitializeData(this, -1);
		while (mHandle != null)
		{
			yield return null;
		}
		mHandle = Storage<DataV1, EncryptedIO<DataV1>>.StartWrite("inventory.bin", data);
		while (mHandle.MoveNext())
		{
			yield return null;
		}
		mHandle = null;
	}

	private string GetURLForBundle(string id)
	{
		return string.Format("{0}.assetBundle", id);
	}

	private void LoadFile(string url)
	{
		// Port: the csv is read from Assets/Resources/Bootstrap (it used to be read out of the APK).
		byte[] buffer = PortCompat.ReadBundledFile(url);
		MemoryStream stream = new MemoryStream(buffer);
		CsvReader csvReader = new CsvReader(stream);
		using (csvReader)
		{
			while (csvReader.ReadNextRecord())
			{
				string uRLForBundle = GetURLForBundle((2 >= csvReader.Fields.Count) ? string.Empty : csvReader.Fields[2]);
				BundleResource bundleResource = ResourceMgr.Inst.Find<BundleResource>(uRLForBundle);
				if (bundleResource == null)
				{
					bundleResource = new BundleResource(uRLForBundle);
					ResourceMgr.Inst.Register(bundleResource);
				}
				Record record = new Record();
				record.id = ((1 >= csvReader.Fields.Count) ? string.Empty : csvReader.Fields[1]);
				record.description = ((3 >= csvReader.Fields.Count) ? string.Empty : csvReader.Fields[3]);
				record.sortIndex = ((4 < csvReader.Fields.Count) ? int.Parse(csvReader.Fields[4]) : 0);
				if (csvReader.Fields[0] == "p")
				{
					Props.Add(record);
					ResourceMgr.Inst.Register(new AssetResource<GameObject>(record.id, bundleResource));
				}
				else
				{
					Materials.Add(record);
					ResourceMgr.Inst.Register(new AssetResource<Material>(record.id, bundleResource));
				}
			}
		}
	}
}
