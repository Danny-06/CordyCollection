using System.Collections;
using UnityEngine;

public class Title : MonoBehaviour
{
	public enum TitleProgression
	{
		PreGame = 0,
		Totem = 1,
		TotemFinished = 2,
		Windmill = 3,
		WindmillFinished = 4,
		Balloon = 5,
		BalloonFinished = 6,
		Mountain = 7,
		MountainFinished = 8,
		Core = 9,
		CoreFinished = 10,
		PostGame = 11
	}

	private const string TITLE_PROGRESSION = "TitleProgression";

	public TitleProgression progression;

	public Transform planet;

	public TagTrigger stopTrigger;

	public TagTrigger fullStopTrigger;

	public Transform standHere;

	public Transform platforms;

	public Transform spaceship;

	public ZapFX totemZap;

	public ZapFX windmillZap;

	public ZapFX balloonZap;

	public ZapFX mountainZap;

	public SpinFX windmillSpin;

	public SpinFX windmillSpin2;

	public SpinFX windmillSpin3;

	public SimpleFloatFX balloonBob1;

	public SimpleFloatFX balloonBob2;

	public SimpleFloatFX balloonBob3;

	public GameObject antigravFX;

	public SpinFX antigravSpin;

	public SpinFX antigravSpin2;

	public GameObject totemFX;

	public GameObject coreFX;

	public GameObject coronaFX;

	public GameObject superCoronaFX;

	public GameObject innerStuff;

	public GameObject confettiPrefab;

	public AudioClip powerupMusic;

	public AudioClip endingMusic;

	public AudioSource rocketSfx;

	public AudioSource pressStartSfx;

	public AudioSource pressedStartSfx;

	public GameObject logo;

	public Anim tapUI;

	public Transform narration;

	private Vector3 narrationOrigin;

	private bool customIntroStarted;

	private bool hitStopTrigger;

	private bool hitFullStopTrigger;

	private bool pressedStart;

	private bool pressedStartLeft;

	private bool stopWatchingForStart;

	private CordyInput input;

	private CordyCamera cordyCamera;

	private bool cancelHubCompleteNarration;

	private float lastSpinDownAmt;

	private float spindownCumuAngle;

	private bool spindownCancel;

	private bool appeared;

	private bool goingAway;

	private static TitleProgression UpdateAndGetProgression(TitleProgression progression)
	{
		if (ScopedPrefs.HasKey("TitleProgression"))
		{
			progression = (TitleProgression)ScopedPrefs.GetInt("TitleProgression");
		}
		string text = MetagameHelper.loadedLevelName;
		if (text == null || text == string.Empty || text == "Title" || SaveManager.Inst.GetLevelRecord(text) == null)
		{
			text = MetagameHelper.previousLevel;
		}
		if ((text == null || text == string.Empty || text == "Title") && ScopedPrefs.HasKey("LastLevelPlayed"))
		{
			text = ScopedPrefs.GetString("LastLevelPlayed");
		}
		SaveManager.DataV2.LevelRecord levelRecord = SaveManager.Inst.GetLevelRecord(text);
		if (levelRecord != null && levelRecord.completed)
		{
			if (text == "Maze" && progression <= TitleProgression.Totem)
			{
				progression = TitleProgression.TotemFinished;
			}
			if (text == "Maze02" && progression <= TitleProgression.Windmill)
			{
				progression = TitleProgression.WindmillFinished;
			}
			if (text == "Maze03" && progression <= TitleProgression.Balloon)
			{
				progression = TitleProgression.BalloonFinished;
			}
			if (text == "Puzzle04-08" && progression <= TitleProgression.Mountain)
			{
				progression = TitleProgression.MountainFinished;
			}
			if (text == "PlanetCore" && (progression <= TitleProgression.Core || text == MetagameHelper.previousLevel))
			{
				progression = TitleProgression.CoreFinished;
			}
			ScopedPrefs.SetInt("TitleProgression", (int)progression);
		}
		return progression;
	}

	public static bool IsTitleCinematicPending()
	{
		TitleProgression titleProgression = UpdateAndGetProgression(TitleProgression.PreGame);
		if (titleProgression == TitleProgression.TotemFinished || titleProgression == TitleProgression.WindmillFinished || titleProgression == TitleProgression.BalloonFinished || titleProgression == TitleProgression.MountainFinished || titleProgression == TitleProgression.CoreFinished)
		{
			return true;
		}
		return false;
	}

	private void Update()
	{
		if (input != null)
		{
			input.DisableInput(null);
		}
		if (cordyCamera != null)
		{
			cordyCamera.enabled = false;
		}
	}

