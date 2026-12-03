using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class PseudoComponents : MonoBehaviour
{
	public PseudoGameObject[] pseudoRoots;

	public static List<PseudoComponents> allPseudoComponents;

	public Matrix4x4 origWorldToLocal;

	private CoroutineHandle updateCoroutine;

	private void Start()
	{
		if (!Application.isPlaying)
		{
			PseudoGameObject[] array = pseudoRoots;
			foreach (PseudoGameObject pseudoGameObject in array)
			{
				pseudoGameObject.PreviewAwake();
			}
			return;
		}
		bool flag = false;
		for (int j = 0; j < 16; j++)
		{
			if (!MathUtil.NearZero(origWorldToLocal[j]))
			{
				flag = true;
				break;
			}
		}
		Matrix4x4 parentLocalToWorld = ((!flag) ? Matrix4x4.identity : (base.transform.localToWorldMatrix * origWorldToLocal));
		PseudoGameObject[] array2 = pseudoRoots;
		foreach (PseudoGameObject pseudoGameObject2 in array2)
		{
			pseudoGameObject2.Awake(parentLocalToWorld);
		}
		if (allPseudoComponents == null)
		{
			allPseudoComponents = new List<PseudoComponents>();
		}
		allPseudoComponents.Add(this);
		OnEnable();
	}

	private void OnDestroy()
	{
		if (Application.isPlaying)
		{
			PseudoGameObject[] array = pseudoRoots;
			foreach (PseudoGameObject pseudoGameObject in array)
			{
				pseudoGameObject.OnDestroy();
			}
			if (allPseudoComponents != null)
			{
				allPseudoComponents.Remove(this);
			}
			OnDisable();
		}
	}

	private void OnEnable()
	{
		if (Application.isPlaying)
		{
			Debug.Log(string.Concat("OnEnable! ", this, "\n"), this);
			if (UpdateMgr.Inst != null && updateCoroutine == null)
			{
				updateCoroutine = UpdateMgr.Inst.StartSequence(null, DoUpdate(), SequenceType.RealTime, true);
			}
		}
	}

	private void OnDisable()
	{
		if (Application.isPlaying)
		{
			Debug.Log(string.Concat("OnDisable! ", this, "\n"), this);
			if (UpdateMgr.Inst != null && updateCoroutine != null)
			{
				UpdateMgr.Inst.StopSequence(updateCoroutine);
				updateCoroutine = null;
			}
		}
	}

	private IEnumerator DoUpdate()
	{
		while (true)
		{
			// Port: two Debug.Log calls stood here, before and after the yield. They ran every frame for every
			// object of this kind, which wrote about 240 lines a second into the player log.
			yield return null;
			Render();
		}
	}

	private void Render()
	{
		PseudoGameObject[] array = pseudoRoots;
		foreach (PseudoGameObject pseudoGameObject in array)
		{
			pseudoGameObject.Render();
		}
	}

	private void Update()
	{
		if (Application.isPlaying)
		{
			return;
		}
		PseudoGameObject[] array = pseudoRoots;
		foreach (PseudoGameObject pseudoGameObject in array)
		{
			if (pseudoGameObject.components_MeshRenderer.Length != 0 && pseudoGameObject.components_MeshRenderer[0].gameObject == null)
			{
				pseudoGameObject.PreviewAwake();
			}
		}
		Render();
	}

	public static void RenderAll()
	{
		int count = allPseudoComponents.Count;
		for (int i = 0; i < count; i++)
		{
			allPseudoComponents[i].Render();
		}
	}
}
