using UnityEngine;

// Added during the port. The game only understands touches. On devices without a touch screen this
// presents the left mouse button as a single finger, so menus and on-screen controls can be clicked.
public static class PortTouch
{
	private const int MouseFingerId = 31;

	// Test hook: fingers moved by a script instead of a person (see DevScreenshot, option -devtaps).
	public const int ScriptedFingers = 4;
	private static readonly bool[] sScriptHeld = new bool[ScriptedFingers];
	private static readonly bool[] sScriptWasHeld = new bool[ScriptedFingers];
	private static readonly Vector2[] sScriptPos = new Vector2[ScriptedFingers];
	private static readonly Vector2[] sScriptLastPos = new Vector2[ScriptedFingers];

	private static int sFrame = -1;
	private static int sCount;
	private static readonly Touch[] sTouches = new Touch[ScriptedFingers + 1];
	private static Vector2 sLastMousePos;

	// Puts scripted finger number 'finger' down at a window position (pixels), moves it, or lifts it.
	public static void SetScriptedFinger(int finger, bool held, Vector2 windowPos)
	{
		sScriptHeld[finger] = held;
		sScriptPos[finger] = windowPos;
	}

	private static void Add(int fingerId, Vector2 pos, bool down, bool up, ref Vector2 lastPos)
	{
		Touch t = new Touch();
		t.fingerId = fingerId;
		t.position = pos;
		t.rawPosition = pos;
		t.tapCount = 1;
		t.deltaTime = Time.unscaledDeltaTime;
		if (down)
		{
			t.phase = TouchPhase.Began;
			t.deltaPosition = Vector2.zero;
		}
		else if (up)
		{
			t.phase = TouchPhase.Ended;
			t.deltaPosition = pos - lastPos;
		}
		else
		{
			t.deltaPosition = pos - lastPos;
			t.phase = t.deltaPosition.sqrMagnitude > 0f ? TouchPhase.Moved : TouchPhase.Stationary;
		}
		lastPos = pos;
		sTouches[sCount++] = t;
	}

	private static void Refresh()
	{
		if (sFrame == Time.frameCount)
		{
			return;
		}
		sFrame = Time.frameCount;
		sCount = 0;
		for (int i = 0; i < ScriptedFingers; i++)
		{
			bool held = sScriptHeld[i];
			bool wasHeld = sScriptWasHeld[i];
			sScriptWasHeld[i] = held;
			if (held || wasHeld)
			{
				Add(MouseFingerId - 1 - i, sScriptPos[i], held && !wasHeld, !held && wasHeld, ref sScriptLastPos[i]);
			}
		}
		if (!Input.mousePresent)
		{
			return;
		}
		bool down = GameInput.GetMouseButtonDown(0);
		bool up = GameInput.GetMouseButtonUp(0);
		if (down || up || GameInput.GetMouseButton(0))
		{
			Add(MouseFingerId, Input.mousePosition, down, up, ref sLastMousePos);
		}
	}

	public static int touchCount
	{
		get
		{
			if (GameInput.touchCount > 0)
			{
				return GameInput.touchCount;
			}
			Refresh();
			return sCount;
		}
	}

	public static Touch GetTouch(int index)
	{
		if (GameInput.touchCount > 0)
		{
			return GameInput.GetTouch(index);
		}
		Refresh();
		return sTouches[index];
	}
}
