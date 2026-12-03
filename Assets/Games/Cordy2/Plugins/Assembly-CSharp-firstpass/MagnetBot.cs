using System.Collections;
using UnityEngine;

public class MagnetBot : EquippableBot
{
	public float magnetBoostSpeed = 20f;

	public Transform[] magnetJoints;

	public float magnetHeight = 0.9f;

	public static MagnetBot Inst;

	private CordyChargeFX mChargeFX;

	private CordyWalk mCordyWalk;

	private Transform rigParent;

	private bool mBoosting;

	private bool mButtonJustPressed;

	private float mBoostFactor;

	public float mBoostCooldown = 0.25f;

	private Vector3 groundNormal;

	private Vector3 groundPos;

	private float groundFactor;

	internal Cordy.InputDirection tieBreakerInputDirection;

	public event Delegates.Action onBoostAction;

	public event Callback onAttach;

	public event Callback onDetach;

	protected override EquippableBot FindInst()
	{
		return Inst;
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
		Vector3 positionAttached = new Vector3(0.24f, 0f, 0f);
		Vector3 rotationAttached = new Vector3(90f, -90f, 0f);
		SetupBase(positionAttached, rotationAttached, (bool)Inst && !isAttachedToCordy);
		mRig.Player.BlendTo("float");
		mCordyWalk = Cordy.Inst.GetController<CordyWalk>();
	}

	private void OnDestroy()
	{
		if (Inst == this)
		{
			Inst = null;
		}
	}

	public override void DetachFromCordy(bool skipShow = false)
	{
		isAttachedToCordy = false;
		if (Inst == this)
		{
			Inst = null;
			EquippableBot.SetTransparency(GetType(), Inst);
			skipDetachShow = skipShow;
			mCordy.magnetOn = false;
			if (!skipShow && onDetach != null)
			{
				onDetach(this);
			}
		}
	}

	protected override IEnumerator DoAttachToCordy(bool skipShow = false)
	{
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
			for (float t = 0f; t < 1f; t += Time.deltaTime)
			{
				Vector3 pos = mCordy.Root.localPosition;
				Root.position = Ease.Towards(Root.position, pos, 0.999f, Time.deltaTime * t);
				mCordy.Root.localPosition = Ease.Towards(pos, Root.position, 0.999f, Time.deltaTime * (1f - t));
				yield return null;
			}
		}
		rigParent = mCordy.Rig.Root.Find("root/waist") ?? mCordy.Rig.Root;
		Root.parent = rigParent;
		mCordy.magnetOn = true;
		if (GlobalEmitters.Inst != null)
		{
			GlobalEmitters.Inst.EmitAt(GlobalEmitters.Inst.zapBurst, Root.position);
			GlobalEmitters.Inst.EmitAt(GlobalEmitters.Inst.zapBurst, mCordy.Body.position);
		}
		mCordy.Rig.Player.BlendTo("voltAttaching");
		if (!skipShow)
		{
			for (float t2 = 0f; t2 < 0.3f; t2 += Time.deltaTime)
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
		mButtonJustPressed = false;
		mChargeFX = mCordy.GetComponent<CordyChargeFX>();
		mCordy.attachingRobot = false;
		while (isAttachedToCordy)
		{
			UpdateAttachedPosition();
			UpdateAction();
			yield return null;
		}
		Renderer[] array2 = mRenderers;
		foreach (Renderer r2 in array2)
		{
			r2.gameObject.layer = 0;
		}
		Root.parent = null;
		mRig.Player.BlendTo("float");
		CoroutineHandle returnPosCoro = UpdateMgr.Inst.StartSequence(base.gameObject, DoReturnToOriginalPosition(12f, 1f, 1.5f));
		for (float t3 = 0f; t3 < 2f || !returnPosCoro.IsDone; t3 += Time.deltaTime)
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
		if (mChargeFX.IsBreakerActive)
		{
			mRig.Player.BlendTo("float");
			if (Root.parent != mCordy.Rig.Rotor)
			{
				Root.parent = mCordy.Rig.Rotor;
			}
			Root.localPosition = Ease.Towards(Root.localPosition, new Vector3(0f, -0.5f, -1f) + mCordy.Rig.Rotor.InverseTransformDirection(mCordy.Body.velocity.normalized), 0.999f);
			Root.localRotation = Ease.SlerpTowards(Root.localRotation, Quaternion.identity, 0.999f);
		}
		else
		{
			if (Root.parent != rigParent)
			{
				Root.parent = rigParent;
			}
			Root.localPosition = Ease.Towards(Root.localPosition, positionAttached, 0.999f);
			Root.localRotation = Ease.SlerpTowards(Root.localRotation, rotationAttachedQ, 0.999f);
		}
	}

