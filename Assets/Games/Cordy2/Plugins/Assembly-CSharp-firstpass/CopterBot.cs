using System.Collections;
using UnityEngine;

public class CopterBot : EquippableBot, IBreaker
{
	public Vector3 flightDirection = new Vector3(1f, 0f, 0f);

	public float flightDistance = 100f;

	public float flightSpeed = 10f;

	public float upAcceleration = 40f;

	public float downAcceleration = 15f;

	public bool resetOnAccident = true;

	public bool overrideCamera = true;

	public CordyCamera.Attribs camAttribs;

	public Iris irisPrefab;

	public static CopterBot Inst;

	public SpinFX spinfx;

	private IAnimationState cordyFlyUpAnim;

	private IAnimationState cordyFlyDownAnim;

	private IAnimationState cordyFlyIdleAnim;

	private bool relockRequested;

	private bool reachedEnd;

	private Transform rigParent;

	public event Callback onAccident;

	public event Callback onAttach;

	public event Callback onDetach;

	bool IBreaker.CanBreak(Vector3? breakPos)
	{
		return Inst == this;
	}

	void IBreaker.OnBreak()
	{
		if (Achievement.Inst != null)
		{
			Achievement.Inst.Unlock("ChopperChomper");
		}
	}

	protected override EquippableBot FindInst()
	{
		return Inst;
	}

	private new void Awake()
	{
		base.Awake();
		flightDirection = flightDirection.normalized;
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
		Vector3 positionAttached = new Vector3(0.18f, 0.02f, 0f);
		Vector3 rotationAttached = new Vector3(90f, 0f, 90f);
		SetupBase(positionAttached, rotationAttached, (bool)Inst && !isAttachedToCordy);
		mRig.Player.BlendTo("standBy");
		cordyFlyUpAnim = mCordy.Rig.Player.GetAnimation("copter_flyUp");
		cordyFlyDownAnim = mCordy.Rig.Player.GetAnimation("copter_flyDown");
		cordyFlyIdleAnim = mCordy.Rig.Player.GetAnimation("copter_flyIdle");
	}

	public override void DetachFromCordy(bool skipShow = false)
	{
		isAttachedToCordy = false;
		if (Inst == this)
		{
			Inst = null;
			EquippableBot.SetTransparency(GetType(), Inst);
			skipDetachShow = skipShow;
			mCordy.copterOn = false;
			if (!skipShow && onDetach != null)
			{
				onDetach(this);
			}
		}
	}

	protected override IEnumerator DoAttachToCordy(bool skipShow = false)
	{
		mCordy.DetachRobots(skipShow);
		mCordy.attachingRobot = false;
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
		reachedEnd = false;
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
		CordyJump jump = mCordy.GetController<CordyJump>();
		jump.DoubleJumps = 0;
		jump.JumpAssists = 0;
		mRig.Player.BlendTo("activate");
		mCordy.RequestController<CordyPuppet>();
		yield return null;
		if (!skipShow)
		{
			mCordy.ClearVelocity();
		}
		CordyRig cordyRig = mCordy.Rig;
		relockRequested = true;
		if (!skipShow)
		{
			for (float t = 0f; t < 0.966667f; t += Time.deltaTime)
			{
				mCordy.Root.position = Ease.Towards(mCordy.Root.position, Root.position, 0.9999f);
				mCordy.ClearVelocity();
				fx.LockTurnForward();
				cordyRig.tipsy = true;
				yield return null;
			}
		}
		if (!overrideCamera)
		{
			camAttribs = CordyCamera.Inst.GetCurAttrib().Clone();
		}
		camAttribs.lockToLine = true;
		camAttribs.lockToLineOrigin = mOriginalPosition;
		camAttribs.lockToLineDirection = flightDirection;
		CordyCamera.Inst.PushAttribs2(camAttribs);
		Transform parent = cordyRig.Root.Find("root/waist") ?? cordyRig.Root;
		rigParent = cordyRig.Root.Find("root/waist") ?? cordyRig.Root;
		Root.parent = rigParent;
		if (!skipShow)
		{
			if (GlobalEmitters.Inst != null)
			{
				GlobalEmitters.Inst.EmitAt(GlobalEmitters.Inst.zapBurst, Root.position);
				GlobalEmitters.Inst.EmitAt(GlobalEmitters.Inst.zapBurst, mCordy.Body.position);
			}
			for (float t2 = 0f; t2 < 0.2f; t2 += Time.deltaTime)
			{
				Root.localPosition = Ease.Towards(Root.localPosition, positionAttached, 0.999f);
				Root.localRotation = Ease.SlerpTowards(Root.localRotation, rotationAttachedQ, 0.999f);
				Root.parent = parent;
				fx.LockTurnForward();
				cordyRig.tipsy = true;
				yield return null;
			}
		}
		cordyRig.Player.BlendTo("voltAttaching");
		if (!skipShow)
		{
			for (float t3 = 0f; t3 < 0.1f; t3 += Time.deltaTime)
			{
				Root.localPosition = Ease.Towards(Root.localPosition, positionAttached, 0.999f);
				Root.localRotation = Ease.SlerpTowards(Root.localRotation, rotationAttachedQ, 0.999f);
				fx.LockTurnForward();
				cordyRig.tipsy = true;
				yield return null;
			}
		}
		Root.localPosition = positionAttached;
		Root.localRotation = rotationAttachedQ;
		while (mCordy.Body.isKinematic)
		{
			yield return null;
		}
		mRig.Player.BlendTo("flyIdle");
		cordyRig.Player.BlendTo(cordyFlyIdleAnim);
		mCordy.copterOn = true;
		mCordy.attachingRobot = false;
		while (isAttachedToCordy)
		{
			while (isAttachedToCordy)
			{
				UpdateAttachedPosition();
				UpdateCopterController();
				cordyRig.tipsy = true;
				yield return null;
			}
			if (reachedEnd || mCordy.HasRobot())
			{
				continue;
			}
			if (resetOnAccident)
			{
				isAttachedToCordy = true;
				Inst = this;
				mCordy.copterOn = true;
				if ((bool)irisPrefab)
				{
					Iris irisOut = Object.Instantiate(irisPrefab) as Iris;
					irisOut.type = IrisType.TransitionOut;
					irisOut.duration = 0.4f;
					irisOut.waitAfterFrames = 4f;
					Iris irisIn = Object.Instantiate(irisPrefab) as Iris;
					irisIn.type = IrisType.TransitionIn;
					irisIn.duration = 0.4f;
					irisIn.waitBeforeVisible = 0.4f;
					irisIn.waitBefore = 0.2f;
				}
				yield return 0.4f;
				if (onAccident != null)
				{
					onAccident(this);
				}
				mCordy.Root.position = mOriginalPosition;
				mCordy.ClearVelocity();
				yield return 0.6f;
			}
			else if (onAccident != null)
			{
				onAccident(this);
			}
		}
		mCordy.RequestController<CordyFreefall>();
		jump.DoubleJumps = 1;
		jump.JumpAssists = 1;
		fx.UnlockTurn();
		CordyCamera.Inst.PopAttribs2(camAttribs);
		Renderer[] array2 = mRenderers;
		foreach (Renderer r2 in array2)
		{
			r2.gameObject.layer = 0;
		}
		Root.parent = null;
		mRig.Player.BlendTo("standBy");
		CoroutineHandle returnPosCoro = UpdateMgr.Inst.StartSequence(base.gameObject, DoReturnToOriginalPosition(12f, -0.5f, 2f));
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
		if (Achievement.Inst != null && MetagameHelper.IsInRegularLevel())
		{
			Achievement.Inst.Unlock("GetToTheChopper");
		}
	}

