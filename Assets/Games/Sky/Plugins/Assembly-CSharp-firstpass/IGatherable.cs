using UnityEngine;

public interface IGatherable
{
	bool CanGather();

	GatherableApp GetApp();

	void Gather(out Transform item);
}
