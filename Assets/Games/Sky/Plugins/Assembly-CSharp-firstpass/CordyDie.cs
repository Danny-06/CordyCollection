using System.Collections;
using UnityEngine;

public class CordyDie : MonoBehaviour, ICordyController
{
	private Cordy mCordy;

	private float fallVelY;

	public MonoBehaviour AsBehaviour
	{
		get
		{
			return this;
		}
	}

	public void InitializeController(Cordy cordy)
	{
		mCordy = cordy;
	}

	public bool CanEnterController(ICordyController previousController)
	{
		return true;
	}

	public bool CanLeaveController(ICordyController nextController)
	{
		return mCordy.Body.position.y < 2f;
	}

	public void EnterController(ICordyController previousController)
	{
		CordyFX component = mCordy.GetComponent<CordyFX>();
		component.disableAllFX = true;
		if (!mCordy.Body.isKinematic)
		{
			mCordy.Body.velocity = Vector3.zero;
		}
		mCordy.Body.isKinematic = true;
		mCordy.EnableSnapToPlane(false);
		mCordy.DisablePlaneToggle(null);
		CordyInput.Inst.enabled = false;
		HUD.Inst.Hide();
		if (Cordy.Inst.Body.position.y > 15000f)
		{
			Cordy.Inst.Body.position = new Vector3(Cordy.Inst.Body.position.x, 15000f, Cordy.Inst.Body.position.z);
			Cordy.Inst.Root.position = new Vector3(Cordy.Inst.Root.position.x, 15000f, Cordy.Inst.Root.position.z);
		}
		fallVelY = 0f;
		ResumeData.Inst.resume = false;
		ResumeData.Inst.Save();
		SceneMgr.Inst.ResetPlacementStreams();
		mCordy.Rig.Player.BlendTo("fallFromHigh");
	}

	public void FixedUpdateController()
	{
		CordyFX component = mCordy.GetComponent<CordyFX>();
		float num = Mathf.Sin(fallVelY * 0.03f);
		if (num > 0.75f)
		{
			Cordy.Inst.Rig.SetBaseScreenImage(component.faces.run);
		}
		else if (num > 0.375f)
		{
			Cordy.Inst.Rig.SetBaseScreenImage(component.faces.walk);
		}
		else
		{
			Cordy.Inst.Rig.SetBaseScreenImage(component.faces.falling);
		}
		fallVelY += -500f * Time.deltaTime;
		if (fallVelY < -5000f)
		{
			fallVelY = -5000f;
		}
		float x = 0f - mCordy.Root.position.x;
		float z = 0f - mCordy.Root.position.z;
		mCordy.Root.position += new Vector3(x, fallVelY, z) * Time.deltaTime;
		if (mCordy.Root.position.y < 0.5f)
		{
			mCordy.Root.position = new Vector3(MathUtil.Clamp(mCordy.Root.position.x, -2f, 2f), 0f, 0f);
			mCordy.RequestController<CordyFreefall>(true);
		}
		if (mCordy.Root.position.y + fallVelY * 0.2f < 2f)
		{
			mCordy.Rig.Player.BlendTo("landFromHighFall");
		}
		Jukebox.Inst.PlaySFXLoop("SFX_CS_RocketLoop");
		mCordy.EnablePlaneToggle(null);
		mCordy.ResetPlane();
	}

	public void LeaveController(ICordyController nextController)
	{
		mCordy.Body.position = new Vector3(mCordy.Body.position.x, mCordy.Body.position.y, 0f);
		mCordy.Root.position = new Vector3(mCordy.Root.position.x, mCordy.Root.position.y, 0f);
		mCordy.Rig.ResetRotorTarget();
		mCordy.EnableSnapToPlane(true);
		mCordy.EnablePlaneToggle(null);
		mCordy.ResetPlane();
		bool flag = CordyStatus.Inst.cordyMaxHeight > 30f;
		CordyFX component = mCordy.GetComponent<CordyFX>();
		component.disableAllFX = false;
		if (flag)
		{
			component.bigLandQueued = true;
		}
		mCordy.Body.isKinematic = false;
		if (TitleSequence.Inst != null)
		{
			TitleSequence.Inst.Restart();
			if (flag)
			{
				UpdateMgr.Inst.StartSequence(null, EnforceO());
			}
		}
		else
		{
			SceneMgr.Inst.ResetStreams();
			UpdateMgr.Inst.StartSequence(null, EnableInputLater());
		}
		if (flag)
		{
			Jukebox.Inst.PlaySFX("SFX_CS_MeteorExplodes");
		}
	}

	private IEnumerator EnableInputLater()
	{
		yield return WaitTimer.Wait(2.5f);
		CordyInput.Inst.enabled = true;
	}

	private IEnumerator EnforceO()
	{
		CordyFX fx = mCordy.GetComponent<CordyFX>();
		Cordy.Inst.Rig.SetModalScreenImage(fx.faces.falling);
		yield return WaitTimer.Wait(1f);
		Cordy.Inst.Rig.SetModalScreenImage(fx.faces.pullUp);
		yield return WaitTimer.Wait(0.25f);
		Cordy.Inst.Rig.SetModalScreenImage(fx.faces.run);
		yield return WaitTimer.Wait(0.125f);
		Cordy.Inst.Rig.ClearModalScreenImage();
	}
}
