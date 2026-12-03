using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cutscene : DynamicDispatcher
{
	[Serializable]
	public class Participant
	{
		public string name;

		public Transform root;

		[NonSerialized]
		public Rig rig;

		[NonSerialized]
		public CordyRig cordyRig;

		[NonSerialized]
		public Anim faceFlash;

		[NonSerialized]
		public bool playedFirstAnim;
	}

	[Serializable]
	public class CharacterAction
	{
		public string participantName;

		public string animName;

		public string facialExpression;

		public Transform turnToFace;

		public bool teleport;

		public Vector3 teleportPos;

		public bool show;

		public bool hide;

		public bool tempHide;

		[NonSerialized]
		public Participant participant;
	}

	[Serializable]
	public class TransitionSettings
	{
		public bool rePopDialog;

		public bool doIris;

		public float irisOutDuration = 0.4f;

		public float irisWaitOnBlackScreenTime = 0.2f;

		public float irisInDuration = 0.4f;
	}

	[Serializable]
	public class DialogScreen
	{
		public string name;

		public float appearTime = 3f;

		public float timeout = 20f;

		public string text = string.Empty;

		public bool tappable;

		public CharacterAction[] characterActions;

		public TransitionSettings transition;

		public bool useCustomCameraAttribs;

		public CordyCamera.Attribs customCameraAttribs;

		public GameObject onStartTarget;

		public string onStartMessage;
	}

	private const int kTrackAppear = 0;

	private const int kTrackPulse = 1;

	private const int kTrackLoop = 2;

	private const int kTrackTap = 3;

	private const int kTrackRelease = 4;

	private const int kTrackVanish = 5;

	private const int kDialogTrackAppear = 0;

	private const int kDialogTrackIdle = 1;

	public Transform dialogPrefab;

	public Transform dialogParent;

	public Vector3 dialogOffset = Vector3.zero;

	public Vector3 dialogScale = Vector3.one;

	public bool autoStart;

	public string goToLevelAtEnd = string.Empty;

	public Anim skipBtnPrefab;

	public float beforeCutsceneWaitDuration;

	public float afterCutsceneWaitDuration = 2f;

	public int forceHUDAtEnd;

	private bool skipped;

	private bool needTextVisible;

	private bool okToUnscale;

	public Participant[] participants;

	public DialogScreen[] screens;

	public Iris irisPrefab;

	public TextField[] textFields;

	private Transform mBase;

	private Transform[] mBubbles;

	private Sprite[] mBubbleSprites;

	private Vector3 tempPos;

	private Iris irisOut;

	private Iris irisIn;

	public event Callback onStart;

	public event Callback onEnd;

	public override IEnumerable<string> ListDynamicEvents()
	{
		if (screens == null)
		{
			yield break;
		}
		int i = 1;
		DialogScreen[] array = screens;
		foreach (DialogScreen screen in array)
		{
			string name = screen.name;
			if (name == string.Empty)
			{
				name = "Screen" + i;
			}
			yield return name;
			i++;
		}
	}

	private void Start()
	{
		if (autoStart)
		{
			Show();
		}
	}

	public void Show(Dispatcher sender)
	{
		UpdateMgr.Inst.StartSequence(null, DoShow());
	}

	public CoroutineHandle Show()
	{
		return UpdateMgr.Inst.StartSequence(null, DoShow());
	}

	private Participant FindParticipant(CharacterAction action)
	{
		Participant[] array = participants;
		foreach (Participant participant in array)
		{
			if (participant.name.Equals(action.participantName, StringComparison.InvariantCultureIgnoreCase))
			{
				return participant;
			}
		}
		return null;
	}

	private IEnumerator CheckConfirmButton(Delegates.Action action)
	{
		while (true)
		{
			if (ButtonMgr.Inst.confirmButton.IsJustPressed || ButtonMgr.Inst.cancelButton.IsJustPressed || skipped)
			{
				action();
			}
			yield return null;
		}
	}

	private IEnumerator CheckSkipButton(Delegates.Action action)
	{
		while (true)
		{
			if (ButtonMgr.Inst.skipButton.IsJustPressed || MetagameHelper.Inst.IsPhaseComplete())
			{
				action();
			}
			yield return null;
		}
	}

	private IEnumerator LockTransformForward(Transform t, Renderer r)
	{
		Vector3 prevScale = t.localScale;
		while (true)
		{
			t.rotation = Quaternion.Slerp(Quaternion.identity, Camera.main.transform.rotation, Mathf.Sin(Time.time * 0.5f) * 0.0625f + 0.5f);
			Vector3 extra = new Vector3(Mathf.Sin(Time.time * 0.45f) * 0.025f, Mathf.Cos(Time.time * 0.6f) * 0.025f, 0f);
			t.position += extra;
			yield return null;
			t.position -= extra;
			if (needTextVisible)
			{
				Bounds bounds = r.bounds;
				Vector3 center = bounds.center;
				Vector3 refWorldPoint = Camera.main.WorldToViewportPoint(center);
				float camLeft = Camera.main.ViewportToWorldPoint(new Vector3(0f, 0.5f, refWorldPoint.z)).x;
				float camRight = Camera.main.ViewportToWorldPoint(new Vector3(1f, 0.5f, refWorldPoint.z)).x;
				float boundsLeft = center.x - bounds.extents.x;
				float boundsRight = center.x + bounds.extents.x;
				float boundsBottom = center.y - bounds.extents.y;
				float boundsTop = center.y + bounds.extents.y;
				if (boundsLeft < camLeft)
				{
					float diff = camLeft + (camRight - camLeft) * 0.125f - boundsLeft;
					boundsLeft += diff;
					boundsRight += diff;
				}
				if (boundsRight > camRight)
				{
					float diff2 = camRight - (camRight - camLeft) * 0.125f - boundsRight;
					boundsLeft += diff2;
					boundsRight += diff2;
				}
				if (boundsLeft < camLeft)
				{
					float desiredWidth = MathUtil.Abs(camRight - camLeft);
					float actualWidth = MathUtil.Abs(bounds.size.x);
					if (actualWidth / desiredWidth > 1.1f)
					{
						t.localScale = new Vector3(t.localScale.x * 0.999f, t.localScale.y, t.localScale.z);
					}
					if (actualWidth / desiredWidth > 1.2f)
					{
						t.localScale = new Vector3(t.localScale.x * 0.999f, t.localScale.y, t.localScale.z);
					}
					if (actualWidth / desiredWidth > 1.3f)
					{
						t.localScale = new Vector3(t.localScale.x * 0.999f, t.localScale.y, t.localScale.z);
					}
					if (actualWidth / desiredWidth > 1.4f)
					{
						t.localScale = new Vector3(t.localScale.x * 0.999f, t.localScale.y, t.localScale.z);
					}
					boundsLeft = camLeft;
					boundsRight = camRight;
				}
				else if (t.localScale.x < prevScale.x)
				{
					t.localScale = new Vector3(t.localScale.x * 1.001001f, t.localScale.y, t.localScale.z);
				}
				Vector3 newCenter = new Vector3((boundsLeft + boundsRight) * 0.5f, (boundsBottom + boundsTop) * 0.5f, center.z);
				Vector3 centerDiff = newCenter - center;
				centerDiff.z = 0f;
				t.position += centerDiff * 0.5f;
			}
			else if (okToUnscale)
			{
				t.localScale = prevScale;
			}
			Transform pointAt = dialogParent;
			if (!pointAt || !mBase || mBubbles == null)
			{
				continue;
			}
			Vector3 a = mBase.position;
			Vector3 b = pointAt.position;
			Vector3 ab = b - a;
			for (int i = 0; i < 3; i++)
			{
				Vector3 pos = mBubbles[i].position;
				float t2 = (pos.y - a.y) / ab.y;
				float x = a.x + ab.x * t2;
				x = (x - b.x) * 2f * (1f - t2) + b.x;
				if (MathUtil.Dist(x, pos.x) > 0.01f && x < float.MaxValue && x > float.MinValue)
				{
					mBubbles[i].position = new Vector3(x, pos.y, a.z);
					mBubbleSprites[i].dirty = true;
				}
			}
		}
	}

	private IEnumerator DoForceDisableInputHack()
	{
		while (true)
		{
			CordyInput.Inst.enabled = false;
			yield return null;
		}
	}

	private IEnumerator DoShow()
	{
		MetagameHelper.Inst.Menu = MetagameHelper.MenuStatus.Cutscene;
		if (onStart != null)
		{
			onStart(this);
		}
		Screen.sleepTimeout = -1;
		Participant[] array = participants;
		foreach (Participant p in array)
		{
			if ((bool)p.root && p.root.name.ToLower() == "fakecordy")
			{
				p.root = Cordy.Inst.Root;
			}
			if ((bool)p.root)
			{
				p.rig = SceneHelper.GetComponentInChildrenIncludingDisabled<Rig>(p.root);
				p.cordyRig = SceneHelper.GetComponentInChildrenIncludingDisabled<CordyRig>(p.root);
				p.faceFlash = SceneHelper.GetComponentInChildrenIncludingDisabled<Anim>(p.root);
			}
		}
		DialogScreen[] array2 = screens;
		foreach (DialogScreen screen in array2)
		{
			CharacterAction[] characterActions = screen.characterActions;
			foreach (CharacterAction action in characterActions)
			{
				action.participant = FindParticipant(action);
				switch (action.facialExpression)
				{
				case ":)":
					action.facialExpression = "idle";
					break;
				case ":D":
					action.facialExpression = "happy";
					break;
				case ":O":
					action.facialExpression = "surprise";
					break;
				case ":(":
					action.facialExpression = "sad";
					break;
				case ":/":
				case ":\\":
					action.facialExpression = "angry";
					break;
				case ":|":
					action.facialExpression = "smug";
					break;
				case ":o":
					action.facialExpression = "worried";
					break;
				default:
					action.facialExpression = action.facialExpression.ToLower();
					break;
				}
			}
		}
		if (!Cordy.Inst.Body.isKinematic)
		{
			Cordy.Inst.Body.velocity = MathUtil.Clamp(Cordy.Inst.Body.velocity, new Vector3(-1f, 0f, -1f), new Vector3(1f, 8f, 1f));
		}
		Cordy.Inst.HiddenVelocity = Vector3.zero;
		Achievement.Inst.PausePop(true);
		CordyInput.Inst.enabled = false;
		CoroutineHandle disableInputCoroutine = UpdateMgr.Inst.StartSequence(base.gameObject, DoForceDisableInputHack());
		bool hudWasVisible = (bool)HUD.Inst && HUD.Inst.IsVisible;
		if (hudWasVisible)
		{
			yield return HUD.Inst.Hide();
		}
		CordyFX fx = Cordy.Inst.GetComponent<CordyFX>();
		fx.disableAllFX = true;
		fx.moveSpeed = 0f;
		fx.LockTurnForward();
		Cordy.Inst.Body.isKinematic = false;
		Cordy.Inst.Body.velocity = Vector3.zero;
		Cordy.Inst.HiddenVelocity = Vector3.zero;
		for (float t = 0f; t < beforeCutsceneWaitDuration; t += Time.deltaTime)
		{
			yield return null;
		}
		yield return null;
		if (base.gameObject == null)
		{
			Cordy.Inst.Rig.ResetRotorTarget();
			fx.disableAllFX = false;
			Achievement.Inst.PausePop(false);
			UpdateMgr.Inst.StopSequence(disableInputCoroutine);
			if (goToLevelAtEnd.Length == 0)
			{
				if (hudWasVisible)
				{
					HUD.Inst.Show();
				}
				CordyInput.Inst.enabled = true;
			}
			MetagameHelper.Inst.Menu = MetagameHelper.MenuStatus.NotInMenu;
			yield break;
		}
		Anim skipBtnAnim = null;
		if (skipBtnPrefab != null && !DeviceInfo.IsTV)
		{
			skipBtnAnim = UnityEngine.Object.Instantiate(skipBtnPrefab) as Anim;
		}
		if (skipBtnAnim != null)
		{
			skipBtnAnim["btn_skip"].KeyTextField.SetMaxWidth(120f);
		}
		UIButtonInfo btn_skip = ((!(skipBtnAnim != null)) ? null : new UIButtonInfo(skipBtnAnim["btn_skip"], 3, 4, 0.1f, 0.3f, 0.2f, 0.4f));
		UIButtonInfo[] buttons = new UIButtonInfo[1] { btn_skip };
		if (skipBtnAnim != null)
		{
			btn_skip.onPressStarted = (Delegates.Action)Delegate.Combine(btn_skip.onPressStarted, (Delegates.Action)(() =>
			{
				Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
			}));
			btn_skip.onPressPaused = (Delegates.Action)Delegate.Combine(btn_skip.onPressPaused, (Delegates.Action)(() =>
			{
				Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
			}));
			btn_skip.onPressConfirmed = (Delegates.Action)Delegate.Combine(btn_skip.onPressConfirmed, (Delegates.Action)(() =>
			{
				Jukebox.Inst.PlaySFX("SFX_CS_ButtonBack");
				skipped = true;
			}));
			skipBtnAnim.PlayTrack(0, 1f, LoopType.Clamp);
		}
		ChainOfCommand.Callback btnTouchCb = UIButtonInfo.MakeTouchCallback(buttons);
		InputMgr.Inst.onTouchBegin.Subscribe(btnTouchCb, 20002, string.Empty);
		bool touched = false;
		ChainOfCommand.Callback touchCb = (TouchRef touchRef) =>
		{
			touched = true;
			return false;
		};
		InputMgr.Inst.onTouchBegin.Subscribe(touchCb, 20001, string.Empty);
		CoroutineHandle buttonCheckCoroutine = UpdateMgr.Inst.StartSequence(base.gameObject, CheckConfirmButton(() =>
		{
			touched = true;
		}));
		CoroutineHandle skipCheckCoroutine = UpdateMgr.Inst.StartSequence(base.gameObject, CheckSkipButton(() =>
		{
			skipped = true;
		}));
		CoroutineHandle lockTransformCoroutine = null;
		string lastVoltAnimName = string.Empty;
		Anim anim = null;
		Transform dialogTransform = null;
		mBase = null;
		mBubbles = null;
		mBubbleSprites = null;
		CordyCamera ccam = Cordy.Inst.GetComponent<CordyCamera>();
		bool pushed = false;
		bool dialogShown = false;
		for (int screenIndex = 0; screenIndex < screens.Length; screenIndex++)
		{
			MetagameHelper.Inst.Menu = MetagameHelper.MenuStatus.Cutscene;
			DialogScreen screen2 = screens[screenIndex];
			touched = false;
			if (dialogShown && (screen2.transition.rePopDialog || screen2.text == string.Empty))
			{
				if (anim != null)
				{
					anim.PlayTrack(0, -1f, LoopType.Clamp);
					while (!anim.AtStart && !skipped)
					{
						yield return null;
						if (touched)
						{
							touched = false;
							break;
						}
					}
				}
				dialogShown = false;
				Jukebox.Inst.PlaySFX("SFX_CS_DialogBubbleOut");
			}
			if (screen2.transition.doIris)
			{
				IrisOutThenIn(screen2.transition.irisOutDuration, screen2.transition.irisWaitOnBlackScreenTime, screen2.transition.irisInDuration);
				for (float t2 = 0f; t2 < screen2.transition.irisOutDuration; t2 += Time.deltaTime)
				{
					yield return null;
					if (touched)
					{
						touched = false;
						if ((bool)irisOut)
						{
							UnityEngine.Object.Destroy(irisOut);
						}
						break;
					}
				}
			}
			if (dialogTransform == null)
			{
				dialogTransform = (Transform)UnityEngine.Object.Instantiate(dialogPrefab);
				if (dialogTransform != null)
				{
					if (dialogParent != null)
					{
						dialogTransform.parent = dialogParent;
					}
					else
					{
						Participant[] array3 = participants;
						foreach (Participant participant in array3)
						{
							if ((bool)participant.rig && !(participant.rig is CordyRig))
							{
								dialogTransform.parent = participant.rig.Root;
								break;
							}
						}
						if (dialogTransform.parent == null)
						{
							dialogTransform.parent = Cordy.Inst.Rig.Root;
						}
					}
					dialogTransform.localPosition = dialogOffset;
					dialogTransform.localRotation = Quaternion.identity;
					dialogTransform.localScale = dialogScale;
					anim = SceneHelper.GetComponentInChildrenIncludingDisabled<Anim>(dialogTransform);
					anim["txt_dialogueSpeech"].KeyTextField.maxLines = 4;
					anim["txt_dialogueSpeech"].KeyTextField.width = 412f;
					anim["txt_dialogueSpeech"].KeyTextField.transform.localPosition += new Vector3(14f, 0f, 0f);
					if (anim != null)
					{
						anim.PlayTrack(0, 0.0001f, LoopType.Clamp);
					}
					lockTransformCoroutine = UpdateMgr.Inst.StartSequence(base.gameObject, LockTransformForward(dialogTransform.GetChild(0), anim.Batch.GetRenderer()));
					mBase = anim["dialogueBase"].transform;
					mBubbles = new Transform[3]
					{
						anim["dialogueBubble1"].transform,
						anim["dialogueBubble2"].transform,
						anim["dialogueBubble3"].transform
					};
					mBubbleSprites = new Sprite[3]
					{
						anim["dialogueBubble1"].KeySprite,
						anim["dialogueBubble2"].KeySprite,
						anim["dialogueBubble3"].KeySprite
					};
				}
			}
			if (pushed)
			{
				ccam.PopAttribs(null);
				pushed = false;
			}
			if (screen2.useCustomCameraAttribs)
			{
				ccam.PushAttribs(null);
				ccam.SetAttrib(screen2.customCameraAttribs);
				pushed = true;
			}
			CharacterAction[] characterActions2 = screen2.characterActions;
			foreach (CharacterAction action2 in characterActions2)
			{
				if (action2.participant == null || action2.participant.root == null)
				{
					continue;
				}
				if (action2.show && !action2.hide)
				{
					if (action2.tempHide)
					{
						TempHide(action2, true);
					}
					SceneHelper.EnableRenderersRecursively(action2.participant.root, true);
				}
				if (action2.hide && !action2.show)
				{
					SceneHelper.EnableRenderersRecursively(action2.participant.root, false);
				}
				if (action2.show && action2.hide)
				{
					SceneHelper.ToggleRenderersRecursively(action2.participant.root);
				}
				if (action2.teleport)
				{
					action2.participant.root.position = action2.teleportPos;
					PlaneBody pb = SceneHelper.GetComponentInChildrenIncludingDisabled<PlaneBody>(action2.participant.root);
					if ((bool)pb)
					{
						pb.ResetPlane();
					}
				}
				if (action2.animName.Length != 0 && (bool)action2.participant.rig)
				{
					if (!action2.participant.playedFirstAnim)
					{
						action2.participant.playedFirstAnim = true;
						action2.participant.root.gameObject.SetActive(true);
						action2.participant.rig.transform.gameObject.SetActive(true);
					}
					action2.participant.rig.Player.BlendTo(action2.animName);
					if (action2.participantName.ToLower() != "cordy")
					{
						lastVoltAnimName = action2.animName;
					}
					if (action2.tempHide)
					{
						yield return null;
						TempHide(action2, false);
					}
				}
				if (action2.facialExpression.Length == 0)
				{
					continue;
				}
				if ((bool)action2.participant.cordyRig)
				{
					switch (action2.facialExpression)
					{
					case "idle":
					case "cheerful":
					case "normal":
						action2.participant.cordyRig.SetFacialExpression(CordyRig.FacialExpression.Cheerful);
						continue;
					case "happy":
					case "veryhappy":
						action2.participant.cordyRig.SetFacialExpression(CordyRig.FacialExpression.VeryHappy);
						continue;
					case "surprise":
					case "surprised":
					case "yelling":
						action2.participant.cordyRig.SetFacialExpression(CordyRig.FacialExpression.Yelling);
						continue;
					case "sad":
						action2.participant.cordyRig.SetFacialExpression(CordyRig.FacialExpression.Sad);
						continue;
					case "angry":
						action2.participant.cordyRig.SetFacialExpression(CordyRig.FacialExpression.Angry);
						continue;
					case "smug":
						action2.participant.cordyRig.SetFacialExpression(CordyRig.FacialExpression.Smug);
						continue;
					case "worried":
						action2.participant.cordyRig.SetFacialExpression(CordyRig.FacialExpression.Worried);
						continue;
					case "blank":
					case "faceless":
						action2.participant.cordyRig.SetFacialExpression(CordyRig.FacialExpression.Faceless);
						continue;
					}
					if ((bool)action2.participant.faceFlash)
					{
						int track = action2.participant.faceFlash.FindTrackIndex(action2.facialExpression);
						if (track != -1)
						{
							action2.participant.faceFlash.PlayTrack(track, 1f, LoopType.Loop);
						}
					}
				}
				else if ((bool)action2.participant.faceFlash)
				{
					int track2 = action2.participant.faceFlash.FindTrackIndex(action2.facialExpression);
					if (track2 != -1)
					{
						action2.participant.faceFlash.PlayTrack(track2, 1f, LoopType.Loop);
					}
				}
			}
			if (screen2.transition.doIris)
			{
				for (float t3 = 0f; t3 < screen2.transition.irisWaitOnBlackScreenTime + screen2.transition.irisInDuration; t3 += Time.deltaTime)
				{
					yield return null;
					if (touched)
					{
						touched = false;
						if ((bool)irisIn)
						{
							UnityEngine.Object.Destroy(irisIn);
						}
						break;
					}
				}
			}
			string name = screen2.name;
			if (name == string.Empty)
			{
				name = "Screen" + (screenIndex + 1);
			}
			Raise(name);
			string localizedText = string.Empty;
			if (screen2.text != string.Empty && !skipped)
			{
				if (anim != null)
				{
					localizedText = Text.Inst[screen2.text];
					anim["txt_dialogueSpeech"].KeyTextField.DrawLocalizedText(string.Empty);
				}
				needTextVisible = true;
				if (!dialogShown)
				{
					if (anim != null)
					{
						anim.PlayTrack(0, 1f, LoopType.Clamp);
						while (!anim.AtEnd && !skipped)
						{
							yield return null;
							if (touched)
							{
								touched = false;
								break;
							}
						}
						anim.PlayTrack(1, 1f, LoopType.Clamp);
					}
					dialogShown = true;
				}
				else if (anim != null)
				{
					anim.PlayTrack(1, 1f, LoopType.Clamp);
				}
				Jukebox.Inst.PlaySFX("SFX_CS_DialogBubbleIn");
				okToUnscale = true;
			}
			bool forceAppear = false;
			float prevAppearRatio = 0f;
			for (float t4 = 0f; t4 < screen2.timeout; t4 += Time.deltaTime)
			{
				MetagameHelper.Inst.Menu = MetagameHelper.MenuStatus.Cutscene;
				float appearRatio = (t4 + Time.deltaTime) * 3.3333333f;
				if (!forceAppear)
				{
					if (prevAppearRatio < 1f && appearRatio > prevAppearRatio)
					{
						if (appearRatio > 1f)
						{
							appearRatio = 1f;
						}
						anim["txt_dialogueSpeech"].KeyTextField.DrawLocalizedText(localizedText.Substring(0, (int)((float)localizedText.Length * appearRatio)));
					}
					prevAppearRatio = appearRatio;
				}
				if (!skipped)
				{
					yield return null;
				}
				CharacterAction[] characterActions3 = screen2.characterActions;
				foreach (CharacterAction action3 in characterActions3)
				{
					if (action3.participant != null && action3.turnToFace != null && (bool)action3.participant.root)
					{
						Transform target = action3.turnToFace;
						Vector3 targetPos = target.position;
						if (target.name == "FakeCordy")
						{
							targetPos = Cordy.Inst.Root.position + target.localPosition;
						}
						Vector3 localDiff = action3.participant.root.InverseTransformDirection(targetPos - action3.participant.root.position);
						localDiff.y = 0f;
						if ((bool)action3.participant.rig)
						{
							action3.participant.rig.SetRotorTarget(Vector3.zero, Quaternion.LookRotation(localDiff));
						}
					}
				}
				EaseRotors();
				if (skipped)
				{
					break;
				}
				if (touched)
				{
					touched = false;
					if (!forceAppear && appearRatio < 1f && screen2.text != string.Empty)
					{
						forceAppear = true;
						anim["txt_dialogueSpeech"].KeyTextField.DrawLocalizedText(Text.Inst[screen2.text]);
					}
					else if (screen2.tappable)
					{
						break;
					}
				}
			}
			if (screen2.text != string.Empty && !skipped)
			{
				anim["txt_dialogueSpeech"].KeyTextField.DrawLocalizedText(Text.Inst[screen2.text]);
			}
			needTextVisible = false;
			okToUnscale = false;
		}
		if (pushed)
		{
			ccam.PopAttribs(null);
			pushed = false;
		}
		Participant[] array4 = participants;
		foreach (Participant participant2 in array4)
		{
			if ((bool)participant2.rig)
			{
				participant2.rig.ResetRotorTarget();
			}
		}
		fx.disableAllFX = false;
		fx.PlayCurrentStateAnim();
		if (skipped && btn_skip != null && !btn_skip.clicked)
		{
			yield return UpdateMgr.Inst.StartSequence(null, btn_skip.DoFakePress());
			yield return WaitTimer.Wait(0.25f);
		}
		if (skipBtnAnim != null)
		{
			skipBtnAnim.PlayTrack(5, 1f, LoopType.Clamp);
		}
		if (anim != null && dialogShown)
		{
			anim.PlayTrack(0, -1f, LoopType.Clamp);
			while (!anim.AtStart && !skipped)
			{
				yield return null;
				EaseRotors();
				if (touched)
				{
					touched = false;
					break;
				}
			}
		}
		if (lockTransformCoroutine != null)
		{
			UpdateMgr.Inst.StopSequence(lockTransformCoroutine);
		}
		if (dialogTransform != null)
		{
			lockTransformCoroutine = null;
			UnityEngine.Object.Destroy(dialogTransform.gameObject);
			dialogTransform = null;
			anim = null;
			mBase = null;
			mBubbles = null;
			mBubbleSprites = null;
		}
		UpdateMgr.Inst.StartSequence(null, EaseVoltRigForAWhile(2f, lastVoltAnimName == "flyFromCordy"));
		for (float t5 = 0f; t5 < afterCutsceneWaitDuration; t5 += Time.deltaTime)
		{
			if (touched || skipped)
			{
				touched = false;
				break;
			}
			yield return null;
		}
		if ((bool)SmashBot.Inst && (bool)SmashBot.Inst.breakerRoot)
		{
			SmashBot.Inst.breakerRoot.gameObject.SetActive(false);
		}
		InputMgr.Inst.onTouchBegin.Unsubscribe(touchCb);
		InputMgr.Inst.onTouchBegin.Unsubscribe(btnTouchCb);
		UpdateMgr.Inst.StopSequence(skipCheckCoroutine);
		UpdateMgr.Inst.StopSequence(buttonCheckCoroutine);
		if (goToLevelAtEnd.Length == 0)
		{
			if ((hudWasVisible && forceHUDAtEnd == 0) || (forceHUDAtEnd == 1 && (bool)HUD.Inst))
			{
				HUD.Inst.Show();
			}
			CordyInput.Inst.enabled = true;
		}
		UpdateMgr.Inst.StopSequence(disableInputCoroutine);
		if (skipBtnAnim != null)
		{
			while (!skipBtnAnim.AtEnd)
			{
				yield return null;
			}
			UnityEngine.Object.Destroy(skipBtnAnim.gameObject);
		}
		Achievement.Inst.PausePop(false);
		MetagameHelper.Inst.Menu = MetagameHelper.MenuStatus.NotInMenu;
		Options.Inst.ApplySettingsToScreen();
		if (onEnd != null)
		{
			onEnd(this);
		}
		if (goToLevelAtEnd.Length != 0)
		{
			irisOut = UnityEngine.Object.Instantiate(irisPrefab) as Iris;
			irisOut.type = IrisType.TransitionOut;
			irisOut.duration = 0.5f;
			irisOut.waitAfterFrames = 4f;
			yield return WaitTimer.Wait(irisOut.duration);
			MetagameHelper.LoadLevel(goToLevelAtEnd);
		}
	}

	private void EaseRotors()
	{
		Participant[] array = participants;
		foreach (Participant participant in array)
		{
			if ((bool)participant.rig && !(participant.rig is CordyRig))
			{
				participant.rig.EaseRotor();
			}
		}
	}

	private IEnumerator EaseVoltRigForAWhile(float duration, bool hideAfterward)
	{
		for (float t = 0f; t < duration; t += Time.deltaTime)
		{
			EaseRotors();
			yield return null;
		}
		Participant[] array = participants;
		foreach (Participant participant in array)
		{
			if ((bool)participant.rig && !(participant.rig is CordyRig))
			{
				participant.rig.SnapToTarget();
			}
		}
		if (!hideAfterward)
		{
			yield break;
		}
		Participant[] array2 = participants;
		foreach (Participant participant2 in array2)
		{
			if ((bool)participant2.root && (bool)participant2.rig && !(participant2.rig is CordyRig))
			{
				SceneHelper.EnableRenderersRecursively(participant2.root, false);
			}
		}
	}

	private void TempHide(CharacterAction ca, bool bHide)
	{
		if (bHide)
		{
			tempPos = ca.participant.root.position;
			ca.participant.root.position = new Vector3(-500f, -500f, -500f);
		}
		else
		{
			ca.participant.root.position = tempPos;
		}
	}

	private void IrisOutThenIn(float irisOutDuration, float irisWaitOnBlackScreenTime, float irisInDuration)
	{
		irisOut = UnityEngine.Object.Instantiate(irisPrefab) as Iris;
		irisOut.type = IrisType.TransitionOut;
		irisOut.duration = irisOutDuration;
		irisOut.waitAfterFrames = 4f;
		irisIn = UnityEngine.Object.Instantiate(irisPrefab) as Iris;
		irisIn.type = IrisType.TransitionIn;
		irisIn.duration = irisInDuration;
		irisIn.waitBeforeVisible = irisOutDuration;
		irisIn.waitBefore = irisWaitOnBlackScreenTime;
	}
}
