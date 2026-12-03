using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
[AddComponentMenu("Gameplay/Door")]
[RequireComponent(typeof(Rigidbody))]
public class Door : Dispatcher
{
	public enum CordyPositionFromDoor
	{
		LeftFromDoor = 0,
		RightFromDoor = 1,
		BackFromDoor = 2
	}

	public Transform hinge;

	public AudioSource openSound;

	public AudioSource closeSound;

	public bool open;

	public float rate = 1f;

	public float killOffForce = 15f;

	public bool stayOpenAfterKick;

	public bool defaultStartDoor;

	public string toLevel;

	public string fromLevel;

	public List<string> fromLevels = new List<string>();

	public CordyPositionFromDoor cordyPositionFromDoor;

	public bool isGoalDoor;

	public EnterDoorTrigger enterDoorTrigger;

	private float mAmount;

	private Quaternion mClosedRotation;

	private Quaternion mOpenedRotation;

	private BoxCollider mCollider;

	private TagTrigger mExitTrigger;

	private bool mIsReady;

	private bool mKickComplete;

	private Transform mRoot;

	private static bool mAnyoneKickingCordyHack;

	public Transform Root
	{
		get
		{
			return mRoot;
		}
	}

	public Vector3 EnteringDirection
	{
		get
		{
			return -mRoot.right;
		}
	}

	public bool IsFullyOpen
	{
		get
		{
			return open && mAmount == 1f;
		}
	}

	public bool IsFullyClosed
	{
		get
		{
			return !open && mAmount == 0f;
		}
	}

	public bool IsReady
	{
		get
		{
			return mIsReady;
		}
	}

	public TagTrigger ExitTrigger
	{
		get
		{
			return mExitTrigger;
		}
	}

	public event Callback onOpening;

	public event Callback onClosing;

	public void Open(Dispatcher sender)
	{
		Open(true);
	}

	public void Close(Dispatcher sender)
	{
		Close();
	}

	public void KickOutCordy(Dispatcher sender)
	{
		StartCoroutine(DoKicOutCordy());
	}

	public void KickOutCordy()
	{
		StartCoroutine(DoKicOutCordy());
	}

	public void PutCordyAtDoor(CordyPositionFromDoor cordyPos)
	{
		Cordy inst = Cordy.Inst;
		Vector3 position = base.transform.position;
		Vector3 vector = base.transform.right * -0.6f;
		position += vector;
		inst.Body.position = position;
		Plane plane;
		switch (cordyPos)
		{
		case CordyPositionFromDoor.LeftFromDoor:
			plane = new Plane(base.transform.forward * -1f, position);
			break;
		case CordyPositionFromDoor.RightFromDoor:
			plane = new Plane(base.transform.forward, position);
			break;
		default:
			plane = new Plane(base.transform.right, position);
			inst.IgnorePlane(null);
			break;
		}
		inst.SetPlane(plane);
		inst.Body.rotation = Quaternion.LookRotation(plane.normal);
		inst.Rig.EnableRotor(false);
		inst.Rig.Snap();
	}

	private IEnumerator DoKicOutCordy()
	{
		Cordy cordy = Cordy.Inst;
		CordyInput input = cordy.GetComponent<CordyInput>();
		input.DisableInput(null);
		Open();
		if (Time.timeScale == 0f)
		{
			Time.timeScale = 1f;
			yield return null;
		}
		while (!IsFullyOpen)
		{
			yield return null;
		}
		if (cordyPositionFromDoor == CordyPositionFromDoor.BackFromDoor)
		{
			CordyEnterDoor enterDoor = cordy.GetController<CordyEnterDoor>();
			enterDoor.Focus(this);
			enterDoor.TryEnterDoor(null);
			while (!(cordy.CurrentController is CordyEnterDoor))
			{
				yield return null;
			}
			while (cordy.CurrentController is CordyEnterDoor)
			{
				yield return null;
			}
			cordy.RestorePlane(null);
			enterDoor.Unfocus(this);
			Close();
		}
		else
		{
			while (!(cordy.CurrentController is CordyWalk))
			{
				cordy.RequestController<CordyWalk>(true);
				yield return null;
			}
			((CordyWalk)cordy.CurrentController).Smack(killOffForce * base.transform.right, ForceMode.VelocityChange);
			StartCoroutine(CloseLater());
		}
		Cordy.Inst.SaveSpawnPoint();
		input.EnableInput(null);
		mKickComplete = true;
		cordy.Rig.EnableRotor(true);
	}

