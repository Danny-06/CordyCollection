using UnityEngine;

public interface IPressable
{
	bool CanPress(Collision presserCollision);

	void Press();

	bool ShouldDisableOnPress();
}
