using System.Collections;
using UnityEngine;

public class GearbotFX : ReloadableMonoBehaviour
{
	public Transform pointOfInterest;

	public bool lookAtCordy = true;

	public float walkAnimSpeedFactor = 0.5f;

	public string preIdleAnimName = "idle";

	public string idleAnimName = "idle";

	public int idleFaceTrack;

	public int talkingFaceTrack = 1;

	public int enemyKilledFaceTrack = 4;

	private Transform root;

	private Transform headJoint;

	private Transform armLJoint;

	private Transform armRJoint;

	private bool startFinished;

	private bool updating;

	private bool stop;

	private float lastWeakPointDestroyedTime;

	private bool talking;

	private Rig rig;

	private ClipState idleAnim;

	private ClipState preIdleAnim;

	private ClipState leftAnim;

	private ClipState rightAnim;

	private ClipState hurrayAnim;

	private Vector3 prevPos;

	private Anim faceFlash;

	private Cordy mCordy;

	private float factor;

	private bool armrotvalid;

	private Quaternion armlrot;

	private Quaternion armrrot;

	private void Awake()
	{
		root = base.transform;
		headJoint = root.Find("rotor/gearBotRig/root/body/head");
		armLJoint = root.Find("rotor/gearBotRig/root/body/shoulderL/armL");
		armRJoint = root.Find("rotor/gearBotRig/root/body/shoulderR/armR");
		rig = SceneHelper.GetComponentInChildrenIncludingDisabled<Rig>(root);
		prevPos = root.position;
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
		mCordy = Cordy.Inst;
		if (idleAnimName == null || idleAnimName.Length == 0)
		{
			idleAnimName = "idle";
		}
		if (preIdleAnimName == null || preIdleAnimName.Length == 0)
		{
			preIdleAnimName = "idle";
		}
		if ((bool)rig)
		{
			idleAnim = rig.Player.GetAnimation<ClipState>(idleAnimName);
			preIdleAnim = rig.Player.GetAnimation<ClipState>(preIdleAnimName);
			leftAnim = rig.Player.GetAnimationIfExists<ClipState>("walkL");
			rightAnim = rig.Player.GetAnimationIfExists<ClipState>("walkR");
			hurrayAnim = rig.Player.GetAnimationIfExists<ClipState>("gearBotHappy");
		}
		faceFlash = SceneHelper.GetComponentInChildrenIncludingDisabled<Anim>((!rig) ? root : rig.Root);
		if ((bool)faceFlash)
		{
			faceFlash.PlayTrack(idleFaceTrack, 1f, LoopType.Loop);
		}
		startFinished = true;
	}

	public void Enable(Dispatcher d)
	{
		if ((bool)this && startFinished)
		{
			if (updating && stop && (bool)faceFlash && faceFlash.currentTrackIndex == talkingFaceTrack)
			{
				faceFlash.loopType = LoopType.Loop;
				faceFlash.speed = 1f;
			}
			stop = false;
			if ((bool)rig)
			{
				rig.Player.BlendTo(idleAnim);
			}
			preIdleAnim = idleAnim;
			if (!updating)
			{
				updating = true;
				UpdateMgr.Inst.StartSequence(base.gameObject, DoUpdate());
			}
		}
	}

	public void Disable(Dispatcher d)
	{
		stop = true;
	}

	private IEnumerator DoUpdate()
	{
		if ((bool)faceFlash)
		{
			faceFlash.PlayTrack(talkingFaceTrack, 1f, LoopType.Loop);
		}
		float f = 0f;
		while (!stop)
		{
			while (!stop && f < 1f)
			{
				UpdateWith(f);
				f += Time.deltaTime * 2f;
				yield return null;
			}
			talking = true;
			f = 1f;
			while (!stop)
			{
				UpdateWith(1f);
				yield return null;
			}
			talking = false;
			if ((bool)faceFlash && faceFlash.currentTrackIndex == talkingFaceTrack)
			{
				faceFlash.loopType = LoopType.Clamp;
				faceFlash.speed = 8f;
			}
			while (stop && f > 0f)
			{
				UpdateWith(f);
				f -= Time.deltaTime * 2f;
				yield return null;
			}
		}
		UpdateWith(0f);
		updating = false;
	}

	private void UpdateWith(float factor)
	{
		this.factor = factor;
	}

