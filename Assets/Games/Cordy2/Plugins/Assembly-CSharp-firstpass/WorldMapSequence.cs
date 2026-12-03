using System;
using System.Collections;
using UnityEngine;

public class WorldMapSequence : Dispatcher
{
	[Serializable]
	public class SubRotor
	{
		public Transform rotor;

		public Vector3 axis = Vector3.up;

		public float rotationFactor;
	}

	public static WorldMapSequence Inst;

	public bool autoTrigger = true;

	public float autoTriggerDelay;

	public Transform planetRotor;

	public Transform cameraRotor;

	private Camera skyboxCamera;

	private Camera mainCamera;

	public Camera zoomedCameraDisabled;

	public Camera levelCamera;

	public Anim levelSelectFlashPrefab;

	public float yRotationFactor = 1f;

	public float skyboxRotationFactor = 0.25f;

	public WorldMapWorld[] worlds;

	private float[] lockAngles;

	public float angle;

	private int touchDownCount;

	private float dragFactor = 0.9f;

	[NonSerialized]
	public bool stop;

	public SubRotor[] subRotors;

	public ParticleEmitter[] starEmitters;

	private ParticleEmitter[] allEmitters;

	public CordyRig worldMapCordyPrefab;

	[NonSerialized]
	public CordyRig worldMapCordy;

	public Transform bullyIconPrefab;

	public Transform bridge1a;

	public Transform bridge1b;

	public Transform bridge2a;

	public Transform bridge2b;

	public Transform bridge3a;

	public Transform bridge3b;

	public Interpolator zoomInterpolator = new Interpolator(1f, Interpolator.SlopeType.Linear, Interpolator.SlopeType.Slow, 1f, Interpolator.SlopeType.Slow, Interpolator.SlopeType.Slow);

	public Interpolator fovZoomInterpolator = new Interpolator(1f, Interpolator.SlopeType.Slow, Interpolator.SlopeType.Slow, 1f, Interpolator.SlopeType.Linear, Interpolator.SlopeType.Slow);

	[NonSerialized]
	public string musicBefore;

	private float yRotationSpeed;

	private bool hasTargetAngle;

	private float targetAngle;

	private Transform mainCamTransform;

	private Transform zoomedCamTransform;

	private Vector3 unzoomedCamLocalPosition;

	private Vector3 zoomedCamLocalPosition;

	private Quaternion unzoomedCamLocalRotation;

	private Quaternion zoomedCamLocalRotation;

	private float unzoomedCamFOV;

	private float zoomedCamFOV;

	private bool levelSelectActive;

	private float lastLevelSelectActiveChangeTime;

	private float[] recentTouchDeltas = new float[8];

	public static int forceAutoRotateQueuedIndex;

	private float hPrev;

	private bool onBackoutActive;

	private bool backToTitleScreen;

	private bool bridgeCutsceneActive;

	private bool bridgeCutsceneStarted;

	private bool bridgeCutsceneSemiDone;

	private TextureUnloader textureUnloader = new TextureUnloader();

	public void Trigger(Dispatcher sender)
	{
		if ((bool)Jukebox.Inst)
		{
			musicBefore = Jukebox.Inst.LastPlayedMusic;
			Jukebox.Inst.PlayMusic("Music_Intermission");
		}
		if (!base.gameObject.activeInHierarchy)
		{
			if (!levelCamera)
			{
				levelCamera = Camera.main;
			}
			if ((bool)levelCamera)
			{
				levelCamera.gameObject.SetActive(false);
			}
			base.transform.root.gameObject.SetActive(true);
			WorldMapWorld[] array = worlds;
			foreach (WorldMapWorld worldMapWorld in array)
			{
				if ((bool)worldMapWorld)
				{
					worldMapWorld.CalculateGrayed();
					worldMapWorld.SetVisibleState();
				}
			}
			zoomedCameraDisabled.gameObject.SetActive(false);
		}
		UpdateMgr.Inst.StartSequence(base.gameObject, DoShowWorldMap(), SequenceType.RealTime);
		SnapUpdateBridges();
	}

	public void Stop(Dispatcher sender)
	{
		stop = true;
	}

	private void Update()
	{
		if (!PauseManager.Inst.IsPaused())
		{
			return;
		}
		ParticleEmitter[] array = allEmitters;
		foreach (ParticleEmitter particleEmitter in array)
		{
			if ((bool)particleEmitter && particleEmitter.gameObject.activeInHierarchy)
			{
				particleEmitter.Simulate(RealTime.DeltaTime);
			}
		}
	}

	private void Start()
	{
		UpdateMgr.Inst.StartSequence(null, DoStart(), SequenceType.RealTime, true);
	}

