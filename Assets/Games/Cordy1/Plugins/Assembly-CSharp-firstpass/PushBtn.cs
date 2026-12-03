using UnityEngine;

public class PushBtn
{
	internal Sprite mSprite;

	private AnimLayer mFlourish;

	private bool mShaded;

	public PushBtn(Sprite keySprite, AnimLayer flourish)
	{
		mSprite = keySprite;
		mFlourish = flourish;
		mFlourish.trackOverride = 1;
		mFlourish.timeOverride = 0f;
	}

	public void EnableShade(bool flag)
	{
		mShaded = flag;
		mSprite.modColor = ((!mShaded) ? Color.white : Dialog.kTintPress);
	}

	public void OnClicked()
	{
		if (!mShaded)
		{
			mFlourish.timeOverride = 0f;
			mFlourish.OverrideSeesaw();
		}
	}

	public bool CanClick()
	{
		return !mShaded;
	}
}
