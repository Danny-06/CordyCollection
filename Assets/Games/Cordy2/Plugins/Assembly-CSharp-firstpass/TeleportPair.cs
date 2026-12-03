using System;
using System.Collections;
using UnityEngine;

public class TeleportPair : ReloadableMonoBehaviour
{
	public float ejectionSpeed = 20f;

	public float travelSpeed = 20f;

	public float timeScale = 1f;

	public float initialEjectDistance = 2f;

	public bool lockAngleOn;

	public bool lockInitialAngleOn;

	public float lockAngleDegreesA;

	public float lockAngleDegreesB;

	private Outlet teleportPointA;

	private Outlet teleportPointB;

	private ZapFX zapFX;

	private void Start()
	{
		UpdateMgr.Inst.StartSequence(null, DoStart(), SequenceType.RealTime, true);
	}

	private IEnumerator DoStart()
	{
		Outlet[] outlets = GetComponentsInChildren<Outlet>();
		zapFX = SceneHelper.FastGetComponentInChildren<ZapFX>(base.transform);
		if (!(zapFX == null) && outlets.Length != 0)
		{
			Array.Sort(outlets, (Outlet a, Outlet b) => a.transform.parent.gameObject.name.CompareTo(b.transform.parent.gameObject.name));
			teleportPointA = outlets[0];
			teleportPointB = outlets[outlets.Length - 1];
			teleportPointA.onPlugged += OnAToB;
			if (teleportPointA != teleportPointB)
			{
				teleportPointB.onPlugged += OnBToA;
			}
			if (lockInitialAngleOn)
			{
				float angle = lockAngleDegreesA * ((float)Math.PI / 180f);
				Vector3 dir = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f);
				teleportPointA.plugSpinObject.rotation = Quaternion.LookRotation(-dir) * Quaternion.AngleAxis(90f, Vector3.up);
				float angle2 = lockAngleDegreesB * ((float)Math.PI / 180f);
				Vector3 dir2 = new Vector3(Mathf.Cos(angle2), Mathf.Sin(angle2), 0f);
				teleportPointB.plugSpinObject.rotation = Quaternion.LookRotation(-dir2) * Quaternion.AngleAxis(90f, Vector3.up);
			}
		}
		yield break;
	}

	private void OnAToB(Dispatcher sender)
	{
		UpdateMgr.Inst.StartSequence(null, DoTravel(false));
	}

	private void OnBToA(Dispatcher sender)
	{
		UpdateMgr.Inst.StartSequence(null, DoTravel(true));
	}

	private IEnumerator DoTravel(bool reverse)
	{
		if (!(zapFX != null))
		{
			yield break;
		}
		if ((bool)Jukebox.Inst)
		{
			Jukebox.Inst.PlaySFX("SFX_warpin");
		}
		float length = zapFX.GetPrimaryArcLength();
		zapFX.duration = length / travelSpeed;
		zapFX.emitterDurationMultiplier = MathUtil.Clamp(30f / travelSpeed, 0.25f, 16f) * Mathf.Pow(timeScale, 0.375f);
		zapFX.emitterFrequencyMultiplier = MathUtil.Clamp(travelSpeed * travelSpeed / 256f, 0.25f, 16f) / timeScale;
		Outlet startPoint = ((!reverse) ? teleportPointA : teleportPointB);
		Outlet endPoint = ((!reverse) ? teleportPointB : teleportPointA);
		Cordy cordy = Cordy.Inst;
		Vector3 directionToStartPoint;
		if (!lockAngleOn)
		{
			directionToStartPoint = (startPoint.Position - cordy.Body.position).normalized;
		}
		else
		{
			float angle = ((!reverse) ? lockAngleDegreesB : lockAngleDegreesA);
			angle *= (float)Math.PI / 180f;
			directionToStartPoint = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f);
		}
		if (cordy.CurrentController is CordySwing)
		{
			((CordySwing)cordy.CurrentController).Unswing();
		}
		cordy.GetController<CordyFreezed>().Freeze(null);
		if (GlobalEmitters.Inst != null)
		{
			GlobalEmitters.Inst.EmitAt(GlobalEmitters.Inst.zapBurst, cordy.Body.position);
		}
		yield return null;
		cordy.Hide();
		PauseManager.Inst.SetUnpausedTimeScale(timeScale);
		if (GlobalEmitters.Inst != null)
		{
			GlobalEmitters.Inst.EmitEx(GlobalEmitters.Inst.zapBurstBig, startPoint.Position + directionToStartPoint * 1.5f, directionToStartPoint, Vector3.zero);
		}
		CordyThrow cordyThrow = cordy.Throw;
		cordyThrow.CancelNextRetract();
		CoroutineHandle coroutine = UpdateMgr.Inst.StartSequence(null, zapFX.DoTravel(reverse, false, false));
		while (!coroutine.IsDone)
		{
			yield return null;
			if (cordy.respawning)
			{
				break;
			}
			cordy.Root.position = zapFX.GetPrimaryPosition();
			startPoint.plugSpinObject.rotation = Ease.SlerpTowards(startPoint.plugSpinObject.rotation, Quaternion.LookRotation(-directionToStartPoint) * Quaternion.AngleAxis(90f, Vector3.up), 0.99f);
			endPoint.plugSpinObject.rotation = Ease.SlerpTowards(endPoint.plugSpinObject.rotation, Quaternion.LookRotation(-directionToStartPoint) * Quaternion.AngleAxis(90f, Vector3.up), 0.99f);
			if ((bool)Jukebox.Inst)
			{
				Jukebox.Inst.PlaySFXLoop("SFX_zapping");
			}
		}
		cordy.GetController<CordyFreezed>().Unfreeze(null);
		if ((bool)Jukebox.Inst)
		{
			Jukebox.Inst.FadeOutSFX("SFX_zapping", 0.2f);
		}
		PauseManager.Inst.SetUnpausedTimeScale(1f);
		if (!cordy.respawning)
		{
			Vector3 finalDestination = endPoint.transform.position + directionToStartPoint * initialEjectDistance;
			cordy.Root.position = finalDestination;
			cordy.ResetPlane();
			if (GlobalEmitters.Inst != null)
			{
				GlobalEmitters.Inst.EmitEx(GlobalEmitters.Inst.zapBurstBig, endPoint.Position + directionToStartPoint * (initialEjectDistance * 0.75f), directionToStartPoint, Vector3.zero);
			}
			yield return null;
			if ((cordy.Root.position - finalDestination).sqrMagnitude > 1f)
			{
				cordy.Root.position = finalDestination;
				cordy.ResetPlane();
			}
			if (GlobalEmitters.Inst != null)
			{
				GlobalEmitters.Inst.EmitAt(GlobalEmitters.Inst.zapBurst, cordy.Body.position);
			}
			CordyJump cordyJump = cordy.GetController<CordyJump>();
			cordyJump.DoubleJumps = 1;
			cordyJump.JumpAssists = 1;
		}
		yield return null;
		cordy.Show();
		if (!cordy.respawning)
		{
			yield return null;
			cordy.Body.isKinematic = false;
			cordy.Body.velocity = directionToStartPoint * ejectionSpeed;
			cordy.CapSpeed();
			if ((bool)Jukebox.Inst)
			{
				Jukebox.Inst.PlaySFX("SFX_warpin", -1f);
			}
			CordyJump cordyJump2 = cordy.GetController<CordyJump>();
			cordyJump2.DoubleJumps = 1;
			cordyJump2.JumpAssists = 1;
		}
	}
}