	private IEnumerator Start()
	{
		progression = UpdateAndGetProgression(progression);
		if (progression == TitleProgression.CoreFinished || progression == TitleProgression.PostGame)
		{
			Jukebox.PlayMusic(endingMusic, 0.5f);
		}
		else if (progression == TitleProgression.Totem || progression == TitleProgression.Windmill || progression == TitleProgression.Balloon || progression == TitleProgression.Mountain || progression == TitleProgression.Core)
		{
			Jukebox.PlayMusic(null, 0.5f);
		}
		Time.timeScale = 1f;
		AnimLayer tapButton = tapUI["UI_continue"];
		tapButton.KeySprite.visible = false;
		spaceship.gameObject.SetActiveRecursively(false);
		logo.SetActiveRecursively(true);
		yield return null;
		logo.SetActiveRecursively(false);
		OverrideRenderQueuesForCorona();
		EnableSpinnersInLiteMode();
		Cordy cordy = Cordy.Inst;
		while (cordy == null)
		{
			yield return null;
			cordy = Cordy.Inst;
		}
		input = cordy.GetComponent<CordyInput>();
		while (input == null)
		{
			yield return null;
			input = cordy.GetComponent<CordyInput>();
		}
		cordyCamera = cordy.GetComponent<CordyCamera>();
		while (cordyCamera == null)
		{
			yield return null;
			cordyCamera = cordy.GetComponent<CordyCamera>();
		}
		cordyCamera.enabled = false;
		Transform shield1 = planet.Find("planet_shield1");
		Transform shield2 = planet.Find("planet_shield2");
		Transform shield3 = planet.Find("planet_shield3");
		Transform shield4 = planet.Find("planet_shield4");
		shield4.GetComponent<Renderer>().material.shader = GameScope.FindShader("SilverTree/ShieldGlass");
		shield3.GetComponent<Renderer>().material.shader = GameScope.FindShader("SilverTree/ShieldGlass");
		shield2.GetComponent<Renderer>().material.shader = GameScope.FindShader("SilverTree/ShieldGlass");
		shield1.GetComponent<Renderer>().material.shader = GameScope.FindShader("SilverTree/ShieldGlass");
		if (progression > TitleProgression.TotemFinished)
		{
			shield4.GetComponent<Renderer>().material.shader = GameScope.FindShader("SilverTree/ShieldGlass2");
			shield4.GetComponent<SpinFX>().enabled = true;
			totemFX.SetActiveRecursively(true);
		}
		if (progression > TitleProgression.WindmillFinished)
		{
			shield3.GetComponent<Renderer>().material.shader = GameScope.FindShader("SilverTree/ShieldGlass2");
			shield3.GetComponent<SpinFX>().enabled = true;
			windmillSpin.enabled = true;
			windmillSpin2.enabled = true;
			windmillSpin3.enabled = true;
		}
		if (progression > TitleProgression.BalloonFinished)
		{
			shield2.GetComponent<Renderer>().material.shader = GameScope.FindShader("SilverTree/ShieldGlass2");
			shield2.GetComponent<SpinFX>().enabled = true;
			balloonBob1.enabled = true;
			balloonBob2.enabled = true;
			balloonBob3.enabled = true;
		}
		if (progression > TitleProgression.MountainFinished)
		{
			shield1.GetComponent<Renderer>().material.shader = GameScope.FindShader("SilverTree/ShieldGlass2");
			shield1.GetComponent<SpinFX>().enabled = true;
			antigravFX.SetActiveRecursively(true);
			antigravSpin.enabled = true;
			antigravSpin2.enabled = true;
			if (progression == TitleProgression.Core)
			{
				StartCoroutine(DoTranslate(planet, new Vector3(0f, 90f, 0f), 0.96f, 0f));
				StartCoroutine(DoTranslate(planet.Find("planet_gateUp"), new Vector3(0f, 7f, 0f), 0.92857f, 1.5f));
				StartCoroutine(DoTranslate(planet.Find("planet_gateBelow"), new Vector3(0f, -7f, 0f), 0.92857f, 1.5f));
			}
		}
		if (progression > TitleProgression.CoreFinished)
		{
			coronaFX.SetActiveRecursively(true);
			Camera.main.GetComponent<Skybox>().enabled = false;
			if (!DoesPlayerHaveAllStars())
			{
				superCoronaFX.SetActiveRecursively(false);
			}
			else
			{
				Camera.main.backgroundColor = new Color(0f, 0.1f, 0.3f);
			}
		}
		if (progression < TitleProgression.MountainFinished || progression > TitleProgression.CoreFinished)
		{
			innerStuff.SetActiveRecursively(false);
		}
		bool isLandFinish = progression == TitleProgression.PreGame || progression == TitleProgression.TotemFinished || progression == TitleProgression.WindmillFinished || progression == TitleProgression.BalloonFinished || progression == TitleProgression.MountainFinished || progression == TitleProgression.CoreFinished;
		float z = planet.eulerAngles.z;
		if (progression == TitleProgression.Totem || progression == TitleProgression.TotemFinished || progression == TitleProgression.PreGame)
		{
			z = 270f;
		}
		if (progression == TitleProgression.Windmill || progression == TitleProgression.WindmillFinished)
		{
			z = 180f;
		}
		if (progression == TitleProgression.Balloon || progression == TitleProgression.BalloonFinished)
		{
			z = 90f;
		}
		if (progression == TitleProgression.Mountain || progression == TitleProgression.MountainFinished || progression == TitleProgression.Core)
		{
			z = 0f;
		}
		if (progression == TitleProgression.CoreFinished)
		{
			z = 270f;
		}
		planet.eulerAngles = new Vector3(planet.eulerAngles.x, planet.eulerAngles.y, z);
		Coroutine waitForEnding = null;
		if (progression == TitleProgression.PreGame)
		{
			StartCoroutine(DoPreGame());
		}
		else if (progression == TitleProgression.CoreFinished)
		{
			waitForEnding = StartCoroutine(DoEnding());
		}
		else if (progression == TitleProgression.PostGame)
		{
			StartCoroutine(DoPostGame());
		}
		else if (isLandFinish)
		{
			StartCoroutine(DoPowerAndRotatePlanet());
		}
		Transform camt = Camera.main.transform;
		Vector3 cameraStartOffset = new Vector3(0.1819874f, -1.925458f, 3.709188f);
		StartCoroutine(DoTranslateFrom(camt, cameraStartOffset, 0.99f, 1.5f));
		camt.localRotation *= Quaternion.AngleAxis(-18.0968f, Vector3.right);
		StartCoroutine(DoRotate(camt, 18.0968f, Vector3.right, 0.985f, 1.5f));
		if (isLandFinish && progression != TitleProgression.PreGame)
		{
			tapUI.gameObject.active = false;
		}
		logo.SetActiveRecursively(false);
		Vector3 initialCordyPosition = cordy.Root.position;
		MetagameHelper meta = (MetagameHelper)Object.FindObjectOfType(typeof(MetagameHelper));
		meta.onCustomIntro += (Dispatcher sender) =>
		{
			customIntroStarted = true;
		};
		meta.onGameplayBegin += (Dispatcher sender) =>
		{
		};
		stopTrigger.onTriggered += (Dispatcher sender) =>
		{
			hitStopTrigger = true;
		};
		fullStopTrigger.onTriggered += (Dispatcher sender) =>
		{
			hitFullStopTrigger = true;
		};
		yield return null;
		cordy.Body.isKinematic = true;
		cordy.Root.position = initialCordyPosition;
		yield return null;
		cordy.Root.position = initialCordyPosition;
		while (!customIntroStarted)
		{
			yield return null;
		}
		if (progression == TitleProgression.PreGame)
		{
			logo.SetActiveRecursively(true);
			yield return new WaitForSeconds(1f);
		}
		if (!isLandFinish)
		{
			StartCoroutine(WatchForStartButton());
		}
		CordyFX cordyfx = cordy.GetComponentInChildren<CordyFX>();
		cordy.Body.isKinematic = false;
		while (!hitStopTrigger && !hitFullStopTrigger)
		{
			cordy.inputDirection = Cordy.InputDirection.Right;
			cordy.Body.velocity *= Mathf.Pow(1.05f, Time.deltaTime * 60f);
			yield return null;
		}
		meta.CompleteCustomIntro(null);
		if (!isLandFinish)
		{
			logo.SetActiveRecursively(true);
		}
		cordy.Rig.Player.BlendTo("getApp");
		cordyfx.SetIdleWeight(1f);
		while (!hitFullStopTrigger && cordy.Body.velocity.sqrMagnitude > 0.0001f)
		{
			cordy.inputDirection = Cordy.InputDirection.None;
			cordy.Body.velocity *= Mathf.Pow(0.925f, Time.deltaTime * 60f);
			cordy.Rig.Player.BlendTo("getApp");
			cordyfx.SetIdleWeight(1f);
			yield return null;
		}
		Vector3 stopPos = cordy.Root.position;
		if (standHere != null)
		{
			stopPos = standHere.position;
		}
		cordy.ClearVelocity();
		cordyfx.SetIdleWeight(1f);
		yield return null;
		cordy.Root.position = stopPos;
		cordy.ClearVelocity();
		cordyfx.SetIdleWeight(1f);
		yield return null;
		cordy.Root.position = stopPos;
		cordy.ClearVelocity();
		cordyfx.SetIdleWeight(1f);
		if (progression != TitleProgression.CoreFinished)
		{
			if (isLandFinish)
			{
				StartCoroutine(WatchForStartButton());
			}
			bool isRealLandFinish = isLandFinish && progression != TitleProgression.PreGame;
			if (isRealLandFinish)
			{
				narration.gameObject.SetActiveRecursively(true);
				narrationOrigin = narration.localPosition;
				if (progression == TitleProgression.TotemFinished)
				{
					SetNarration(Text.Inst["igcHub1Complete"]);
				}
				if (progression == TitleProgression.WindmillFinished)
				{
					SetNarration(Text.Inst["igcHub2Complete"]);
				}
				if (progression == TitleProgression.BalloonFinished)
				{
					SetNarration(Text.Inst["igcHub3Complete"]);
				}
				if (progression == TitleProgression.MountainFinished)
				{
					SetNarration(Text.Inst["igcHub4Complete"]);
				}
				Jukebox.PlayMusic(powerupMusic, 0f);
			}
			float mintime = ((!isRealLandFinish) ? 0f : 3.75f);
			float timeout = Mathf.Max(mintime, (!isRealLandFinish) ? 140.5f : 4.5f);
			if (!isLandFinish)
			{
				StartCoroutine(DoCordyBlinking());
			}
			StartCoroutine(DoPlayThenPulse(tapButton, mintime + 2f));
			if (isRealLandFinish)
			{
				StartCoroutine(DoHubCompleteNarrationAfterDelay());
			}
			float prevTime = Time.time;
			while ((!pressedStart || !(Time.time >= prevTime + mintime)) && Time.time < prevTime + timeout)
			{
				cordy.Root.position = stopPos;
				cordy.ClearVelocity();
				cordyfx.SetIdleWeight(1f);
				yield return null;
			}
			if (!isLandFinish)
			{
				logo.GetComponent<AnimationPlayer>().BlendTo("logoGoAway");
			}
			StartCoroutine(DoGoAway(tapButton));
			float pullupTime = 2f;
			float maxCamUp = 2f;
			Vector3 camSpeed;
			Vector3 camRotateSpeed;
			if (progression == TitleProgression.MountainFinished || progression == TitleProgression.Core || progression == TitleProgression.PostGame)
			{
				camSpeed = new Vector3(0f, 0f, -4f);
				camRotateSpeed = new Vector3(-2f, 0f, 0f);
			}
			else
			{
				camSpeed = new Vector3(0f, 1f, 0f);
				camRotateSpeed = new Vector3(0f, 0f, 0f);
			}
			StartCoroutine(DoMoveCordy(pullupTime, pressedStartLeft ? Cordy.InputDirection.Left : Cordy.InputDirection.Right));
			Transform cordyFakeRotor = Cordy.Inst.Root.Find("RotorOrigin");
			StartCoroutine(DoRotate(cordyFakeRotor, -90f, new Vector3(0f, 1f, 0f), 0.4f, 0f));
			StartCoroutine(DoRotate(cordyFakeRotor, 90f, new Vector3(0f, 1f, 0f), 0.4f, 0.5f));
			StartCoroutine(DoMoveCamera(camSpeed, camRotateSpeed, pullupTime, maxCamUp));
			yield return new WaitForSeconds(pullupTime - 0.5f);
			if (isRealLandFinish)
			{
				cancelHubCompleteNarration = true;
				SetNarration(string.Empty);
			}
			stopWatchingForStart = true;
		}
		else
		{
			float time = 0f;
			while (time < 4f)
			{
				cordy.Root.position = stopPos;
				time += Time.deltaTime;
				yield return null;
			}
			yield return waitForEnding;
		}
		MetagameHelper.Inst.ShowMapAtEnd();
		MetagameHelper.Inst.EndLevel();
		yield return null;
		if (isLandFinish)
		{
			progression++;
		}
		ScopedPrefs.SetInt("TitleProgression", (int)progression);
		Time.timeScale = 1f;
	}

