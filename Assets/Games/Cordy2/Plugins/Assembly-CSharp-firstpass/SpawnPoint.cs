using System.Collections;
using UnityEngine;

public class SpawnPoint : ReloadableMonoBehaviour
{
	public Transform[] resetPositionRoots;

	private Vector3[] savedPositions;

	private Transform root;

	public bool invisible;

	public bool noLegs;

	public Material litUpMat;

	public Material litUpLegMat;

	private bool hideBall;

	private void Awake()
	{
		root = base.transform;
		base.gameObject.tag = "SpawnPoint";
		savedPositions = new Vector3[resetPositionRoots.Length];
		for (int i = 0; i < resetPositionRoots.Length; i++)
		{
			if ((bool)resetPositionRoots[i])
			{
				savedPositions[i] = resetPositionRoots[i].position;
			}
		}
		if (invisible)
		{
			Transform transform = root.Find("prop_respawnPoint");
			if ((bool)transform)
			{
				Object.Destroy(transform.gameObject);
			}
		}
		else if (noLegs)
		{
			Transform transform2 = root.Find("prop_respawnPoint/prop_pipe_flat1x1a");
			Transform transform3 = root.Find("prop_respawnPoint/prop_pipe_flat1x1b");
			if ((bool)transform2)
			{
				Object.Destroy(transform2.gameObject);
			}
			if ((bool)transform3)
			{
				Object.Destroy(transform3.gameObject);
			}
		}
	}

	public void OnRespawn()
	{
		for (int i = 0; i < resetPositionRoots.Length; i++)
		{
			if ((bool)resetPositionRoots[i])
			{
				resetPositionRoots[i].position = savedPositions[i];
			}
		}
		Transform transform = root.Find("prop_respawnPoint/m_prop_ferrisUVVertical");
		if ((bool)transform)
		{
			UpdateMgr.Inst.StartSequence(null, DoLightUp(transform, null, null, null, true));
		}
	}

	public static void OnSwitchedActiveSpawnPoint(SpawnPoint oldSpawnPoint, SpawnPoint newSpawnPoint)
	{
		if (!(oldSpawnPoint == newSpawnPoint))
		{
			if ((bool)oldSpawnPoint)
			{
				oldSpawnPoint.MoveOn();
			}
			if ((bool)newSpawnPoint)
			{
				newSpawnPoint.LightUp();
			}
		}
	}

	private void LightUp()
	{
		Transform transform = root.Find("prop_respawnPoint/m_prop_inGameBoard");
		Transform leg = root.Find("prop_respawnPoint/prop_pipe_flat1x1a");
		Transform leg2 = root.Find("prop_respawnPoint/prop_pipe_flat1x1b");
		Transform transform2 = root.Find("prop_respawnPoint/m_prop_ferrisUVVertical");
		if ((bool)transform2)
		{
			transform2.gameObject.SetActive(true);
			hideBall = false;
			UpdateMgr.Inst.StartSequence(null, DoLightUp(transform2, transform, leg, leg2));
			return;
		}
		if ((bool)transform || (bool)transform2)
		{
			if ((bool)Jukebox.Inst)
			{
				Jukebox.Inst.PlaySFX("SFX_C2_Checkpoint");
			}
			if (GlobalEmitters.Inst != null)
			{
				GlobalEmitters.Inst.EmitAt(GlobalEmitters.Inst.checkpoint, ((!transform) ? transform2 : transform).position + new Vector3(0f, -0.25f, -1f));
			}
		}
		FinalizeLightUp(transform, leg, leg2);
	}

	private void MoveOn()
	{
		Transform transform = root.Find("prop_respawnPoint/m_prop_ferrisUVVertical");
		if ((bool)transform)
		{
			if (transform.gameObject.activeInHierarchy)
			{
				transform.gameObject.SetActive(false);
				hideBall = false;
			}
			else
			{
				hideBall = true;
			}
		}
	}

	private IEnumerator DoLightUp(Transform ball, Transform board, Transform leg1, Transform leg2, bool isRespawn = false)
	{
		if (isRespawn)
		{
			yield return WaitTimer.Wait(0.25f);
		}
		else if ((bool)board || (bool)ball)
		{
			if ((bool)Jukebox.Inst)
			{
				Jukebox.Inst.PlaySFX("SFX_C2_Checkpoint");
			}
			if (GlobalEmitters.Inst != null)
			{
				GlobalEmitters.Inst.EmitAt(GlobalEmitters.Inst.checkpoint, ((!board) ? ball : board).position + new Vector3(0f, -0.25f, -1f));
			}
		}
		if ((bool)ball)
		{
			Vector3 targetScale = ball.localScale;
			for (float t = 0f; t < 0.25f; t += Time.deltaTime)
			{
				float f = t * 4f;
				float amt = Mathf.Lerp(0.75f, 1f, f) + (f - f * f) * 4f * 0.375f;
				ball.localScale = targetScale * amt;
				yield return null;
			}
			ball.localScale = targetScale;
		}
		FinalizeLightUp(board, leg1, leg2);
	}

	private void FinalizeLightUp(Transform board, Transform leg1, Transform leg2)
	{
		bool flag = false;
		if ((bool)litUpMat && (bool)board)
		{
			Renderer renderer = board.GetComponent<Renderer>();
			if ((bool)renderer && renderer.sharedMaterial != litUpMat)
			{
				renderer.sharedMaterial = litUpMat;
				flag = true;
			}
		}
		if ((bool)litUpLegMat)
		{
			if ((bool)leg1)
			{
				Renderer renderer2 = leg1.GetComponent<Renderer>();
				if ((bool)renderer2 && renderer2.sharedMaterial != litUpLegMat)
				{
					renderer2.sharedMaterial = litUpLegMat;
					flag = true;
				}
			}
			if ((bool)leg2)
			{
				Renderer renderer3 = leg2.GetComponent<Renderer>();
				if ((bool)renderer3 && renderer3.sharedMaterial != litUpLegMat)
				{
					renderer3.sharedMaterial = litUpLegMat;
					flag = true;
				}
			}
		}
		if (flag && (bool)Jukebox.Inst)
		{
			Jukebox.Inst.PlaySFX("SFX_C2_Pop");
		}
	}

	private void OnEnable()
	{
		if (hideBall)
		{
			UpdateMgr.Inst.StartSequence(null, DoMoveOn());
		}
	}

	private IEnumerator DoMoveOn()
	{
		MoveOn();
		yield break;
	}
}
