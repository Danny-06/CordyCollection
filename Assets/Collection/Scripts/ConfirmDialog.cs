using System;
using UnityEngine;
using UnityEngine.UI;

namespace CordyCollection
{
	// The yes/no box: the games' dialogue frame (Cordy 2's "volt" box) with the green and orange buttons of
	// their title screens. Runs on unscaled time, so it works while the game under it is paused.
	public class ConfirmDialog : MonoBehaviour
	{
		private RectTransform mRoot, mPanel;
		private RawImage mDim;
		private CordyText mTitle, mMessage;
		private DialogButton mYes, mNo;
		private Action mOnYes, mOnNo;
		private float mOpenTime;
		private bool mOpen, mClosing;
		private float mCloseTime;
		private int mFocus;   // 0 yes, 1 no

		public bool IsOpen
		{
			get { return mOpen; }
		}

		private class DialogButton
		{
			public RectTransform Rt;
			public UiButton Button;
			public Image Glow;
			public CordyText Label;
		}

		public static ConfirmDialog Create(Transform parent)
		{
			Canvas canvas = UiKit.Canvas(parent, "CollectionDialog", 30000);
			ConfirmDialog d = canvas.gameObject.AddComponent<ConfirmDialog>();
			d.Build((RectTransform)canvas.transform);
			return d;
		}

		private void Build(RectTransform canvas)
		{
			mRoot = UiKit.Stretch(UiKit.Rect(canvas, "Root"));
			mDim = UiKit.Raw(mRoot, "Dim", Texture2D.whiteTexture, new Color(0.01f, 0.02f, 0.08f, 0f));
			UiKit.Stretch(mDim.rectTransform);

			mPanel = UiKit.Place(UiKit.Rect(mRoot, "Panel"), new Vector2(0.5f, 0.5f), new Vector2(0f, 10f), new Vector2(1000f, 500f));
			Image glow = UiKit.Image(mPanel, "Glow", UiKit.GlowFrame(), new Color(0.35f, 0.85f, 1f, 0.45f));
			UiKit.Stretch(glow.rectTransform).offsetMin = new Vector2(-50f, -50f);
			glow.rectTransform.offsetMax = new Vector2(50f, 50f);
			Image frame = UiKit.Image(mPanel, "Frame", UiKit.Art("panel_volt", new Vector4(112f, 58f, 112f, 58f)), Color.white);
			UiKit.Stretch(frame.rectTransform);

			mTitle = UiKit.Text(mPanel, "Title", "", 66f, Color.white);
			UiKit.Place(mTitle.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -95f), new Vector2(900f, 80f));
			mMessage = UiKit.Text(mPanel, "Message", "", 38f, Color.white);
			mMessage.wrap = true;
			UiKit.Place(mMessage.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 20f), new Vector2(820f, 150f));