	private IEnumerator WatchForStartButton()
	{
		ChainOfCommand.Callback touchCallback = (TouchRef touch) =>
		{
			Vector2 normalizedScreenPoint = new Vector2(touch.position.x / (float)PortScreen.width, touch.position.y / (float)PortScreen.height);
			AnimLayer animLayer = tapUI["UI_continue"];
			if (animLayer.KeySprite.Clicked(normalizedScreenPoint, 0.5f, 0.5f))
			{
				StartCoroutine(DoTapped(animLayer));
				pressedStart = true;
				return false;
			}
			StartCoroutine(DoPlayThenPulse(animLayer, 0f));
			return true;
		};
		InputMgr.Inst.onTouchBegin.Subscribe(touchCallback, 10000);
		while (!stopWatchingForStart)
		{
			if (GameInput.GetKeyDown(KeyCode.Return) || GameInput.GetKeyDown((KeyCode)10) || GameInput.GetKeyDown(KeyCode.JoystickButton0) || GameInput.GetKeyDown(KeyCode.RightArrow) || GameInput.GetKeyDown(KeyCode.Alpha1))
			{
				pressedStart = true;
			}
			if (GameInput.GetKeyDown(KeyCode.LeftArrow))
			{
				pressedStart = true;
				pressedStartLeft = true;
			}
			yield return null;
		}
		InputMgr.Inst.onTouchBegin.Unsubscribe(touchCallback);
	}