	private IEnumerator DoStart()
	{
		if (FlurryHelper.Inst.drivenFrom == "Title")
		{
			FlurryHelper.Inst.flurryLogEvent("Funnel_WorldMap", FlurryHelper.Inst.FirstTime(), FlurryHelper.Inst.Paid());
		}
		lockAngles = new float[worlds.Length];
		for (int i = 0; i < worlds.Length; i++)
		{
			Vector3 diff = planetRotor.position - worlds[i].root.position;
			float ang = Mathf.Atan2(diff.z, diff.x) * 57.29578f;
			lockAngles[i] = (ang + 270f) % 360f;
		}
		mainCamera = Camera.main;
		Skybox skybox = UnityEngine.Object.FindObjectOfType(typeof(Skybox)) as Skybox;
		if (skybox != null)
		{
			skyboxCamera = skybox.GetComponent<Camera>();
		}
		if (skyboxCamera == null)
		{
			skyboxCamera = mainCamera;
		}
		if (zoomedCameraDisabled == null)
		{
			zoomedCameraDisabled = mainCamera;
		}
		mainCamTransform = mainCamera.transform;
		zoomedCamTransform = zoomedCameraDisabled.transform;
		unzoomedCamLocalPosition = mainCamTransform.localPosition;
		zoomedCamLocalPosition = zoomedCamTransform.localPosition;
		unzoomedCamLocalRotation = mainCamTransform.localRotation;
		zoomedCamLocalRotation = zoomedCamTransform.localRotation;
		unzoomedCamFOV = mainCamera.fieldOfView;
		zoomedCamFOV = zoomedCameraDisabled.fieldOfView;
		zoomInterpolator.Init();
		fovZoomInterpolator.Init();
		SpinFX[] componentsInChildren = base.transform.parent.GetComponentsInChildren<SpinFX>(true);
		foreach (SpinFX spinFX in componentsInChildren)
		{
			spinFX.timeType = TimeCategory.Real;
		}
		SimpleFloatFX[] componentsInChildren2 = base.transform.parent.GetComponentsInChildren<SimpleFloatFX>(true);
		foreach (SimpleFloatFX simpleFloatFX in componentsInChildren2)
		{
			simpleFloatFX.timeType = TimeCategory.Real;
		}
		allEmitters = base.transform.parent.GetComponentsInChildren<ParticleEmitter>(true);
		WorldMapWorld[] array = worlds;
		foreach (WorldMapWorld world in array)
		{
			if ((bool)world)
			{
				world.worldMapSequence = this;
				if (!world.levelSelectFlashPrefab)
				{
					world.levelSelectFlashPrefab = levelSelectFlashPrefab;
				}
				world.onLevelSelectShow += OnLevelSelectShow;
				world.onActiveChanged += OnLevelSelectActiveChanged;
				world.ActivateLevelSelect(false);
			}
		}
		if (autoTrigger)
		{
			yield return new WaitForSeconds(autoTriggerDelay);
			Trigger(this);
		}
	}

	private new void Awake()
	{
		base.Awake();
		if (Inst == null)
		{
			Inst = this;
		}
		GameObject gameObject = new GameObject("worldmap_OnLevelWasLoadedHelper");
		OnLevelWasLoadedHelper onLevelWasLoadedHelper = gameObject.AddComponent<OnLevelWasLoadedHelper>();
		onLevelWasLoadedHelper.onLevelWasLoaded += OnLevelWasLoadedEvenIfIAmDisabled;
		OnLevelWasLoadedEvenIfIAmDisabled();
		SceneHelper.Immortalize(gameObject);
	}

	private void OnDestroy()
	{
		WorldMapWorld[] array = worlds;
		foreach (WorldMapWorld worldMapWorld in array)
		{
			if ((bool)worldMapWorld)
			{
				worldMapWorld.onActiveChanged -= OnLevelSelectActiveChanged;
			}
		}
		if (Inst == this)
		{
			Inst = null;
		}
	}

	private void OnLevelSelectActiveChanged(bool active)
	{
		bool flag = levelSelectActive;
		if (onBackoutActive)
		{
			flag = false;
		}
		if (flag == active)
		{
			return;
		}
		levelSelectActive = active;
		lastLevelSelectActiveChangeTime = GetTime();
		if (!active)
		{
			skyboxCamera.enabled = true;
		}
		ParticleEmitter[] array = starEmitters;
		foreach (ParticleEmitter particleEmitter in array)
		{
			if ((bool)particleEmitter)
			{
				particleEmitter.emit = !active;
			}
		}
	}

