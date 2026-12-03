using System;

[Serializable]
public class Track
{
	public IndirectReference spawnablePrefabRef;

	public Bar[] Bars;

	public bool disabled;

	public Spawnable spawnablePrefab
	{
		get
		{
			return spawnablePrefabRef.Get<Spawnable>();
		}
		set
		{
			spawnablePrefabRef.Set(value);
		}
	}

	public bool enabled
	{
		get
		{
			return !disabled;
		}
		set
		{
			disabled = !value;
		}
	}

	public void EnsureConsistency()
	{
		if (Bars == null)
		{
			Bars = new Bar[0];
		}
	}
}
