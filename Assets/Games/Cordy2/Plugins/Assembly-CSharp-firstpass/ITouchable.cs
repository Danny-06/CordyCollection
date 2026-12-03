using UnityEngine;

public interface ITouchable
{
	void GetTouchableInfo(out bool canBeTouched, out bool couldBeTouched, out bool shouldBeTouched, out bool highPriority, out float priorityBoost);

	Vector3 GetWorldPosition();

	MonoBehaviour GetMonoBehavior();
}