	private void OnLevelSelectShow()
	{
		skyboxCamera.enabled = false;
	}

	private float GetTime()
	{
		return Time.realtimeSinceStartup;
	}

	private float GetDeltaTime()
	{
		return RealTime.DeltaTime;
	}

	private IEnumerator DoShowWorldMap()
	{
		PauseManager.Inst.Pause();
		stop = false;
		backToTitleScreen = false;
		yield return null;
		bool fogWasOn = RenderSettings.fog;
		RenderSettings.fog = false;
		int prevTargetIndex = -1;
		Anim prevTitleCard = null;
		InputMgr.Inst.onTouchBegin.Subscribe(OnTouchBegin1, 19990, string.Empty);
		while (!stop)
		{
			CheckButtonInput();
			float prevAngle = angle;
			yield return null;
			float rotationSpeed = recentTouchDeltas[0];
			float newAngle;
			if (forceAutoRotateQueuedIndex != 0)
			{
				newAngle = angle;
			}
			else if (hasTargetAngle)
			{
				float curTargetAngle = targetAngle;
				if (curTargetAngle - angle > 180f)
				{
					curTargetAngle -= 360f;
				}
				else if (curTargetAngle - angle < -180f)
				{
					curTargetAngle += 360f;
				}
				newAngle = angle + (curTargetAngle - angle) * 6.25f * GetDeltaTime();
			}
			else
			{
				newAngle = angle - recentTouchDeltas[0];
			}
			float angleDiff = newAngle - prevAngle;
			float curRotationFactor = skyboxRotationFactor * skyboxCamera.fieldOfView / mainCamera.fieldOfView;
			planetRotor.Rotate(new Vector3(0f, angleDiff * (1f - curRotationFactor), 0f));
			SubRotor[] array = subRotors;
			foreach (SubRotor subRotor in array)
			{
				if ((bool)subRotor.rotor)
				{
					subRotor.rotor.Rotate(subRotor.axis * (angleDiff * (1f - subRotor.rotationFactor)));
				}
			}
			Vector3 cameraEulerAngles = cameraRotor.localEulerAngles;
			cameraEulerAngles.y += angleDiff * (0f - curRotationFactor);
			cameraEulerAngles.x += yRotationSpeed * GetDeltaTime() * yRotationFactor;
			if (cameraEulerAngles.x < 0f)
			{
				cameraEulerAngles.x += 360f;
			}
			if (cameraEulerAngles.x > 4f && cameraEulerAngles.x < 356f)
			{
				cameraEulerAngles.x = ((!(cameraEulerAngles.x > 180f)) ? 4f : 356f);
			}
			cameraRotor.localEulerAngles = cameraEulerAngles;
			angle = newAngle;
			if (angle < 0f)
			{
				angle += 360f;
			}
			else if (angle > 360f)
			{
				angle -= 360f;
			}
			CycleTouchDelta();
			if (touchDownCount == 0)
			{
				recentTouchDeltas[0] = Ease.Towards(rotationSpeed, 0f, dragFactor);
			}
			if (GetTime() < lastLevelSelectActiveChangeTime + 5f && !bridgeCutsceneStarted)
			{
				bool levelSelectActiveNow = levelSelectActive;
				if (onBackoutActive)
				{
					levelSelectActiveNow = false;
				}
				float dt = GetDeltaTime();
				zoomInterpolator.SetReverse(!levelSelectActiveNow);
				fovZoomInterpolator.SetReverse(!levelSelectActiveNow);
				mainCamTransform.localPosition = zoomInterpolator.Advance(dt, unzoomedCamLocalPosition, zoomedCamLocalPosition);
				mainCamTransform.localRotation = zoomInterpolator.Advance(0f, unzoomedCamLocalRotation, zoomedCamLocalRotation);
				mainCamera.fieldOfView = fovZoomInterpolator.Advance(dt, unzoomedCamFOV, zoomedCamFOV);
			}
			int curTargetIndex = FindNearestLockIndex((!hasTargetAngle) ? angle : targetAngle);
			if (prevTargetIndex != curTargetIndex)
			{
				prevTargetIndex = curTargetIndex;
				WorldMapWorld world = ((curTargetIndex < 0) ? null : worlds[curTargetIndex]);
				Anim titleCard = null;
				if ((bool)world)
				{
					titleCard = world.titleAnim;
				}
				if ((bool)prevTitleCard)
				{
					prevTitleCard.EnableRendering(false, false);
				}
				if ((bool)titleCard)
				{
					UpdateMgr.Inst.StartSequence(null, DoPlayTitleCardTrackAfterDelay(titleCard, 0.25f, world), SequenceType.RealTime);
				}
				prevTitleCard = titleCard;
			}
		}
		InputMgr.Inst.onTouchBegin.Unsubscribe(OnTouchBegin1);
		RenderSettings.fog = fogWasOn;
		base.transform.root.gameObject.SetActive(false);
		if ((bool)levelCamera)
		{
			levelCamera.gameObject.SetActive(true);
			Skybox skybox = levelCamera.GetComponent<Skybox>();
			if ((bool)skybox)
			{
				skybox.enabled = true;
			}
			levelCamera = null;
		}
		PauseManager.Inst.Unpause();
		if (backToTitleScreen)
		{
			backToTitleScreen = false;
			VignetteFX.TeardownWithoutHiding2();
			MetagameHelper.LoadLevel("Opening");
		}
	}

