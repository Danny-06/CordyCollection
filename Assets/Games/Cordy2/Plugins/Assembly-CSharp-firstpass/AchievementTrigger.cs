using UnityEngine;

public class AchievementTrigger : TagTrigger
{
	public string achievementId;

	public bool keepAlive;

	public new void Awake()
	{
		base.Awake();
		if (keepAlive)
		{
			PlanarStream.DisableAutomaticDespawn(base.gameObject.transform);
		}
	}

	protected override void OnTagEnter(Collider c)
	{
		if ((bool)CordyInput.Inst && CordyInput.Inst.enabled)
		{
			Achievement.Inst.Unlock(achievementId);
		}
	}

	public void TriggerUnlockAchievement(Dispatcher sender)
	{
		Achievement.Inst.Unlock(achievementId);
	}
}
