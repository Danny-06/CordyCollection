using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HintBot : Dispatcher, SpendTarget
{
	private const int kTrackAppear = 0;

	private const int kTrackPulse = 1;

	private const int kTrackLoop = 2;

	private const int kTrackTap = 3;

	private const int kTrackRelease = 4;

	private const int kTrackVanish = 5;

	public DemoRecorder[] recordings;

	public bool randomizeRecordings;

	public Transform[] preserveRoots;

	private Transform[] preserveRootTemplates;

	private Transform[] preserveRootTemps;

	private List<Transform> preserveTransformsToReEnable;

	public Transform[] hideRoots;

	public int tippyID;

	public string textKey = "hintbotGeneric";

	public string textKeySubsequent = "hintbotGenericSubsequent";

	public string textKeyAfter = "hintbotAfter";

	public Iris irisPrefab;

	public Anim skipBtnPrefab;

	private bool alreadyShown;

	private int recordingIndex = -1;

	private CordyRig hintbotRig;

	private CordyRig cordyRig;

	private DialogFX dialog;

	private bool demoActive;

	private float demoEndedTime;

	private bool gotDeactivate;

	public static bool hintbotActive;

	public event Callback onHintPreStart;

	public event Callback onHintStart;

	public event Callback onHintEnd;

	void SpendTarget.OnSpendButton()
	{
		UpdateMgr.Inst.StartSequence(null, DoShowHint());
	}

	bool SpendTarget.CanPay()
	{
		if (!this || !base.enabled || !base.gameObject || !base.gameObject.activeInHierarchy)
		{
			return false;
		}
		if (!Cordy.Inst.IsGrounded)
		{
			return false;
		}
		return true;
	}

	SpendTargetType SpendTarget.GetSpendType()
	{
		return SpendTargetType.GetHint;
	}

	public void HintActivate(Dispatcher sender)
	{
		if (demoActive)
		{
			return;
		}
		if ((bool)dialog)
		{
			dialog.Enable(this);
		}
		if (alreadyShown && Time.time > demoEndedTime + 2f)
		{
			TextField componentInChildrenIncludingDisabled = SceneHelper.GetComponentInChildrenIncludingDisabled<TextField>(base.transform);
			if ((bool)componentInChildrenIncludingDisabled)
			{
				string text = Text.Inst[textKeySubsequent];
				if (text.Length != 0)
				{
					componentInChildrenIncludingDisabled.dontLocalize = true;
					componentInChildrenIncludingDisabled.text = text;
					componentInChildrenIncludingDisabled.DrawLocalizedText(text);
				}
			}
		}
		if ((bool)CordyInput.Inst)
		{
			CordyInput.Inst.PushSpendTarget(this);
		}
		hintbotRig.Player.BlendTo("talkToVolt");
	}

	public void HintDeactivate(Dispatcher sender)
	{
		gotDeactivate = true;
		if (demoActive)
		{
			return;
		}
		if ((bool)dialog)
		{
			dialog.Disable(this);
		}
		if ((bool)CordyInput.Inst)
		{
			CordyInput.Inst.PopSpendTarget(this);
		}
		if (alreadyShown)
		{
			hintbotRig.Player.BlendTo("bye");
			if ((bool)UpdateMgr.Inst)
			{
				UpdateMgr.Inst.StartSequence(base.gameObject, DoCheckStopWaving());
			}
		}
		else
		{
			hintbotRig.Player.BlendTo("Move");
		}
	}

	private void OnEnable()
	{
		if ((bool)hintbotRig)
		{
			hintbotRig.Player.BlendTo("Move");
		}
		if (preserveTransformsToReEnable == null)
		{
			preserveTransformsToReEnable = new List<Transform>();
		}
	}

	private void OnDisable()
	{
		if ((bool)hintbotRig)
		{
			hintbotRig.Player.BlendTo("Move");
		}
	}

	private IEnumerator DoCheckStopWaving()
	{
		bool cordyIsOnRight = cordyRig.Root.position.x > hintbotRig.Root.position.x;
		while (!demoActive)
		{
			float xFacing = cordyRig.Root.forward.x;
			if ((!cordyIsOnRight) ? (xFacing > 0.0001f) : (xFacing < -0.0001f))
			{
				break;
			}
			yield return null;
		}
		hintbotRig.Player.BlendTo("Move");
	}

	private IEnumerator DoShowHint()
	{
		hintbotActive = true;
		if (onHintPreStart != null)
		{
			onHintPreStart(this);
		}
		if (recordings.Length != 0)
		{
			if (randomizeRecordings)
			{
				if (recordings.Length == 1)
				{
					recordingIndex = 0;
				}
				else
				{
					int prevIndex = recordingIndex;
					while (prevIndex == recordingIndex)
					{
						recordingIndex = UnityEngine.Random.Range(0, recordings.Length);
					}
				}
			}
			else
			{
				recordingIndex++;
				if (recordingIndex == recordings.Length)
				{
					recordingIndex = 0;
				}
			}
			GameStatus.Inst.Freeze();
			HintDeactivate(this);
			demoActive = true;
			gotDeactivate = false;
			Achievement.Inst.HandleTippyChecklist(tippyID);
			CordyFX fx = Cordy.Inst.GetComponent<CordyFX>();
			if ((Cordy.Inst.Root.position - base.transform.position).sqrMagnitude < 0.7f)
			{
				CordyInput.Inst.DisableInput(this);
				Cordy.Inst.RequestController<CordyFreefall>();
				Cordy.Inst.Body.velocity = new Vector3(-8f, 5.5f, 0f);
				for (float t = 0f; t < 0.3f || !Cordy.Inst.IsGrounded; t += Time.deltaTime)
				{
					yield return null;
				}
				fx.moveSpeed = 0f;
				fx.ResetMoveSpeedEasing();
				Cordy.Inst.ClearVelocity();
				for (float t2 = 0f; t2 < 0.2f; t2 += Time.deltaTime)
				{
					yield return null;
				}
				CordyInput.Inst.EnableInput(this);
			}
			if ((bool)dialog)
			{
				dialog.Disable(this);
				dialog.gameObject.SetActive(false);
			}
			fx.moveSpeed = 0f;
			fx.ResetMoveSpeedEasing();
			Cordy.Inst.ClearVelocity();
			PlanarStream.DisableAutomaticDespawn(hintbotRig.transform);
			Vector3 cordyOrigPos = Cordy.Inst.Root.position;
			Quaternion cordyOrigRot = Cordy.Inst.Root.rotation;
			SwapRigs(hintbotRig, cordyRig);
			Vector3 hintbotOrigPos = Cordy.Inst.Root.position;
			Quaternion hintbotOrigRot = Cordy.Inst.Root.rotation;
			Cordy.Inst.ResetPlane();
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
				}));
				skipBtnAnim.PlayTrack(0, 1f, LoopType.Clamp);
			}
			ChainOfCommand.Callback btnTouchCb = UIButtonInfo.MakeTouchCallback(buttons);
			InputMgr.Inst.onTouchBegin.Subscribe(btnTouchCb, 20002, string.Empty);
			PreserveRoots();
			if (onHintStart != null)
			{
				onHintStart(this);
			}
			DemoRecorder dr = recordings[recordingIndex];
			dr.StartPlaying();
			while (!dr.AtOrNearEnd(0.4f))
			{
				yield return null;
				if (btn_skip != null && btn_skip.clicked)
				{
					break;
				}
			}
			if ((bool)irisPrefab)
			{
				Iris irisOut = UnityEngine.Object.Instantiate(irisPrefab) as Iris;
				irisOut.type = IrisType.TransitionOut;
				irisOut.duration = 0.4f;
				irisOut.waitAfterFrames = 4f;
			}
			InputMgr.Inst.onTouchBegin.Unsubscribe(btnTouchCb);
			if ((bool)skipBtnAnim)
			{
				skipBtnAnim.PlayTrack(5, 1f, LoopType.Clamp);
			}
			if (btn_skip != null && btn_skip.clicked)
			{
				for (float t3 = 0f; t3 < 0.4f; t3 += Time.deltaTime)
				{
					yield return null;
				}
				dr.StopPlaying();
			}
			else
			{
				while (!dr.AtEnd)
				{
					yield return null;
				}
			}
			demoActive = false;
			demoEndedTime = Time.time;
			fx.disableAllFX = true;
			fx.moveSpeed = 0f;
			fx.ResetMoveSpeedEasing();
			Cordy.Inst.ClearVelocity();
			Cordy.Inst.Root.position = hintbotOrigPos;
			Cordy.Inst.Root.rotation = hintbotOrigRot;
			Cordy.Inst.Rig.Player.BlendTo("Move");
			SwapRigs(hintbotRig, cordyRig);
			Cordy.Inst.Root.position = cordyOrigPos;
			Cordy.Inst.Root.rotation = cordyOrigRot;
			Cordy.Inst.ResetPlane();
			PlanarStream.ReEnableAutomaticDespawn(hintbotRig.transform);
			if ((bool)irisPrefab)
			{
				yield return null;
				yield return null;
				yield return null;
				Iris irisIn = UnityEngine.Object.Instantiate(irisPrefab) as Iris;
				irisIn.type = IrisType.TransitionIn;
				irisIn.duration = 0.4f;
			}
			CordyCamera.Inst.ResetEasing();
			if ((bool)dialog)
			{
				dialog.Enable(this);
			}
			for (int i = 0; i < 10; i++)
			{
				Cordy.Inst.Root.position = cordyOrigPos;
				Cordy.Inst.Root.rotation = cordyOrigRot;
				Cordy.Inst.ClearVelocity();
				Cordy.Inst.Rig.Player.BlendTo("Move");
				yield return null;
			}
			fx.disableAllFX = false;
			GameStatus.Inst.Thaw();
			GameStatus.Inst.levelTime = Mathf.Floor(GameStatus.Inst.levelTime);
			if ((bool)skipBtnAnim)
			{
				UnityEngine.Object.Destroy(skipBtnAnim.gameObject);
			}
			RestoreRoots();
			if (!gotDeactivate)
			{
				HintActivate(this);
			}
		}
		if (onHintEnd != null)
		{
			onHintEnd(this);
		}
		alreadyShown = true;
		TextField textField = SceneHelper.GetComponentInChildrenIncludingDisabled<TextField>(base.transform);
		if ((bool)textField)
		{
			string text = Text.Inst[textKeyAfter];
			if (text.Length != 0)
			{
				textField.dontLocalize = true;
				textField.text = text;
				textField.DrawLocalizedText(text);
			}
		}
		hintbotActive = false;
	}

	private static void SwapRigs(CordyRig a, CordyRig b)
	{
		Vector3 position = a.Root.parent.parent.parent.position;
		Vector3 position2 = b.Root.parent.parent.parent.position;
		a.Root.parent.parent.parent.position = position2;
		b.Root.parent.parent.parent.position = position;
		Material sharedMaterial = a.body.sharedMaterial;
		Material sharedMaterial2 = b.body.sharedMaterial;
		a.body.sharedMaterial = sharedMaterial2;
		b.body.sharedMaterial = sharedMaterial;
		Material sharedMaterial3 = a.screen.sharedMaterial;
		Material sharedMaterial4 = b.screen.sharedMaterial;
		a.screen.sharedMaterial = sharedMaterial4;
		b.screen.sharedMaterial = sharedMaterial3;
		List<Transform> list = new List<Transform>();
		List<Transform> list2 = new List<Transform>();
		foreach (Transform item in a.headJoint)
		{
			if (item.gameObject.name.StartsWith("cos_"))
			{
				list.Add(item);
			}
		}
		foreach (Transform item2 in b.headJoint)
		{
			if (item2.gameObject.name.StartsWith("cos_"))
			{
				list2.Add(item2);
			}
		}
		int count = list.Count;
		for (int i = 0; i < count; i++)
		{
			Transform transform3 = list[i];
			Vector3 localPosition = transform3.localPosition;
			Quaternion localRotation = transform3.localRotation;
			Vector3 localScale = transform3.localScale;
			transform3.parent = b.headJoint;
			transform3.localPosition = localPosition;
			transform3.localRotation = localRotation;
			transform3.localScale = localScale;
		}
		int count2 = list2.Count;
		for (int j = 0; j < count2; j++)
		{
			Transform transform4 = list2[j];
			Vector3 localPosition2 = transform4.localPosition;
			Quaternion localRotation2 = transform4.localRotation;
			Vector3 localScale2 = transform4.localScale;
			transform4.parent = a.headJoint;
			transform4.localPosition = localPosition2;
			transform4.localRotation = localRotation2;
			transform4.localScale = localScale2;
		}
		Transform transform5 = a.Root.Find("root/waist/mesh_gear2");
		Transform transform6 = b.Root.Find("root/waist/mesh_gear2");
		if ((bool)transform5)
		{
			Transform transform7 = transform5;
			Vector3 localPosition3 = transform7.localPosition;
			Quaternion localRotation3 = transform7.localRotation;
			Vector3 localScale3 = transform7.localScale;
			transform7.parent = b.Root.Find("root/waist");
			transform7.localPosition = localPosition3;
			transform7.localRotation = localRotation3;
			transform7.localScale = localScale3;
		}
		if ((bool)transform6)
		{
			Transform transform8 = transform6;
			Vector3 localPosition4 = transform8.localPosition;
			Quaternion localRotation4 = transform8.localRotation;
			Vector3 localScale4 = transform8.localScale;
			transform8.parent = a.Root.Find("root/waist");
			transform8.localPosition = localPosition4;
			transform8.localRotation = localRotation4;
			transform8.localScale = localScale4;
		}
		Anim anim = SceneHelper.FastGetComponentInChildren<Anim>(a.Root);
		Anim anim2 = SceneHelper.FastGetComponentInChildren<Anim>(b.Root);
		Transform transform9 = ((!anim) ? null : anim.transform.parent);
		Transform transform10 = ((!anim2) ? null : anim2.transform.parent);
		if ((bool)transform9 && (bool)transform10)
		{
			Transform parent = transform9.parent;
			Transform parent2 = transform10.parent;
			Vector3 localPosition5 = transform9.localPosition;
			Vector3 localPosition6 = transform10.localPosition;
			Quaternion localRotation5 = transform9.localRotation;
			Quaternion localRotation6 = transform10.localRotation;
			transform9.parent = parent2;
			transform10.parent = parent;
			transform9.localPosition = localPosition5;
			transform10.localPosition = localPosition6;
			transform9.localRotation = localRotation5;
			transform10.localRotation = localRotation6;
		}
	}

	private void PreserveRoots()
	{
		preserveTransformsToReEnable.Clear();
		for (int i = 0; i < hideRoots.Length; i++)
		{
			if (!hideRoots[i])
			{
				continue;
			}
			Transform[] componentsInChildren = hideRoots[i].GetComponentsInChildren<Transform>();
			foreach (Transform transform in componentsInChildren)
			{
				if (transform.gameObject.activeInHierarchy && transform != hideRoots[i])
				{
					preserveTransformsToReEnable.Add(transform);
				}
			}
			PlanarStream.DisableAutomaticDespawn(hideRoots[i], false);
		}
		if (preserveRootTemplates == null)
		{
			return;
		}
		for (int k = 0; k < preserveRootTemplates.Length; k++)
		{
			if ((bool)preserveRootTemplates[k])
			{
				Transform transform2 = SceneHelper.DuplicateInHierarchy(preserveRootTemplates[k]);
				transform2.gameObject.SetActive(true);
				preserveRootTemps[k] = transform2;
			}
		}
		for (int l = 0; l < preserveRoots.Length; l++)
		{
			if (!preserveRoots[l])
			{
				continue;
			}
			Transform[] componentsInChildren2 = preserveRoots[l].GetComponentsInChildren<Transform>();
			foreach (Transform transform3 in componentsInChildren2)
			{
				if (transform3.gameObject.activeInHierarchy && transform3 != preserveRoots[l])
				{
					preserveTransformsToReEnable.Add(transform3);
				}
			}
			PlanarStream.DisableAutomaticDespawn(preserveRoots[l], false);
		}
	}

	private void RestoreRoots()
	{
		for (int i = 0; i < hideRoots.Length; i++)
		{
			if ((bool)hideRoots[i])
			{
				PlanarStream.ReEnableAutomaticDespawn(hideRoots[i], true);
			}
		}
		if (preserveRootTemplates == null)
		{
			return;
		}
		for (int j = 0; j < preserveRootTemps.Length; j++)
		{
			if ((bool)preserveRootTemps[j])
			{
				UnityEngine.Object.Destroy(preserveRootTemps[j].gameObject);
				preserveRootTemps[j] = null;
			}
		}
		for (int k = 0; k < preserveRoots.Length; k++)
		{
			if ((bool)preserveRoots[k])
			{
				PlanarStream.ReEnableAutomaticDespawn(preserveRoots[k], true);
			}
		}
		int count = preserveTransformsToReEnable.Count;
		for (int l = 0; l < count; l++)
		{
			Transform transform = preserveTransformsToReEnable[l];
			if ((bool)transform && !transform.gameObject.activeInHierarchy)
			{
				transform.gameObject.SetActive(true);
			}
		}
		preserveTransformsToReEnable.Clear();
	}

	private void Start()
	{
		hintbotRig = SceneHelper.GetComponentInChildrenIncludingDisabled<CordyRig>(base.transform);
		cordyRig = Cordy.Inst.Rig;
		dialog = SceneHelper.GetComponentInChildrenIncludingDisabled<DialogFX>(base.transform);
		if (textKey.Length != 0)
		{
			TextField componentInChildrenIncludingDisabled = SceneHelper.GetComponentInChildrenIncludingDisabled<TextField>(base.transform);
			if ((bool)componentInChildrenIncludingDisabled)
			{
				string text = Text.Inst[textKey];
				if (text.Length != 0)
				{
					componentInChildrenIncludingDisabled.dontLocalize = true;
					componentInChildrenIncludingDisabled.text = text;
					componentInChildrenIncludingDisabled.DrawLocalizedText(text);
				}
			}
		}
		preserveRootTemplates = new Transform[preserveRoots.Length];
		preserveRootTemps = new Transform[preserveRoots.Length];
		for (int i = 0; i < preserveRoots.Length; i++)
		{
			if ((bool)preserveRoots[i])
			{
				Transform transform = SceneHelper.DuplicateInHierarchy(preserveRoots[i]);
				transform.gameObject.SetActive(false);
				preserveRootTemplates[i] = transform;
			}
		}
	}
}