	private IEnumerator CloseLater()
	{
		yield return new WaitForSeconds(1f);
		Close();
	}

	public void Open()
	{
		Open(true);
	}

	public void Open(bool playSound)
	{
		if (!open)
		{
			open = true;
			if (mCollider != null)
			{
				mCollider.isTrigger = true;
			}
			if (mExitTrigger != null)
			{
				mExitTrigger.doEnter = true;
			}
			if (onOpening != null)
			{
				onOpening(this);
			}
			if (playSound)
			{
				openSound.Play();
			}
		}
	}

	public void Close()
	{
		if (open)
		{
			open = false;
			if (mCollider != null)
			{
				mCollider.isTrigger = false;
			}
			if (mExitTrigger != null)
			{
				mExitTrigger.doEnter = false;
			}
			if (onClosing != null)
			{
				onClosing(this);
			}
			if ((bool)closeSound)
			{
				closeSound.Play();
			}
		}
	}

	protected override void Awake()
	{
		mAnyoneKickingCordyHack = false;
		base.Awake();
	}

	private IEnumerator Start()
	{
		if (!fromLevels.Contains(fromLevel))
		{
			fromLevels.Add(fromLevel);
		}
		mRoot = base.transform;
		mClosedRotation = hinge.localRotation;
		mOpenedRotation = mClosedRotation * Quaternion.Euler(0f, 90f, 0f);
		SetAmount((!open) ? 0f : 1f);
		mCollider = GetComponent<BoxCollider>();
		mCollider.isTrigger = open;
		TagTrigger[] triggers = GetComponentsInChildren<TagTrigger>();
		if (triggers.Length == 1)
		{
			mExitTrigger = triggers[0];
		}
		else
		{
			TagTrigger[] array = triggers;
			foreach (TagTrigger next in array)
			{
				if (next.GetComponent<EnterDoorTrigger>() == null)
				{
					mExitTrigger = next;
					break;
				}
			}
		}
		if (!open)
		{
			mExitTrigger.doEnter = false;
		}
		yield return null;
		for (int pass = 0; pass < 2; pass++)
		{
			if ((defaultStartDoor && (MetagameHelper.previousLevel == string.Empty || (pass == 1 && !mAnyoneKickingCordyHack))) || (MetagameHelper.previousLevel != string.Empty && fromLevels.Contains(MetagameHelper.previousLevel)))
			{
				mAnyoneKickingCordyHack = true;
				PutCordyAtDoor(cordyPositionFromDoor);
				MetagameHelper.Inst.onGameplayBegin += (Dispatcher sender) =>
				{
					KickOutCordy(sender);
				};
				while (!mKickComplete)
				{
					yield return null;
				}
			}
			if (pass == 0 && !mAnyoneKickingCordyHack)
			{
				yield return null;
				if (mAnyoneKickingCordyHack)
				{
					break;
				}
				continue;
			}
			break;
		}
		if (toLevel != null && toLevel != string.Empty && mExitTrigger != null)
		{
			string nextLevel = toLevel;
			bool forceHideResult = !isGoalDoor;
			mExitTrigger.onTriggered += (Dispatcher sender) =>
			{
				ResultUI.Inst.forceHideResultScreen = forceHideResult;
				MetagameHelper.Inst.GoToLevel(nextLevel);
			};
		}
		mIsReady = true;
	}

	private void Update()
	{
		if (open)
		{
			if (mAmount < 1f)
			{
				SetAmount(mAmount + rate * RealTime.DeltaTime);
			}
		}
		else if (mAmount > 0f)
		{
			SetAmount(mAmount - rate * RealTime.DeltaTime);
		}
	}

	[NotSignal]
	private void SetAmount(float u)
	{
		mAmount = Mathf.Clamp01(u);
		hinge.localRotation = Quaternion.Slerp(mClosedRotation, mOpenedRotation, u);
	}
}
