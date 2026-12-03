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

	public static UpdateMgr Inst;

	private Dictionary<string, StaggeredUpdater> mStaggeredUpdaterMap = new Dictionary<string, StaggeredUpdater>();

	private StaggeredUpdater[] mGameTimeStaggeredUpdaters = new StaggeredUpdater[0];

	private StaggeredUpdater[] mRealTimeStaggeredUpdaters = new StaggeredUpdater[0];

	public static bool isQuitting;

	public static bool isQuittingOrExitingLevel;

	private Sequence[] mSequences = new Sequence[2];

	private float pausedTime;

	private int mScreenWidth;

	private int mScreenHeight;

	private float mNearClip;

	private float mFarClip;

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
		if (handle != null && handle.mZombie && !handle.mFinished)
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
		isQuittingOrExitingLevel = false;
		if (Inst == null)
		{
			Inst = this;
			for (int i = 0; i < 2; i++)
			{
				mSequences[i].Initialize();
			}
			if (QualitySettings.antiAliasing != 0)
			{
				QualitySettings.antiAliasing = 0;
			}
			Options.StaticInitialize();
			GameStatusData.StaticInitialize();
			SharedSoundFX.StaticInitialize();
			SharedParticleFX.StaticInitialize();
		}
		else
		{
			Debug.LogError("There are multiple UpdateMgr");
		}
	}

	private void OnDestroy()
	{
		if (Inst == this)
		{
			Inst = null;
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
		if (GlobalEmitters.Inst != null)
		{
			GlobalEmitters.Inst.Initialize();
		}
		if (MetagameHelper.Inst != null)
		{
			MetagameHelper.Inst.onExitLevel += (Dispatcher sender) =>
			{
				isQuittingOrExitingLevel = true;
			};
		}
	}

	private void Update()
	{
		CheckScreenSizeHack();
		mSequences[1].Update(RealTime.DeltaTime);
		if (!PauseManager.Inst.IsPaused())
		{
			mSequences[0].Update(Time.deltaTime);
		}
	}

	private void CheckScreenSizeHack()
	{
		float num = 0.001f;
		float num2 = 9999f;
		Camera main = Camera.main;
		if ((bool)main)
		{
			num = main.nearClipPlane;
			num2 = main.farClipPlane;
		}
		int width = PortScreen.width;
		int height = PortScreen.height;
		if (mScreenWidth != width || mScreenHeight != height || num != mNearClip || num2 != mFarClip)
		{
			mScreenWidth = width;
			mScreenHeight = height;
			mNearClip = num;
			mFarClip = num2;
			float num3 = 192f / DeviceInfo.DPI;
			float num4 = (float)width * num3;
			float num5 = (float)height * num3;
			float num6 = 2f * num2 / (1f + num2 / num);
			num6 *= 4f;
			Shader.SetGlobalVector("_CustomScreenParams", new Vector4(1f / num4, 1f / num5, num4 / num5, num6));
		}
	}

	public void RegisterStaggeredUpdater(StaggeredUpdater su)
	{
		if (su != null)
		{
			if (su.updaterName != null && su.updaterName.Length != 0)
			{
				mStaggeredUpdaterMap[su.updaterName] = su;
			}
			if (su.updateWhilePaused)
			{
				ArrayHelper.Add(ref mRealTimeStaggeredUpdaters, su);
			}
			else
			{
				ArrayHelper.Add(ref mGameTimeStaggeredUpdaters, su);
			}
		}
	}

	public StaggeredUpdater GetStaggeredUpdater(string updaterName)
	{
		StaggeredUpdater value;
		mStaggeredUpdaterMap.TryGetValue(updaterName, out value);
		return value;
	}

	private void OnApplicationQuit()
	{
		isQuitting = true;
		isQuittingOrExitingLevel = true;
		QuitGame.Quit().MoveNext();
	}
}