	private IEnumerator DoHubCompleteNarrationAfterDelay()
	{
		yield return new WaitForSeconds(3f);
		if (cancelHubCompleteNarration)
		{
			yield break;
		}
		SetNarration(string.Empty);
		yield return new WaitForSeconds(0.5f);
		if (!cancelHubCompleteNarration)
		{
			if (progression == TitleProgression.MountainFinished)
			{
				SetNarration(Text.Inst["igcHub4CompleteNext"]);
			}
			else
			{
				SetNarration(Text.Inst["igcHubCompleteNext"]);
			}
		}
	}

	private IEnumerator DoCordyWatchPlanetWithAnim(string animName, float initialDelay)
	{
		Transform cordyFakeRotor = Cordy.Inst.Root.Find("RotorOrigin");
		StartCoroutine(DoRotate(cordyFakeRotor, -179.999f, new Vector3(0f, 1f, 0f), 0.6f, 0f));
		yield return new WaitForSeconds(initialDelay);
		StartCoroutine(DoRotate(cordyFakeRotor, 179.999f, new Vector3(0f, 1f, 0f), 0.6f, 0f));
		Cordy.Inst.GetComponentInChildren<CordyFX>().disableWalkFX = true;
		AnimationPlayer player = Cordy.Inst.Rig.Player;
		ClipState anim = player.GetAnimation<ClipState>(animName);
		player.BlendTo(anim);
		while (anim.GetNormalizedTime() < 1f)
		{
			yield return null;
		}
		player.BlendTo("Move");
	}

	private IEnumerator DoPowerAndRotatePlanet()
	{
		yield return new WaitForSeconds(3f);
		StartCoroutine(DoCordyWatchPlanetWithAnim("dance" + Random.Range(1, 4), 2.1f));
		yield return new WaitForSeconds(0.5f);
		float rotateDegrees = -90f;
		Vector3 rotateAxis = new Vector3(0f, 0f, 1f);
		if (progression == TitleProgression.TotemFinished)
		{
			totemZap.Zap(null);
			yield return new WaitForSeconds(0.1f);
			Transform shield4 = planet.Find("planet_shield4");
			shield4.GetComponent<Renderer>().material.shader = GameScope.FindShader("SilverTree/ShieldGlass2");
			shield4.GetComponent<SpinFX>().enabled = true;
			totemFX.SetActiveRecursively(true);
			yield return new WaitForSeconds(1.9f);
		}
		if (progression == TitleProgression.WindmillFinished)
		{
			windmillZap.Zap(null);
			yield return new WaitForSeconds(0.2f);
			Transform shield5 = planet.Find("planet_shield3");
			shield5.GetComponent<Renderer>().material.shader = GameScope.FindShader("SilverTree/ShieldGlass2");
			shield5.GetComponent<SpinFX>().enabled = true;
			windmillSpin.enabled = true;
			windmillSpin2.enabled = true;
			windmillSpin3.enabled = true;
			yield return new WaitForSeconds(1.8f);
		}
		if (progression == TitleProgression.BalloonFinished)
		{
			balloonZap.Zap(null);
			yield return new WaitForSeconds(0.1f);
			Transform shield6 = planet.Find("planet_shield2");
			shield6.GetComponent<Renderer>().material.shader = GameScope.FindShader("SilverTree/ShieldGlass2");
			shield6.GetComponent<SpinFX>().enabled = true;
			balloonBob1.enabled = true;
			balloonBob2.enabled = true;
			balloonBob3.enabled = true;
			yield return new WaitForSeconds(1.9f);
		}
		if (progression == TitleProgression.MountainFinished)
		{
			mountainZap.Zap(null);
			yield return new WaitForSeconds(0.4f);
			Transform shield7 = planet.Find("planet_shield1");
			shield7.GetComponent<Renderer>().material.shader = GameScope.FindShader("SilverTree/ShieldGlass2");
			shield7.GetComponent<SpinFX>().enabled = true;
			antigravFX.SetActiveRecursively(true);
			antigravSpin.enabled = true;
			antigravSpin2.enabled = true;
			yield return new WaitForSeconds(2.1f);
			rotateDegrees = 0f;
			StartCoroutine(DoTranslate(planet, new Vector3(0f, 90f, 0f), 0.96f, 0f));
			StartCoroutine(DoTranslate(planet.Find("planet_gateUp"), new Vector3(0f, 7f, 0f), 0.92857f, 1f));
			StartCoroutine(DoTranslate(planet.Find("planet_gateBelow"), new Vector3(0f, -7f, 0f), 0.92857f, 1f));
		}
		if (rotateDegrees != 0f)
		{
			StartCoroutine(DoRotate(planet, rotateDegrees, rotateAxis, 0.985f, 0f));
		}
	}

	private IEnumerator DoTranslateFrom(Transform t, Vector3 diff, float oneMinusLerpRate, float initialDelay)
	{
		t.localPosition += diff;
		yield return StartCoroutine(DoTranslate(t, -diff, oneMinusLerpRate, initialDelay));
	}