	private void LateUpdate()
	{
		bool flag = pointOfInterest != null && pointOfInterest.gameObject.activeInHierarchy && (bool)armLJoint && (bool)armRJoint;
		if ((bool)headJoint && ((lookAtCordy && (bool)mCordy) || flag))
		{
			Vector3 position = ((!lookAtCordy) ? pointOfInterest.position : (mCordy.Root.localPosition + new Vector3(0f, 0.8f, 0f)));
			Vector3 vector = headJoint.parent.InverseTransformPoint(position);
			Vector3 toDirection = Vector3.ClampMagnitude(vector * 0.125f, 1f);
			toDirection.x = MathUtil.Clamp(toDirection.x, -0.125f, 0.125f);
			toDirection.y = MathUtil.Clamp(toDirection.y, -0.15f, 0.2f);
			toDirection.z = MathUtil.Max(toDirection.z, 0.25f);
			Quaternion to = Quaternion.FromToRotation(Vector3.forward, toDirection);
			headJoint.localRotation = Quaternion.Lerp(Quaternion.identity, to, factor);
		}
		if (flag)
		{
			Vector3 position2 = pointOfInterest.position;
			Vector3 vector2 = default(Vector3);
			Vector3 vector3 = default(Vector3);
			bool flag2 = armLJoint;
			bool flag3 = armRJoint;
			if (flag2)
			{
				vector2 = armLJoint.parent.InverseTransformPoint(position2);
			}
			if (flag3)
			{
				vector3 = armRJoint.parent.InverseTransformPoint(position2);
			}
			if (vector2.x > 0f && vector3.x < 0f)
			{
				flag2 = vector2.y > 0f;
				flag3 = vector3.y > 0f;
				vector2.y *= 100f;
				vector3.y *= 100f;
			}
			else if (flag2 && flag3)
			{
				flag2 = vector2.sqrMagnitude < vector3.sqrMagnitude;
				flag3 = !flag2;
			}
			if (!armrotvalid)
			{
				armlrot = armLJoint.localRotation;
				armrrot = armRJoint.localRotation;
				armrotvalid = true;
			}
			if (flag2)
			{
				Vector3 normalized = vector2.normalized;
				Quaternion to2 = Quaternion.FromToRotation(new Vector3(0f, -1f, 0f), normalized);
				to2 = Quaternion.Lerp(armlrot, to2, 0.25f);
				armlrot = Quaternion.Lerp(Quaternion.identity, to2, factor);
			}
			else
			{
				armlrot = Quaternion.Lerp(armlrot, armLJoint.localRotation, 0.1f);
			}
			armLJoint.localRotation = armlrot;
			if (flag3)
			{
				Vector3 normalized2 = vector3.normalized;
				Quaternion to3 = Quaternion.FromToRotation(new Vector3(0f, -1f, 0f), normalized2);
				to3 = Quaternion.Lerp(armrrot, to3, 0.25f);
				armrrot = Quaternion.Lerp(Quaternion.identity, to3, factor);
			}
			else
			{
				armrrot = Quaternion.Lerp(armrrot, armRJoint.localRotation, 0.1f);
			}
			armRJoint.localRotation = armrrot;
		}
		if (leftAnim != null && rightAnim != null)
		{
			Vector3 position3 = root.position;
			float num = (position3.x - prevPos.x) / Time.deltaTime;
			if (num < -0.2f)
			{
				rig.Player.BlendTo(leftAnim);
				leftAnim.speed = num * (0f - walkAnimSpeedFactor);
			}
			else if (num > 0.2f)
			{
				rig.Player.BlendTo(rightAnim);
				rightAnim.speed = num * walkAnimSpeedFactor;
			}
			else
			{
				rig.Player.BlendTo(idleAnim);
			}
			prevPos = position3;
		}
		float num2 = WeakPoint.lastWeakPointDestroyedTime;
		if (!(num2 > lastWeakPointDestroyedTime))
		{
			return;
		}
		lastWeakPointDestroyedTime = num2;
		if (hurrayAnim != null)
		{
			rig.Player.BlendTo(hurrayAnim);
			if ((bool)faceFlash)
			{
				faceFlash.PlayTrack(enemyKilledFaceTrack, 1f, LoopType.Clamp);
				faceFlash.SetNextTrack((!talking) ? idleFaceTrack : talkingFaceTrack, 1f, LoopType.Loop);
			}
		}
	}

	private void OnEnable()
	{
		lastWeakPointDestroyedTime = WeakPoint.lastWeakPointDestroyedTime;
		if ((bool)rig && (bool)rig.Player && (bool)preIdleAnim)
		{
			rig.Player.BlendTo(preIdleAnim);
		}
	}
}
