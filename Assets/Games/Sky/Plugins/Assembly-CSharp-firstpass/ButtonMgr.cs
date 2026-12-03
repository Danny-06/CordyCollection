using System;
using UnityEngine;

public class ButtonMgr : MonoBehaviour
{
	[NonSerialized]
	public GameButton leftButton = new GameButton(new KeyCode[3]
	{
		KeyCode.LeftArrow,
		KeyCode.A,
		KeyCode.JoystickButton0
	}, new CustomKeyCode[1], true);

	[NonSerialized]
	public GameButton rightButton = new GameButton(new KeyCode[3]
	{
		KeyCode.RightArrow,
		KeyCode.D,
		KeyCode.JoystickButton2
	}, new CustomKeyCode[1] { CustomKeyCode.LeftStickRight }, true);

	[NonSerialized]
	public GameButton upButton = new GameButton(new KeyCode[2]
	{
		KeyCode.UpArrow,
		KeyCode.W
	}, new CustomKeyCode[1] { CustomKeyCode.LeftStickUp });

	[NonSerialized]
	public GameButton downButton = new GameButton(new KeyCode[3]
	{
		KeyCode.DownArrow,
		KeyCode.X,
		KeyCode.S
	}, new CustomKeyCode[1] { CustomKeyCode.LeftStickDown });

	[NonSerialized]
	public GameButton jumpButton = new GameButton(new KeyCode[9]
	{
		KeyCode.LeftControl,
		KeyCode.RightControl,
		KeyCode.Space,
		KeyCode.JoystickButton1,
		KeyCode.JoystickButton3,
		KeyCode.Alpha1,
		KeyCode.Alpha4,
		KeyCode.Alpha6,
		KeyCode.Alpha8
	}, new CustomKeyCode[1] { CustomKeyCode.RightStickAnywhere });

	[NonSerialized]
	public GameButton voltButton = new GameButton(new KeyCode[3]
	{
		KeyCode.UpArrow,
		KeyCode.V,
		KeyCode.W
	});

	[NonSerialized]
	public GameButton actionButton = new GameButton(new KeyCode[6]
	{
		KeyCode.LeftShift,
		KeyCode.RightShift,
		KeyCode.Alpha2,
		KeyCode.Alpha3,
		KeyCode.Alpha5,
		KeyCode.Alpha7
	});

	[NonSerialized]
	public GameButton menuButton = new GameButton(new KeyCode[1] { KeyCode.Menu });

	[NonSerialized]
	public GameButton pauseButton = new GameButton(new KeyCode[5]
	{
		KeyCode.Pause,
		KeyCode.Return,
		(KeyCode)10,
		GameScope.BackKey,
		KeyCode.Menu
	});

	[NonSerialized]
	public GameButton confirmButton = new GameButton(new KeyCode[8]
	{
		KeyCode.Return,
		(KeyCode)10,
		KeyCode.Space,
		KeyCode.LeftControl,
		KeyCode.RightControl,
		KeyCode.JoystickButton0,
		KeyCode.JoystickButton3,
		KeyCode.Alpha1
	});

	[NonSerialized]
	public GameButton cancelButton = new GameButton(new KeyCode[4]
	{
		KeyCode.Pause,
		GameScope.BackKey,
		KeyCode.JoystickButton2,
		KeyCode.Alpha2
	});

	[NonSerialized]
	public GameButton skipButton = new GameButton(new KeyCode[3]
	{
		KeyCode.Return,
		(KeyCode)10,
		GameScope.BackKey
	});

	private static ButtonMgr sInst;

	internal GameButton[] buttonsArray;

	private bool mUseCustomXAxisThisFrame;

	private bool mUseCustomYAxisThisFrame;

	private float mXAxis;

	private float mYAxis;

	private bool[] mCustomKeysHeld;

	private float lastLeftDownTime;

	private float lastLeftUpTime;

	private bool lastLeftWasTap;

	private bool lastLeftWasDoubleTap;

	private static bool mConfirmedHasNavigationKeyboard;

	private static bool mIsUnbuggedXperia;

	private float analogDisabledUntil;

	public float xAxis
	{
		get
		{
			return mXAxis;
		}
		set
		{
			mXAxis = value;
			mUseCustomXAxisThisFrame = true;
		}
	}

	public float yAxis
	{
		get
		{
			return mYAxis;
		}
		set
		{
			mYAxis = value;
			mUseCustomYAxisThisFrame = true;
		}
	}

	public static ButtonMgr Inst
	{
		get
		{
			if (!sInst)
			{
				new GameObject("ButtonMgr(Clone)").AddComponent<ButtonMgr>();
			}
			return sInst;
		}
	}

	public bool ConfirmedHasNavigationKeyboard
	{
		get
		{
			return (!mIsUnbuggedXperia) ? mConfirmedHasNavigationKeyboard : DeviceInfo.IsSlideOpen;
		}
	}

	private void Awake()
	{
		if (sInst != null)
		{
			Debug.LogError("Duplicated entries: ButtonMgr");
			base.gameObject.active = false;
			return;
		}
		sInst = this;
		if (DeviceInfo.PhoneModel.ToLower().Contains("r800") || DeviceInfo.PhoneModel.ToLower().Contains("z1i"))
		{
			mIsUnbuggedXperia = true;
		}
		UnityEngine.Object.DontDestroyOnLoad(this);
		buttonsArray = new GameButton[12]
		{
			leftButton, rightButton, upButton, downButton, jumpButton, voltButton, actionButton, pauseButton, confirmButton, cancelButton,
			menuButton, skipButton
		};
		mCustomKeysHeld = new bool[5];
	}