	private void UpdateAttachedPosition()
	{
		if (Root.parent != rigParent)
		{
			Root.parent = rigParent;
		}
		Root.localPosition = Ease.Towards(Root.localPosition, positionAttached, 0.999f);
		Root.localRotation = Ease.SlerpTowards(Root.localRotation, rotationAttachedQ, 0.999f);
		fx.UnlockTurn();
		fx.SetIdleWeight(0f);
	}

	private void UpdateCopterController()
	{
		Vector3 position = Root.position;
		float num = Vector3.Dot(position - mOriginalPosition, flightDirection);
		if (num >= flightDistance == flightDistance >= 0f)
		{
			reachedEnd = true;
			Detach();
			return;
		}
		if (relockRequested)
		{
			fx.LockTurnAt(0f - Mathf.Sign(flightDirection.x * flightDistance));
			relockRequested = false;
		}
		ICordyController currentController = mCordy.CurrentController;
		if (currentController is CordyFreefall || currentController is CordyWalk)
		{
			mCordy.RequestController<CordyPuppet>();
			relockRequested = true;
		}
		Vector3 target = MathUtil.Rescale(flightDirection, flightSpeed);
		Vector3 velocity = Ease.Towards(mCordy.Body.velocity, target, 0.9f);
		bool flag = false;
		if (ButtonMgr.Inst != null && (ButtonMgr.Inst.jumpButton.IsPressed || ButtonMgr.Inst.screenButton.IsPressed))
		{
			flag = true;
		}
		if (flag)
		{
			mCordy.Rig.Player.BlendTo(cordyFlyUpAnim);
		}
		else
		{
			mCordy.Rig.Player.BlendTo(cordyFlyDownAnim);
		}
		if ((bool)spinfx)
		{
			spinfx.degreesPerSecond = ((!flag) ? (-500f) : (-1000f));
		}
		CordyCamera.Attribs attribs = ((!overrideCamera) ? CordyCamera.Inst.GetCurAttrib() : camAttribs);
		float num2 = attribs.position.z * 0.5f;
		Vector3 vector = mOriginalPosition + flightDirection * num;
		float num3 = position.y - vector.y;
		if (num3 > num2)
		{
			if (velocity.y > 0f)
			{
				velocity.y = 0f;
			}
			flag = false;
		}
		if (num3 < 0f - num2)
		{
			if (velocity.y < 0f)
			{
				velocity.y = 0f;
			}
			flag = true;
		}
		velocity.y = MathUtil.Clamp(velocity.y + Time.deltaTime * ((!flag) ? (0f - downAcceleration) : upAcceleration), -25f, 25f);
		if (!mCordy.Body.isKinematic)
		{
			mCordy.Body.velocity = velocity;
		}
	}
}