	private IEnumerator DoPlayTitleCardTrackAfterDelay(Anim titleCard, float delay, WorldMapWorld world)
	{
		if (bridgeCutsceneActive)
		{
			if (!bridgeCutsceneSemiDone)
			{
				yield break;
			}
			delay += 2f;
		}
		for (float t = 0f; t < delay; t += RealTime.DeltaTime)
		{
			int curTargetIndex = FindNearestLockIndex((!hasTargetAngle) ? angle : targetAngle);
			WorldMapWorld world2 = ((curTargetIndex < 0) ? null : worlds[curTargetIndex]);
			if (world2 != world)
			{
				yield break;
			}
			yield return null;
		}
		titleCard.EnableRendering(true, false);
		titleCard.PlayTrack(0, 1f, LoopType.Clamp);
		for (float t2 = 0f; t2 < 0.75f; t2 += RealTime.DeltaTime)
		{
			int curTargetIndex2 = FindNearestLockIndex((!hasTargetAngle) ? angle : targetAngle);
			WorldMapWorld world3 = ((curTargetIndex2 < 0) ? null : worlds[curTargetIndex2]);
			if (world3 != world)
			{
				yield break;
			}
			yield return null;
		}
		if (!world || world.isGrayed || (forceAutoRotateQueuedIndex != 0 && !bridgeCutsceneSemiDone) || levelSelectActive)
		{
			yield break;
		}
		IndicatorTarget target = new IndicatorTarget
		{
			targetAbsolute = true,
			offset = new Vector3(599f, -400f),
			textId = "TAP_TO_PLAY!"
		};
		IndicatorFX fx = IndicatorUI.Inst.GetOrCreateFX(IndicatorUI.Index.Tap);
		if ((bool)fx)
		{
			fx.TrackIndicator(target, 0.93f);
		}
		for (float t3 = 0f; t3 < 2f; t3 += RealTime.DeltaTime)
		{
			yield return null;
			int curTargetIndex3 = FindNearestLockIndex((!hasTargetAngle) ? angle : targetAngle);
			WorldMapWorld world4 = ((curTargetIndex3 < 0) ? null : worlds[curTargetIndex3]);
			if (touchDownCount != 0 || world4 != world || levelSelectActive)
			{
				if ((bool)fx)
				{
					fx.UnTrackIndicator();
				}
				break;
			}
		}
	}

	private void CheckButtonInput()
	{
		if (levelSelectActive)
		{
			return;
		}
		if (forceAutoRotateQueuedIndex == 0)
		{
			ButtonMgr inst = ButtonMgr.Inst;
			float num = ((!inst.disableRealInput) ? inst.xAxis : inst.xAxisRaw);
			if (inst.rightButton.IsJustPressed || (num > 0.25f && hPrev <= 0.25f))
			{
				int num2 = FindNearestLockIndex((!hasTargetAngle) ? angle : targetAngle);
				targetAngle = lockAngles[(num2 + 1) % lockAngles.Length];
				hasTargetAngle = true;
			}
			if (inst.leftButton.IsJustPressed || (num < -0.25f && hPrev >= -0.25f))
			{
				int num3 = FindNearestLockIndex((!hasTargetAngle) ? angle : targetAngle);
				targetAngle = lockAngles[(num3 - 1 + lockAngles.Length) % lockAngles.Length];
				hasTargetAngle = true;
			}
			if (inst.confirmButton.IsJustPressed)
			{
				int num4 = FindNearestLockIndex((!hasTargetAngle) ? angle : targetAngle);
				WorldMapWorld worldMapWorld = ((num4 < 0) ? null : worlds[num4]);
				if ((bool)worldMapWorld)
				{
					worldMapWorld.ActivateLevelSelect(true);
				}
			}
			if (inst.cancelButton.IsJustPressed)
			{
				UpdateMgr.Inst.StartSequence(null, DoOnBackOut(), SequenceType.RealTime, true);
			}
			hPrev = num;
		}
		else if (!bridgeCutsceneActive)
		{
			UpdateMgr.Inst.StartSequence(null, DoBridgeCutscene(), SequenceType.RealTime, true);
		}
	}

