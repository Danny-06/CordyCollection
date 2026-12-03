using System;

[Serializable]
public class SyncedInt : IStorable
{
	public SyncedInt original;

	public int synced;

	public int current;

	public object Clone()
	{
		SyncedInt syncedInt = new SyncedInt();
		if (original == null)
		{
			syncedInt.original = this;
		}
		else
		{
			syncedInt.original = original;
		}
		syncedInt.synced = synced;
		syncedInt.current = current;
		return syncedInt;
	}

	public void Sync(string name)
	{
		synced = current;
		if (original != null)
		{
			original.synced = current;
		}
	}

	public void Merge(string name, SyncedInt server, bool noNegative = true)
	{
		int num = current - synced;
		int num2 = server.current - synced;
		int num3 = synced + num + num2;
		if (noNegative && num3 < 0)
		{
			num3 = 0;
		}
		current = num3;
		synced = num3;
		if (original != null)
		{
			original.synced = num3;
		}
	}
}
