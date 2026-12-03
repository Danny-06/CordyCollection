using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpdateMgr : MonoBehaviour
{
	private struct Sequence
	{
		public List<CoroutineHandle> mFunctions;

		public bool mCleanUpZombies;

		public void Initialize()
		{
			mFunctions = new List<CoroutineHandle>();
			mCleanUpZombies = false;
		}

		private static bool IsZombie(CoroutineHandle target)
		{
			return target.mZombie;
		}

		public void Update(float delta)
		{
			if (mCleanUpZombies)
			{
				mFunctions.RemoveAll(IsZombie);
				mCleanUpZombies = false;
			}
			int count = mFunctions.Count;
			for (int i = 0; i < count; i++)
			{
				CoroutineHandle coroutineHandle = mFunctions[i];
				if (coroutineHandle.Update(delta))
				{
					mCleanUpZombies = true;
				}
			}
		}
	}

	private static UpdateMgr sInst;

	private Sequence[] mSequences = new Sequence[2];

	private static bool mConfirmedHasNavigationKeyboard;

	private static bool mIsUnbuggedXperia;

	private int mScreenWidth;

	private int mScreenHeight;

	public static UpdateMgr Inst
	{
		get
		{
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

	public CoroutineHandle StartSequence(GameObject target, IEnumerator function, SequenceType type = SequenceType.Normal, bool syncStart = false)
	{
		if (!syncStart || function.MoveNext())
		{
			CoroutineHandle coroutineHandle = new CoroutineHandle(target, function, type);
			mSequences[(int)type].mFunctions.Add(coroutineHandle);
			if (syncStart)
			{
				coroutineHandle.ProcessMoveResult();
			}
			return coroutineHandle;
		}
		return null;
	}

	public void StartSequence(ref CoroutineHandle coroutineHandle, GameObject target, IEnumerator function, SequenceType type = SequenceType.Normal, bool syncStart = false)
	{
		if (coroutineHandle != null)
		{
			StopSequence(coroutineHandle);
		}
		coroutineHandle = StartSequence(target, function, type, syncStart);
	}

	public void StopSequence(CoroutineHandle handle)
	{
		if (handle != null && !handle.mZombie)
		{
			handle.mZombie = true;
			mSequences[(int)handle.mType].mCleanUpZombies = true;
			if (handle.mWaitSequence != null)
			{
				StopSequence(handle.mWaitSequence);
			}
		}
	}

	public CoroutineHandle ResumeSequence(CoroutineHandle handle, SequenceType type = SequenceType.Normal)
	{
		if (handle != null && handle.mZombie)
		{
			handle.mZombie = false;
			mSequences[(int)type].mFunctions.Add(handle);
			if (handle.mWaitSequence != null)
			{
				ResumeSequence(handle.mWaitSequence);
			}
			return handle;
		}
		return null;
	}

	private void Awake()
	{
		if (sInst == null)
		{
			sInst = this;
			for (int i = 0; i < 2; i++)
			{
				mSequences[i].Initialize();
			}
			if (DeviceInfo.PhoneModel.ToLower().Contains("r800") || DeviceInfo.PhoneModel.ToLower().Contains("z1i"))
			{
				mIsUnbuggedXperia = true;
			}
			if (QualitySettings.antiAliasing != 0)
			{
				QualitySettings.antiAliasing = 0;
			}
			Options.StaticInitialize();
			ResumeData.StaticInitialize();
			SharedSoundFX.StaticInitialize();
			SharedParticleFX.StaticInitialize();
		}
		else
		{
			Debug.LogError("There are multiple UpdateMgr");
		}
	}

	private void Start()
	{
		if (LevelSettings.Inst != null)
		{
			LevelSettings.Inst.Initialize();
		}
		if (Jukebox.Inst != null)
		{
			Jukebox.Inst.Initialize();
		}
		if (SpawnMgr.Inst != null)
		{
			SpawnMgr.Inst.Initialize();
		}
		if (SceneMgr.Inst != null)
		{
			SceneMgr.Inst.Initialize();
		}
		if (SceneMgr.Inst != null)
		{
			SceneMgr.Inst.PreAllocate();
		}
	}

	private void Update()
	{
		CheckInputHack();
		CheckScreenSizeHack();
		mSequences[1].Update(RealTime.DeltaTime);
		if (!PauseManager.Inst.IsPaused())
		{
			mSequences[0].Update(Time.deltaTime);
			if ((bool)SceneMgr.Inst)
			{
				SceneMgr.Inst.UpdateStreams();
			}
		}
	}

	private void CheckInputHack()
	{
		bool flag = mIsUnbuggedXperia && !DeviceInfo.IsSlideOpen;
		if ((!mConfirmedHasNavigationKeyboard || flag) && (GameInput.GetKeyDown(KeyCode.Return) || GameInput.GetKeyDown(KeyCode.JoystickButton0) || GameInput.GetKeyDown(KeyCode.Alpha1) || GameInput.GetKeyDown(KeyCode.UpArrow) || GameInput.GetKeyDown(KeyCode.W) || GameInput.GetKeyDown(KeyCode.LeftArrow) || GameInput.GetKeyDown(KeyCode.A) || GameInput.GetKeyDown(KeyCode.DownArrow) || GameInput.GetKeyDown(KeyCode.S) || GameInput.GetKeyDown(KeyCode.RightArrow) || GameInput.GetKeyDown(KeyCode.D)))
		{
			mConfirmedHasNavigationKeyboard = true;
			if (flag)
			{
				mIsUnbuggedXperia = false;
			}
		}
	}

	private void CheckScreenSizeHack()
	{
		int width = PortScreen.width;
		int height = PortScreen.height;
		if (mScreenWidth != width || mScreenHeight != height)
		{
			mScreenWidth = width;
			mScreenHeight = height;
			float num = 192f / DeviceInfo.DPI;
			float num2 = (float)width * num;
			float num3 = (float)height * num;
			Shader.SetGlobalVector("_CustomScreenParams", new Vector4(1f / num2, 1f / num3, num2 / num3, num3 / num2));
		}
	}
}