	private void LateUpdate()
	{
		if (!(Inst == this) || magnetJoints.Length == 0)
		{
			return;
		}
		float num = ((!mCordy.magnetOn) ? 0f : 1f);
		if (!mCordy.IsGrounded)
		{
			num -= (mCordy.GroundDistance - 0.1f) * 0.5f;
		}
		groundFactor = MathUtil.Lerp(groundFactor, num, 0.05f);
		groundNormal = MathUtil.Lerp(groundNormal, mCordy.GroundNormal, 0.2375f).normalized;
		Vector3 vector = MathUtil.Lerp(groundPos, mCordy.SmoothGroundPosition, 0.2375f) - groundPos;
		float num2 = ((!(vector.sqrMagnitude < 10f)) ? 1000f : MathUtil.Max(10f, mCordy.Body.velocity.magnitude));
		groundPos += Vector3.ClampMagnitude(vector, num2 * Time.deltaTime);
		if (!(groundFactor > 0.01f))
		{
			return;
		}
		Transform[] array = magnetJoints;
		foreach (Transform transform in array)
		{
			Vector3 forward = transform.forward;
			forward -= groundNormal * Vector3.Dot(forward, groundNormal);
			Quaternion quaternion = Quaternion.LookRotation(forward, groundNormal);
			if (groundFactor < 0.99f)
			{
				quaternion = Quaternion.Slerp(transform.rotation, quaternion, groundFactor);
			}
			transform.rotation = quaternion;
			Vector3 vector2 = transform.localPosition;
			vector2.y = MathUtil.Max(transform.parent.InverseTransformPoint(groundPos).y + magnetHeight, transform.InverseTransformPoint(groundPos).y + magnetHeight + 0.2f);
			if (groundFactor < 0.99f)
			{
				vector2 = MathUtil.Lerp(transform.localPosition, vector2, groundFactor);
			}
			transform.localPosition = vector2;
		}
	}

	private void UpdateAction()
	{
		if (mCordy.inputDirection != Cordy.InputDirection.None)
		{
			tieBreakerInputDirection = mCordy.inputDirection;
		}
		if (mBoosting)
		{
			mBoostFactor += Time.deltaTime / mBoostCooldown;
			if (mBoostFactor > 1f)
			{
				mBoosting = false;
			}
		}
		if (mButtonJustPressed)
		{
			Vector3 velocity = mCordy.Body.velocity;
			if (mCordy.inputDirection == Cordy.InputDirection.None)
			{
				mCordy.inputDirection = tieBreakerInputDirection;
			}
			Quaternion quaternion = Quaternion.LookRotation(-mCordy.Root.forward, mCordy.GroundNormal);
			velocity = MathUtil.Rescale(quaternion * mCordy.InputVector, MathUtil.Max(magnetBoostSpeed, velocity.magnitude));
			mCordy.Body.velocity = ((!mCordyWalk.controlsStartedUpsideDown) ? velocity : (-velocity));
			mButtonJustPressed = false;
			mBoosting = true;
			mBoostFactor = 0f;
			if (GlobalEmitters.Inst != null)
			{
				GlobalEmitters.Inst.EmitAt(GlobalEmitters.Inst.zapBurst, Root.position);
			}
			if (onBoostAction != null)
			{
				onBoostAction();
			}
			if ((bool)Jukebox.Inst)
			{
				Jukebox.Inst.PlaySFX("SFX_tinyzoom", Random.Range(0.9f, 1.1f));
			}
		}
	}

	public void OnActionButtonPressed()
	{
		mButtonJustPressed = true;
	}
}
