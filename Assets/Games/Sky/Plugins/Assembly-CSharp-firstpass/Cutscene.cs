using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cutscene : DynamicDispatcher
{
	[Serializable]
	public class CharacterActions
	{
		public string animName;

		public Transform turnToFace;

		public bool teleport;

		public float teleportXPos;
	}

	[Serializable]
	public class CordyActions : CharacterActions
	{
		public string facialExpression;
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

		public CordyActions cordyActions;

		public CharacterActions voltActions;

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

	private bool skipped;

	private bool needTextVisible;

	private bool okToUnscale;

	public DialogScreen[] screens;

	public Iris irisPrefab;

	public TextField[] textFields;

	private Iris irisOut;

	private Iris irisIn;

	public event Callback onStart;

	public event Callback onEnd;

	public override IEnumerable<string> ListDynamicEvents()
	{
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

	private IEnumerator Start()
	{
		if (autoStart)
		{
			yield return WaitTimer.Wait(4f);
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
			if (ButtonMgr.Inst.skipButton.IsJustPressed)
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
				float camBottom = Camera.main.ViewportToWorldPoint(new Vector3(0.5f, 0f, refWorldPoint.z)).y;
				float camTop = Camera.main.ViewportToWorldPoint(new Vector3(0.5f, 1f, refWorldPoint.z)).y;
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
				if (boundsBottom < camBottom)
				{
					float diff3 = camBottom + (camTop - camBottom) * 0.125f - boundsBottom;
					boundsBottom += diff3;
					boundsTop += diff3;
				}
				if (boundsTop > camTop)
				{
					float diff4 = camTop - (camTop - camBottom) * 0.125f - boundsTop;
					boundsBottom += diff4;
					boundsTop += diff4;
				}
				if (boundsBottom < camBottom)
				{
					boundsBottom = camBottom;
					boundsTop = camTop;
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
		}
	}

	private IEnumerator DoPauseTimer()
	{
		while (true)
		{
			CordyStatus.Inst.EraseCountingTime(Time.deltaTime);
			yield return null;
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
		CoroutineHandle pauseTimerCoroutine = UpdateMgr.Inst.StartSequence(base.gameObject, DoPauseTimer());
		Volt.Inst.DisableVolt(4f);
		if (!Cordy.Inst.Body.isKinematic)
		{
			Cordy.Inst.Body.velocity = MathUtil.Clamp(Cordy.Inst.Body.velocity, new Vector3(-1f, 0f, -1f), new Vector3(1f, 8f, 1f));
		}
		Cordy.Inst.HiddenVelocity = Vector3.zero;
		Achievement.Inst.PausePop(true);
		CordyInput.Inst.enabled = false;
		CoroutineHandle disableInputCoroutine = UpdateMgr.Inst.StartSequence(base.gameObject, DoForceDisableInputHack());
		bool hudWasVisible = HUD.Inst.IsVisible;
		if (hudWasVisible)
		{
			yield return HUD.Inst.Hide();
		}
		CordyFX fx = Cordy.Inst.GetComponent<CordyFX>();
		fx.disableAllFX = true;
		fx.moveSpeed = 0f;
		Cordy.Inst.Body.isKinematic = false;
		Cordy.Inst.Body.velocity = Vector3.zero;
		Cordy.Inst.HiddenVelocity = Vector3.zero;
		for (float t = 0f; t < beforeCutsceneWaitDuration; t += Time.deltaTime)
		{
			yield return null;
		}
		while (!Volt.Inst.IsClear)
		{
			yield return null;
		}
		Volt.Inst.Root.position = Cordy.Inst.Root.position + new Vector3(1f, 1f, 0f);
		Volt.Inst.Root.parent = Cordy.Inst.Root;
		SceneHelper.EnableRenderersRecursively(Volt.Inst, false);
		bool voltOn = false;
		yield return null;
		if (base.gameObject == null)
		{
			SceneHelper.EnableRenderersRecursively(Volt.Inst, true);
			Volt.Inst.Root.parent = null;
			Cordy.Inst.Rig.ResetRotorTarget();
			Volt.Inst.Rig.ResetRotorTarget();
			fx.disableAllFX = false;
			Volt.Inst.EnableVolt();
			Achievement.Inst.PausePop(false);
			UpdateMgr.Inst.StopSequence(pauseTimerCoroutine);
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
		if (skipBtnPrefab != null)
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
		CordyCamera ccam = Cordy.Inst.GetComponent<CordyCamera>();
		bool pushed = false;
		bool dialogShown = false;
		for (int screenIndex = 0; screenIndex < screens.Length; screenIndex++)
		{
			MetagameHelper.Inst.Menu = MetagameHelper.MenuStatus.Cutscene;
			DialogScreen screen = screens[screenIndex];
			touched = false;
			if (dialogShown && (screen.transition.rePopDialog || screen.text == string.Empty))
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
			if (screen.transition.doIris)
			{
				IrisOutThenIn(screen.transition.irisOutDuration, screen.transition.irisWaitOnBlackScreenTime, screen.transition.irisInDuration);
				for (float t2 = 0f; t2 < screen.transition.irisOutDuration; t2 += Time.deltaTime)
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
						dialogTransform.parent = Volt.Inst.Rig.Root;
					}
					dialogTransform.localPosition = dialogOffset;
					dialogTransform.localRotation = Quaternion.identity;
					dialogTransform.localScale = dialogScale;
					anim = SceneHelper.FastGetComponentInChildren<Anim>(dialogTransform);
					anim["txt_dialogueSpeech"].KeyTextField.maxLines = 4;
					anim["txt_dialogueSpeech"].KeyTextField.width = 440f;
					if (Text.Inst.currentLanguage == Language.Japanese)
					{
						anim["txt_dialogueSpeech"].KeyTextField.transform.localPosition += new Vector3(5f, 12f, 0f);
					}
					if (anim != null)
					{
						anim.PlayTrack(0, 0.0001f, LoopType.Clamp);
					}
					lockTransformCoroutine = UpdateMgr.Inst.StartSequence(base.gameObject, LockTransformForward(dialogTransform.GetChild(0), anim.Batch.GetRenderer()));
				}
			}
			if (pushed)
			{
				ccam.PopAttribs(null);
				pushed = false;
			}
			if (screen.useCustomCameraAttribs)
			{
				ccam.PushAttribs(null);
				ccam.SetAttrib(screen.customCameraAttribs);
				pushed = true;
			}
			if (screen.transition.doIris)
			{
				for (float t3 = 0f; t3 < screen.transition.irisWaitOnBlackScreenTime + screen.transition.irisInDuration; t3 += Time.deltaTime)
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
			if (screen.cordyActions.animName != string.Empty && !skipped)
			{
				Cordy.Inst.Rig.Player.BlendTo(screen.cordyActions.animName);
			}
			if (screen.voltActions.animName != string.Empty)
			{
				lastVoltAnimName = screen.voltActions.animName;
				Volt.Inst.Rig.Player.BlendTo(screen.voltActions.animName);
				if (!voltOn)
				{
					yield return null;
					voltOn = true;
					SceneHelper.EnableRenderersRecursively(Volt.Inst, true);
				}
			}
			if (screen.cordyActions.teleport)
			{
				Cordy.Inst.Root.position = new Vector3(screen.cordyActions.teleportXPos, Cordy.Inst.Root.position.y, Cordy.Inst.Root.position.z);
			}
			if (screen.voltActions.teleport)
			{
				Volt.Inst.Root.position = new Vector3(screen.voltActions.teleportXPos, Volt.Inst.Root.position.y, Volt.Inst.Root.position.z);
			}
			string name = screen.name;
			if (name == string.Empty)
			{
				name = "Screen" + (screenIndex + 1);
			}
			Raise(name);
			if (screen.cordyActions.facialExpression != string.Empty)
			{
				switch (screen.cordyActions.facialExpression)
				{
				case ":)":
					Cordy.Inst.Rig.SetBaseScreenImage(fx.faces.walk);
					break;
				case ":|":
					Cordy.Inst.Rig.SetBaseScreenImage(fx.faces.run);
					break;
				case ":(":
					Cordy.Inst.Rig.SetBaseScreenImage(fx.faces.pullUp);
					break;
				case ":o":
				case ":O":
					Cordy.Inst.Rig.SetBaseScreenImage(fx.faces.falling);
					break;
				}
			}
			string localizedText = string.Empty;
			if (screen.text != string.Empty && !skipped)
			{
				if (anim != null)
				{
					localizedText = Text.Inst[screen.text];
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
					Jukebox.Inst.PlaySFX("SFX_CS_DialogBubbleIn");
				}
				else if (anim != null)
				{
					anim.PlayTrack(1, 1f, LoopType.Clamp);
				}
				okToUnscale = true;
			}
			bool forceAppear = false;
			float prevAppearRatio = 0f;
			for (float t4 = 0f; t4 < screen.timeout; t4 += Time.deltaTime)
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
				if (screen.cordyActions.turnToFace != null)
				{
					Transform target = screen.cordyActions.turnToFace;
					Vector3 targetPos = target.position;
					if (target.name == "FakeVolt")
					{
						targetPos = Volt.Inst.Root.position + target.localPosition;
					}
					Vector3 localDiff = Cordy.Inst.Root.InverseTransformDirection(targetPos - Cordy.Inst.Root.position);
					localDiff.y = 0f;
					Cordy.Inst.Rig.SetRotorTarget(Vector3.zero, Quaternion.LookRotation(localDiff));
				}
				if (screen.voltActions.turnToFace != null)
				{
					Transform target2 = screen.voltActions.turnToFace;
					Vector3 targetPos2 = target2.position;
					if (target2.name == "FakeCordy")
					{
						targetPos2 = Cordy.Inst.Root.position + target2.localPosition;
					}
					Vector3 localDiff2 = Volt.Inst.Root.InverseTransformDirection(targetPos2 - Volt.Inst.Root.position);
					Volt.Inst.Rig.SetRotorTarget(Vector3.zero, Quaternion.LookRotation(localDiff2));
				}
				Volt.Inst.Rig.EaseRotor();
				if (skipped)
				{
					break;
				}
				if (touched)
				{
					touched = false;
					if (forceAppear || !(appearRatio < 1f) || !(screen.text != string.Empty))
					{
						break;
					}
					forceAppear = true;
					anim["txt_dialogueSpeech"].KeyTextField.DrawLocalizedText(Text.Inst[screen.text]);
				}
			}
			if (screen.text != string.Empty && !skipped)
			{
				anim["txt_dialogueSpeech"].KeyTextField.DrawLocalizedText(Text.Inst[screen.text]);
			}
			needTextVisible = false;
			okToUnscale = false;
		}
		if (pushed)
		{
			ccam.PopAttribs(null);
			pushed = false;
		}
		Volt.Inst.Root.parent = null;
		Cordy.Inst.Rig.ResetRotorTarget();
		Volt.Inst.Rig.ResetRotorTarget();
		fx.disableAllFX = false;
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
				Volt.Inst.Rig.EaseRotor();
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
		InputMgr.Inst.onTouchBegin.Unsubscribe(touchCb);
		InputMgr.Inst.onTouchBegin.Unsubscribe(btnTouchCb);
		UpdateMgr.Inst.StopSequence(skipCheckCoroutine);
		UpdateMgr.Inst.StopSequence(buttonCheckCoroutine);
		if (goToLevelAtEnd.Length == 0)
		{
			if (hudWasVisible)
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
		UpdateMgr.Inst.StopSequence(pauseTimerCoroutine);
		Volt.Inst.EnableVolt();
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
			GameScope.LoadLevel(goToLevelAtEnd);
		}
	}

	private IEnumerator EaseVoltRigForAWhile(float duration, bool hideAfterward)
	{
		for (float t = 0f; t < duration; t += Time.deltaTime)
		{
			Volt.Inst.Rig.EaseRotor();
			yield return null;
		}
		Volt.Inst.Rig.SnapToTarget();
		if (hideAfterward)
		{
			SceneHelper.EnableRenderersRecursively(Volt.Inst, false);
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
