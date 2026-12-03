using UnityEngine;

public interface IAnimationState
{
	void Initialize(Animation animation);

	string GetName();

	void ClearWeight();

	void SetWeight(float weight);

	IAnimationState UpdateState(TimeCategory timeType);

	float GetBlendTime(IAnimationState previousState);

	void SetEnable(bool enable);

	bool IsPlaying();

	void SetNormalizedTime(float time);

	float GetNormalizedTime();

	float GetTime();

	float GetLength();

	IAnimationState GetNextState();

	void SetLayer(int layer);

	float GetCurrentWeight();

	MonoBehaviour GetMonoBehaviour();
}