	private IEnumerator DoTranslate(Transform t, Vector3 diff, float oneMinusLerpRate, float initialDelay)
	{
		if (initialDelay > 0f)
		{
			yield return new WaitForSeconds(initialDelay);
		}
		Vector3 initialPosition = t.localPosition;
		Vector3 targetPosition = initialPosition + diff;
		float amt = 1f;
		Vector3 virtualPos = initialPosition;
		Vector3 prevVirtualPos = virtualPos;
		while (amt > 1E-05f)
		{
			amt *= Mathf.Pow(oneMinusLerpRate, Time.deltaTime * 60f);
			float smoothedAmt = Mathf.Sin(amt * 1.570795f);
			virtualPos = Vector3.Lerp(targetPosition, initialPosition, smoothedAmt);
			t.localPosition += virtualPos - prevVirtualPos;
			prevVirtualPos = virtualPos;
			yield return null;
		}
	}

	private IEnumerator DoRotate(Transform t, float rotateDegrees, Vector3 rotateAxis, float oneMinusLerpRate, float initialDelay)
	{
		if (initialDelay > 0f)
		{
			yield return new WaitForSeconds(initialDelay);
		}
		Quaternion initialRotation = t.localRotation;
		Quaternion targetRotation = initialRotation * Quaternion.AngleAxis(rotateDegrees, rotateAxis);
		float amt = 1f;
		Quaternion virtualRot = initialRotation;
		Quaternion prevVirtualRot = virtualRot;
		while (amt > 0.001f)
		{
			amt *= Mathf.Pow(oneMinusLerpRate, Time.deltaTime * 60f);
			float smoothedAmt = Mathf.Sin(amt * 1.570795f);
			virtualRot = Quaternion.Slerp(targetRotation, initialRotation, smoothedAmt);
			t.localRotation *= Quaternion.Inverse(prevVirtualRot) * virtualRot;
			prevVirtualRot = virtualRot;
			yield return null;
		}
	}

	private IEnumerator DoTranslateAccelerating(Transform t, Vector3 diff, float oneMinusLerpRate, float initialDelay)
	{
		if (initialDelay > 0f)
		{
			yield return new WaitForSeconds(initialDelay);
		}
		Vector3 initialPosition = t.localPosition;
		Vector3 targetPosition = initialPosition + diff;
		float amt = 1f;
		Vector3 virtualPos = initialPosition;
		Vector3 prevVirtualPos = virtualPos;
		while (amt > 1E-05f)
		{
			amt *= Mathf.Pow(oneMinusLerpRate, Time.deltaTime * 60f);
			float smoothedAmt = amt * amt;
			virtualPos = Vector3.Lerp(targetPosition, initialPosition, smoothedAmt);
			t.localPosition += virtualPos - prevVirtualPos;
			prevVirtualPos = virtualPos;
			yield return null;
		}
	}

	private IEnumerator SpinPlanetDown(float initialSpeed, float oneMinusLerpFactor, float fakeFrameRate)
	{
		float deltaTime = 1f / fakeFrameRate;
		initialSpeed *= 60f * deltaTime;
		Transform ring = planet.Find("ring");
		ring.GetComponent<SpinFX>().degreesPerSecond *= -0.5f;
		float time = 0f;
		spindownCancel = false;
		while (!spindownCancel)
		{
			time += deltaTime;
			float amt = (lastSpinDownAmt = Mathf.Pow(oneMinusLerpFactor, time * 60f));
			if (amt <= 0.001f)
			{
				break;
			}
			float smoothedAmt = Mathf.Sin(amt * 1.570795f);
			float angleDelta = smoothedAmt * initialSpeed;
			Vector3 ringPosition = ring.position;
			Quaternion ringRotation = ring.rotation;
			planet.Rotate(Vector3.forward * angleDelta);
			spindownCumuAngle += angleDelta;
			ring.position = ringPosition;
			ring.rotation = ringRotation;
			yield return null;
		}
	}

	private IEnumerator SpinPlanetUp(float finalSpeed, float oneMinusLerpFactor)
	{
		Transform ring = planet.Find("ring");
		ring.GetComponent<SpinFX>().degreesPerSecond *= -0.5f;
		float amt = 1f;
		while (amt > 0.001f)
		{
			amt *= Mathf.Pow(oneMinusLerpFactor, Time.deltaTime * 60f);
			float smoothedAmt = Mathf.Sin(amt * 1.570795f);
			float angleDelta = (1f - smoothedAmt) * finalSpeed;
			Vector3 ringPosition = ring.position;
			Quaternion ringRotation = ring.rotation;
			planet.Rotate(Vector3.forward * angleDelta);
			ring.position = ringPosition;
			ring.rotation = ringRotation;
			yield return null;
		}
		while (true)
		{
			Vector3 ringPosition2 = ring.position;
			Quaternion ringRotation2 = ring.rotation;
			planet.Rotate(Vector3.forward * (finalSpeed * Time.deltaTime * 60f));
			ring.position = ringPosition2;
			ring.rotation = ringRotation2;
			yield return null;
		}
	}

	private IEnumerator DoMoveCordy(float duration, Cordy.InputDirection cordyDir)
	{
		Cordy cordy = Cordy.Inst;
		CordyFX cordyfx = cordy.GetComponentInChildren<CordyFX>();
		cordyfx.disableWalkFX = false;
		float prevTime = Time.time;
		while (Time.time < prevTime + duration)
		{
			cordy.inputDirection = cordyDir;
			yield return null;
		}
	}

	private IEnumerator DoMoveCamera(Vector3 camSpeed, Vector3 camRotateSpeed, float duration, float maxCamUp)
	{
		float camUp = 0f;
		float prevTime = Time.time;
		while (Time.time < prevTime + duration)
		{
			camUp += Time.deltaTime * 1.5f;
			if (camUp > maxCamUp)
			{
				camUp = maxCamUp;
			}
			Transform camt = Camera.main.transform;
			camt.position += camSpeed * (camUp * Time.deltaTime);
			camt.Rotate(camRotateSpeed * camUp * Time.deltaTime);
			yield return null;
		}
	}

