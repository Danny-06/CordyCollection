using System.Collections;
using UnityEngine;

public class UIButtonInfo
{
	public AnimLayer layer;

	public Sprite collisionSprite;

	public bool clicked;

	public bool allowed;

	public float extraX;

	public float extraY;

	public float pressedExtraExtraX;

	public float pressedExtraExtraY;

	public int pressTrack;

	public int releaseTrack;

	public Delegates.Action onPressStarted;

	public Delegates.Action onPressConfirmed;

	public Delegates.Action onPressCanceled;

	public Delegates.Action onPressPaused;

	public Delegates.Action onPressResumed;

	public UIButtonInfo(AnimLayer btn, int pressTrack_, int releaseTrack_, float extraX_ = 0f, float extraY_ = 0f, float pressedExtraExtraX_ = 0f, float pressedExtraExtraY_ = 0f)
	{
		layer = btn;
		if (layer != null)
		{
			collisionSprite = layer.KeySprite;
		}
		extraX = extraX_;
		extraY = extraY_;
		pressedExtraExtraX = pressedExtraExtraX_;
		pressedExtraExtraY = pressedExtraExtraY_;
		pressTrack = pressTrack_;
		releaseTrack = releaseTrack_;
		allowed = true;
	}

	public static ChainOfCommand.Callback MakeTouchCallback(UIButtonInfo[] buttons)
	{
		AnimLayer.OverlayInfo pressOverlay = null;
		bool processing = false;
		return (TouchRef touchRef) =>
		{
			if (processing)
			{
				return false;
			}
			Vector2 normalizedPosition = touchRef.NormalizedPosition;
			UIButtonInfo pressedButton = null;
			float num = 0f;
			UIButtonInfo[] array = buttons;
			foreach (UIButtonInfo uIButtonInfo in array)
			{
				if (uIButtonInfo != null)
				{
					if (uIButtonInfo.clicked)
					{
						return false;
					}
					if (uIButtonInfo.allowed)
					{
						if (uIButtonInfo.collisionSprite != null)
						{
							float num2 = uIButtonInfo.collisionSprite.Clickedness(normalizedPosition, uIButtonInfo.extraX, uIButtonInfo.extraY);
							if (num2 > num)
							{
								pressedButton = uIButtonInfo;
								num = num2;
							}
						}
						else if (uIButtonInfo.layer != null)
						{
							Sprite[] sprites = uIButtonInfo.layer.Sprites;
							foreach (Sprite sprite in sprites)
							{
								float num3 = sprite.Clickedness(normalizedPosition, uIButtonInfo.extraX, uIButtonInfo.extraY);
								if (num3 > num)
								{
									pressedButton = uIButtonInfo;
									num = num3;
								}
							}
						}
					}
				}
			}
			if (pressedButton != null)
			{
				if (pressedButton.pressTrack != -1)
				{
					pressOverlay = pressedButton.layer.OverlayPlay(pressedButton.pressTrack, true);
				}
				if (pressedButton.onPressStarted != null)
				{
					pressedButton.onPressStarted();
				}
				bool prevTouched = true;
				touchRef.onMove += (TouchRef touchRef2) =>
				{
					Vector2 normalizedPosition2 = touchRef2.NormalizedPosition;
					float num4 = ((!prevTouched) ? 0f : 1f);
					bool flag = false;
					if (pressedButton.collisionSprite != null)
					{
						flag = pressedButton.collisionSprite.Clicked(normalizedPosition2, (pressedButton.extraX + pressedButton.pressedExtraExtraX) * num4, (pressedButton.extraY + pressedButton.pressedExtraExtraY) * num4);
					}
					else
					{
						Sprite[] sprites2 = pressedButton.layer.Sprites;
						int num5 = sprites2.Length;
						for (int k = 0; k < num5; k++)
						{
							flag |= sprites2[k].Clicked(normalizedPosition2, (pressedButton.extraX + pressedButton.pressedExtraExtraX) * num4, (pressedButton.extraY + pressedButton.pressedExtraExtraY) * num4);
						}
					}
					if (flag && !prevTouched)
					{
						if (pressedButton.pressTrack != -1)
						{
							pressOverlay = pressedButton.layer.OverlayPlay(pressedButton.pressTrack, true);
						}
						if (pressedButton.onPressResumed != null)
						{
							pressedButton.onPressResumed();
						}
					}
					if (!flag && prevTouched)
					{
						if (pressOverlay != null)
						{
							pressedButton.layer.RemoveOverlay(pressOverlay);
							pressOverlay = null;
						}
						if (pressedButton.releaseTrack != -1)
						{
							pressedButton.layer.OverlayRewindReverse(pressedButton.releaseTrack);
						}
						if (pressedButton.onPressPaused != null)
						{
							pressedButton.onPressPaused();
						}
					}
					prevTouched = flag;
				};
				processing = true;
				touchRef.onRelease += (TouchRef touchRef2) =>
				{
					processing = false;
					if (pressOverlay != null)
					{
						pressedButton.layer.RemoveOverlay(pressOverlay);
						pressOverlay = null;
					}
					if (prevTouched)
					{
						if (pressedButton.releaseTrack != -1)
						{
							pressedButton.layer.OverlayRewindReverse(pressedButton.releaseTrack);
						}
						pressedButton.clicked = true;
						if (pressedButton.onPressConfirmed != null)
						{
							pressedButton.onPressConfirmed();
						}
					}
					else if (pressedButton.onPressCanceled != null)
					{
						pressedButton.onPressCanceled();
					}
				};
				return false;
			}
			return true;
		};
	}

	public static SelectableButtonInfo CreateSelectableInfo(UIButtonInfo btn)
	{
		SelectableButtonInfo selectableButtonInfo = new SelectableButtonInfo();
		UpdateSelectableInfo(selectableButtonInfo, btn);
		return selectableButtonInfo;
	}

	public SelectableButtonInfo CreateSelectableInfo()
	{
		return CreateSelectableInfo(this);
	}

	public static void UpdateSelectableInfo(SelectableButtonInfo selectable, UIButtonInfo btn)
	{
		if (btn == null)
		{
			return;
		}
		selectable.layer = btn.layer;
		selectable.pressOverlayTrack = btn.pressTrack;
		selectable.releaseOverlayTrack = btn.releaseTrack;
		selectable.collisionSprite = btn.collisionSprite;
		selectable.onClicked = () =>
		{
			if (btn.onPressStarted != null)
			{
				btn.onPressStarted();
			}
			btn.clicked = true;
			if (btn.onPressConfirmed != null)
			{
				btn.onPressConfirmed();
			}
		};
	}

	public IEnumerator DoFakePress()
	{
		if ((bool)layer)
		{
			AnimLayer.OverlayInfo overlay = layer.OverlayPlay(pressTrack);
			while (!overlay.done)
			{
				yield return null;
			}
			layer.OverlayRewindReverse(releaseTrack);
		}
	}
}
