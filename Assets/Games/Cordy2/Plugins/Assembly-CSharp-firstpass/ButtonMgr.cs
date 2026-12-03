using System;
using UnityEngine;

public class ButtonMgr : ReloadableMonoBehaviour
{
	[NonSerialized]
	public GameButton leftButton = new GameButton(new KeyCode[2]
	{
		KeyCode.LeftArrow,
		KeyCode.A
	}, new CustomKeyCode[1]);

	[NonSerialized]
	public GameButton rightButton = new GameButton(new KeyCode[2]
	{
		KeyCode.RightArrow,
		KeyCode.D
	}, new CustomKeyCode[1] { CustomKeyCode.LeftStickRight });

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
	public GameButton jumpButton = new GameButton(new KeyCode[11]
	{
		KeyCode.LeftControl,
		KeyCode.RightControl,
		KeyCode.Space,
		KeyCode.JoystickButton0,
		KeyCode.JoystickButton14,
		KeyCode.JoystickButton3,
		KeyCode.JoystickButton13,
		KeyCode.Alpha1,
		KeyCode.Alpha4,
		KeyCode.Alpha6,
		KeyCode.Alpha8
	}, new CustomKeyCode[1] { CustomKeyCode.RightStickAnywhere });

	[NonSerialized]
	public GameButton actionButton = new GameButton(new KeyCode[12]
	{
		KeyCode.LeftShift,
		KeyCode.RightShift,
		KeyCode.JoystickButton15,
		KeyCode.JoystickButton12,
		KeyCode.JoystickButton1,
		KeyCode.JoystickButton2,
		KeyCode.JoystickButton4,
		KeyCode.JoystickButton5,
		KeyCode.Alpha2,
		KeyCode.Alpha3,
		KeyCode.Alpha5,
		KeyCode.Alpha7
	});

	[NonSerialized]
	public GameButton screenButton = new GameButton(new KeyCode[0], new CustomKeyCode[0]);

	[NonSerialized]
	public GameButton menuButton = new GameButton(new KeyCode[1] { KeyCode.Menu });

	[NonSerialized]
	public GameButton pauseButton = new GameButton(new KeyCode[6]
	{
		KeyCode.Pause,
		KeyCode.Return,
		(KeyCode)10,
		GameScope.BackKey,
		KeyCode.JoystickButton6,
		KeyCode.JoystickButton7
	});

	[NonSerialized]
	public GameButton confirmButton = new GameButton(new KeyCode[10]
	{
		KeyCode.Return,
		(KeyCode)10,
		KeyCode.Space,
		KeyCode.LeftControl,
		KeyCode.RightControl,
		KeyCode.JoystickButton14,
		KeyCode.JoystickButton13,
		KeyCode.JoystickButton0,
		KeyCode.JoystickButton7,
		KeyCode.Alpha1
	});

	[NonSerialized]
	public GameButton cancelButton = new GameButton(new KeyCode[8]
	{
		KeyCode.Pause,
		GameScope.BackKey,
		KeyCode.JoystickButton15,
		KeyCode.JoystickButton12,
		KeyCode.JoystickButton3,
		KeyCode.JoystickButton1,
		KeyCode.JoystickButton6,
		KeyCode.Alpha2
	});

	[NonSerialized]
	public GameButton skipButton = new GameButton(new KeyCode[3]
	{
		KeyCode.Return,
		(KeyCode)10,
		GameScope.BackKey
	});

	[NonSerialized]
	public bool disableRealInput;

	private static ButtonMgr sInst;

	internal GameButton[] buttonsArray;

	private bool mUseCustomXAxisThisFrame;

	private bool mUseCustomYAxisThisFrame;

	private float mXAxis;

	private float mYAxis;

	[NonSerialized]
	public bool[] mCustomKeysHeld;

	private bool mIsDummy;

	private static bool mConfirmedHasNavigationKeyboard;

