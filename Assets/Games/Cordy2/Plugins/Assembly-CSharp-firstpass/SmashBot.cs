using System;
using System.Collections;
using UnityEngine;

public class SmashBot : EquippableBot, IBreaker
{
	private const float mSmashDuration = 0.15f;

	public Vector3 chargeRotationFactor = new Vector3(0f, 1f, 0f);

	public Vector3 chargeRotationOffset = new Vector3(0f, 90f, 22.5f);

	public Transform breakerRoot;

	public static SmashBot Inst;

	private bool justBrokeSomething;

	private Transform rigParent;

	private bool mSmashing;

	private bool mSmashButtonJustPressed;

	private float mSmashFactor;

	private Transform cordyRotor;

	private Transform ballRoot;

	private Transform cordyWaist;

	public Vector3 ballAttachOffset = new Vector3(0f, 0.5f, -0.5f);

	private float chestUp;

	private bool lateUpdateActive;

	public bool Smashing
	{
		get
		{
			return mSmashing;
		}
	}

	public event Delegates.Action onSmashAction;

	public event Callback onAttach;

	public event Callback onDetach;

	bool IBreaker.CanBreak(Vector3? breakPos)
	{
		return mSmashing;
	}

	void IBreaker.OnBreak()
	{
		if (Achievement.Inst != null)
		{
			Achievement.Inst.BlockBreakingHandler();
		}
		justBrokeSomething = true;
	}

	protected override EquippableBot FindInst()
	{
		return Inst;
	}