	private IEnumerator NotchPlanetAtTotem()
	{
		while (lastSpinDownAmt > 0.01f && !pressedStart)
		{
			yield return null;
		}
		spindownCancel = true;
		float angOff = spindownCumuAngle % 360f;
		if (angOff > 180f)
		{
			angOff -= 360f;
		}
		StartCoroutine(DoRotate(planet, 0f - angOff, Vector3.forward, 0.96f, 0f));
	}

	private IEnumerator DoEnding()
	{
		Cordy cordy = Cordy.Inst;
		CordyFX cordyfx = cordy.GetComponentInChildren<CordyFX>();
		Transform cordyFakeRotor = cordy.Root.Find("RotorOrigin");
		planet.localPosition += new Vector3(0f, 130f, 0f);
		planet.Find("ring").gameObject.SetActiveRecursively(false);
		narration.gameObject.SetActiveRecursively(true);
		narrationOrigin = narration.localPosition;
		SetNarration(string.Empty);
		yield return new WaitForSeconds(3.5f);
		cordyfx.disableWalkFX = true;
		cordy.Rig.SetBaseScreenImage(cordyfx.faces.pullUp);
		StartCoroutine(DoTranslate(planet, new Vector3(0f, -130f, 0f), 0.96f, 0f));
		StartCoroutine(DoRotate(planet, -90f, Vector3.up, 0.96f, 0f));
		totemZap.Zap(null);
		windmillZap.Zap(null);
		balloonZap.Zap(null);
		mountainZap.Zap(null);
		yield return new WaitForSeconds(1f);
		StartCoroutine(DoRotate(cordyFakeRotor, -179.999f, new Vector3(0f, 1f, 0f), 0.4f, 0f));
		cordy.Rig.SetBaseScreenImage(cordyfx.faces.falling);
		SetNarration(Text.Inst[(!DoesPlayerHaveAllStars()) ? "ending1" : "ending5"]);
		StartCoroutine(DoTranslate(planet.Find("planet_gateUp"), new Vector3(0f, 7f, 0f), 0.92857f, 0f));
		StartCoroutine(DoTranslate(planet.Find("planet_gateBelow"), new Vector3(0f, -7f, 0f), 0.92857f, 0f));
		coreFX.SetActiveRecursively(true);
		coronaFX.SetActiveRecursively(true);
		if (!DoesPlayerHaveAllStars())
		{
			superCoronaFX.SetActiveRecursively(false);
		}
		else
		{
			StartCoroutine(AnimateEndingBackgroundColor());
			SceneHelper.Duplicate(confettiPrefab, cordy.Root.position + new Vector3(0f, 8f, 0f)).transform.parent = Camera.main.transform;
		}
		coronaFX.transform.position += new Vector3(0f, -100f, 0f);
		coronaFX.transform.Rotate(Vector3.right * -22f);
		Camera.main.GetComponent<Skybox>().enabled = false;
		Camera.main.farClipPlane += 100f;
		yield return new WaitForSeconds(0.5f);
		cordy.Rig.Player.BlendTo("amazed");
		yield return new WaitForSeconds(2.5f);
		StartCoroutine(DoTranslate(Camera.main.transform, new Vector3(0f, 6f, 0f), 0.98f, 0f));
		StartCoroutine(DoTranslate(coronaFX.transform, new Vector3(0f, 6f, 0f), 0.98f, 0f));
		ParticleEmitter[] componentsInChildren = coreFX.GetComponentsInChildren<ParticleEmitter>();
		foreach (ParticleEmitter emitter in componentsInChildren)
		{
			emitter.emit = false;
		}
		StartCoroutine(DoTranslate(planet.Find("planet_gateUp"), new Vector3(0f, -7f, 0f), 0.92857f, 0f));
		StartCoroutine(DoTranslate(planet.Find("planet_gateBelow"), new Vector3(0f, 7f, 0f), 0.92857f, 0f));
		StartCoroutine(DoRotate(planet, 90f, new Vector3(0f, 1f, 0f), 0.985f, 0f));
		StartCoroutine(DoTranslate(planet, new Vector3(0f, 100f, -200f), 0.99f, 0f));
		StartCoroutine(DoTranslate(coronaFX.transform, new Vector3(0f, 100f, 0f), 0.99f, 0f));
		StartCoroutine(DoRotate(coronaFX.transform, 22f, coronaFX.transform.right, 0.99f, 0f));
		yield return new WaitForSeconds(4f);
		StartCoroutine(SpinPlanetUp(1f, 0.99f));
		innerStuff.SetActiveRecursively(false);
		yield return new WaitForSeconds(4f);
		SetNarration(string.Empty);
		StartCoroutine(DoTranslate(Camera.main.transform, new Vector3(0f, -6f, 0f), 0.98f, 0f));
		StartCoroutine(DoTranslate(coronaFX.transform, new Vector3(0f, -6f, 0f), 0.98f, 0f));
		cordy.Rig.SetBaseScreenImage(cordyfx.faces.walk);
		cordy.Rig.Player.BlendTo("Move");
		yield return new WaitForSeconds(4f);
		SetNarration(Text.Inst[(!DoesPlayerHaveAllStars()) ? "ending2b" : "ending2"]);
		spaceship.gameObject.SetActiveRecursively(true);
		spaceship.Find("booster").gameObject.SetActiveRecursively(false);
		StartCoroutine(DoTranslateFrom(spaceship, new Vector3(0f, -5f, 0f), 0.96f, 0f));
		yield return new WaitForSeconds(0.3f);
		cordy.Rig.Player.BlendTo("amazed");
		yield return new WaitForSeconds(0.3f);
		cordy.Rig.Player.BlendTo("Move");
		yield return new WaitForSeconds(0.4f);
		StartCoroutine(DoRotate(cordyFakeRotor, 179.999f, new Vector3(0f, 1f, 0f), 0.9f, 0f));
		cordy.Rig.Player.BlendTo("getApp");
		yield return new WaitForSeconds(0.5f);
		cordy.Rig.Player.BlendTo("bye");
		StartCoroutine(DoRotate(spaceship.Find("cabinDoor"), 90f, new Vector3(1f, 0f, 0f), 0.975f, 0f));
		yield return new WaitForSeconds(0.75f);
		cordy.Rig.Player.BlendTo("Move");
		yield return new WaitForSeconds(0.75f);
		StartCoroutine(DoRotate(spaceship.Find("hatchDoorL"), -45f, new Vector3(0f, 1f, 0f), 0.985f, 0f));
		StartCoroutine(DoRotate(spaceship.Find("hatchDoorR"), 45f, new Vector3(0f, 1f, 0f), 0.985f, 0f));
		StartCoroutine(DoRotate(cordyFakeRotor, 179.999f, new Vector3(0f, 1f, 0f), 0.55f, 0f));
		yield return new WaitForSeconds(1f);
		cordy.Rig.Player.BlendTo("superJump");
		StartCoroutine(DoTranslate(cordyFakeRotor, new Vector3(0f, 1f, -2f), 0.9f, 0f));
		StartCoroutine(DoTranslate(cordyFakeRotor, new Vector3(0f, -0.9f, 0f), 0.9f, 0.25f));
		yield return new WaitForSeconds(0.5f);
		cordy.Rig.Player.BlendTo("amazed");
		StartCoroutine(DoRotate(cordyFakeRotor, 179.999f, new Vector3(0f, 1f, 0f), 0.4f, 0f));
		yield return new WaitForSeconds(0.5f);
		StartCoroutine(DoRotate(spaceship.Find("cabinDoor"), -90f, new Vector3(1f, 0f, 0f), 0.9f, 0f));
		StartCoroutine(DoRotate(spaceship.Find("hatchDoorL"), 45f, new Vector3(0f, 1f, 0f), 0.9f, 0f));
		StartCoroutine(DoRotate(spaceship.Find("hatchDoorR"), -45f, new Vector3(0f, 1f, 0f), 0.9f, 0f));
		yield return new WaitForSeconds(0.5f);
		if (Jukebox.Inst == null || Jukebox.Inst.IsMusicEnabled)
		{
			rocketSfx.Play();
		}
		yield return new WaitForSeconds(1f);
		Renderer[] componentsInChildren2 = cordy.GetComponentsInChildren<Renderer>();
		foreach (Renderer renderer in componentsInChildren2)
		{
			renderer.enabled = false;
		}
		spaceship.Find("booster").gameObject.SetActiveRecursively(true);
		StartCoroutine(DoTranslateAccelerating(spaceship, new Vector3(0f, 15f, 0f), 0.998f, 0f));
		StartCoroutine(DoTranslate(Camera.main.transform, new Vector3(0f, 6f, 0f), 0.98f, 0f));
		StartCoroutine(DoTranslate(coronaFX.transform, new Vector3(0f, 6f, 0f), 0.98f, 0f));
		StartCoroutine(DoTranslate(Camera.main.transform, new Vector3(0f, 30f, 30f), 0.998f, 0f));
		StartCoroutine(DoTranslate(coronaFX.transform, new Vector3(0f, 0f, 30f), 0.998f, 0f));
		StartCoroutine(DoRotate(coronaFX.transform, -6f, coronaFX.transform.right, 0.998f, 0f));
		yield return new WaitForSeconds(3.5f);
		StartCoroutine(DoTranslateAccelerating(spaceship, new Vector3(0f, 65f, 0f), 0.998f, 0f));
		yield return new WaitForSeconds(0.5f);
		SetNarration(string.Empty);
		yield return new WaitForSeconds(2f);
		spaceship.gameObject.SetActiveRecursively(false);
		SetNarration(Text.Inst[(!DoesPlayerHaveAllStars()) ? "ending3" : "ending6"]);
		yield return new WaitForSeconds(8f);
		SetNarration(Text.Inst[(!DoesPlayerHaveAllStars()) ? "ending4" : "ending7"]);
		yield return new WaitForSeconds(8f);
		SetNarration(string.Empty);
		yield return new WaitForSeconds(4f);
	}

