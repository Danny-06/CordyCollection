using System;
using UnityEngine;

[Serializable]
public class EmitterId
{
	[HideInInspector]
	public int globalEmitterIndex = -1;

	[HideInInspector]
	public ParticleEmitter emitterPrefab;

	[HideInInspector]
	public Transform otherPrefab;

	public GlobalEmitters.Emitter globalEmitterPrefab
	{
		get
		{
			if (globalEmitterIndex >= 0 && GlobalEmitters.Inst != null)
			{
				GlobalEmitters.Emitter[] emitters = GlobalEmitters.Inst.emitters;
				if (globalEmitterIndex < emitters.Length)
				{
					return emitters[globalEmitterIndex];
				}
			}
			return null;
		}
	}
}