			mYes = MakeButton("Yes", "btn_green", new Vector4(44f, 44f, 44f, 44f), new Vector2(-200f, 95f));
			mNo = MakeButton("No", "btn_orange", new Vector4(40f, 38f, 40f, 38f), new Vector2(200f, 95f));
			mYes.Button.onClick = () => Answer(true);
			mNo.Button.onClick = () => Answer(false);
			mYes.Button.onHover = () => mFocus = 0;
			mNo.Button.onHover = () => mFocus = 1;
			mRoot.gameObject.SetActive(false);
		}

		private DialogButton MakeButton(string name, string art, Vector4 border, Vector2 pos)
		{
			DialogButton b = new DialogButton();
			b.Rt = UiKit.Place(UiKit.Rect(mPanel, name), new Vector2(0.5f, 0f), pos, new Vector2(320f, 104f));
			b.Glow = UiKit.Image(b.Rt, "Glow", UiKit.GlowFrame(), new Color(1f, 1f, 0.75f, 0f));
			UiKit.Stretch(b.Glow.rectTransform).offsetMin = new Vector2(-34f, -34f);
			b.Glow.rectTransform.offsetMax = new Vector2(34f, 34f);
			Image face = UiKit.Image(b.Rt, "Face", UiKit.Art(art, border), Color.white);
			UiKit.Stretch(face.rectTransform);
			b.Label = UiKit.Text(b.Rt, "Label", "", 54f, Color.white);
			UiKit.Stretch(b.Label.rectTransform).offsetMin = new Vector2(0f, 6f);
			b.Button = b.Rt.gameObject.AddComponent<UiButton>();
			b.Button.layer = 100;
			return b;
		}

		public void Show(string title, string message, Action onYes, Action onNo, bool focusYes = false)
		{
			mTitle.text = title;
			mMessage.text = message;
			mYes.Label.text = Texts.Yes;
			mNo.Label.text = Texts.No;
			mOnYes = onYes;
			mOnNo = onNo;
			mFocus = focusYes ? 0 : 1;
			mOpen = true;
			mClosing = false;
			mOpenTime = Time.unscaledTime;
			mRoot.gameObject.SetActive(true);
			UpdateVisuals();
		}

		public void Cancel()
		{
			if (mOpen && !mClosing)
			{
				Answer(false);
			}
		}

		private void Answer(bool yes)
		{
			if (!mOpen || mClosing || Time.unscaledTime - mOpenTime < 0.15f)
			{
				return;
			}
			mClosing = true;
			mCloseTime = Time.unscaledTime;
			mFocus = yes ? 0 : 1;
			Action action = yes ? mOnYes : mOnNo;
			mOnYes = null;
			mOnNo = null;
			if (action != null)
			{
				action();
			}
		}

		// Closes at once (when the screen under it is being replaced).
		public void HideNow()
		{
			mOpen = false;
			mClosing = false;
			mRoot.gameObject.SetActive(false);
		}

		private void Update()
		{
			if (!mOpen)
			{
				return;
			}
			if (!mClosing)
			{
				if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
				{
					mFocus = 0;
				}
				if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
				{
					mFocus = 1;
				}
				if (Input.GetKeyDown(KeyCode.Tab))
				{
					mFocus = 1 - mFocus;
				}
				if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.JoystickButton0))
				{
					Answer(mFocus == 0);
				}
				else if (Input.GetKeyDown(KeyCode.JoystickButton1))
				{
					Answer(false);
				}
			}
			UpdateVisuals();
		}

		private void UpdateVisuals()
		{
			float now = Time.unscaledTime;
			float open = UiKit.Back((now - mOpenTime) / 0.28f);
			float fade = UiKit.Ease((now - mOpenTime) / 0.2f);
			if (mClosing)
			{
				float k = Mathf.Clamp01((now - mCloseTime) / 0.16f);
				open = 1f - UiKit.Ease(k) * 0.15f;
				fade = 1f - k;
				if (k >= 1f)
				{
					HideNow();
					return;
				}
			}
			mDim.color = new Color(0.01f, 0.02f, 0.08f, 0.68f * fade);
			// Narrow (portrait) screens: the panel and its glow shrink to fit the width.
			float fit = Mathf.Min(1f, mRoot.rect.width / (1000f + 120f));
			mPanel.localScale = Vector3.one * (Mathf.LerpUnclamped(0.75f, 1f, open) * fit);
			CanvasGroupAlpha(mPanel, fade);
			float pulse = 0.5f + 0.5f * Mathf.Sin(now * 5f);
			Style(mYes, mFocus == 0, pulse);
			Style(mNo, mFocus == 1, pulse);
		}

		private static void CanvasGroupAlpha(RectTransform rt, float a)
		{
			CanvasGroup g = rt.GetComponent<CanvasGroup>();
			if (g == null)
			{
				g = rt.gameObject.AddComponent<CanvasGroup>();
			}
			g.alpha = a;
		}

		private static void Style(DialogButton b, bool focused, float pulse)
		{
			float target = b.Button.pressed ? 0.94f : (focused ? 1.08f + 0.02f * pulse : 1f);
			b.Rt.localScale = Vector3.one * Mathf.Lerp(b.Rt.localScale.x, target, 1f - Mathf.Exp(-Time.unscaledDeltaTime * 18f));
			b.Glow.color = new Color(1f, 1f, 0.75f, focused ? 0.35f + 0.25f * pulse : 0f);
		}
	}
}