	private IEnumerator DoPreGame()
	{
		Camera.main.farClipPlane += 100f;
		Vector3 startOut = new Vector3(0f, 100f, -200f);
		planet.localPosition += startOut;
		StartCoroutine(DoTranslateFrom(logo.transform, new Vector3(0f, 4f, 8f), 0.98f, 1.5f));
		yield return null;
		yield return null;
		yield return null;
		float frameRate = Mathf.Clamp(1f / Time.deltaTime, 15f, 60f);
		StartCoroutine(SpinPlanetDown(3.72f, 0.993f, frameRate));
		StartCoroutine(NotchPlanetAtTotem());
		yield return new WaitForSeconds(4.5f);
		StartCoroutine(DoTranslate(planet, -startOut, 0.98f, 0f));
		StartCoroutine(DoCordyBlinking());
		Camera.main.farClipPlane -= 100f;
	}

	private IEnumerator DoPostGame()
	{
		Camera.main.farClipPlane += 100f;
		Vector3 startOut = new Vector3(0f, 100f, -200f);
		planet.localPosition += startOut;
		StartCoroutine(SpinPlanetDown(1f, 0.9999f, 60f));
		yield break;
	}

	private IEnumerator DoCordyBlinking()
	{
		Cordy cordy = Cordy.Inst;
		CordyRig cordyRig = cordy.Rig;
		CordyFX cordyfx = cordy.GetComponentInChildren<CordyFX>();
		cordyfx.disableWalkFX = true;
		while (true)
		{
			for (int i = 0; i < 10; i++)
			{
				cordyRig.SetBaseScreenImage(cordyfx.faces.pullUp);
				yield return new WaitForSeconds(2f + Random.value);
				cordyRig.SetBaseScreenImage(cordyfx.faces.walk);
				yield return new WaitForSeconds(0.1f);
				if (Random.value < 0.2f)
				{
					yield return new WaitForSeconds(0.4f);
				}
				cordyRig.SetBaseScreenImage(cordyfx.faces.pullUp);
				yield return new WaitForSeconds(0.2f);
				if (Random.value < 0.5f)
				{
					cordyRig.SetBaseScreenImage(cordyfx.faces.walk);
					yield return new WaitForSeconds(0.1f);
					cordyRig.SetBaseScreenImage(cordyfx.faces.pullUp);
					yield return new WaitForSeconds(0.2f);
				}
			}
			cordyRig.SetBaseScreenImage(cordyfx.faces.walk);
			yield return new WaitForSeconds(0.1f);
			cordyRig.SetBaseScreenImage(cordyfx.faces.falling);
			yield return new WaitForSeconds(0.75f);
		}
	}