	private static bool mIsUnbuggedXperia;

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
				new GameObject("ButtonMgr(Clone)").AddComponent<ButtonMgr>().Dummy();
			}
			return sInst;
		}
	}

	public static bool InstExists
	{
		get
		{
			return sInst != null;
		}
	}

	public bool ConfirmedHasNavigationKeyboard
	{
		get
		{
			return (!mIsUnbuggedXperia) ? mConfirmedHasNavigationKeyboard : DeviceInfo.IsSlideOpen;
		}
	}

	public float xAxisRaw
	{
		get
		{
			if (rightButton.IsPressedRaw)
			{
				return (!leftButton.IsPressedRaw) ? 1f : 0f;
			}
			if (leftButton.IsPressedRaw)
			{
				return -1f;
			}
			float num = GameInput.GetAxisRaw("HorizontalAnalog");
			if (MathUtil.NearZero(num, 0.16f))
			{
				num = 0f;
			}
			return num;
		}
	}

	public float yAxisRaw
	{
		get
		{
			if (upButton.IsPressedRaw)
			{
				return (!downButton.IsPressedRaw) ? 1f : 0f;
			}
			if (downButton.IsPressedRaw)
			{
				return -1f;
			}
			float num = GameInput.GetAxisRaw("VerticalAnalog");
			if (MathUtil.NearZero(num, 0.16f))
			{
				num = 0f;
			}
			return num;
		}
	}

	public void Dummy()
	{
		mIsDummy = true;
	}

	private void Awake()
	{
		if (sInst != null)
		{
			if (!sInst.mIsDummy)
			{
				UnityEngine.Object.Destroy(base.gameObject);
				return;
			}
			UnityEngine.Object.Destroy(sInst.gameObject);
		}
		sInst = this;
		if (DeviceInfo.PhoneModel.ToLower().Contains("r800") || DeviceInfo.PhoneModel.ToLower().Contains("z1i"))
		{
			mIsUnbuggedXperia = true;
		}
		buttonsArray = new GameButton[12]
		{
			leftButton, rightButton, upButton, downButton, jumpButton, actionButton, screenButton, pauseButton, confirmButton, cancelButton,
			menuButton, skipButton
		};
		mCustomKeysHeld = new bool[5];
	}

	private void OnDestroy()
	{
		if (sInst == this)
		{
			sInst = null;
		}
	}

	private void Update()
	{
		GameButton[] array = buttonsArray;
		foreach (GameButton gameButton in array)
		{
			gameButton.prevHeldCount = gameButton.heldCount + gameButton.queuedPrevHeldCount;
			gameButton.heldCount += gameButton.queuedHeldCount + gameButton.unheldKeyCount - (gameButton.keyCodes.Length + gameButton.customKeyCodes.Length);
			gameButton.queuedHeldCount = 0;
			gameButton.unheldKeyCount = 0;
			gameButton.queuedPrevHeldCount = 0;
			KeyCode[] keyCodes = gameButton.keyCodes;
			foreach (KeyCode key in keyCodes)
			{
				if (GameInput.GetKey(key) && !disableRealInput)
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
				if (mCustomKeysHeld[(int)customKeyCode] && !disableRealInput)
				{
					gameButton.heldCount++;
				}
				else
				{
					gameButton.unheldKeyCount++;
				}
			}
		}
		if (mUseCustomXAxisThisFrame && !disableRealInput)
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
			mXAxis = (disableRealInput ? 0f : GameInput.GetAxisRaw("HorizontalAnalog"));
			if (MathUtil.NearZero(mXAxis, 0.16f))
			{
				mXAxis = 0f;
			}
		}
		if (mUseCustomYAxisThisFrame && !disableRealInput)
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
			mYAxis = (disableRealInput ? 0f : GameInput.GetAxisRaw("VerticalAnalog"));
			if (MathUtil.NearZero(mYAxis, 0.16f))
			{
				mYAxis = 0f;
			}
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
}
