using UnityEngine;

public class CoronaFX : ReloadableMonoBehaviour
{
	private ParticleEmitter[] mEmitters;

	private Transform mRoot;

	private void Awake()
	{
		mRoot = base.transform;
		mEmitters = GetComponentsInChildren<ParticleEmitter>(true);
	}

	private void Update()
	{
		mRoot.rotation = Quaternion.identity;
	}

	private void Start()
	{
		FlareMgr.Inst.RegisterFlare(this);
	}

	private void OnDestroy()
	{
		if (FlareMgr.Inst != null)
		{
			FlareMgr.Inst.UnregisterFlare(this);
		}
	}

	public void Enable(bool flag)
	{
		ParticleEmitter[] array = mEmitters;
		foreach (ParticleEmitter particleEmitter in array)
		{
			particleEmitter.enabled = flag;
		}
	}
}
