using UnityEngine;

public interface IThrowable
{
	PlaneBody AsPlaneBody();

	GameObject GetColliderGroup();

	bool CanPull();

	void BeginPull(Plug plug);

	void BeganPull();

	bool BeginLift();

	void Throw(Vector3 direction);
}