	private IEnumerator AnimateEndingBackgroundColor()
	{
		yield return StartCoroutine(AnimateBackgroundColorTo(new Color(0f, 0.1875f, 0.375f), 4f));
		yield return StartCoroutine(AnimateBackgroundColorTo(new Color(1f, 1f, 1f), 1f));
		yield return StartCoroutine(AnimateBackgroundColorTo(new Color(0f, 0.1875f, 0.375f), 2f));
		while (true)
		{
			yield return StartCoroutine(AnimateBackgroundColorTo(new Color(0.25f, 0.25f, 0f), 2f));
			yield return StartCoroutine(AnimateBackgroundColorTo(new Color(0f, 0.1875f, 0.375f), 2f));
			yield return new WaitForSeconds(4f);
		}
	}

	private IEnumerator AnimateBackgroundColorTo(Color to, float duration)
	{
		Color from = Camera.main.backgroundColor;
		float invDuration = 1f / duration;
		float t = 0f;
		while (t < duration)
		{
			t += Time.deltaTime;
			Camera.main.backgroundColor = Color.Lerp(from, to, t * invDuration);
			yield return null;
		}
		Camera.main.backgroundColor = to;
	}

	private bool DoesPlayerHaveAllStars()
	{
		LevelDatabase inst = LevelDatabase.Inst;
		if (inst == null || inst.hubData == null)
		{
			return false;
		}
		int num = 0;
		int num2 = 0;
		int num3 = inst.hubData.Length;
		for (int i = 0; i < num3; i++)
		{
			HubData hubData = inst.hubData[i];
			int num4 = hubData.innerLevels.Length;
			int num5 = 0;
			int num6 = 0;
			for (int j = 0; j < num4; j++)
			{
				string levelName = hubData.innerLevels[j];
				SaveManager.DataV2.LevelRecord levelRecord = SaveManager.Inst.GetLevelRecord(levelName);
				int num7 = (levelRecord.completed ? 1 : 0) + (levelRecord.gearBeated ? 1 : 0) + (levelRecord.timeBeated ? 1 : 0);
				num += num7;
				num5 += num7;
				num2 += 3;
				num6 += 3;
			}
			if (i < 4)
			{
				if (num5 == num6)
				{
					num++;
				}
				num2++;
			}
		}
		return num >= num2;
	}

	private void OverrideRenderQueuesForCorona()
	{
		Renderer[] componentsInChildren = GameObject.Find("prop_titleDecoration").GetComponentsInChildren<Renderer>(true);
		foreach (Renderer renderer in componentsInChildren)
		{
			renderer.sharedMaterial.renderQueue = 1992;
		}
	}

	private void EnableSpinnersInLiteMode()
	{
		SpinFX[] array = (SpinFX[])Object.FindObjectsOfType(typeof(SpinFX));
		foreach (SpinFX spinFX in array)
		{
			spinFX.disableInLiteMode = false;
		}
	}

	private IEnumerator DoPlayThenPulse(AnimLayer tapButton, float initialDelay)
	{
		if (!tapUI.gameObject.active || !tapUI.enabled || tapButton.KeySprite.visible || goingAway || appeared)
		{
			yield break;
		}
		if (initialDelay > 0f)
		{
			yield return new WaitForSeconds(initialDelay);
		}
		if (!goingAway && !appeared)
		{
			appeared = true;
			tapButton.trackOverride = 0;
			tapButton.timeOverride.HasValue = false;
			tapButton.OverridePlay();
			pressStartSfx.volume *= 0.2f;
			pressStartSfx.Play();
			yield return null;
			tapButton.KeySprite.visible = true;
			while (tapButton.timeOverride.Value < tapButton.CurrentTrackLength * 0.5f)
			{
				yield return null;
			}
			tapButton.trackOverride = 2;
			tapButton.timeOverride.HasValue = false;
			tapButton.OverrideLoopForever();
		}
	}

	private IEnumerator DoTapped(AnimLayer tapButton)
	{
		if (tapUI.gameObject.active && tapUI.enabled && tapButton.KeySprite.visible && !goingAway)
		{
			tapButton.trackOverride = 1;
			tapButton.timeOverride.HasValue = false;
			tapButton.OverridePlay();
			yield return null;
			while (tapButton.timeOverride.Value < tapButton.CurrentTrackLength)
			{
				yield return null;
			}
		}
	}

	private IEnumerator DoGoAway(AnimLayer tapButton)
	{
		if (tapUI.gameObject.active && tapUI.enabled && tapButton.KeySprite.visible)
		{
			goingAway = true;
			yield return StartCoroutine(DoTapped(tapButton));
			tapButton.trackOverride = 0;
			tapButton.timeOverride = tapButton.CurrentTrackLength * 0.5f;
			tapButton.OverrideRewind();
			pressedStartSfx.volume *= 0.2f;
			pressedStartSfx.Play();
			yield return null;
			while (tapButton.timeOverride.Value > 0f)
			{
				yield return null;
			}
			tapButton.KeySprite.visible = false;
		}
	}

	private void SetNarration(string text)
	{
		if (text != null && text != string.Empty)
		{
			narration.localPosition = narrationOrigin;
			StartCoroutine(DoTranslateFrom(narration, new Vector3(0f, -120f, 0f), 0.8f, 0f));
			TextField[] componentsInChildren = narration.GetComponentsInChildren<TextField>();
			foreach (TextField textField in componentsInChildren)
			{
				textField.DrawText(text);
				if (textField.color.g < 0.1f)
				{
					textField.GetComponent<Renderer>().sharedMaterial.renderQueue--;
				}
			}
		}
		else
		{
			narration.localPosition = narrationOrigin;
			StartCoroutine(DoTranslate(narration, new Vector3(0f, -120f, 0f), 0.8f, 0f));
		}
	}
}
