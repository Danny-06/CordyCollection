using System;
using System.Collections;
using UnityEngine;

public class DemoRecorder : ReloadableMonoBehaviour
{
	[Serializable]
	public class FrameData
	{
		public bool left;

		public bool right;

		public bool jump;

		public bool action;

		public Vector3 cordyPos;

		public Vector3 cordyVel;

		public float time;
	}

	public bool debugRecordOnStart;

	public bool debugPlayOnStart;

	public bool debugDeleteRestOfLevel;

	public float recordMaxFPS = 30f;

	public float recordTimeScale = 1f;

	public Vector3 recordInitialVelocity = new Vector3(16f, 0f, 0f);

	public bool autoPlayOnStart = true;

	public bool skipIrisIn = true;

	public float playbackTimeScale = 1f;

	public EquippableBot startWithBot;

	public bool hideHUD = true;

	public bool hideControls;

	public bool snapCamera = true;

	public bool shouldActivateScene;

	public float distanceTolerance = 0.05f;

	public float velocityTolerance = 0.2f;

	public FrameData[] frameData;

	private float baseTime;

	private int frameIndex;

	private bool playing;

	private bool left_on;

	private bool right_on;

	private bool jump_on;

	private bool action_on;

	private bool resetPlane;

	public static int playbackOrRecordingActive;

	public bool AtEnd
	{
		get
		{
			return frameIndex >= frameData.Length;
		}
	}

	public bool IsPlaying
	{
		get
		{
			return playing;
		}
	}

	public bool AtOrNearEnd(float timeRange)
	{
		if (frameData.Length == 0)
		{
			return true;
		}
		return Time.time - baseTime >= frameData[frameData.Length - 1].time - timeRange;
	}

	private void Awake()
	{
		if (autoPlayOnStart && skipIrisIn && (bool)MetagameHelper.Inst)
		{
			MetagameHelper.Inst.skipIrisIn = true;
		}
	}

	private void Start()
	{
		if (autoPlayOnStart)
		{
			UpdateMgr.Inst.StartSequence(null, DoStart());
		}
	}

	public void StartPlaying(Dispatcher sender = null)
	{
		if (!base.gameObject.activeInHierarchy)
		{
			autoPlayOnStart = false;
		}
		ActivateRoot();
		frameIndex = 0;
		baseTime = Time.time;
		UpdateMgr.Inst.StartSequence(null, DoStart(true));
	}

	private IEnumerator DoStart(bool alreadyActive = false)
	{
		if (!alreadyActive)
		{
			ActivateRoot();
		}
		baseTime = Time.time;
		frameIndex = 0;
		if (skipIrisIn)
		{
			MetagameHelper.Inst.skipIrisIn = true;
		}
		if (!playing)
		{
			playing = true;
			playbackOrRecordingActive++;
		}
		yield return null;
		Cordy.Inst.DetachRobots(true, true);
		if ((bool)startWithBot)
		{
			startWithBot.forceSkipAttachShow = true;
			startWithBot.AttachToCordy();
		}
		resetPlane = true;
		if (hideHUD && (bool)HUD.Inst)
		{
			HUD.Inst.ImmediateHideHUD();
		}
		if ((bool)ControlUI.Inst)
		{
			if (hideControls)
			{
				ControlUI.Inst.forceHideControlUI = true;
			}
			else
			{
				ControlUI.Inst.semiHideControlUI = true;
			}
		}
		Time.timeScale = playbackTimeScale;
	}

	private void Update()
	{
		if (playing)
		{
			if (!MathUtil.NearEqual(playbackTimeScale, 1f))
			{
				Time.timeScale = playbackTimeScale;
			}
			FrameData currentPlaybackData = GetCurrentPlaybackData();
			if (currentPlaybackData != null)
			{
				ApplyFrame(currentPlaybackData);
			}
		}
	}

	private FrameData GetCurrentPlaybackData()
	{
		if (frameIndex >= this.frameData.Length)
		{
			return null;
		}
		FrameData frameData = this.frameData[frameIndex];
		float num = Time.time - baseTime;
		if (num < frameData.time)
		{
			return frameData;
		}
		while (frameIndex < this.frameData.Length - 1)
		{
			int num2 = frameIndex + 1;
			FrameData frameData2 = this.frameData[num2];
			if (num < frameData2.time)
			{
				float t = MathUtil.InverseLerp(frameData.time, frameData2.time, num);
				FrameData frameData3 = new FrameData();
				frameData3.left = frameData.left;
				frameData3.right = frameData.right;
				frameData3.jump = frameData.jump;
				frameData3.action = frameData.action;
				frameData3.cordyPos = MathUtil.Lerp(frameData.cordyPos, frameData2.cordyPos, t);
				frameData3.cordyVel = MathUtil.Lerp(frameData.cordyVel, frameData2.cordyVel, t);
				frameData3.time = num;
				return frameData3;
			}
			frameIndex++;
			frameData = frameData2;
		}
		StopPlaying();
		return null;
	}

