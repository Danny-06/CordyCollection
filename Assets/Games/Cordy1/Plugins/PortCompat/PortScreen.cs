using UnityEngine;

// Added during the port. The game is designed for landscape phones and tablets (4:3 up to 16:9; the port also fills today's wider phones, up to 22:9). Whatever the
// shape of the window, the game is drawn in a centred landscape area and the rest of the window is black.
//
// Game code uses PortScreen.width / height instead of Screen.width / height, and all "screen" positions it
// works with (touches, WorldToScreenPoint results) are relative to the game area, not to the window.
public class PortScreen : MonoBehaviour
{
	// The widest and narrowest screen shapes of the devices the game was made for.
	public const float MaxAspect = 22f / 9f;   // widest shape (the original stopped at 16:9; today's phones got black bars)
	public const float MinAspect = 4f / 3f;

	private static int sFrame = -1;
	private static int sWindowW;
	private static int sWindowH;
	private static Rect sPixelRect = new Rect(0f, 0f, 1f, 1f);
	private static Rect sNormalizedRect = new Rect(0f, 0f, 1f, 1f);
	private static readonly Rect FullRect = new Rect(0f, 0f, 1f, 1f);
	private static Camera sBarsCamera;

	private static void Refresh()
	{
		if (sFrame == Time.frameCount && sWindowW == Screen.width && sWindowH == Screen.height)
		{
			return;
		}
		sFrame = Time.frameCount;
		sWindowW = Mathf.Max(1, Screen.width);
		sWindowH = Mathf.Max(1, Screen.height);
		float aspect = (float)sWindowW / sWindowH;
		int w = sWindowW;
		int h = sWindowH;
		if (aspect > MaxAspect)
		{
			w = Mathf.Max(1, Mathf.RoundToInt(sWindowH * MaxAspect));
		}
		else if (aspect < MinAspect)
		{
			h = Mathf.Max(1, Mathf.RoundToInt(sWindowW / MinAspect));
		}
		int x = (sWindowW - w) / 2;
		int y = (sWindowH - h) / 2;
		sPixelRect = new Rect(x, y, w, h);
		sNormalizedRect = new Rect((float)x / sWindowW, (float)y / sWindowH, (float)w / sWindowW, (float)h / sWindowH);
	}

	// Size of the game area in pixels.
	public static int width
	{
		get { Refresh(); return (int)sPixelRect.width; }
	}

	public static int height
	{
		get { Refresh(); return (int)sPixelRect.height; }
	}

	// The interface was laid out for screens up to 752 pixels high (the tablets of the time). Above that, many
	// of its parts stop growing with the screen, which would leave menus and dialogs small on a large monitor.
	// A bigger game area is therefore laid out like a 752-pixel-high screen of the same shape and simply
	// drawn larger. Set to 0 for the original behaviour.
	public const float MaxLayoutHeight = 752f;

	// Size of the game area as far as the layout of the interface is concerned (see RescaleScreenFX).
	public static Vector2 LayoutSize
	{
		get
		{
			Refresh();
			Vector2 size = new Vector2(sPixelRect.width, sPixelRect.height);
			if (MaxLayoutHeight > 0f && size.y > MaxLayoutHeight)
			{
				size *= MaxLayoutHeight / size.y;
			}
			return size;
		}
	}

	// Bottom-left corner of the game area inside the window, in pixels.
	public static Vector2 offset
	{
		get { Refresh(); return new Vector2(sPixelRect.x, sPixelRect.y); }
	}

	// Port: how far a phone's camera notch and rounded corners reach into the game area, in pixels:
	// x = left, y = right, z = top, w = bottom. Zero where the whole screen can be used (desktop, older phones).
	// The game still draws there; RescaleScreenFX keeps edge-anchored UI out of it.
	public static Vector4 SafeInsets
	{
		get
		{
			Refresh();
			Rect safe = Screen.safeArea;
			float w = Screen.width, h = Screen.height;
			// left, right, top, bottom of the usable screen, measured from each screen edge
			float l = safe.xMin, rt = w - safe.xMax, t = h - safe.yMax, b = safe.yMin;
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
			// Rounded screen corners aren't part of Android's safe area: keep a small margin on every edge.
			float pad = 0.035f * Mathf.Min(w, h);
			l = Mathf.Max(l, pad);
			rt = Mathf.Max(rt, pad);
			t = Mathf.Max(t, pad);
			b = Mathf.Max(b, pad);
#endif
			Rect r = sPixelRect;   // black bars beside the game area count towards the margin
			return new Vector4(Mathf.Max(0f, l - r.xMin), Mathf.Max(0f, rt - (w - r.xMax)),
				Mathf.Max(0f, t - (h - r.yMax)), Mathf.Max(0f, b - r.yMin));
		}
	}

	// Window position (mouse, touch) -> position inside the game area.
	public static Vector2 FromWindow(Vector2 windowPos)
	{
		return windowPos - offset;
	}

	public static Vector3 WorldToScreenPoint(Camera cam, Vector3 world)
	{
		Vector3 p = cam.WorldToScreenPoint(world);
		Vector2 o = offset;
		p.x -= o.x;
		p.y -= o.y;
		return p;
	}

	private static Vector3 ToWindow(Vector3 p)
	{
		Vector2 o = offset;
		p.x += o.x;
		p.y += o.y;
		return p;
	}

	public static Vector3 ScreenToWorldPoint(Camera cam, Vector3 screen)
	{
		return cam.ScreenToWorldPoint(ToWindow(screen));
	}

	public static Vector3 ScreenToViewportPoint(Camera cam, Vector3 screen)
	{
		return cam.ScreenToViewportPoint(ToWindow(screen));
	}

	public static Ray ScreenPointToRay(Camera cam, Vector3 screen)
	{
		return cam.ScreenPointToRay(ToWindow(screen));
	}

	// Cameras that draw to the window use the game area; cameras drawing into a texture use all of it.
	public static void ApplyTo(Camera cam)
	{
		if (cam == null || cam == sBarsCamera)
		{
			return;
		}
		Refresh();
		Rect wanted = cam.targetTexture != null ? FullRect : sNormalizedRect;
		if (cam.rect != wanted)
		{
			cam.rect = wanted;
		}
	}

	[CordyCollection.GameStart]
	private static void Init()
	{
		GameObject go = new GameObject("PortScreen");
		DontDestroyOnLoad(go);
		go.AddComponent<PortScreen>();
		// Paints the whole window black before anything else draws, which makes the bars.
		sBarsCamera = go.AddComponent<Camera>();
		sBarsCamera.depth = -1000f;
		sBarsCamera.clearFlags = CameraClearFlags.SolidColor;
		sBarsCamera.backgroundColor = Color.black;
		sBarsCamera.cullingMask = 0;
		sBarsCamera.rect = FullRect;
		sBarsCamera.useOcclusionCulling = false;
		sBarsCamera.allowHDR = false;
		sBarsCamera.allowMSAA = false;
		Camera.onPreCull += ApplyTo;
	}

	private void OnDestroy()
	{
		Camera.onPreCull -= ApplyTo;
	}

	private void LateUpdate()
	{
		PortCompat.ApplyDesktopFrameRate();
		PortCompat.HandleVolumeKeys();
		Camera[] cams = Camera.allCameras;
		for (int i = 0; i < cams.Length; i++)
		{
			ApplyTo(cams[i]);
		}
	}
}
