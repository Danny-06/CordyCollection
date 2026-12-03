using System;
using System.Collections;

public class LevelTag : Dispatcher
{
	public string tagName = "something";

	public string sceneNameOverride;

	public bool autoCheckOnStart = true;

	public bool missingIfHaveTagStar;

	public bool missingIfLevelNotCompleted;

	public bool missingIfGameNotPurchased;

	private string SceneName
	{
		get
		{
			return (sceneNameOverride.Length == 0) ? MetagameHelper.loadedSceneName : sceneNameOverride;
		}
	}

	public event Callback onHadTag;

	public event Callback onMissingTag;

	private void Start()
	{
		UpdateMgr.Inst.StartSequence(null, DoStart(), SequenceType.RealTime, true);
	}

	private IEnumerator DoStart()
	{
		if (sceneNameOverride == MetagameHelper.loadedSceneName)
		{
			sceneNameOverride = string.Empty;
		}
		if (autoCheckOnStart)
		{
			yield return null;
			CheckTag(this);
		}
	}

	public int GetLiveOpTag()
	{
		return LiveOps.CheckTag(SceneName, tagName);
	}

	public void CheckTag(Dispatcher sender)
	{
		int num = -1;
		LevelStatusData lSD = GetLSD();
		if (lSD != null)
		{
			num = Array.IndexOf(lSD.levelTags, tagName);
		}
		if (num == -1)
		{
			num = GetLiveOpTag();
		}
		if (lSD != null && num != -1 && missingIfHaveTagStar && Array.IndexOf(lSD.tagStars, LiveOps.GetActiveTagID(SceneName, tagName)) != -1)
		{
			num = -1;
		}
		if (num != -1 && missingIfLevelNotCompleted && (lSD == null || !lSD.completed))
		{
			num = -1;
		}
		if (num != -1 && missingIfGameNotPurchased && (!Purchase.InstExists || !Purchase.Inst.IsPreviouslyPurchased()))
		{
			num = -1;
		}
		if (num == -1)
		{
			if (onMissingTag != null)
			{
				onMissingTag(this);
			}
		}
		else if (onHadTag != null)
		{
			onHadTag(this);
		}
	}

	public void SetTag(Dispatcher sender)
	{
		if (sceneNameOverride.Length == 0)
		{
			LevelStatusData lSD = GetLSD();
			if (lSD != null)
			{
				ArrayHelper.AddIfUnique(ref lSD.levelTags, tagName);
			}
		}
	}

	public void ClearTag(Dispatcher sender)
	{
		if (sceneNameOverride.Length == 0)
		{
			LevelStatusData lSD = GetLSD();
			if (lSD != null)
			{
				ArrayHelper.Remove(ref lSD.levelTags, tagName);
			}
		}
	}

	private LevelStatusData GetLSD()
	{
		if (GameStatusData.Inst != null)
		{
			if (sceneNameOverride.Length != 0)
			{
				return GameStatusData.Inst.GetExistingLevelStatus(sceneNameOverride);
			}
			return GameStatusData.Inst.GetOrCreateLevelStatus(MetagameHelper.loadedSceneName);
		}
		return null;
	}
}