	private IEnumerator DoOnBackOut()
	{
		onBackoutActive = true;
		bool confirmed = false;
		bool canceled = false;
		Delegates.Action<bool> res = (bool result) =>
		{
			if (result)
			{
				confirmed = true;
			}
			else
			{
				canceled = true;
			}
		};
		VignetteFX.disableVignetteHack = true;
		levelSelectActive = true;
		CoroutineHandle confirm = NewDialog.Confirm(Text.Inst["returnToTitleTitle"], Text.Inst[(!(MetagameHelper.loadedLevelName == "Opening")) ? "returnToTitle2Description" : "returnToTitleDescription"], Text.Inst["yes"], Text.Inst["no"], DialogIcon.Alert, res);
		NewDialog.Inst.requestWaitAtEndHack = true;
		while (!confirmed && !canceled)
		{
			yield return null;
		}
		VignetteFX.disableVignetteHack = false;
		levelSelectActive = false;
		if (canceled)
		{
			NewDialog.Inst.requestWaitAtEndHack = false;
			while (!confirm.IsDone)
			{
				yield return null;
			}
		}
		if (confirmed)
		{
			NewDialog.Inst.requestWaitAtEndHack = false;
			while (!confirm.IsDone)
			{
				yield return null;
			}
			stop = true;
			backToTitleScreen = true;
		}
		onBackoutActive = false;
	}

