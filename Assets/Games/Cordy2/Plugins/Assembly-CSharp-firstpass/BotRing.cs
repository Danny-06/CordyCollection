using System.Collections;
using UnityEngine;

public class BotRing : ReloadableMonoBehaviour
{
	public enum BotType
	{
		None = 0,
		Volt = 1,
		Smash = 2,
		Magnet = 3,
		Copter = 4
	}

	private const float updateInterval = 0.1f;

	private Transform root;

	public BotType botType;

	public Material lightUpScreenMat;

	public Renderer screenRenderer;

	private Material unlitScreenMat;

	public Material lightUpEdgeMat;

	public Renderer edgeRenderer;

	private Material unlitEdgeMat;

	public Material lightUpSonarMat;

	public Renderer sonarRenderer;

	private Material unlitSonarMat;

	private CoroutineHandle updateCoro;

	private bool isAttachedToCordy;

	private bool firstUpdateAfterEnable;

	private void Awake()
	{
		root = base.transform;
		if ((bool)screenRenderer)
		{
			unlitScreenMat = screenRenderer.sharedMaterial;
		}
		if ((bool)edgeRenderer)
		{
			unlitEdgeMat = edgeRenderer.sharedMaterial;
		}
		if ((bool)sonarRenderer)
		{
			unlitSonarMat = sonarRenderer.sharedMaterial;
		}
	}

	private void Start()
	{
		updateCoro = UpdateMgr.Inst.StartSequence(base.gameObject, DoUpdate());
	}

	private void OnEnable()
	{
		firstUpdateAfterEnable = true;
		if (updateCoro != null)
		{
			UpdateMgr.Inst.ResumeSequence(updateCoro);
		}
	}

	private IEnumerator DoUpdate()
	{
		yield return WaitTimer.Wait(Random.Range(0f, 0.1f));
		while (true)
		{
			bool newAttachedToCordy = false;
			switch (botType)
			{
			case BotType.Volt:
				newAttachedToCordy = Volt.Inst;
				break;
			case BotType.Smash:
				newAttachedToCordy = SmashBot.Inst;
				break;
			case BotType.Magnet:
				newAttachedToCordy = MagnetBot.Inst;
				break;
			case BotType.Copter:
				newAttachedToCordy = CopterBot.Inst;
				break;
			}
			if (isAttachedToCordy != newAttachedToCordy)
			{
				isAttachedToCordy = newAttachedToCordy;
				if ((bool)screenRenderer && (bool)lightUpScreenMat)
				{
					screenRenderer.sharedMaterial = ((!newAttachedToCordy) ? unlitScreenMat : lightUpScreenMat);
				}
				if ((bool)edgeRenderer && (bool)lightUpEdgeMat)
				{
					edgeRenderer.sharedMaterial = ((!newAttachedToCordy) ? unlitEdgeMat : lightUpEdgeMat);
				}
				if ((bool)sonarRenderer && (bool)lightUpSonarMat)
				{
					sonarRenderer.sharedMaterial = ((!newAttachedToCordy) ? unlitSonarMat : lightUpSonarMat);
				}
				if (!firstUpdateAfterEnable && GlobalEmitters.Inst != null)
				{
					GlobalEmitters.Inst.EmitAt(GlobalEmitters.Inst.checkpoint, root.position);
				}
			}
			if (firstUpdateAfterEnable)
			{
				firstUpdateAfterEnable = false;
				if (!newAttachedToCordy && GlobalEmitters.Inst != null)
				{
					GlobalEmitters.Inst.EmitAt(GlobalEmitters.Inst.checkpoint, root.position);
				}
			}
			yield return WaitTimer.Wait(0.1f);
		}
	}
}
