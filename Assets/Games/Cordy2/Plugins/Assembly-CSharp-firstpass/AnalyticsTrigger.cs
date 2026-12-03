using System.Collections.Generic;
using UnityEngine;

public class AnalyticsTrigger : TagTrigger
{
	public string analyticsData;

	protected override void OnTagEnter(Collider c)
	{
		FlurryHelper.Inst.flurryLogEvent("LevelPenetration", new KeyValuePair<string, string>("data", analyticsData));
	}
}