	private void Update()
	{
		GameButton[] array = buttonsArray;
		foreach (GameButton gameButton in array)
		{
			gameButton.prevHeldCount = gameButton.heldCount;
			gameButton.heldCount += gameButton.queuedHeldCount + gameButton.unheldKeyCount - (gameButton.keyCodes.Length + gameButton.customKeyCodes.Length);
			gameButton.queuedHeldCount = 0;
			gameButton.unheldKeyCount = 0;
			KeyCode[] keyCodes = gameButton.keyCodes;
			foreach (KeyCode key in keyCodes)
			{
				if (GameInput.GetKey(key))
				{
					gameButton.heldCount++;
				}
				else
				{
					gameButton.unheldKeyCount++;
				}
			}
			CustomKeyCode[] customKeyCodes = gameButton.customKeyCodes;
			foreach (CustomKeyCode customKeyCode in customKeyCodes)
			{
				if (mCustomKeysHeld[(int)customKeyCode])
				{
					gameButton.heldCount++;
				}
				else
				{
					gameButton.unheldKeyCount++;
				}
			}
			if (gameButton.doubleTapCheckingEnabled)
			{
				gameButton.UpdateDoubleTap();
			}
		}
		if (AndroidInput.secondaryTouchEnabled)
		{
			ReadDigitalSecondaryTouchInput();
		}
		if (mUseCustomXAxisThisFrame)
		{
			mUseCustomXAxisThisFrame = false;
		}
		else if (rightButton.IsPressed)
		{
			mXAxis = ((!leftButton.IsPressed) ? 1f : 0f);
		}
		else if (leftButton.IsPressed)
		{
			mXAxis = -1f;
		}
		else
		{
			mXAxis = GameInput.GetAxisRaw("HorizontalAnalog");
		}
		if (mUseCustomYAxisThisFrame)
		{
			mUseCustomYAxisThisFrame = false;
		}
		else if (upButton.IsPressed)
		{
			mYAxis = ((!downButton.IsPressed) ? 1f : 0f);
		}
		else if (downButton.IsPressed)
		{
			mYAxis = -1f;
		}
		else
		{
			mYAxis = GameInput.GetAxisRaw("VerticalAnalog");
		}
		bool isPressed = leftButton.IsPressed;
		bool isPressed2 = rightButton.IsPressed;
		if (isPressed && rightButton.maybeDoubleTapStarted)
		{
			rightButton.maybeDoubleTapStarted = false;
			rightButton.doubleTapSucceded = false;
			rightButton.doubleTapFailed = true;
		}
		if (isPressed2 && leftButton.maybeDoubleTapStarted)
		{
			leftButton.maybeDoubleTapStarted = false;
			leftButton.doubleTapSucceded = false;
			leftButton.doubleTapFailed = true;
		}
		CheckInputHack();
	}

	private void CheckInputHack()
	{
		bool flag = mIsUnbuggedXperia && !DeviceInfo.IsSlideOpen;
		if ((!mConfirmedHasNavigationKeyboard || flag) && (GameInput.GetKeyDown(KeyCode.Return) || GameInput.GetKeyDown((KeyCode)10) || GameInput.GetKeyDown(KeyCode.JoystickButton0) || GameInput.GetKeyDown(KeyCode.Alpha1) || GameInput.GetKeyDown(KeyCode.UpArrow) || GameInput.GetKeyDown(KeyCode.W) || GameInput.GetKeyDown(KeyCode.LeftArrow) || GameInput.GetKeyDown(KeyCode.A) || GameInput.GetKeyDown(KeyCode.DownArrow) || GameInput.GetKeyDown(KeyCode.S) || GameInput.GetKeyDown(KeyCode.RightArrow) || GameInput.GetKeyDown(KeyCode.D)))
		{
			mConfirmedHasNavigationKeyboard = true;
			if (flag)
			{
				mIsUnbuggedXperia = false;
			}
		}
	}

	public bool IsAnalogAllowed()
	{
		return Time.realtimeSinceStartup >= analogDisabledUntil && Options.Inst.analogSticksOn;
	}

	private void ReadDigitalSecondaryTouchInput()
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (GameInput.GetKey(KeyCode.LeftArrow) || GameInput.GetKey(KeyCode.RightArrow))
		{
			analogDisabledUntil = realtimeSinceStartup + 2f;
		}
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		bool flag5 = false;
		bool flag6 = CordyInput.Inst != null && CordyInput.Inst.enabled && Time.timeScale != 0f;
		if (realtimeSinceStartup >= analogDisabledUntil && Options.Inst.analogSticksOn)
		{
			float num = ((!flag6) ? 0.2f : 0.1f);
			int touchCountSecondary = AndroidInput.touchCountSecondary;
			for (int i = 0; i < touchCountSecondary; i++)
			{
				Vector2 position = AndroidInput.GetSecondaryTouch(i).position;
				if (position.x < 403.2f)
				{
					if (position.x < 192f - 384f * num)
					{
						flag = true;
					}
					if (position.x > 192f + 384f * num)
					{
						flag2 = true;
					}
					if (position.y < 160f - 360f * num)
					{
						flag3 = true;
					}
					if (position.y > 160f + 360f * num)
					{
						flag4 = true;
					}
				}
				if (position.x < 927.6f && position.x > 620.4f)
				{
					flag5 = true;
				}
			}
		}
		mCustomKeysHeld[0] = flag;
		mCustomKeysHeld[1] = flag2;
		mCustomKeysHeld[2] = flag3;
		mCustomKeysHeld[3] = flag4;
		mCustomKeysHeld[4] = flag5;
	}
}
