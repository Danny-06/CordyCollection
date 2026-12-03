using UnityEngine;

public interface IBreaker
{
	bool CanBreak(Vector3? breakPos);

	void OnBreak();
}
