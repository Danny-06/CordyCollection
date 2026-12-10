using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace CordyCollection
{
	// The game selection screen. Built in code when the Selector scene opens (the scene itself is empty).
	public class SelectorMenu : MonoBehaviour
	{
		// Left to right, in the order the games came out.
		private static readonly string[] sOrder = { "Cordy1", "Cordy2", "Sky" };
		private static readonly Dictionary<string, string> sCardArt = new Dictionary<string, string>
		{
			{ "Cordy1", "card_cordy1" }, { "Cordy2", "card_cordy2" }, { "Sky", "card_sky" },
		};

		private class Card
		{
			public GameInfo Game;
			public RectTransform Rt;
			public RawImage Art;
			public RectTransform Window, Rim;
			public Image Glow;
			public RectTransform PlayRt;
			public Image PlayGlow;
			public UiButton Button;
			public UiButton PlayButton;
			public CordyText PlayLabel;
			public float Appear;
			public float Scale = 1f;
		}

		private readonly List<Card> mCards = new List<Card>();
		private readonly List<RawImage> mStars = new List<RawImage>();
		private readonly List<Vector4> mStarData = new List<Vector4>();
		private RectTransform mCanvas, mSafe, mTitle;
		private RawImage mGlowA, mGlowB;
		private AudioSource mMusic;
		private CordyText mChoose;
		private int mSelected;
		private float mStart;
		private bool mLaunching;
		private float mAxisRepeat;
		private int mHeldDir;

		// The language button (top right; bottom centre in portrait): opens the language list. Up arrow focuses
		// it, Down goes back (in portrait: Down past the last card, Up to come back).
		private RectTransform mLangRt;
		private UiButton mLangButton;
		private Image mLangGlow;
		private CordyText mLangCaption, mLangName;
		private bool mLangFocus;

		// The layout follows the screen's shape (checked every frame: windows get resized, phones turn):
		// - a row of three square cards, or a column of three wide cards (art left, PLAY right; Up/Down choose),
		//   whichever lets the cards be bigger;
		// - the cards are scaled to fit what is left under the title;
		// - the language button sits top right, or at the bottom when the corner would run into the title.
		private const float TitleSpace = 345f;   // canvas units taken by the title and "choose a game"
		private const float LangSpace = 170f;    // taken at the bottom by the language button when it is there
		private bool mPortrait;                  // column layout
		private bool mLangBelow;
		private bool mLaidOut;
		private float mFit = 1f;
		private float mCardsY = -150f;           // centre of the free space under the title

		public static SelectorMenu Create()
		{
			GameObject go = new GameObject("SelectorMenu");
			return go.AddComponent<SelectorMenu>();
		}

		private void Start()
		{
			mStart = Time.unscaledTime;
			string last = SaveStore.Collection.GetString("LastGame", "Cordy1");
			mSelected = Mathf.Max(0, System.Array.IndexOf(sOrder, last));

			Camera cam = new GameObject("SelectorCamera").AddComponent<Camera>();
			cam.transform.SetParent(transform, false);
			cam.clearFlags = CameraClearFlags.SolidColor;
			cam.backgroundColor = new Color(0.03f, 0.04f, 0.11f);
			cam.cullingMask = 0;
			cam.depth = -10f;
			cam.gameObject.AddComponent<AudioListener>();

			mCanvas = (RectTransform)UiKit.Canvas(transform, "SelectorCanvas", 0).transform;
			BuildBackground();
			// Everything but the background stays clear of a phone's camera notch and rounded corners.
			mSafe = UiKit.Rect(mCanvas, "Safe");
			mSafe.gameObject.AddComponent<SafeArea>();
			BuildTitle();
			for (int i = 0; i < sOrder.Length; i++)
			{
				GameInfo g = GameCatalog.Find(sOrder[i]);
				if (g != null)
				{
					BuildCard(g, i);
				}
			}
			BuildLanguageButton();
			// The version, small in the bottom right corner, so a bug report can say which build it is about.
			CordyText version = UiKit.Text(mSafe, "Version", AppVersion.Label, 28f, new Color(0.7f, 0.85f, 1f, 0.6f));
			version.fontSet = "";
			UiKit.Place(version.rectTransform, new Vector2(1f, 0f), new Vector2(-70f, 32f), new Vector2(120f, 40f));
			UpdateLayout();
			Lang.Changed += RefreshTexts;
			mMusic = gameObject.AddComponent<AudioSource>();
			mMusic.clip = Resources.Load<AudioClip>("Collection/menu_music");
			mMusic.loop = true;
			mMusic.volume = 0f;
			mMusic.ignoreListenerPause = true;
			mMusic.Play();
		}

		private void BuildBackground()
		{
			RawImage bg = UiKit.Raw(mCanvas, "Background", UiKit.Gradient("selector_bg",
				new Color(0.03f, 0.05f, 0.16f), new Color(0.09f, 0.11f, 0.33f), new Color(0.24f, 0.12f, 0.36f), new Color(0.06f, 0.03f, 0.12f)), Color.white);
			UiKit.Stretch(bg.rectTransform);
			mGlowA = UiKit.Raw(mCanvas, "GlowA", UiKit.Glow(), new Color(0.2f, 0.75f, 1f, 0.22f));
			UiKit.Place(mGlowA.rectTransform, new Vector2(0.2f, 0.75f), Vector2.zero, new Vector2(1500f, 1500f));
			mGlowB = UiKit.Raw(mCanvas, "GlowB", UiKit.Glow(), new Color(1f, 0.35f, 0.75f, 0.16f));
			UiKit.Place(mGlowB.rectTransform, new Vector2(0.85f, 0.15f), Vector2.zero, new Vector2(1700f, 1700f));
			Random.State keep = Random.state;
			Random.InitState(1234);
			for (int i = 0; i < 90; i++)
			{
				RawImage star = UiKit.Raw(mCanvas, "Star", UiKit.Glow(), Color.white);
				float size = Random.Range(6f, 22f);
				UiKit.Place(star.rectTransform, new Vector2(Random.value, Random.value), Vector2.zero, new Vector2(size, size));
				mStars.Add(star);
				mStarData.Add(new Vector4(Random.Range(0.6f, 2.2f), Random.Range(0f, 6.3f), Random.Range(0.25f, 0.9f), Random.Range(4f, 18f)));
			}
			Random.state = keep;
		}

		private void BuildTitle()
		{
			mTitle = UiKit.Place(UiKit.Rect(mSafe, "Title"), new Vector2(0.5f, 1f), new Vector2(0f, -150f), new Vector2(1600f, 200f));
			RawImage halo = UiKit.Raw(mTitle, "Halo", UiKit.Glow(), new Color(0.35f, 0.8f, 1f, 0.28f));
			UiKit.Place(halo.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, -10f), new Vector2(1500f, 420f));
			CordyText cordy = UiKit.Text(mTitle, "Cordy", "CORDY", 150f, Color.white);
			cordy.fontSet = "";   // names stay in the games' lettering in every language
			UiKit.Place(cordy.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 30f), new Vector2(1600f, 160f));
			CordyText collection = UiKit.Text(mTitle, "Collection", "COLLECTION", 74f, Color.white);
			collection.fontSet = "";
			UiKit.Place(collection.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, -78f), new Vector2(1600f, 90f));
			mChoose = UiKit.Text(mSafe, "Choose", Texts.Choose, 40f, Color.white);
			UiKit.Place(mChoose.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -318f), new Vector2(1600f, 50f));
		}

		private void BuildLanguageButton()
		{
			mLangRt = UiKit.Place(UiKit.Rect(mSafe, "Language"), new Vector2(1f, 1f), new Vector2(-215f, -78f), new Vector2(340f, 104f));
			mLangGlow = UiKit.Image(mLangRt, "Glow", UiKit.GlowFrame(), new Color(0.35f, 0.9f, 1f, 0f));
			UiKit.Stretch(mLangGlow.rectTransform).offsetMin = new Vector2(-34f, -34f);
			mLangGlow.rectTransform.offsetMax = new Vector2(34f, 34f);
			Image face = UiKit.Image(mLangRt, "Face", UiKit.Rounded(30), new Color(0.07f, 0.13f, 0.34f, 0.85f));
			face.type = Image.Type.Sliced;
			UiKit.Stretch(face.rectTransform);
			Image rim = UiKit.Image(mLangRt, "Rim", UiKit.Rounded(32), new Color(0.45f, 0.88f, 1f, 0.75f));
			rim.type = Image.Type.Sliced;
			UiKit.Stretch(rim.rectTransform).offsetMin = new Vector2(-4f, -4f);
			rim.rectTransform.offsetMax = new Vector2(4f, 4f);
			rim.transform.SetAsFirstSibling();
			mLangGlow.transform.SetAsFirstSibling();
			mLangCaption = UiKit.Text(mLangRt, "Caption", "", 26f, new Color(0.7f, 0.9f, 1f));
			mLangCaption.maxWidth = 300f;
			UiKit.Place(mLangCaption.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -26f), new Vector2(320f, 34f));
			mLangName = UiKit.Text(mLangRt, "Name", "", 42f, Color.white);
			mLangName.maxWidth = 300f;
			UiKit.Place(mLangName.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 34f), new Vector2(320f, 50f));
			mLangButton = mLangRt.gameObject.AddComponent<UiButton>();
			mLangButton.layer = 1;
			mLangButton.onHover = () => mLangFocus = true;
			mLangButton.onClick = OpenLanguages;
			RefreshTexts();
		}

		private void OpenLanguages()
		{
			if (!mLaunching && !Shell.Busy && !Shell.DialogOpen)
			{
				mLangFocus = true;
				LanguagePicker.Open(transform);
			}
		}

		// The language changed: the menu's words follow (the letters follow by themselves, see CordyText).
		private void RefreshTexts()
		{
			mChoose.text = Texts.Choose;
			foreach (Card c in mCards)
			{
				c.PlayLabel.text = Texts.Play;
			}
			mLangCaption.text = Texts.Language;
			mLangName.text = Lang.Choice.Length > 0 ? Texts.NameOf(Lang.Code) : Texts.Automatic;
		}

		private void OnDestroy()
		{
			Lang.Changed -= RefreshTexts;
		}

		private void BuildCard(GameInfo g, int index)
		{
			Card c = new Card { Game = g };
			float x = (index - (sOrder.Length - 1) * 0.5f) * 600f;
			c.Rt = UiKit.Place(UiKit.Rect(mSafe, "Card_" + g.Id), new Vector2(0.5f, 0.5f), new Vector2(x, -150f), new Vector2(540f, 540f));

			c.Glow = UiKit.Image(c.Rt, "Glow", UiKit.GlowFrame(), new Color(0.35f, 0.9f, 1f, 0f));
			UiKit.Stretch(c.Glow.rectTransform).offsetMin = new Vector2(-60f, -60f);
			c.Glow.rectTransform.offsetMax = new Vector2(60f, 60f);
			Image frame = UiKit.Image(c.Rt, "Frame", UiKit.Art("panel_volt", new Vector4(112f, 58f, 112f, 58f)), Color.white);
			UiKit.Stretch(frame.rectTransform);

			// The game's title art in a rounded window.
			RectTransform window = UiKit.Place(UiKit.Rect(c.Rt, "ArtWindow"), new Vector2(0.5f, 1f), new Vector2(0f, -178f), new Vector2(472f, 266f));
			c.Window = window;
			Image mask = window.gameObject.AddComponent<Image>();
			mask.sprite = UiKit.Rounded(26);
			mask.type = Image.Type.Sliced;
			mask.raycastTarget = false;
			window.gameObject.AddComponent<Mask>().showMaskGraphic = false;
			c.Art = UiKit.Raw(window, "Art", UiKit.Art(sCardArt[g.Id]), Color.white);
			UiKit.Stretch(c.Art.rectTransform);
			Image rim = UiKit.Image(c.Rt, "ArtRim", UiKit.Rounded(28), new Color(0.45f, 0.88f, 1f, 0.9f));
			UiKit.Place(rim.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -178f), new Vector2(482f, 276f));
			rim.transform.SetSiblingIndex(window.GetSiblingIndex());
			c.Rim = rim.rectTransform;

			// Name strip along the bottom of the picture.
			RawImage shade = UiKit.Raw(window, "Shade", UiKit.Gradient("card_shade", new Color(0f, 0f, 0f, 0f), new Color(0.02f, 0.03f, 0.1f, 0.92f)), Color.white);
			UiKit.Place(shade.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 45f), new Vector2(472f, 90f));
			CordyText name = UiKit.Text(window, "Name", g.DisplayName.ToUpperInvariant(), 52f, Color.white);
			name.fontSet = "";
			UiKit.Place(name.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 34f), new Vector2(460f, 60f));

			// JUGAR
			c.PlayRt = UiKit.Place(UiKit.Rect(c.Rt, "Play"), new Vector2(0.5f, 0f), new Vector2(0f, 118f), new Vector2(330f, 112f));
			c.PlayGlow = UiKit.Image(c.PlayRt, "Glow", UiKit.GlowFrame(), new Color(1f, 1f, 0.7f, 0f));
			UiKit.Stretch(c.PlayGlow.rectTransform).offsetMin = new Vector2(-36f, -36f);
			c.PlayGlow.rectTransform.offsetMax = new Vector2(36f, 36f);
			Image face = UiKit.Image(c.PlayRt, "Face", UiKit.Art("btn_green", new Vector4(44f, 44f, 44f, 44f)), Color.white);
			UiKit.Stretch(face.rectTransform);
			c.PlayLabel = UiKit.Text(c.PlayRt, "Label", Texts.Play, 60f, Color.white);
			c.PlayLabel.maxWidth = 290f;
			UiKit.Stretch(c.PlayLabel.rectTransform).offsetMin = new Vector2(0f, 6f);

			int i = mCards.Count;
			// The card and its play button are on the same layer; a press on the play button goes to it
			// (it was added last), anywhere else on the card to the card.
			c.Button = c.Rt.gameObject.AddComponent<UiButton>();
			c.Button.layer = 1;
			c.Button.onHover = () => Select(i);
			c.Button.onClick = () => { Select(i); Launch(); };
			c.PlayButton = c.PlayRt.gameObject.AddComponent<UiButton>();
			c.PlayButton.layer = 1;
			c.PlayButton.onHover = () => Select(i);
			c.PlayButton.onClick = () => { Select(i); Launch(); };
			mCards.Add(c);
		}

		// Landscape: three square cards side by side, art on top, PLAY below.
		// Portrait: three wide cards one above the other, art on the left, PLAY on the right.
		private void ApplyLayout(bool portrait)
		{
			mPortrait = portrait;
			foreach (Card c in mCards)
			{
				if (portrait)
				{
					c.Rt.sizeDelta = new Vector2(1000f, 400f);
					Vector2 left = new Vector2(0f, 0.5f);
					PlaceAt(c.Window, left, new Vector2(330f, 4f), 1.15f);
					PlaceAt(c.Rim, left, new Vector2(330f, 4f), 1.15f);
					PlaceAt(c.PlayRt, new Vector2(1f, 0.5f), new Vector2(-200f, 0f), 1f);
				}
				else
				{
					c.Rt.sizeDelta = new Vector2(540f, 540f);
					Vector2 top = new Vector2(0.5f, 1f);
					PlaceAt(c.Window, top, new Vector2(0f, -178f), 1f);
					PlaceAt(c.Rim, top, new Vector2(0f, -178f), 1f);
					PlaceAt(c.PlayRt, new Vector2(0.5f, 0f), new Vector2(0f, 118f), 1f);
				}
			}
		}

		// Picks the row or the column and the scale, from the canvas' size in its own units (the reference is
		// 1920x1080, or 1080x1920 on a portrait screen; the other side follows the screen's shape).
		private void UpdateLayout()
		{
			float w = mSafe.rect.width, h = mSafe.rect.height;
			// Top right needs the half-width of the title (about 380) plus the button (about 420) on each side.
			bool langBelow = w < 1600f;
			float bottom = langBelow ? LangSpace : 40f;
			float free = h - TitleSpace - bottom - 20f;
			float rowFit = Mathf.Min(1f, (w - 60f) / 1800f, free / 640f);   // the selected card and its glow
			float colFit = Mathf.Min(1f, (w - 40f) / 1100f, (h - TitleSpace - LangSpace - 20f) / 1420f);   // 3 cards 460 apart + the selected glow
			bool column = colFit > rowFit * 1.05f;
			if (column)
			{
				langBelow = true;   // the wide cards fill the width
				bottom = LangSpace;
			}
			if (!mLaidOut || column != mPortrait)
			{
				ApplyLayout(column);
			}
			if (!mLaidOut || langBelow != mLangBelow)
			{
				Vector2 corner = langBelow ? new Vector2(0.5f, 0f) : new Vector2(1f, 1f);
				mLangRt.anchorMin = corner;
				mLangRt.anchorMax = corner;
				mLangBelow = langBelow;
			}
			mFit = Mathf.Max(0.3f, column ? colFit : rowFit);
			mCardsY = (bottom - TitleSpace) * 0.5f;
			mLaidOut = true;
		}

		private static void PlaceAt(RectTransform rt, Vector2 anchor, Vector2 pos, float scale)
		{
			rt.anchorMin = anchor;
			rt.anchorMax = anchor;
			rt.anchoredPosition = pos;
			rt.localScale = new Vector3(scale, scale, 1f);
		}

		// Where card i rests: in a row (landscape) or in a column between the title and the language button.
		private Vector2 CardPos(int i)
		{
			float centre = i - (mCards.Count - 1) * 0.5f;
			return mPortrait ? new Vector2(0f, mCardsY - centre * 460f * mFit) : new Vector2(centre * 600f * mFit, mCardsY);
		}

		private void Select(int i)
		{
			if (!mLaunching)
			{
				mSelected = Mathf.Clamp(i, 0, mCards.Count - 1);
				mLangFocus = false;
			}
		}

		public void Launch()
		{
			if (mLaunching || Shell.Busy || mCards.Count == 0)
			{
				return;
			}
			mLaunching = true;
			Card c = mCards[mSelected];
			SaveStore.Collection.SetString("LastGame", c.Game.Id);
			SaveStore.Collection.Save();
			c.Rt.localScale = Vector3.one * 1.14f;
			Shell.StartGame(c.Game.Id);
		}

		public string SelectedId
		{
			get { return mCards.Count > 0 ? mCards[mSelected].Game.Id : ""; }
		}

		private void Update()
		{
			float now = Time.unscaledTime;
			float dt = Time.unscaledDeltaTime;
			float t = now - mStart;
			UpdateLayout();
			if (!mLaunching && !Shell.DialogOpen && !LanguagePicker.IsOpen)
			{
				HandleKeys(dt);
			}

			mTitle.anchoredPosition = new Vector2(0f, -150f + Mathf.Sin(t * 1.3f) * 6f + (1f - UiKit.Ease(t / 0.6f)) * 120f);
			mGlowA.rectTransform.anchoredPosition = new Vector2(Mathf.Sin(t * 0.21f) * 120f, Mathf.Cos(t * 0.17f) * 80f);
			mGlowB.rectTransform.anchoredPosition = new Vector2(Mathf.Cos(t * 0.15f) * 140f, Mathf.Sin(t * 0.19f) * 90f);
			for (int i = 0; i < mStars.Count; i++)
			{
				Vector4 d = mStarData[i];
				float tw = 0.5f + 0.5f * Mathf.Sin(t * d.x + d.y);
				mStars[i].color = new Color(0.85f, 0.95f, 1f, d.z * (0.25f + 0.75f * tw));
				RectTransform rt = mStars[i].rectTransform;
				rt.anchoredPosition = new Vector2(0f, Mathf.Repeat(t * d.w + d.y * 100f, 1080f) - 540f) * 0.05f;
			}

			float pulse = 0.5f + 0.5f * Mathf.Sin(now * 4f);
			float k = 1f - Mathf.Exp(-dt * 12f);
			for (int i = 0; i < mCards.Count; i++)
			{
				Card c = mCards[i];
				bool sel = i == mSelected;
				float appear = UiKit.Back((t - 0.15f - i * 0.1f) / 0.5f);
				float target = mLaunching ? (sel ? 1.1f : 0.9f) : (sel ? (mPortrait ? 1.03f : 1.06f) : 0.95f);
				if (sel && (c.Button.pressed || c.PlayButton.pressed))
				{
					target = 1.0f;
				}
				c.Scale = Mathf.Lerp(c.Scale, target, k);
				c.Rt.localScale = Vector3.one * (c.Scale * mFit);
				Vector2 rest = CardPos(i);
				float bob = sel ? Mathf.Sin(now * 2f) * 5f : 0f;
				c.Rt.anchoredPosition = mPortrait
					? new Vector2(rest.x + (1f - appear) * 1200f, rest.y + bob)
					: new Vector2(rest.x, rest.y - (1f - appear) * 700f + bob);
				c.Glow.color = new Color(0.35f, 0.9f, 1f, sel ? 0.45f + 0.3f * pulse : 0f);
				c.Art.color = Color.Lerp(c.Art.color, sel ? Color.white : new Color(0.62f, 0.66f, 0.78f), k);
				c.PlayGlow.color = new Color(1f, 1f, 0.7f, sel ? 0.25f + 0.25f * pulse : 0f);
				c.PlayRt.localScale = Vector3.one * (sel ? 1f + 0.03f * pulse : 0.96f);
			}

			bool langLit = mLangFocus && !mLaunching;
			float langTarget = mLangButton.pressed ? 0.95f : (langLit ? 1.05f + 0.015f * pulse : 1f);
			mLangRt.localScale = Vector3.one * Mathf.Lerp(mLangRt.localScale.x, langTarget, k);
			mLangGlow.color = new Color(0.35f, 0.9f, 1f, langLit ? 0.35f + 0.25f * pulse : 0f);
			float langIn = (1f - UiKit.Ease(t / 0.6f)) * 200f;
			mLangRt.anchoredPosition = mLangBelow ? new Vector2(0f, 110f - langIn) : new Vector2(-215f, -78f + langIn);

			float vol = mLaunching ? Mathf.MoveTowards(mMusic.volume, 0f, dt * 1.5f) : Mathf.MoveTowards(mMusic.volume, 0.55f, dt * 0.5f);
			mMusic.volume = vol;
		}

		private void HandleKeys(float dt)
		{
			// One held direction from keys or a stick. The merged "Horizontal" axis also holds the arrow keys,
			// so keys and axis are combined into one direction, not added: a press moves one card, holding it
			// repeats after a pause. Stops at the first and last card.
			// In portrait the cards are a column: Up/Down move between them (Left/Right still work too).
			int dir = 0;
			bool back = Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A) || (mPortrait && (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W)));
			bool forward = Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D) || (mPortrait && (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S)));
			if (back)
			{
				dir = -1;
			}
			else if (forward)
			{
				dir = 1;
			}
			else
			{
				float axis = 0f;
				try
				{
					axis = Input.GetAxisRaw("Horizontal");
					if (mPortrait && Mathf.Abs(axis) < 0.6f)
					{
						axis = -Input.GetAxisRaw("Vertical");
					}
				}
				catch (System.ArgumentException)
				{
				}
				if (Mathf.Abs(axis) > 0.6f)
				{
					dir = axis > 0f ? 1 : -1;
				}
			}
			int move = 0;
			if (dir == 0)
			{
				mHeldDir = 0;
			}
			else if (dir != mHeldDir)
			{
				mHeldDir = dir;
				move = dir;
				mAxisRepeat = 0.45f;
			}
			else
			{
				mAxisRepeat -= dt;
				if (mAxisRepeat <= 0f)
				{
					move = dir;
					mAxisRepeat = 0.25f;
				}
			}
			if (mPortrait)
			{
				// The language button is below the last card: Down from there reaches it, Up comes back.
				if (move > 0 && mSelected == mCards.Count - 1)
				{
					mLangFocus = true;
				}
				else if (move < 0 && mLangFocus)
				{
					mLangFocus = false;
				}
				else if (move != 0 && !mLangFocus)
				{
					mSelected = Mathf.Clamp(mSelected + move, 0, mCards.Count - 1);
				}
			}
			else if (move != 0)
			{
				mSelected = Mathf.Clamp(mSelected + move, 0, mCards.Count - 1);
				mLangFocus = false;
			}
			// The language button: Up when it is top right, Down when it is at the bottom.
			float vertical = 0f;
			try
			{
				vertical = Input.GetAxisRaw("Vertical");
			}
			catch (System.ArgumentException)
			{
			}
			bool upKey = Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W);
			bool downKey = Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S);
			if (mPortrait)
			{
				// handled with the cards above
			}
			else if (mLangBelow)
			{
				// Row with the language button under it: Down reaches it, Up goes back to the games.
				if (downKey || (vertical < -0.6f && !mLangFocus && mHeldDir == 0))
				{
					mLangFocus = true;
				}
				else if (upKey || (vertical > 0.6f && mLangFocus))
				{
					mLangFocus = false;
				}
			}
			else if (upKey || (vertical > 0.6f && !mLangFocus && mHeldDir == 0))
			{
				mLangFocus = true;
			}
			else if (downKey || (vertical < -0.6f && mLangFocus))
			{
				mLangFocus = false;
			}
			if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.JoystickButton0))
			{
				if (mLangFocus)
				{
					OpenLanguages();
				}
				else
				{
					Launch();
				}
			}
		}
	}
}
