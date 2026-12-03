using UnityEngine;

public interface ICordyController
{
	MonoBehaviour AsBehaviour { get; }

	void InitializeController(Cordy cordy);

	bool CanEnterController(ICordyController previousController);

	bool CanLeaveController(ICordyController nextController);

	void EnterController(ICordyController previousController);

	void FixedUpdateController();

	void LeaveController(ICordyController nextController);
}
