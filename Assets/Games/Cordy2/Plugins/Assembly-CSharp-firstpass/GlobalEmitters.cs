using System;
using System.Collections;
using UnityEngine;

public class GlobalEmitters : ReloadableMonoBehaviour
{
	[Serializable]
	public class Emitter
	{
		public ParticleEmitter emitterPrefab;

		[NonSerialized]
		public ParticleEmitter emitter;

		[NonSerialized]
		public ParticleRenderer renderer;

		[NonSerialized]
		public ParticleAnimator animator;

		[NonSerialized]
		public Transform transform;

		[NonSerialized]
		public bool enabled;
	}

	public static GlobalEmitters Inst;

	public Emitter blockBreak;

	public Emitter blockBreakSmall;

	public Emitter blockUnBreak;

	public Emitter blockUnBreakSmall;

	public Emitter zapBurst;

	public Emitter zapBurstBig;

	public Emitter land;

	public Emitter bigLand;

	public Emitter jump;

	public Emitter kaboom;

	public Emitter smashShockwave;

	public Emitter bubbles;

	public Emitter blockBreakLarge;

	public Emitter blockBreakHuge;

	public Emitter blockUnBreakLarge;

	public Emitter blockUnBreakHuge;

	public Emitter splash;

	public Emitter sparkBurstDark;

	public Emitter wetLand;

	public Emitter checkpoint;

	public Emitter gearGet;

	public Emitter bigGearGet;

	public Emitter spring;

	public Emitter bumper2;

	public Emitter bumperBlue;

	[NonSerialized]
	public Emitter[] emitters;

	private Emitter[] GetEmitterArray()
	{
		return new Emitter[25]
		{
			blockBreak, blockBreakSmall, blockUnBreak, blockUnBreakSmall, zapBurst, zapBurstBig, land, bigLand, jump, kaboom,
			smashShockwave, bubbles, blockBreakLarge, blockBreakHuge, blockUnBreakLarge, blockUnBreakHuge, splash, sparkBurstDark, wetLand, checkpoint,
			gearGet, bigGearGet, spring, bumper2, bumperBlue
		};
	}

	public void EmitAt(Emitter emitter, Vector3 position)
	{
		SetEnabled(emitter, true);
		emitter.transform.localPosition = position;
		emitter.emitter.Emit();
	}

	public void EmitEx(Emitter emitter, Vector3 position, Vector3 upVector, Vector3 extraVelocity)
	{
		SetEnabled(emitter, true);
		emitter.transform.localPosition = position;
		emitter.transform.up = upVector;
		Vector3 worldVelocity = emitter.emitter.worldVelocity;
		emitter.emitter.worldVelocity = worldVelocity + extraVelocity;
		emitter.emitter.Emit();
		emitter.emitter.worldVelocity = worldVelocity;
	}

	public void ClearParticles(Emitter emitter)
	{
		emitter.emitter.ClearParticles();
	}

	public Emitter RegisterExtraEmitter(ParticleEmitter particleEmitter)
	{
		if (!particleEmitter)
		{
			return null;
		}
		Emitter emitter = new Emitter();
		InitializeEmitter(emitter, particleEmitter);
		ArrayHelper.Add(ref emitters, emitter);
		return emitter;
	}

	public void EmitGradually(Emitter emitter)
	{
		SetEnabled(emitter, true);
		emitter.emitter.emit = true;
		emitter.emitter.Emit(1);
	}

	private void Awake()
	{
		emitters = GetEmitterArray();
		Emitter[] array = emitters;
		foreach (Emitter emitter in array)
		{
			ParticleEmitter particleEmitter = SceneHelper.Duplicate(emitter.emitterPrefab);
			if ((bool)particleEmitter)
			{
				particleEmitter.transform.parent = base.transform;
				InitializeEmitter(emitter, particleEmitter);
				if ((bool)emitter.emitter)
				{
					emitter.emitter.emit = false;
				}
			}
		}
		Inst = this;
	}

	private void OnDestroy()
	{
		if (Inst == this)
		{
			Inst = null;
		}
	}

	private void InitializeEmitter(Emitter emitter, ParticleEmitter particleEmitter)
	{
		emitter.emitter = particleEmitter;
		if ((bool)emitter.emitter)
		{
			emitter.transform = emitter.emitter.transform;
			emitter.renderer = emitter.emitter.GetComponent<ParticleRenderer>();
			emitter.animator = emitter.emitter.GetComponent<ParticleAnimator>();
			if (emitter.animator != null)
			{
				emitter.animator.autodestruct = false;
			}
			emitter.enabled = true;
			SetEnabled(emitter, false);
		}
	}

	private void SetEnabled(Emitter emitter, bool enabled)
	{
		if (emitter.enabled != enabled)
		{
			emitter.enabled = enabled;
			emitter.emitter.enabled = enabled;
			emitter.renderer.enabled = enabled;
		}
	}

	public void Initialize()
	{
		UpdateMgr.Inst.StartSequence(null, DoStart());
	}

	private IEnumerator DoStart()
	{
		while (true)
		{
			for (int i = 0; i < emitters.Length; i++)
			{
				Emitter emitter = emitters[i];
				if (emitter.enabled)
				{
					if (!emitter.emitter)
					{
						emitter.enabled = false;
					}
					else if (emitter.emitter.particleCount <= 0)
					{
						SetEnabled(emitter, false);
					}
				}
				yield return null;
			}
			yield return null;
		}
	}
}