	private IEnumerator DoBridgeCutscene()
	{
		bridgeCutsceneActive = true;
		bridgeCutsceneStarted = false;
		bridgeCutsceneSemiDone = false;
		yield return WaitTimer.Wait(1f);
		while (zoomInterpolator.t > 0.05f || fovZoomInterpolator.t > 0.05f)
		{
			yield return null;
		}
		bridgeCutsceneStarted = true;
		float ang = lockAngles[(forceAutoRotateQueuedIndex + lockAngles.Length - 1) % lockAngles.Length];
		Transform bridgeL = null;
		Transform bridgeR = null;
		switch (forceAutoRotateQueuedIndex)
		{
		case 1:
			bridgeL = bridge3a;
			bridgeR = bridge3b;
			break;
		case 2:
			bridgeL = bridge2a;
			bridgeR = bridge2b;
			break;
		case 3:
			bridgeL = bridge1a;
			bridgeR = bridge1b;
			break;
		}
		Vector3 zoomed2CamLocalPosition = new Vector3(0f, 6f, -135f);
		Quaternion zoomed2CamLocalRotation = Quaternion.Euler(3f, 0f, 0f);
		float zoomed2CamFOV = 20f;
		zoomInterpolator.t = 0f;
		fovZoomInterpolator.t = 0f;
		if (worldMapCordy == null)
		{
			worldMapCordy = SceneHelper.Duplicate(worldMapCordyPrefab);
		}
		if ((bool)worldMapCordy)
		{
			float prevAng = 220f - lockAngles[(forceAutoRotateQueuedIndex + lockAngles.Length - 2) % lockAngles.Length];
			worldMapCordy.Player.BlendTo("Move");
			worldMapCordy.Player.GetAnimation<MoveState>("Move").speed = 8f;
			Transform worldMapCordyRoot = worldMapCordy.transform;
			worldMapCordyRoot.parent = planetRotor;
			for (float t = 0f; t < 1.5f; t += RealTime.DeltaTime)
			{
				float a = MathUtil.Rescale(t, 0f, 1.5f, prevAng, prevAng - 32f);
				angle = 0f - (a - 220f - 16f * Mathf.Sqrt(t / 1.5f));
				worldMapCordyRoot.localPosition = new Vector3(0f - Mathf.Sin(a * ((float)Math.PI / 180f)), -0.003f, 0f - Mathf.Cos(a * ((float)Math.PI / 180f))) * 78f;
				worldMapCordyRoot.localRotation = Quaternion.AngleAxis(a + 90f, Vector3.up);
				float dt = RealTime.DeltaTime;
				zoomInterpolator.SetReverse(false);
				fovZoomInterpolator.SetReverse(false);
				mainCamTransform.localPosition = zoomInterpolator.Advance(dt, unzoomedCamLocalPosition, zoomed2CamLocalPosition);
				mainCamTransform.localRotation = zoomInterpolator.Advance(0f, unzoomedCamLocalRotation, zoomed2CamLocalRotation);
				mainCamera.fieldOfView = fovZoomInterpolator.Advance(dt, unzoomedCamFOV, zoomed2CamFOV);
				yield return null;
			}
			worldMapCordy.Player.GetAnimation<MoveState>("Move").speed = 0f;
			worldMapCordy.Player.BlendTo("dance5");
			bridgeCutsceneSemiDone = true;
			for (float t2 = 0f; t2 < 1f; t2 += RealTime.DeltaTime)
			{
				if ((bool)bridgeL)
				{
					bridgeL.Rotate(0f, 0f, -90f * RealTime.DeltaTime * 1f);
				}
				if ((bool)bridgeR)
				{
					bridgeR.Rotate(0f, 0f, 90f * RealTime.DeltaTime * 1f);
				}
				angle = 0f - (prevAng - 32f - 220f - 16f);
				float dt2 = RealTime.DeltaTime;
				zoomInterpolator.SetReverse(false);
				fovZoomInterpolator.SetReverse(false);
				mainCamTransform.localPosition = zoomInterpolator.Advance(dt2, unzoomedCamLocalPosition, zoomed2CamLocalPosition);
				mainCamTransform.localRotation = zoomInterpolator.Advance(0f, unzoomedCamLocalRotation, zoomed2CamLocalRotation);
				mainCamera.fieldOfView = fovZoomInterpolator.Advance(dt2, unzoomedCamFOV, zoomed2CamFOV);
				yield return null;
			}
			worldMapCordy.Player.BlendTo("Move");
			worldMapCordy.Player.GetAnimation<MoveState>("Move").speed = 6f;
			for (float t3 = 0f; t3 < 2.5866873f; t3 += RealTime.DeltaTime)
			{
				float a2 = MathUtil.Rescale(t3, 0f, 2.5866873f, prevAng - 32f, prevAng - 32f - 55.7f);
				angle = 0f - (a2 - 220f - 16f + 2.3912892f * (t3 * t3));
				worldMapCordyRoot.localPosition = new Vector3(0f - Mathf.Sin(a2 * ((float)Math.PI / 180f)), -0.003f, 0f - Mathf.Cos(a2 * ((float)Math.PI / 180f))) * 78f;
				worldMapCordyRoot.localRotation = Quaternion.AngleAxis(a2 + 90f, Vector3.up);
				if (t3 > 1.75f)
				{
					float dt3 = RealTime.DeltaTime;
					zoomInterpolator.SetReverse(true);
					fovZoomInterpolator.SetReverse(true);
					mainCamTransform.localPosition = zoomInterpolator.Advance(dt3, unzoomedCamLocalPosition, zoomed2CamLocalPosition);
					mainCamTransform.localRotation = zoomInterpolator.Advance(0f, unzoomedCamLocalRotation, zoomed2CamLocalRotation);
					mainCamera.fieldOfView = fovZoomInterpolator.Advance(dt3, unzoomedCamFOV, zoomed2CamFOV);
				}
				yield return null;
			}
			worldMapCordy.Player.GetAnimation<MoveState>("Move").speed = 0f;
			worldMapCordy.Player.BlendTo("dance4");
		}
		targetAngle = ang;
		hasTargetAngle = true;
		forceAutoRotateQueuedIndex = 0;
		for (float t4 = 0f; t4 < 2f; t4 += RealTime.DeltaTime)
		{
			float dt4 = RealTime.DeltaTime;
			zoomInterpolator.SetReverse(true);
			fovZoomInterpolator.SetReverse(true);
			mainCamTransform.localPosition = zoomInterpolator.Advance(dt4, unzoomedCamLocalPosition, zoomed2CamLocalPosition);
			mainCamTransform.localRotation = zoomInterpolator.Advance(0f, unzoomedCamLocalRotation, zoomed2CamLocalRotation);
			mainCamera.fieldOfView = fovZoomInterpolator.Advance(dt4, unzoomedCamFOV, zoomed2CamFOV);
		}
		if ((bool)worldMapCordy)
		{
			UnityEngine.Object.Destroy(worldMapCordy.gameObject);
			worldMapCordy = null;
		}
		bridgeCutsceneActive = false;
		bridgeCutsceneStarted = false;
	}

