using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HUD : Dispatcher
{
	private const int MAX_CHARGE = 6;

	public Anim hudPrefab;

	public AudioSource transitionIn;

	public AudioSource transitionOut;

	public bool showGear;

	public bool showBattery;

	public bool showTime;

	public bool showMapButton;

	private static HUD mInst;

	private Anim mHUD;

	private CordyStatus mStatus;

	private bool mVisible;

	private Dictionary<string, TextField> mTexts = new Dictionary<string, TextField>();

	private Dictionary<string, AnimLayer> mLayers = new Dictionary<string, AnimLayer>();

	private Dictionary<string, Sprite> mSprites = new Dictionary<string, Sprite>();

	private IEnumerator mGearAnim;

	private IEnumerator mChargeAnim;

	private Sprite[] mCharges = new Sprite[6];

	private Sprite[] mEmpties = new Sprite[6];

	private Sprite mChargeBackground;

	private int mCurrentTime;

	private bool fullyCharged;

	public static HUD Inst
	{
		get
		{
			return mInst;
		}
	}

	private bool OnTouchBegin(TouchRef touch)
	{
		Vector2 normalizedPosition = touch.NormalizedPosition;
		if (mSprites["btn_pause"].Clicked(normalizedPosition))
		{
			DoPause();
			return false;
		}
		if (mSprites["btn_customizer"].Clicked(normalizedPosition))
		{
			DoDressUp();
			return false;
		}
		if (mSprites["btn_pause"].Clicked(normalizedPosition, 0.75f, 0.2f))
		{
			DoPause();
			return false;
		}
		if (mSprites["btn_customizer"].Clicked(normalizedPosition, 0.75f, 0.2f))
		{
			DoDressUp();
			return false;
		}
		return true;
	}

	private void DoPause()
	{
		PauseUI pauseUI = SceneHelper.Find<PauseUI>();
		if ((bool)pauseUI && !pauseUI.IsActive)
		{
			pauseUI.OnBackButton();
		}
	}

	private void DoDressUp()
	{
		CordyEquip cordyEquip = SceneHelper.Find<CordyEquip>();
		if ((bool)cordyEquip)
		{
			cordyEquip.EnterInventoryUI();
		}
	}

	public IEnumerator ShowHUD()
	{
		if (!mVisible)
		{
			mVisible = true;
			mHUD.PlayTrack(0, 1f, LoopType.Clamp);
			yield return null;
			mHUD.EnableRendering(true);
			_ShowGear(showGear);
			_ShowBattery(showBattery);
			_ShowTime(showTime);
			_ShowMap(showMapButton);
			if (showGear)
			{
				SetGearText(0);
			}
			while (!mHUD.AtEnd)
			{
				yield return null;
			}
			InputMgr.Inst.onTouchBegin.Subscribe(OnTouchBegin);
			mHUD.speed = 0f;
		}
	}

	public void ImmediateHideHUD()
	{
		mVisible = false;
		mHUD.PlayTrack(0, -1f, LoopType.Clamp);
		mHUD.EnableRendering(false);
	}

	public IEnumerator HideHUD()
	{
		if (mVisible)
		{
			while (mGearAnim != null)
			{
				yield return null;
			}
			while (mChargeAnim != null)
			{
				yield return null;
			}
			mVisible = false;
			mHUD.PlayTrack(0, -1f, LoopType.Clamp);
			yield return null;
			while (!mHUD.AtStart)
			{
				yield return null;
			}
			mHUD.EnableRendering(false);
		}
	}

	private void Update()
	{
		if (!mVisible)
		{
			return;
		}
		if (mCurrentTime != (int)mStatus.playSeconds)
		{
			mCurrentTime = (int)mStatus.playSeconds;
			int num = mCurrentTime / 60;
			int num2 = mCurrentTime % 60;
			int num3 = num / 10;
			int num4 = num % 10;
			int num5 = num2 / 10;
			int num6 = num2 % 10;
			mTexts["txt_timeNum1"].DrawText(num3.ToString());
			mTexts["txt_timeNum2"].DrawText(num4.ToString());
			mTexts["txt_timeNum4"].DrawText(num5.ToString());
			mTexts["txt_timeNum5"].DrawText(num6.ToString());
		}
		if (mGearAnim != null && !mGearAnim.MoveNext())
		{
			mGearAnim = null;
		}
		if (mChargeAnim != null && !mChargeAnim.MoveNext())
		{
			if (fullyCharged)
			{
				mChargeAnim = PlayLayerOnce(mLayers["icon_charges"], 3, true);
			}
			else
			{
				mChargeAnim = null;
			}
		}
	}

	private static bool PlayLayer(AnimLayer layer, int track, bool forward)
	{
		if (forward)
		{
			float num = layer.timeOverride.Value + RealTime.DeltaTime;
			layer.timeOverride = num;
			if (num >= layer.tracks[track].length)
			{
				layer.timeOverride = layer.tracks[track].length;
				return false;
			}
		}
		else
		{
			float num2 = layer.timeOverride.Value - RealTime.DeltaTime;
			layer.timeOverride = num2;
			if (num2 <= 0f)
			{
				layer.timeOverride = 0f;
				return false;
			}
		}
		return true;
	}

	private static IEnumerator PlayLayerOnce(AnimLayer layer, int track, bool forward)
	{
		if (forward)
		{
			layer.timeOverride = 0f;
		}
		else
		{
			layer.timeOverride = layer.tracks[track].length;
		}
		layer.trackOverride = track;
		yield return null;
		while (PlayLayer(layer, track, true))
		{
			yield return null;
		}
		layer.timeOverride.HasValue = false;
		layer.trackOverride.HasValue = false;
	}

	private void ShowCharge(int count)
	{
		for (int i = 0; i < 6; i++)
		{
			mCharges[i].visible = i < count;
			mEmpties[i].visible = i >= count;
		}
	}

	private void OnCharge(int count)
	{
		ShowCharge(count);
		if (mVisible)
		{
			if (count < 6)
			{
				mChargeAnim = PlayLayerOnce(mLayers["icon_charges"], 2, true);
				return;
			}
			mChargeAnim = PlayLayerOnce(mLayers["icon_charges"], 3, true);
			fullyCharged = true;
		}
	}

	private void OnDischarge(int count)
	{
		ShowCharge(count);
		fullyCharged = false;
	}

	private void SetGearText(int count)
	{
		LevelData currentLevelData = MetagameHelper.Inst.GetCurrentLevelData();
		if (currentLevelData != null)
		{
			mTexts["txt_gearNum"].DrawText(count.ToString() + "/" + currentLevelData.goalCollection);
		}
		else
		{
			mTexts["txt_gearNum"].DrawText(count.ToString());
		}
	}

	private void OnEarnedGears(int count)
	{
		SetGearText(count);
		if (mVisible)
		{
			mGearAnim = PlayLayerOnce(mLayers["icon_gears"], 1, true);
		}
	}

	private void OnChargeBlocked()
	{
		if (mVisible)
		{
			mChargeAnim = PlayLayerOnce(mLayers["icon_charges"], 5, true);
		}
	}

	private void _ShowGear(bool show)
	{
		mSprites["icon_gears"].visible = show;
		mSprites["panel_backgroundGears"].visible = show;
		mTexts["txt_gearNum"].EnableRendering(show);
	}

	private void _ShowBattery(bool show)
	{
		mSprites["panel_backgroundCharge"].visible = show;
		mChargeBackground.visible = show;
		for (int i = 0; i < 6; i++)
		{
			mCharges[i].visible = show;
			mEmpties[i].visible = show;
		}
	}

	private void _ShowTime(bool show)
	{
		mSprites["icon_time"].visible = show;
		mSprites["panel_backgroundTime"].visible = show;
		mTexts["txt_timeNum1"].EnableRendering(show);
		mTexts["txt_timeNum2"].EnableRendering(show);
		mTexts["txt_timeNum3"].EnableRendering(show);
		mTexts["txt_timeNum4"].EnableRendering(show);
		mTexts["txt_timeNum5"].EnableRendering(show);
	}

	private void _ShowMap(bool show)
	{
		mSprites["btn_pause"].visible = show;
		mSprites["btn_customizer"].visible = show;
	}

	private IEnumerator Start()
	{
		mHUD = Object.Instantiate(hudPrefab) as Anim;
		mHUD.speed = 0f;
		mHUD.EnableRendering(false);
		mHUD.gameObject.layer = 14;
		TextField[] fields = mHUD.GetComponentsInChildren<TextField>();
		for (int i = 0; i < fields.Length; i++)
		{
			fields[i].gameObject.layer = 14;
		}
		Sprite[] sprites = mHUD.GetComponentsInChildren<Sprite>();
		foreach (Sprite next in sprites)
		{
			if (next.transform.parent.gameObject.name != "icon_charges")
			{
				mSprites.Add(next.transform.parent.gameObject.name, next);
			}
		}
		TextField[] texts = mHUD.GetComponentsInChildren<TextField>();
		TextField[] array = texts;
		foreach (TextField next2 in array)
		{
			mTexts.Add(next2.transform.parent.gameObject.name, next2);
		}
		AnimLayer[] layers = mHUD.GetComponentsInChildren<AnimLayer>();
		AnimLayer[] array2 = layers;
		foreach (AnimLayer next3 in array2)
		{
			mLayers.Add(next3.gameObject.name, next3);
		}
		Cordy cordy = Cordy.Inst;
		while (!cordy)
		{
			yield return null;
			cordy = Cordy.Inst;
		}
		mStatus = cordy.GetComponent<CordyStatus>();
		while (!mStatus)
		{
			yield return null;
			mStatus = cordy.GetComponent<CordyStatus>();
		}
		mStatus.onCharge += OnCharge;
		mStatus.onDischarge += OnDischarge;
		mStatus.onEarnedGears += OnEarnedGears;
		CordyThrow cordyThrow = cordy.GetComponent<CordyThrow>();
		cordyThrow.onChargeBlocked += OnChargeBlocked;
		Sprite[] charges = mLayers["icon_charges"].transform.GetComponentsInChildren<Sprite>();
		for (int m = 0; m < 6; m++)
		{
			mEmpties[m] = charges[charges.Length - 2 - m - 6];
			mCharges[m] = charges[charges.Length - 2 - m];
		}
		mChargeBackground = charges[charges.Length - 1];
		ShowCharge(mStatus.chargeCount);
		SetGearText(mStatus.gearCount);
		mCurrentTime = -1;
		mInst = this;
	}
}
