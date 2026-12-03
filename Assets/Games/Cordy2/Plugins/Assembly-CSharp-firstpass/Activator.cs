using UnityEngine;

[AddComponentMenu("Gameplay/Activator")]
public class Activator : Dispatcher
{
	public enum Style
	{
		NormalWithCompatibilityCheck = 0,
		Normal = 1,
		ComponentsOnly = 2,
		FullyRecursive = 3,
		UpwardActivating = 4,
		SelfReparentingOnActivate = 5,
		ChildReparentingOnDeactivate = 6,
		DoNothing = 7
	}

	public GameObject target;

	public Style style;

	public bool setRecursively = true;

	private Transform targetRoot;

	public event Callback onActivateTarget;

	public event Callback onDeactivateTarget;

	public static void ActivateObject(GameObject go, bool active, Style style, bool oldSetRecursively, Transform targetRoot, Dispatcher sender)
	{
		switch (style)
		{
		case Style.NormalWithCompatibilityCheck:
			go.SetActive(active);
			break;
		case Style.Normal:
			go.SetActive(active);
			break;
		case Style.ComponentsOnly:
			ComponentsOnly(go, active);
			break;
		case Style.FullyRecursive:
			FullyRecursive(go, active);
			break;
		case Style.UpwardActivating:
			UpwardActivating(go, targetRoot, active);
			break;
		case Style.SelfReparentingOnActivate:
			SelfReparentingOnActivate(go, targetRoot, active);
			break;
		case Style.ChildReparentingOnDeactivate:
			ChildReparentingOnDeactivate(go, targetRoot, active);
			break;
		case Style.DoNothing:
			break;
		}
	}

	private static void ComponentsOnly(GameObject go, bool active)
	{
		Behaviour[] components = go.GetComponents<Behaviour>();
		foreach (Behaviour behaviour in components)
		{
			behaviour.enabled = active;
		}
		Renderer[] components2 = go.GetComponents<Renderer>();
		foreach (Renderer renderer in components2)
		{
			renderer.enabled = active;
		}
		Collider[] components3 = go.GetComponents<Collider>();
		foreach (Collider collider in components3)
		{
			collider.enabled = active;
		}
	}

	private static void FullyRecursive(GameObject go, bool active)
	{
		Transform[] componentsInChildren = go.GetComponentsInChildren<Transform>(true);
		foreach (Transform transform in componentsInChildren)
		{
			transform.gameObject.SetActive(active);
		}
	}

	private static void UpwardActivating(GameObject go, Transform targetRoot, bool active)
	{
		go.SetActive(active);
		if (!active || go.activeInHierarchy)
		{
			return;
		}
		Transform transform = targetRoot;
		Transform parent = targetRoot.parent;
		while (!go.activeInHierarchy)
		{
			if (!parent.gameObject.activeSelf)
			{
				parent.gameObject.SetActive(true);
			}
			foreach (Transform item in parent)
			{
				if (item.gameObject.activeSelf && item != transform)
				{
					item.gameObject.SetActive(false);
				}
			}
			transform = parent;
			parent = parent.parent;
		}
	}

	private static void SelfReparentingOnActivate(GameObject go, Transform targetRoot, bool active)
	{
		go.SetActive(active);
		if (active && !go.activeInHierarchy)
		{
			do
			{
				targetRoot.parent = targetRoot.parent.parent;
			}
			while (!go.activeInHierarchy);
		}
	}

	private static void ChildReparentingOnDeactivate(GameObject go, Transform targetRoot, bool active)
	{
		if (active == go.activeSelf)
		{
			return;
		}
		if (!active && targetRoot.childCount != 0)
		{
			Transform[] array = new Transform[targetRoot.childCount];
			int num = 0;
			foreach (Transform item in targetRoot)
			{
				array[num++] = item;
			}
			Transform parent = targetRoot.parent;
			Transform[] array2 = array;
			foreach (Transform transform2 in array2)
			{
				transform2.parent = parent;
			}
		}
		go.SetActive(active);
	}

	private void SetTargetActive(bool active, Dispatcher d)
	{
		if ((bool)this)
		{
			GameObject gameObject = ((!(target != null)) ? base.gameObject : target);
			if (!targetRoot)
			{
				targetRoot = gameObject.transform;
			}
			ActivateObject(gameObject, active, style, setRecursively, targetRoot, d);
		}
	}

	public void ActivateTarget(Dispatcher d)
	{
		SetTargetActive(true, d);
		if (onActivateTarget != null)
		{
			onActivateTarget(this);
		}
	}

	public void DeactivateTarget(Dispatcher d)
	{
		SetTargetActive(false, d);
		if (onDeactivateTarget != null)
		{
			onDeactivateTarget(this);
		}
	}
}
