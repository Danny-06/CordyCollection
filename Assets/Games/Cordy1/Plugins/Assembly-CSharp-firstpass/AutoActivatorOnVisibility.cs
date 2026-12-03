using UnityEngine;

public class AutoActivatorOnVisibility : MonoBehaviour
{
	private Renderer[] mRenderers;

	private Rigidbody[] mBodies;

	public int visibleCount;

	private Transform[] mRendererParents;

	private Vector3[] mRendererLocations;

	private Transform outerParent;

	public event ActivatorCallback onBecameVisible;

	public event ActivatorCallback onBecameInvisible;

	private void Start()
	{
		mRenderers = GetComponentsInChildren<Renderer>();
		mBodies = GetComponentsInChildren<Rigidbody>();
		mRendererParents = new Transform[mRenderers.Length];
		mRendererLocations = new Vector3[mRenderers.Length];
		Animation[] componentsInChildren = GetComponentsInChildren<Animation>(true);
		foreach (Animation animation in componentsInChildren)
		{
			animation.cullingType = AnimationCullingType.AlwaysAnimate;
		}
		int num = mRenderers.Length;
		for (int j = 0; j < num; j++)
		{
			Renderer renderer = mRenderers[j];
			renderer.gameObject.AddComponent<AutoActivatorOnVisibilityHelper>().Owner = this;
			mRendererParents[j] = renderer.transform.parent;
			mRendererLocations[j] = renderer.transform.localPosition;
		}
		outerParent = base.transform.parent;
		visibleCount = 1;
		OnChildBecameInvisible();
	}

	private void OnDestroy()
	{
		visibleCount += 999;
	}

	public void OnChildBecameVisible()
	{
		visibleCount++;
		if (visibleCount != 1)
		{
			return;
		}
		base.gameObject.SetActive(true);
		int num = mBodies.Length;
		for (int i = 0; i < num; i++)
		{
			Rigidbody rigidbody = mBodies[i];
			if ((bool)rigidbody)
			{
				rigidbody.WakeUp();
			}
		}
		int num2 = mRenderers.Length;
		for (int j = 0; j < num2; j++)
		{
			Renderer renderer = mRenderers[j];
			if ((bool)renderer && (bool)renderer.gameObject)
			{
				renderer.transform.parent = mRendererParents[j];
				renderer.transform.localPosition = mRendererLocations[j];
			}
		}
		if (onBecameVisible != null)
		{
			onBecameVisible();
		}
	}

	public void OnChildBecameInvisible()
	{
		visibleCount--;
		if (visibleCount < 0)
		{
			visibleCount = 0;
		}
		if (visibleCount != 0 || !base.gameObject.activeInHierarchy)
		{
			return;
		}
		base.gameObject.SetActive(false);
		int num = mRenderers.Length;
		for (int i = 0; i < num; i++)
		{
			Renderer renderer = mRenderers[i];
			if ((bool)renderer && (bool)renderer.gameObject && !(renderer is ParticleRenderer))
			{
				renderer.transform.parent = outerParent;
			}
		}
		if (onBecameInvisible != null)
		{
			onBecameInvisible();
		}
	}

	public void PreventDeactivation()
	{
		OnChildBecameVisible();
	}

	public void ReAllowDeactivation()
	{
		OnChildBecameInvisible();
	}
}
