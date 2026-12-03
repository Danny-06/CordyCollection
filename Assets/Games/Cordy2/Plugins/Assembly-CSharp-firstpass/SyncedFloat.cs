using System;

[Serializable]
public class SyncedFloat : IStorable
{
	public SyncedFloat original;

	public float synced;

	public float current;

	public object Clone()
	{
		SyncedFloat syncedFloat = new SyncedFloat();
		if (original == null)
		{
			syncedFloat.original = this;
		}
		else
		{
			syncedFloat.original = original;
		}
		syncedFloat.synced = synced;
		syncedFloat.current = current;
		return syncedFloat;
	}

	public void Sync(string name)
	{
		synced = current;
		if (original != null)
		{
			original.synced = current;
		}
	}

	public void Merge(string name, SyncedFloat server, bool noNegative = true)
	{
		float num = current - synced;
		float num2 = server.current - synced;
		float num3 = synced + num + num2;
		if (noNegative && num3 < 0f)
		{
			num3 = 0f;
		}
		current = num3;
		synced = num3;
		if (original != null)
		{
			original.synced = num3;
		}
	}
}
