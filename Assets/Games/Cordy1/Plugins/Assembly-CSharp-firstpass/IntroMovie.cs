using System.Collections;
using UnityEngine;

public class IntroMovie : MonoBehaviour
{
	public Anim introPrefab;

	public float[] waitTimes;

	private bool mAllDone;

	private bool mIntroDone;

	private Sprite mBtnSkip;

	public bool IsDone
	{
		get
		{
			return mAllDone;
		}
	}

	private IEnumerator Start()
	{
		if (introPrefab == null)
		{
			yield break;
		}
		Anim anim = Object.Instantiate(introPrefab) as Anim;
		anim.EnableRendering(false);
		anim.time = 0f;
		yield return null;
		InputMgr.Inst.onTouchBegin.Subscribe(OnTouchBegin, 20003);
		mBtnSkip = anim["btn_skip"].KeySprite;
		anim["text_sceneOpening"].KeyTextField.DrawText(Text.Inst["subIntro0"]);
		anim["text_scene1"].KeyTextField.DrawText(Text.Inst["subIntro1"]);
		anim["text_scene2"].KeyTextField.DrawText(Text.Inst["subIntro2"]);
		anim["text_scene3"].KeyTextField.DrawText(Text.Inst["subIntro3"]);
		anim["text_scene4"].KeyTextField.DrawText(Text.Inst["subIntro4"]);
		anim["text_scene5"].KeyTextField.DrawText(Text.Inst["subIntro5"]);
		anim["text_scene6"].KeyTextField.DrawText(Text.Inst["subIntro6"]);
		anim["text_scene7"].KeyTextField.DrawText(Text.Inst["subIntro7"]);
		TextField[] text = new TextField[8]
		{
			anim["text_sceneOpening"].KeyTextField,
			anim["text_scene1"].KeyTextField,
			anim["text_scene2"].KeyTextField,
			anim["text_scene3"].KeyTextField,
			anim["text_scene4"].KeyTextField,
			anim["text_scene5"].KeyTextField,
			anim["text_scene6"].KeyTextField,
			anim["text_scene7"].KeyTextField
		};
		for (int i = 0; i < 8; i++)
		{
			text[i].EnableRendering(false);
		}
		yield return null;
		anim.EnableRendering(true);
		for (int j = 0; j < 8; j++)
		{
			text[j].EnableRendering(false);
		}
		mBtnSkip.visible = false;
		UIButtonInfo btn_skip = new UIButtonInfo(anim["btn_skip"], 0.25f, 0.4f);
		SelectableButtonInfo select_btn_skip = btn_skip.CreateSelectableInfoFromUIInfo();
		SelectableButtonInfo[] selectInfos = new SelectableButtonInfo[1] { select_btn_skip };
		for (int k = 0; k < 8; k++)
		{
			if (mIntroDone)
			{
				break;
			}
			text[k].EnableRendering(true);
			anim.PlayTrack(k, 1f, LoopType.Clamp);
			float textTime = 0f;
			bool disableText = k != 0;
			while (!anim.AtEnd && !mIntroDone)
			{
				if (disableText)
				{
					textTime += RealTime.DeltaTime;
					if (textTime > 1f)
					{
						disableText = false;
						text[k - 1].EnableRendering(false);
					}
				}
				yield return null;
				if (btn_skip.clicked)
				{
					mIntroDone = true;
				}
			}
			if (k == 0)
			{
				mBtnSkip.visible = true;
				SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_skip);
				IEnumerator fade = FadeButton(mBtnSkip, 0.2f, true);
				while (fade.MoveNext())
				{
					yield return null;
					if (btn_skip.clicked)
					{
						mIntroDone = true;
					}
				}
			}
			if (k >= waitTimes.Length)
			{
				continue;
			}
			for (float time = 0f; time < waitTimes[k]; time += RealTime.DeltaTime)
			{
				if (mIntroDone)
				{
					break;
				}
				yield return null;
				if (btn_skip.clicked)
				{
					mIntroDone = true;
				}
			}
		}
		for (int l = 0; l < 2; l++)
		{
			IEnumerator fade2 = FadeButton(mBtnSkip, 0.2f, l % 2 == 0, 0.7f, true);
			while (fade2.MoveNext())
			{
				yield return null;
			}
		}
		IEnumerator fade3 = FadeButton(mBtnSkip, 0.2f, false, 0f, true);
		while (fade3.MoveNext())
		{
			yield return null;
		}
		Object.Destroy(anim.gameObject);
		InputMgr.Inst.onTouchBegin.Unsubscribe(OnTouchBegin);
		SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
		mAllDone = true;
	}

	private void Update()
	{
		if (mBtnSkip != null && mBtnSkip.visible && (((GameInput.GetKeyDown(KeyCode.Return) || GameInput.GetKeyDown((KeyCode)10) || GameInput.GetKeyDown(KeyCode.JoystickButton0)) && !UpdateMgr.Inst.ConfirmedHasNavigationKeyboard) || GameInput.GetKeyDown(KeyCode.JoystickButton3) || GameInput.GetKeyDown(KeyCode.Alpha2)))
		{
			mIntroDone = true;
		}
	}

	private bool OnTouchBegin(TouchRef touch)
	{
		Vector2 normalizedScreenPoint = new Vector2(touch.position.x / (float)PortScreen.width, touch.position.y / (float)PortScreen.height);
		if (mBtnSkip.Clicked(normalizedScreenPoint, 0.5f, 0.5f))
		{
			mIntroDone = true;
			return false;
		}
		return true;
	}

	private IEnumerator FadeButton(Sprite s, float duration, bool show, float minAlpha = 0f, bool ignore = false)
	{
		float time = 0f;
		Color modColor = Color.white;
		if (show)
		{
			modColor.a = minAlpha;
		}
		else
		{
			modColor.a = 1f;
		}
		s.modColor = modColor;
		float range = 1f - minAlpha;
		while (time <= duration && (!mIntroDone || ignore))
		{
			yield return null;
			time += RealTime.DeltaTime;
			if (show)
			{
				modColor.a = time / duration * range + minAlpha;
			}
			else
			{
				modColor.a = (1f - time / duration) * range + minAlpha;
			}
			modColor.a = Mathf.Clamp(modColor.a, minAlpha, 1f);
			s.modColor = modColor;
		}
		if (show)
		{
			modColor.a = 1f;
		}
		else
		{
			modColor.a = minAlpha;
		}
		s.modColor = modColor;
	}
}
