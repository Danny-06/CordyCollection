using UnityEngine;

public class CordyReentryFX : MonoBehaviour
{
	public Transform reentryPrefab;

	private Transform reentryObject;

	private ParticleEmitter[] reentryEmitters;

	private Cordy mCordy;

	private bool mReentryFXOn;

	private Vector3 mLastPos;

	private void OnCordyStarted(Cordy c)
	{
		mCordy = c;
	}

	private void Update()
	{
		if (!mReentryFXOn)
		{
			if (mCordy.IsDying)
			{
				mReentryFXOn = true;
				reentryObject = SceneHelper.Duplicate(reentryPrefab, mCordy.Root.position);
				reentryObject.parent = mCordy.Root;
				reentryEmitters = reentryObject.GetComponentsInChildren<ParticleEmitter>();
			}
			return;
		}
		Vector3 position = reentryObject.position;
		float num = 1f / (Time.deltaTime + 1E-05f);
		ParticleEmitter[] array = reentryEmitters;
		foreach (ParticleEmitter particleEmitter in array)
		{
			if ((bool)particleEmitter)
			{
				Vector3 worldVelocity = particleEmitter.worldVelocity;
				worldVelocity.x = (mLastPos.x - position.x) * num;
				particleEmitter.worldVelocity = worldVelocity;
			}
		}
		if (!mCordy.IsDying)
		{
			mReentryFXOn = false;
			ParticleEmitter[] array2 = reentryEmitters;
			foreach (ParticleEmitter particleEmitter2 in array2)
			{
				if ((bool)particleEmitter2)
				{
					particleEmitter2.emit = false;
					particleEmitter2.GetComponent<ParticleAnimator>().damping = 0.05f;
				}
			}
			reentryEmitters = null;
		}
		mLastPos = position;
		Jukebox.Inst.PlaySFXLoop("SFX_CS_RocketLoop");
	}
}
