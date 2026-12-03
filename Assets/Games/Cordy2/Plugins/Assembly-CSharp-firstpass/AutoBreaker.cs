using UnityEngine;

public class AutoBreaker : ReloadableMonoBehaviour, IBreaker
{
	bool IBreaker.CanBreak(Vector3? breakPos)
	{
		return true;
	}

	void IBreaker.OnBreak()
	{
	}
}
