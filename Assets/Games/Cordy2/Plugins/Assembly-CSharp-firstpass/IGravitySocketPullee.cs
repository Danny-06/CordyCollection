using UnityEngine;

public interface IGravitySocketPullee
{
	void AddForce(Vector3 force);

	void Freeze(Vector3 position, bool disablePlaneConstraints);

	Vector3 GetPosition();

	bool IsPullable();

	MonoBehaviour GetMonoBehaviour();
}
