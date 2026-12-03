using UnityEngine;

public class ToggleBtn
{
	private AnimLayer mFlourish;

	private bool mToggled;

	public bool IsToggled
	{
		get
		{
			return mToggled;
		}
	}

	public ToggleBtn(Sprite keySprite, AnimLayer flourish)
	{
		mFlourish = flourish;
		mFlourish.timeOverride = 0f;
	}

	public void Toggle(bool flag)
	{
		if (mToggled != flag)
		{
			mToggled = flag;
			if (mToggled)
			{
				mFlourish.timeOverride = Mathf.Max(0.35f, mFlourish.timeOverride.Value);
				mFlourish.OverridePlay();
			}
			else
			{
				mFlourish.timeOverride = Mathf.Min(mFlourish.timeOverride.Value, 0.65f);
				mFlourish.OverrideRewind();
			}
		}
	}

	public void OnClicked()
	{
		mFlourish.timeOverride = 0f;
		mFlourish.OverridePlay();
	}

	public bool CanClick()
	{
		return !mToggled;
	}
}
