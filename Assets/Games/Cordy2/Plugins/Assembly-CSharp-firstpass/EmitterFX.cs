using UnityEngine;

public class EmitterFX : ReloadableMonoBehaviour
{
	public EmitterId[] emitterPrefabs;

	public Vector3 extraWorldVelocity;

	public Vector3 worldPositionOffset;

	public bool oriented;

	public bool parented;

	public string sndId;

	public float sndPitch = 1f;

	public int disabledFrame = int.MaxValue;

	public bool emitOnEnable;

	public bool emitOnCreate;

	public bool emitOnDestroy;

	private Transform root;

	private void Awake()
	{
		root = base.transform;
	}

	private void Start()
	{
		if (emitOnCreate)
		{
			Emit(null);
		}
	}

	private void OnApplicationQuit()
	{
		emitOnDestroy = false;
		emitOnCreate = false;
	}

	private void OnDestroy()
	{
		if (emitOnDestroy && Time.frameCount <= disabledFrame && !UpdateMgr.isQuittingOrExitingLevel)
		{
			Emit(null);
		}
	}

	private void OnEnable()
	{
		if (emitOnEnable)
		{
			Emit(null);
		}
		disabledFrame = int.MaxValue;
	}

	private void OnDisable()
	{
		disabledFrame = Time.frameCount;
	}

	public void Emit(Dispatcher sender)
	{
		int num = emitterPrefabs.Length;
		EmitterId emitterId;
		switch (num)
		{
		case 0:
			return;
		case 1:
			emitterId = emitterPrefabs[0];
			break;
		default:
			emitterId = emitterPrefabs[Random.Range(0, num)];
			break;
		}
		GlobalEmitters.Emitter globalEmitterPrefab = emitterId.globalEmitterPrefab;
		if (globalEmitterPrefab != null)
		{
			GlobalEmitters.Inst.EmitEx(globalEmitterPrefab, root.position + worldPositionOffset, (!oriented) ? Vector3.up : root.up, extraWorldVelocity);
		}
		ParticleEmitter emitterPrefab = emitterId.emitterPrefab;
		if (emitterPrefab != null)
		{
			ParticleEmitter particleEmitter = SceneHelper.Duplicate(emitterPrefab, root.position + worldPositionOffset, (!oriented) ? Quaternion.identity : root.rotation);
			if ((bool)particleEmitter)
			{
				particleEmitter.worldVelocity += extraWorldVelocity;
			}
			if (parented)
			{
				particleEmitter.transform.parent = root;
			}
		}
		Transform otherPrefab = emitterId.otherPrefab;
		if (otherPrefab != null)
		{
			Transform transform = SceneHelper.Duplicate(otherPrefab, root.position + worldPositionOffset, (!oriented) ? Quaternion.identity : root.rotation);
			if (parented)
			{
				transform.parent = root;
			}
		}
		if (sndId != null && sndId.Length != 0 && (bool)Jukebox.Inst)
		{
			Jukebox.Inst.PlaySFX(sndId, sndPitch);
		}
	}
}
