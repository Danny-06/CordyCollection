using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace CordyCollection
{
	// The language list of the selection screen: "automatic" (the system's language) and the nine languages,
	// each written in its own letters. Mouse, arrow keys + Enter, or a pad; Back/Escape closes it.
	public class LanguagePicker : MonoBehaviour
	{
		private static LanguagePicker sOpen;

		private RectTransform mRoot, mPanel;
		private RawImage mDim;
		private CordyText mTitle;
		private readonly List<Row> mRows = new List<Row>();
		private float mOpenTime, mCloseTime;
		private bool mClosing;
		private int mFocus;
		private int mHeldDir;
		private float mRepeat;

		private const int Columns = 2;
		private const int PerColumn = 5;

		private class Row
		{
			public string Code;   // "" = automatic
			public RectTransform Rt;
			public UiButton Button;
			public Image Face, Glow;
			public CordyText Label;
		}

		public static bool IsOpen
		{
			get { return sOpen != null; }
		}

		// Back/Escape: closes the list if it is open.
		public static bool CloseIfOpen()
		{
			if (sOpen == null)
			{
				return false;
			}
			sOpen.Close();
			return true;
		}

		public static void Open(Transform parent)
		{
			if (sOpen != null)
			{
				return;
			}
			Canvas canvas = UiKit.Canvas(parent, "LanguagePicker", 29000);
			sOpen = canvas.gameObject.AddComponent<LanguagePicker>();
			sOpen.Build((RectTransform)canvas.transform);
		}

		private void Build(RectTransform canvas)
		{
			mRoot = UiKit.Stretch(UiKit.Rect(canvas, "Root"));
			mDim = UiKit.Raw(mRoot, "Dim", Texture2D.whiteTexture, new Color(0.01f, 0.02f, 0.08f, 0f));
			UiKit.Stretch(mDim.rectTransform);
			// a click outside the panel closes the list
			UiButton outside = mDim.gameObject.AddComponent<UiButton>();
			outside.layer = 91;   // same layer as the rows: of the buttons under the pointer, the last made wins
			outside.onClick = Close;

			mPanel = UiKit.Place(UiKit.Rect(mRoot, "Panel"), new Vector2(0.5f, 0.5f), new Vector2(0f, 0f), new Vector2(1120f, 800f));
			Image glow = UiKit.Image(mPanel, "Glow", UiKit.GlowFrame(), new Color(0.35f, 0.85f, 1f, 0.45f));
			UiKit.Stretch(glow.rectTransform).offsetMin = new Vector2(-50f, -50f);
			glow.rectTransform.offsetMax = new Vector2(50f, 50f);
			Image frame = UiKit.Image(mPanel, "Frame", UiKit.Art("panel_volt", new Vector4(112f, 58f, 112f, 58f)), Color.white);
			UiKit.Stretch(frame.rectTransform);
			// the panel itself takes clicks that miss a row, so they do not close the list
			UiButton panelCatch = mPanel.gameObject.AddComponent<UiButton>();
			panelCatch.layer = 91;

			mTitle = UiKit.Text(mPanel, "Title", Texts.Language, 66f, Color.white);
			UiKit.Place(mTitle.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -100f), new Vector2(1000f, 80f));

			List<string> codes = new List<string> { "" };
			codes.AddRange(Lang.Codes);
			for (int i = 0; i < codes.Count; i++)
			{
				mRows.Add(MakeRow(codes[i], i));
			}
			mFocus = Mathf.Max(0, codes.IndexOf(Lang.Choice));
			mOpenTime = Time.unscaledTime;
			Refresh();
			UpdateVisuals();
		}

		private Row MakeRow(string code, int index)
		{
			int col = index / PerColumn;
			int line = index % PerColumn;
			Row r = new Row { Code = code };
			r.Rt = UiKit.Place(UiKit.Rect(mPanel, "Row_" + (code.Length > 0 ? code : "auto")), new Vector2(0.5f, 1f),
				new Vector2(col == 0 ? -262f : 262f, -228f - line * 112f), new Vector2(480f, 96f));
			r.Glow = UiKit.Image(r.Rt, "Glow", UiKit.GlowFrame(), new Color(1f, 1f, 0.75f, 0f));
			UiKit.Stretch(r.Glow.rectTransform).offsetMin = new Vector2(-30f, -30f);
			r.Glow.rectTransform.offsetMax = new Vector2(30f, 30f);
			r.Face = UiKit.Image(r.Rt, "Face", UiKit.Rounded(30), new Color(0.07f, 0.13f, 0.34f, 0.95f));
			r.Face.type = Image.Type.Sliced;
			UiKit.Stretch(r.Face.rectTransform);
			r.Label = UiKit.Text(r.Rt, "Label", "", 46f, Color.white);
			r.Label.maxWidth = 440f;
			UiKit.Stretch(r.Label.rectTransform).offsetMin = new Vector2(0f, 4f);
			if (code.Length > 0)
			{
				r.Label.fontSet = Lang.FontSet(code);   // each language in its own letters
			}
			r.Button = r.Rt.gameObject.AddComponent<UiButton>();
			r.Button.layer = 91;
			int i = index;
			r.Button.onHover = () => mFocus = i;
			r.Button.onClick = () => Pick(i);
			return r;
		}

		private void Refresh()
		{
			mTitle.text = Texts.Language;
			foreach (Row r in mRows)
			{
				r.Label.text = r.Code.Length > 0 ? Texts.NameOf(r.Code) : Texts.Automatic;
			}
		}

		private void Pick(int i)
		{
			if (mClosing || Time.unscaledTime - mOpenTime < 0.15f)
			{
				return;
			}
			mFocus = i;
			Lang.Set(mRows[i].Code);
			Refresh();
			Close();
		}

		private void Close()
		{
			if (mClosing)
			{
				return;
			}
			mClosing = true;
			mCloseTime = Time.unscaledTime;
		}

		private void OnDestroy()
		{
			if (sOpen == this)
			{
				sOpen = null;
			}
		}

		private void Update()
		{
			if (!mClosing)
			{
				HandleKeys();
			}
			UpdateVisuals();
		}

		private void HandleKeys()
		{
			int dx = 0, dy = 0;
			if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) dx = -1;
			else if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) dx = 1;
			else if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W)) dy = -1;
			else if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S)) dy = 1;
			else
			{
				float h = 0f, v = 0f;
				try
				{
					h = Input.GetAxisRaw("Horizontal");
					v = Input.GetAxisRaw("Vertical");
				}
				catch (System.ArgumentException)
				{
				}
				if (Mathf.Abs(h) > 0.6f) dx = h > 0f ? 1 : -1;
				else if (Mathf.Abs(v) > 0.6f) dy = v > 0f ? -1 : 1;
			}
			int dir = dx != 0 ? dx * 2 : dy;
			bool step = false;
			if (dir == 0)
			{
				mHeldDir = 0;
			}
			else if (dir != mHeldDir)
			{
				mHeldDir = dir;
				mRepeat = 0.4f;
				step = true;
			}
			else
			{
				mRepeat -= Time.unscaledDeltaTime;
				if (mRepeat <= 0f)
				{
					mRepeat = 0.2f;
					step = true;
				}
			}
			if (step)
			{
				int col = mFocus / PerColumn, line = mFocus % PerColumn;
				col = Mathf.Clamp(col + dx, 0, Columns - 1);
				line = Mathf.Clamp(line + dy, 0, PerColumn - 1);
				mFocus = Mathf.Min(mRows.Count - 1, col * PerColumn + line);
			}
			if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.JoystickButton0))
			{
				Pick(mFocus);
			}
			else if (Input.GetKeyDown(KeyCode.JoystickButton1))
			{
				Close();
			}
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
					if (sOpen == this)
					{
						sOpen = null;
					}
					Destroy(gameObject);
					return;
				}
			}
			mDim.color = new Color(0.01f, 0.02f, 0.08f, 0.68f * fade);
			// Narrow (portrait) screens: the panel and its glow shrink to fit the width.
			float fit = Mathf.Min(1f, mRoot.rect.width / (1120f + 120f));
			mPanel.localScale = Vector3.one * (Mathf.LerpUnclamped(0.75f, 1f, open) * fit);
			CanvasGroup g = mPanel.GetComponent<CanvasGroup>();
			if (g == null)
			{
				g = mPanel.gameObject.AddComponent<CanvasGroup>();
			}
			g.alpha = fade;
			float pulse = 0.5f + 0.5f * Mathf.Sin(now * 5f);
			string chosen = Lang.Choice;
			float k2 = 1f - Mathf.Exp(-Time.unscaledDeltaTime * 18f);
			for (int i = 0; i < mRows.Count; i++)
			{
				Row r = mRows[i];
				bool focused = i == mFocus;
				bool current = r.Code == chosen;
				float target = r.Button.pressed ? 0.95f : (focused ? 1.06f + 0.015f * pulse : 1f);
				r.Rt.localScale = Vector3.one * Mathf.Lerp(r.Rt.localScale.x, target, k2);
				r.Glow.color = new Color(1f, 1f, 0.75f, focused ? 0.3f + 0.2f * pulse : 0f);
				r.Face.color = current ? new Color(0.13f, 0.45f, 0.2f, 0.97f) : new Color(0.07f, 0.13f, 0.34f, 0.95f);
				r.Label.color = current ? new Color(1f, 0.95f, 0.55f) : Color.white;
			}
		}
	}
}