	protected void OnDisable()
	{
		StopPlaying();
	}

	public void StopPlaying(Dispatcher sender = null)
	{
		if (!playing)
		{
			return;
		}
		playing = false;
		playbackOrRecordingActive--;
		frameIndex = frameData.Length;
		if (ButtonMgr.InstExists)
		{
			UnApplyInput();
		}
		if (hideHUD && (bool)HUD.Inst)
		{
			HUD.Inst.Show();
		}
		if ((bool)ControlUI.Inst)
		{
			if (hideControls)
			{
				ControlUI.Inst.forceHideControlUI = false;
			}
			else
			{
				ControlUI.Inst.semiHideControlUI = false;
			}
		}
	}

	private void ApplyFrame(FrameData data)
	{
		Cordy inst = Cordy.Inst;
		bool isKinematic = inst.Body.isKinematic;
		if (!isKinematic || (resetPlane && snapCamera))
		{
			if ((inst.Root.localPosition - data.cordyPos).sqrMagnitude > distanceTolerance * distanceTolerance)
			{
				inst.Root.localPosition = data.cordyPos;
			}
			if (!isKinematic && (inst.Body.velocity - data.cordyVel).sqrMagnitude > velocityTolerance * velocityTolerance)
			{
				inst.Body.velocity = data.cordyVel;
			}
		}
		if (resetPlane)
		{
			inst.ResetPlane();
			if (snapCamera)
			{
				CordyCamera.Inst.ResetEasing();
			}
			resetPlane = false;
		}
		ApplyInput(data);
	}

	private void ApplyInput(FrameData data)
	{
		ApplyButton(ButtonMgr.Inst.leftButton, data.left, ref left_on);
		ApplyButton(ButtonMgr.Inst.rightButton, data.right, ref right_on);
		ApplyButton(ButtonMgr.Inst.jumpButton, data.jump, ref jump_on);
		ApplyButton(ButtonMgr.Inst.actionButton, data.action, ref action_on);
		ButtonMgr.Inst.disableRealInput = true;
	}

	private void UnApplyInput()
	{
		if (left_on)
		{
			ButtonMgr.Inst.leftButton.SimulateRelease();
			left_on = false;
		}
		if (right_on)
		{
			ButtonMgr.Inst.rightButton.SimulateRelease();
			right_on = false;
		}
		if (jump_on)
		{
			ButtonMgr.Inst.jumpButton.SimulateRelease();
			jump_on = false;
		}
		if (action_on)
		{
			ButtonMgr.Inst.actionButton.SimulateRelease();
			action_on = false;
		}
		ButtonMgr.Inst.disableRealInput = false;
	}

	private void ApplyButton(GameButton button, bool on, ref bool wasOn)
	{
		if (on)
		{
			if (!wasOn)
			{
				button.SimulatePress();
				wasOn = true;
			}
		}
		else if (wasOn)
		{
			button.SimulateRelease();
			wasOn = false;
		}
	}

	public void ActivateRoot()
	{
		if (!shouldActivateScene)
		{
			return;
		}
		UnityEngine.Object[] array = UnityEngine.Object.FindObjectsOfType(typeof(DemoRecorder));
		for (int i = 0; i < array.Length; i++)
		{
			DemoRecorder demoRecorder = (DemoRecorder)array[i];
			if (demoRecorder != this)
			{
				ActivateRootInternal(demoRecorder.transform, false);
			}
		}
		ActivateRootInternal(base.transform, true);
		UnityEngine.Object[] array2 = UnityEngine.Object.FindObjectsOfType(typeof(DemoRecorder));
		for (int j = 0; j < array2.Length; j++)
		{
			DemoRecorder demoRecorder2 = (DemoRecorder)array2[j];
			if (demoRecorder2 != this)
			{
				demoRecorder2.gameObject.SetActive(false);
			}
		}
	}

	private void ActivateRootInternal(Transform t, bool active)
	{
		Transform parent = t.parent;
		while (true)
		{
			Transform parent2 = t.parent;
			if (parent2 == null)
			{
				break;
			}
			bool flag = false;
			DemoRecorder[] componentsInChildren = parent2.GetComponentsInChildren<DemoRecorder>(true);
			foreach (DemoRecorder demoRecorder in componentsInChildren)
			{
				if (demoRecorder.transform.parent != parent)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				break;
			}
			t = parent2;
		}
		SceneHelper.ActivateScene(t, active);
	}
}