	private new void Awake()
	{
		base.Awake();
		if (!breakerRoot)
		{
			breakerRoot = Root.Find("Breaker");
		}
		if ((bool)breakerRoot)
		{
			breakerRoot.gameObject.SetActive(false);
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
		UpdateMgr.Inst.StartSequence(null, DoStart(), SequenceType.RealTime, true);
	}

	private IEnumerator DoStart()
	{
		while (Cordy.Inst == null)
		{
			yield return null;
		}
		Vector3 positionAttached = new Vector3(0.15f, 0f, 0f);
		Vector3 rotationAttached = new Vector3(90f, -90f, 0f);
		SetupBase(positionAttached, rotationAttached, (bool)Inst && !isAttachedToCordy);
		mRig.Player.BlendTo("float");
	}

	public override void DetachFromCordy(bool skipShow = false)
	{
		isAttachedToCordy = false;
		if (Inst == this)
		{
			Inst = null;
			EquippableBot.SetTransparency(GetType(), Inst);
			skipDetachShow = skipShow;
			mCordy.smashOn = false;
			if (!skipShow && onDetach != null)
			{
				onDetach(this);
			}
		}
	}

	private void LateUpdate()
	{
		if (lateUpdateActive)
		{
			Vector3 position = cordyRotor.TransformPoint(ballAttachOffset);
			position.z += chestUp * 0.6f;
			ballRoot.position = position;
		}
	}

	protected override IEnumerator DoAttachToCordy(bool skipShow = false)
	{
		if (!mCordy)
		{
			yield return null;
		}
		mCordy.DetachRobots(skipShow);
		mCordy.attachingRobot = true;
		Inst = this;
		EquippableBot.SetTransparency(GetType(), Inst);
		PlanarStream.DisableAutomaticDespawn(Root);
		isAttachedToCordy = true;
		canAttachToCordy = false;
		if ((bool)swingTarget)
		{
			swingTarget.gameObject.SetActive(false);
		}
		skipDetachShow = false;
		if ((bool)breakerRoot)
		{
			breakerRoot.gameObject.SetActive(false);
		}
		Renderer[] array = mRenderers;
		foreach (Renderer r in array)
		{
			r.gameObject.layer = 11;
		}
		if (!skipShow && onAttach != null)
		{
			onAttach(this);
		}
		Vector3 min = mCordy.Root.localPosition + new Vector3(-8f, -12f, -5f);
		Vector3 max = mCordy.Root.localPosition + new Vector3(8f, 12f, 5f);
		Root.position = MathUtil.Clamp(Root.position, min, max);
		mRig.Player.BlendTo("activate");
		if (!skipShow)
		{
			float circleAnimTime = 0f;
			for (float t = 0f; t < 0.6f; t += Time.deltaTime)
			{
				circleAnimTime += 400f * Time.deltaTime;
				Vector3 pos = mCordy.Root.localPosition;
				float angle = circleAnimTime * 0.025f;
				float radius01 = Mathf.Sin(angle * 0.4f) * 0.5f + 0.5f;
				float radius2 = MathUtil.Lerp(0.85f, 2.25f, radius01);
				float height01 = Mathf.Sin(angle * 1.5f) * 0.5f + 0.5f;
				pos += new Vector3(Mathf.Sin(angle) * radius2, 0f + height01 * 1f, Mathf.Cos(angle) * radius2);
				Vector3 rotoff = chargeRotationOffset;
				rotoff.z *= (height01 + 0.5f) * radius01;
				Root.position = Ease.Towards(Root.position, pos, 0.999f);
				Root.localRotation = Quaternion.Euler(angle * (180f / (float)Math.PI) * chargeRotationFactor + rotoff);
				yield return null;
			}
		}
		rigParent = mCordy.Rig.Root.Find("root/waist");
		if (!rigParent)
		{
			rigParent = mCordy.Rig.Root;
		}
		Root.parent = rigParent;
		mCordy.smashOn = true;
		if (GlobalEmitters.Inst != null)
		{
			GlobalEmitters.Inst.EmitAt(GlobalEmitters.Inst.zapBurst, Root.position);
			GlobalEmitters.Inst.EmitAt(GlobalEmitters.Inst.zapBurst, mCordy.Body.position);
		}
		if (!skipShow)
		{
			for (float t2 = 0f; t2 < 0.2f; t2 += Time.deltaTime)
			{
				Root.localPosition = Ease.Towards(Root.localPosition, positionAttached, 0.999f);
				Root.localRotation = Ease.SlerpTowards(Root.localRotation, rotationAttachedQ, 0.999f);
				Root.parent = rigParent;
				yield return null;
			}
		}
		mCordy.Rig.Player.BlendTo("voltAttaching");
		if (!skipShow)
		{
			for (float t3 = 0f; t3 < 0.1f; t3 += Time.deltaTime)
			{
				Root.localPosition = Ease.Towards(Root.localPosition, positionAttached, 0.999f);
				Root.localRotation = Ease.SlerpTowards(Root.localRotation, rotationAttachedQ, 0.999f);
				yield return null;
			}
		}
		Root.localPosition = positionAttached;
		Root.localRotation = rotationAttachedQ;
		while (mCordy.Body.isKinematic)
		{
			yield return null;
		}
		mSmashButtonJustPressed = false;
		cordyRotor = mCordy.Rig.Root;
		cordyWaist = mCordy.Rig.Root.Find("root/waist/chest");
		ballRoot = mRig.Root.Find("root/whole");
		lateUpdateActive = true;
		mCordy.attachingRobot = false;
		while (isAttachedToCordy)
		{
			UpdateAttachedPosition();
			UpdateSmash();
			yield return null;
		}
		lateUpdateActive = false;
		Renderer[] array2 = mRenderers;
		foreach (Renderer r2 in array2)
		{
			r2.gameObject.layer = 0;
		}
		Root.parent = null;
		mRig.Player.BlendTo("float");
		CoroutineHandle returnPosCoro = UpdateMgr.Inst.StartSequence(base.gameObject, DoReturnToOriginalPosition(12f, 1f, 1.5f));
		for (float t4 = 0f; t4 < 2f || !returnPosCoro.IsDone; t4 += Time.deltaTime)
		{
			Root.localRotation = Ease.SlerpTowards(Root.localRotation, mOrigRotation, 0.999f);
			yield return null;
		}
		Root.localRotation = mOrigRotation;
		canAttachToCordy = true;
		if ((bool)swingTarget && !Inst)
		{
			swingTarget.gameObject.SetActive(true);
		}
		PlanarStream.ReEnableAutomaticDespawn(Root);
	}

	private void UpdateAttachedPosition()
	{
		if (Root.parent != rigParent)
		{
			Root.parent = rigParent;
		}
		Root.localPosition = Ease.Towards(Root.localPosition, positionAttached, 0.999f);
		Root.localRotation = Ease.SlerpTowards(Root.localRotation, rotationAttachedQ, 0.999f);
		chestUp = MathUtil.Abs(cordyWaist.up.y);
	}

	private void UpdateSmash()
	{
		if (mSmashing)
		{
			mSmashFactor += Time.deltaTime / 0.15f;
			if (mSmashFactor > 1f && breakerRoot.gameObject.activeInHierarchy)
			{
				breakerRoot.gameObject.SetActive(false);
			}
			if (mSmashFactor > 1.5f)
			{
				mSmashing = false;
			}
			if (justBrokeSomething)
			{
				justBrokeSomething = false;
				if (!mCordy.Body.isKinematic)
				{
					Vector3 velocity = mCordy.Body.velocity;
					velocity.y += ((!(velocity.y > 0f)) ? 1.5f : 2.5f);
					mCordy.Body.velocity = velocity;
				}
			}
		}
		if (!mSmashButtonJustPressed)
		{
			return;
		}
		if (!mSmashing)
		{
			mSmashButtonJustPressed = false;
			mSmashFactor = 0f;
			mSmashing = true;
			Vector3 velocity2 = mCordy.Body.velocity;
			breakerRoot.gameObject.SetActive(false);
			breakerRoot.gameObject.SetActive(true);
			if (GlobalEmitters.Inst != null)
			{
				GlobalEmitters.Inst.EmitAt(GlobalEmitters.Inst.smashShockwave, breakerRoot.position);
				GlobalEmitters.Inst.EmitEx(GlobalEmitters.Inst.smashShockwave, breakerRoot.position, Vector3.up, velocity2);
			}
			mRig.Player.SetTo("smash");
			if (onSmashAction != null)
			{
				onSmashAction();
			}
		}
		else if (ButtonMgr.Inst == null || !ButtonMgr.Inst.actionButton.IsPressed)
		{
			mSmashButtonJustPressed = false;
		}
	}

	public void OnActionButtonPressed()
	{
		mSmashButtonJustPressed = true;
	}
}
