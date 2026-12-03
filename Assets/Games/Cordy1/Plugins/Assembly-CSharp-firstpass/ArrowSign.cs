using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowSign : MonoBehaviour, IDynamicActor
{
	private const string PREFIX = "RotateTo ";

	public float[] targetRotations;

	public Transform rotor;

	public float extraSpin = 10f;

	public float delay;

	public IEnumerable<string> ListDynamicActions()
	{
		if (targetRotations != null)
		{
			for (int i = 0; i < targetRotations.Length; i++)
			{
				yield return "RotateTo " + targetRotations[i];
			}
		}
	}

	public void DoAction(Dispatcher sender, string action)
	{
		string s = action.Replace("RotateTo ", string.Empty);
		float target = float.Parse(s);
		UpdateMgr.Inst.StartSequence(base.gameObject, DoRotation(target));
	}

	private IEnumerator DoRotation(float target)
	{
		for (float time = 0f; time < delay; time += Time.deltaTime)
		{
			yield return null;
		}
		target = 360f * extraSpin + target;
		Vector3 original = rotor.localEulerAngles;
		float cur = original.z;
		while (cur < target - 0.2f)
		{
			cur = Ease.Towards(cur, target, 0.8f);
			rotor.localRotation = Quaternion.Euler(original.x, original.y, cur);
			yield return null;
		}
	}

	private void Start()
	{
	}

	private void Update()
	{
	}
}
