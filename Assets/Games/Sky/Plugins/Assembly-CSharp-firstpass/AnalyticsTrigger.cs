using UnityEngine;

public class AnalyticsTrigger : TagTrigger
{
	public string analyticsData;

	protected override void OnTagEnter(Collider c)
	{
		if (analyticsData != string.Empty)
		{
			Analytics.Inst.DoEvent("LevelPenetration", analyticsData);
		}
	}
}