	private void SnapUpdateBridges()
	{
		int num = 0;
		for (int i = 0; i < worlds.Length; i++)
		{
			WorldMapWorld worldMapWorld = worlds[i];
			if ((bool)worldMapWorld && !worldMapWorld.isGrayed)
			{
				num = i;
			}
		}
		LevelStatusData levelStatusData = null;
		if (GameStatusData.Inst != null)
		{
			levelStatusData = GameStatusData.Inst.GetExistingLevelStatus("level3-10");
		}
		if (levelStatusData != null && levelStatusData.completed)
		{
			num = 3;
		}
		for (int j = 0; j < 3; j++)
		{
			Transform transform = null;
			Transform transform2 = null;
			bool flag = false;
			switch (j)
			{
			case 0:
				transform = bridge2a;
				transform2 = bridge2b;
				flag = forceAutoRotateQueuedIndex == 2;
				break;
			case 1:
				transform = bridge1a;
				transform2 = bridge1b;
				flag = forceAutoRotateQueuedIndex == 3;
				break;
			case 2:
				transform = bridge3a;
				transform2 = bridge3b;
				flag = forceAutoRotateQueuedIndex == 1;
				break;
			}
			if ((bool)transform)
			{
				Vector3 localEulerAngles = transform.localEulerAngles;
				localEulerAngles.z = ((j < num == flag) ? 90f : 0f);
				transform.localEulerAngles = localEulerAngles;
			}
			if ((bool)transform2)
			{
				Vector3 localEulerAngles2 = transform2.localEulerAngles;
				localEulerAngles2.z = ((j < num == flag) ? (-90f) : 0f);
				transform2.localEulerAngles = localEulerAngles2;
			}
		}
	}

	private void OnDisable()
	{
		if (textureUnloader != null)
		{
			textureUnloader.Unload(base.transform.parent);
		}
	}

	private void OnEnable()
	{
		if (textureUnloader != null)
		{
			textureUnloader.Reload(base.transform.parent);
		}
	}

	public void OnLevelWillLoad(WorldMapLevelNode levelNode)
	{
		if (textureUnloader != null)
		{
			textureUnloader.ClearDoNotUnloadList();
			textureUnloader.DoNotUnload(levelNode.texturesSharedWithWorldMap);
		}
	}

	public static void ForceReloadTexures()
	{
		WorldMapSequence inst = Inst;
		if (inst != null && inst.textureUnloader != null)
		{
			inst.textureUnloader.Reload(inst.transform.parent);
		}
	}

	private void OnLevelWasLoadedEvenIfIAmDisabled()
	{
		WorldMapLevelNode[] componentsInChildren = base.transform.parent.GetComponentsInChildren<WorldMapLevelNode>(true);
		foreach (WorldMapLevelNode worldMapLevelNode in componentsInChildren)
		{
			if (worldMapLevelNode.levelName == MetagameHelper.loadedLevelName)
			{
				textureUnloader.DoNotUnload(worldMapLevelNode.texturesSharedWithWorldMap);
			}
		}
	}

