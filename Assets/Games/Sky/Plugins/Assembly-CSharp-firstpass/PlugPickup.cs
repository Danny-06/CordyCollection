using System.Collections;
using UnityEngine;

public class PlugPickup : MonoBehaviour, IGatherable
{
	public float rotorSpeed = 1f;

	private Transform mRotor;

	bool IGatherable.CanGather()
	{
		return true;
	}

	GatherableApp IGatherable.GetApp()
	{
		GatherableApp gatherableApp = new GatherableApp();
		gatherableApp.screenImage = null;
		gatherableApp.id = string.Empty;
		return gatherableApp;
	}

	void IGatherable.Gather(out Transform item)
	{
		item = mRotor;
	}

	private void Start()
	{
		mRotor = base.transform.Find("Rotor");
	}

	private void Update()
	{
		if ((bool)mRotor)
		{
			mRotor.RotateAround(Vector3.up, rotorSpeed * Time.deltaTime);
		}
	}

	private void OnTriggerEnter(Collider c0)
	{
		if (c0.CompareTag("Player"))
		{
			Cordy.Inst.GetController<CordyGather>().Gather(this);
			GetComponentInChildren<ParticleEmitter>().emit = false;
			StartCoroutine(DoDestroy());
		}
	}

	private IEnumerator DoDestroy()
	{
		yield return new WaitForSeconds(1f);
		Object.Destroy(base.gameObject);
	}
}
