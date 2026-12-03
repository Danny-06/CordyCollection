using UnityEngine;

public interface IPullable
{
	Rigidbody Body { get; }

	Plane Plane { get; }

	Transform Root { get; }

	bool IsGrounded { get; }

	void EnablePull(bool flag, IPuller puller);

	float GetPullDistance();

	Vector3 GetGroundPosition();
}