	private bool OnTouchBegin1(TouchRef touch)
	{
		hasTargetAngle = false;
		touchDownCount++;
		float pixelsToInches = 1f / DeviceInfo.DPI;
		Vector3 touchStartPos = touch.position * pixelsToInches;
		bool hasMoved = false;
		Delegates.Action<TouchRef> value = (TouchRef touchRef) =>
		{
			if (!levelSelectActive)
			{
				if (!hasMoved)
				{
					if (MathUtil.Abs((touchRef.position * pixelsToInches).x - touchStartPos.x) > 0.375f)
					{
						hasMoved = true;
					}
				}
				else
				{
					OnTouchMove1(touchRef);
				}
			}
		};
		touch.onMove += value;
		Delegates.Action<TouchRef> value2 = (TouchRef touch2) =>
		{
			if (levelSelectActive)
			{
				touchDownCount--;
			}
			else
			{
				if (!hasMoved)
				{
					touchDownCount--;
					if (touchDownCount == 0 && forceAutoRotateQueuedIndex == 0)
					{
						int num = FindNearestLockIndexToScreenPoint(touch.position);
						if (num >= 0 && num < lockAngles.Length)
						{
							float num2 = ((!hasTargetAngle) ? angle : targetAngle);
							int num3 = FindNearestLockIndex(num2);
							if (num3 == num)
							{
								targetAngle = FindNearestLockAngle(num2);
								WorldMapWorld worldMapWorld = ((num3 < 0) ? null : worlds[num3]);
								if ((bool)worldMapWorld)
								{
									worldMapWorld.ActivateLevelSelect(true);
								}
								if (FlurryHelper.Inst.drivenFrom == "Title")
								{
									FlurryHelper.Inst.selectedWorld = worldMapWorld.worldId;
									FlurryHelper.Inst.flurryLogEvent("GameStart_WorldSelected_" + worldMapWorld.worldId.ToString(), FlurryHelper.Inst.FirstTime(), FlurryHelper.Inst.Paid(), FlurryHelper.Inst.DaysSinceFirstPlay(), FlurryHelper.Inst.DaysSinceLastPlay(), FlurryHelper.Inst.MaxLevelUnlocked(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.TotalStars());
								}
							}
							else
							{
								targetAngle = lockAngles[num];
							}
						}
					}
				}
				else
				{
					OnTouchRelease1(touch2);
				}
				hasTargetAngle = touchDownCount == 0;
			}
		};
		touch.onRelease += value2;
		return false;
	}

	private void OnTouchMove1(TouchRef touch)
	{
		Vector3 worldDelta = touch.GetWorldDelta(Vector3.zero);
		Vector3 vector = new Vector3(worldDelta.x, 0f, worldDelta.z);
		float x = touch.delta.x;
		if (!MathUtil.NearZero(x))
		{
			float dx = vector.magnitude * Mathf.Sign(x);
			AddTouchDelta(dx);
		}
		float num = 0f - touch.delta.y;
		if (!MathUtil.NearZero(num))
		{
			float dy = MathUtil.Abs(worldDelta.y) * Mathf.Sign(num);
			AddTouchDeltaY(dy);
		}
	}

	private int FindNearestLockIndexToScreenPoint(Vector2 screenPoint)
	{
		float num = float.MaxValue;
		int result = -1;
		for (int i = 0; i < worlds.Length; i++)
		{
			WorldMapWorld worldMapWorld = worlds[i];
			if ((bool)worldMapWorld && (bool)worldMapWorld.root)
			{
				Vector2 vector = PortScreen.WorldToScreenPoint(mainCamera, worldMapWorld.root.position);
				Vector2 vector2 = PortScreen.WorldToScreenPoint(mainCamera, worldMapWorld.root.position + new Vector3(0f, worldMapWorld.radius, 0f));
				float num2 = (screenPoint - vector).magnitude - (vector2 - vector).magnitude;
				if (num2 < num)
				{
					num = num2;
					result = i;
				}
			}
		}
		return result;
	}

	private int FindNearestLockIndex(float angle, int excludeIndex = -1)
	{
		float num = 360f;
		int result = -1;
		int num2 = lockAngles.Length;
		for (int i = 0; i < num2; i++)
		{
			if (i != excludeIndex)
			{
				float num3 = MathUtil.Abs(Mathf.DeltaAngle(angle, lockAngles[i]));
				if (num3 < num)
				{
					num = num3;
					result = i;
				}
			}
		}
		return result;
	}

	private float FindNearestLockAngle(float angle, int excludeIndex = -1)
	{
		int num = FindNearestLockIndex(angle, excludeIndex);
		if (num != -1)
		{
			return lockAngles[num];
		}
		return angle;
	}

	private void OnTouchRelease1(TouchRef touch)
	{
		touchDownCount--;
		if (touchDownCount == 0)
		{
			dragFactor = 0.9f;
			float num = 0f;
			int num2 = recentTouchDeltas.Length;
			for (int i = 1; i < num2; i++)
			{
				num += recentTouchDeltas[i];
			}
			num /= (float)(num2 - 1);
			if (MathUtil.NearZero(num))
			{
				targetAngle = FindNearestLockAngle(angle);
			}
			else
			{
				bool flag = num < 0f;
				int num3 = FindNearestLockIndex(angle);
				int num4 = num3 + (flag ? 1 : (-1));
				num4 = (num4 + lockAngles.Length) % lockAngles.Length;
				targetAngle = lockAngles[num4];
			}
			recentTouchDeltas[0] = num;
		}
	}

	private void AddTouchDelta(float dx)
	{
		if (dx < 0f != recentTouchDeltas[0] < 0f)
		{
			recentTouchDeltas[0] += dx;
		}
		else if (MathUtil.Abs(dx) >= MathUtil.Abs(recentTouchDeltas[0]))
		{
			recentTouchDeltas[0] = dx;
		}
	}

	private void AddTouchDeltaY(float dy)
	{
	}

	private void CycleTouchDelta()
	{
		int num = recentTouchDeltas.Length;
		for (int num2 = num - 2; num2 >= 0; num2--)
		{
			recentTouchDeltas[num2 + 1] = recentTouchDeltas[num2];
		}
		recentTouchDeltas[0] = 0f;
		yRotationSpeed = 0f;
	}

	public static Camera GetMainLevelCamera()
	{
		WorldMapSequence inst = Inst;
		if (inst != null && (bool)inst.levelCamera)
		{
			return inst.levelCamera;
		}
		return Camera.main;
	}
}
