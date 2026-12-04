using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace CordyCollection
{
	// Small helpers for building the collection's screens in code, with the games' art
	// (Resources/Collection: pieces cut from the games' atlases by PortNotes/tools/crop_art.ps1).
	public static class UiKit
	{
		private static readonly Dictionary<string, Sprite> sSprites = new Dictionary<string, Sprite>();
		private static readonly Dictionary<string, Texture2D> sMade = new Dictionary<string, Texture2D>();

		public static Sprite Art(string name, Vector4 border)
		{
			string key = name + border;
			Sprite s;
			if (!sSprites.TryGetValue(key, out s) || s == null)
			{
				Texture2D tex = Resources.Load<Texture2D>("Collection/" + name);
				s = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, border);
				sSprites[key] = s;
			}
			return s;
		}

		public static Texture2D Art(string name)
		{
			return Resources.Load<Texture2D>("Collection/" + name);
		}

		// White rounded rectangle (alpha only), for masks and plain panels.
		public static Sprite Rounded(int radius)
		{
			string key = "rounded" + radius;
			Sprite s;
			if (sSprites.TryGetValue(key, out s) && s != null)
			{
				return s;
			}
			int size = radius * 2 + 4;
			Texture2D tex = Make(key, size, size, (x, y) =>
			{
				float dx = Mathf.Max(0f, Mathf.Abs(x + 0.5f - size * 0.5f) - (size * 0.5f - radius));
				float dy = Mathf.Max(0f, Mathf.Abs(y + 0.5f - size * 0.5f) - (size * 0.5f - radius));
				float d = Mathf.Sqrt(dx * dx + dy * dy);
				return new Color(1f, 1f, 1f, Mathf.Clamp01(radius - d + 0.5f));
			});
			s = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(radius + 1, radius + 1, radius + 1, radius + 1));
			sSprites[key] = s;
			return s;
		}

		// Soft round glow, brightest in the middle.
		public static Texture2D Glow()
		{
			return Make("glow", 128, 128, (x, y) =>
			{
				float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(64f, 64f)) / 64f;
				float a = Mathf.Clamp01(1f - d);
				return new Color(1f, 1f, 1f, a * a * (3f - 2f * a));
			});
		}

		// Soft-edged rounded rectangle glow for behind a card or button.
		public static Sprite GlowFrame()
		{
			Sprite s;
			if (sSprites.TryGetValue("glowframe", out s) && s != null)
			{
				return s;
			}
			const int size = 128, r = 40, soft = 24;
			Texture2D tex = Make("glowframe", size, size, (x, y) =>
			{
				float dx = Mathf.Max(0f, Mathf.Abs(x + 0.5f - 64f) - (64f - r - soft));
				float dy = Mathf.Max(0f, Mathf.Abs(y + 0.5f - 64f) - (64f - r - soft));
				float d = Mathf.Sqrt(dx * dx + dy * dy) - r;
				float a = Mathf.Clamp01(1f - d / soft);
				return new Color(1f, 1f, 1f, a * a);
			});
			s = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(63, 63, 63, 63));
			sSprites["glowframe"] = s;
			return s;
		}

		// Vertical gradient through the given colours (top first).
		public static Texture2D Gradient(string key, params Color[] colors)
		{
			return Make(key, 4, 256, (x, y) =>
			{
				float t = 1f - y / 255f;
				float p = t * (colors.Length - 1);
				int i = Mathf.Min(colors.Length - 2, Mathf.FloorToInt(p));
				return Color.Lerp(colors[i], colors[i + 1], p - i);
			});
		}

		private static Texture2D Make(string key, int w, int h, Func<int, int, Color> pixel)
		{
			Texture2D tex;
			if (sMade.TryGetValue(key, out tex) && tex != null)
			{
				return tex;
			}
			tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
			tex.wrapMode = TextureWrapMode.Clamp;
			tex.filterMode = FilterMode.Bilinear;
			Color[] px = new Color[w * h];
			for (int y = 0; y < h; y++)
			{
				for (int x = 0; x < w; x++)
				{
					px[y * w + x] = pixel(x, y);
				}
			}
			tex.SetPixels(px);
			tex.Apply(false, true);
			sMade[key] = tex;
			return tex;
		}

		public static RectTransform Rect(Transform parent, string name)
		{
			GameObject go = new GameObject(name, typeof(RectTransform));
			go.layer = 5;
			RectTransform rt = (RectTransform)go.transform;
			rt.SetParent(parent, false);
			return rt;
		}

		public static RectTransform Stretch(RectTransform rt)
		{
			rt.anchorMin = Vector2.zero;
			rt.anchorMax = Vector2.one;
			rt.offsetMin = Vector2.zero;
			rt.offsetMax = Vector2.zero;
			return rt;
		}

		public static RectTransform Place(RectTransform rt, Vector2 anchor, Vector2 pos, Vector2 size)
		{
			rt.anchorMin = anchor;
			rt.anchorMax = anchor;
			rt.pivot = new Vector2(0.5f, 0.5f);
			rt.anchoredPosition = pos;
			rt.sizeDelta = size;
			return rt;
		}

		public static Image Image(Transform parent, string name, Sprite sprite, Color color)
		{
			Image img = Rect(parent, name).gameObject.AddComponent<Image>();
			img.sprite = sprite;
			img.type = sprite != null && sprite.border != Vector4.zero ? UnityEngine.UI.Image.Type.Sliced : UnityEngine.UI.Image.Type.Simple;
			img.color = color;
			img.raycastTarget = false;
			return img;
		}

		public static RawImage Raw(Transform parent, string name, Texture tex, Color color)
		{
			RawImage img = Rect(parent, name).gameObject.AddComponent<RawImage>();
			img.texture = tex;
			img.color = color;
			img.raycastTarget = false;
			return img;
		}

		public static CordyText Text(Transform parent, string name, string text, float size, Color color)
		{
			CordyText t = Rect(parent, name).gameObject.AddComponent<CordyText>();
			t.text = text;
			t.size = size;
			t.color = color;
			t.raycastTarget = false;
			return t;
		}

		public static Canvas Canvas(Transform parent, string name, int order)
		{
			RectTransform rt = Rect(parent, name);
			Canvas canvas = rt.gameObject.AddComponent<Canvas>();
			canvas.renderMode = RenderMode.ScreenSpaceOverlay;
			canvas.sortingOrder = order;
			canvas.pixelPerfect = false;
			CanvasScaler scaler = rt.gameObject.AddComponent<CanvasScaler>();
			scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
			scaler.referenceResolution = new Vector2(1920f, 1080f);
			scaler.matchWidthOrHeight = 0.5f;
			rt.gameObject.AddComponent<ShapeFit>();
			return canvas;
		}

		public static float Ease(float t)
		{
			t = Mathf.Clamp01(t);
			return 1f - (1f - t) * (1f - t) * (1f - t);
		}

		// Overshoots a little before settling (for things that pop in).
		public static float Back(float t)
		{
			t = Mathf.Clamp01(t) - 1f;
			const float s = 1.70158f;
			return t * t * ((s + 1f) * t + s) + 1f;
		}
	}

	// Keeps a RectTransform on the part of the screen that a phone's camera notch and rounded corners leave
	// free: Android's safe area, and on phones at least a small margin from every edge. All of it elsewhere.
	public class SafeArea : MonoBehaviour
	{
		private RectTransform mRt;
		private Vector4 mApplied = new Vector4(-1f, -1f, -1f, -1f);
		private Vector2 mScreen;

		private void Awake()
		{
			mRt = (RectTransform)transform;
			mRt.pivot = new Vector2(0.5f, 0.5f);
			Update();
		}

		public static Vector4 Insets()   // left, right, top, bottom, in pixels
		{
			Rect safe = Screen.safeArea;
			float w = Screen.width, h = Screen.height;
			Vector4 inset = new Vector4(safe.xMin, w - safe.xMax, h - safe.yMax, safe.yMin);
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
			float pad = 0.035f * Mathf.Min(w, h);   // rounded screen corners
			inset = Vector4.Max(inset, new Vector4(pad, pad, pad, pad));
#endif
			return inset;
		}

		private void Update()
		{
			Vector4 inset = Insets();
			Vector2 screen = new Vector2(Screen.width, Screen.height);
			if (inset == mApplied && screen == mScreen)
			{
				return;
			}
			mApplied = inset;
			mScreen = screen;
			float w = Mathf.Max(1f, screen.x), h = Mathf.Max(1f, screen.y);
			mRt.anchorMin = new Vector2(inset.x / w, inset.w / h);
			mRt.anchorMax = new Vector2(1f - inset.y / w, 1f - inset.z / h);
			mRt.offsetMin = Vector2.zero;
			mRt.offsetMax = Vector2.zero;
		}
	}

	// Keeps a canvas' reference shape in step with the screen's (portrait for Cordy Sky).
	public class ShapeFit : MonoBehaviour
	{
		private CanvasScaler mScaler;

		private void Awake()
		{
			mScaler = GetComponent<CanvasScaler>();
			Update();
		}

		private void Update()
		{
			bool portrait = Screen.height > Screen.width;
			mScaler.referenceResolution = portrait ? new Vector2(1080f, 1920f) : new Vector2(1920f, 1080f);
		}
	}

	// A button for the collection's screens. Pointer handling is done here instead of uGUI's EventSystem,
	// whose input module would also react to the games' own input set-up. Buttons on a higher layer (an open
	// dialog) shut out the ones below.
	public class UiButton : MonoBehaviour
	{
		public Action onClick;
		public Action onHover;
		public int layer;
		public bool interactable = true;
		public bool focused;

		[NonSerialized] public bool hovered;
		[NonSerialized] public bool pressed;

		private static readonly List<UiButton> sAll = new List<UiButton>();
		private static UiButton sDown;
		private static Vector3 sLastMouse;

		private void OnEnable()
		{
			sAll.Add(this);
		}

		private void OnDisable()
		{
			sAll.Remove(this);
			hovered = false;
			pressed = false;
			if (sDown == this)
			{
				sDown = null;
			}
		}

		public bool Contains(Vector2 screen)
		{
			return RectTransformUtility.RectangleContainsScreenPoint((RectTransform)transform, screen, null);
		}

		private static int TopLayer()
		{
			int top = int.MinValue;
			foreach (UiButton b in sAll)
			{
				if (b.isActiveAndEnabled)
				{
					top = Mathf.Max(top, b.layer);
				}
			}
			return top;
		}

		// Called once a frame by the shell.
		public static void Poll()
		{
			int top = TopLayer();
			Vector3 mouse = Input.mousePosition;
			bool moved = (mouse - sLastMouse).sqrMagnitude > 1f;
			sLastMouse = mouse;
			foreach (UiButton b in sAll.ToArray())
			{
				bool over = b.interactable && b.layer == top && b.Contains(mouse);
				if (over && !b.hovered && moved && b.onHover != null)
				{
					b.onHover();
				}
				b.hovered = over;
			}
			if (Input.GetMouseButtonDown(0))
			{
				sDown = null;
				foreach (UiButton b in sAll)
				{
					if (b.hovered)
					{
						sDown = b;
					}
				}
				if (sDown != null)
				{
					sDown.pressed = true;
				}
			}
			if (Input.GetMouseButtonUp(0) && sDown != null)
			{
				UiButton b = sDown;
				sDown = null;
				b.pressed = false;
				if (b.hovered && b.interactable)
				{
					b.Click();
				}
			}
		}

		public void Click()
		{
			if (onClick != null)
			{
				onClick();
			}
		}

		// Remote testing: a click at a screen point, as if the mouse had been pressed and released there.
		public static bool ClickAt(Vector2 screen)
		{
			int top = TopLayer();
			foreach (UiButton b in sAll.ToArray())
			{
				if (b.isActiveAndEnabled && b.interactable && b.layer == top && b.Contains(screen))
				{
					b.Click();
					return true;
				}
			}
			return false;
		}
	}
}
