using UnityEngine;

public static class SceneHelper
{
	public static T SearchUpwardsFor<T>(Transform t) where T : Component
	{
		while ((bool)t)
		{
			T component = t.GetComponent<T>();
			if (component != null)
			{
				return component;
			}
			t = t.parent;
		}
		return (T)null;
	}

	public static T SearchUpwardsForHighest<T>(Transform t) where T : Component
	{
		T result = (T)null;
		while ((bool)t)
		{
			T component = t.GetComponent<T>();
			if (component != null)
			{
				result = component;
			}
			t = t.parent;
		}
		return result;
	}

	public static T SearchUpwardsFor<T>(Transform t, Transform stop) where T : Component
	{
		while ((bool)t && t != stop)
		{
			T component = t.GetComponent<T>();
			if (component != null)
			{
				return component;
			}
			t = t.parent;
		}
		return (!t) ? ((T)null) : t.GetComponent<T>();
	}

	public static T Find<T>() where T : Object
	{
		return (T)Object.FindObjectOfType(typeof(T));
	}

	public static string FullPathName(Transform t)
	{
		if (t.parent == null)
		{
			return t.name;
		}
		return FullPathName(t.parent) + "." + t.name;
	}

	public static string GetSearchablePathName(Transform t, Transform root)
	{
		if (t == root || t == null)
		{
			return null;
		}
		string searchablePathName = GetSearchablePathName(t.parent, root);
		if (searchablePathName == null)
		{
			return t.name;
		}
		return searchablePathName + "/" + t.name;
	}

	public static T Duplicate<T>(T prefab) where T : Object
	{
		if (!prefab)
		{
			return (T)null;
		}
		return Object.Instantiate(prefab) as T;
	}

	public static T Duplicate<T>(T prefab, Vector3 position) where T : Object
	{
		if (!prefab)
		{
			return (T)null;
		}
		return Object.Instantiate(prefab, position, Quaternion.identity) as T;
	}

	public static T Duplicate<T>(T prefab, Vector3 position, Quaternion rotation) where T : Object
	{
		if (!prefab)
		{
			return (T)null;
		}
		return Object.Instantiate(prefab, position, rotation) as T;
	}

	public static Transform DuplicateInHierarchy(Transform template)
	{
		if (!template)
		{
			return null;
		}
		Transform parent = template.parent;
		if (!parent)
		{
			return Duplicate(template);
		}
		Vector3 localPosition = template.localPosition;
		Quaternion localRotation = template.localRotation;
		Vector3 localScale = template.localScale;
		Transform transform = (Transform)Object.Instantiate(template);
		transform.parent = parent;
		transform.localPosition = localPosition;
		transform.localRotation = localRotation;
		transform.localScale = localScale;
		return transform;
	}

	public static bool IsObjectStaticallyPlaced(GameObject obj)
	{
		if (!obj)
		{
			return false;
		}
		if (obj.isStatic)
		{
			return true;
		}
		if (obj.tag == "StaticRoot")
		{
			return true;
		}
		Transform parent = obj.transform.parent;
		if (parent == null)
		{
			return false;
		}
		return IsObjectStaticallyPlaced(parent.gameObject);
	}

	public static T FastGetComponentInChildren<T>(Component c) where T : Component
	{
		T[] componentsInChildren = c.GetComponentsInChildren<T>();
		int num = 0;
		if (num < componentsInChildren.Length)
		{
			return componentsInChildren[num];
		}
		return (T)null;
	}

	public static T FastGetComponentInChildren<T>(GameObject go) where T : Component
	{
		T[] componentsInChildren = go.GetComponentsInChildren<T>();
		int num = 0;
		if (num < componentsInChildren.Length)
		{
			return componentsInChildren[num];
		}
		return (T)null;
	}

	public static T GetComponentInChildrenIncludingDisabled<T>(Component c) where T : Component
	{
		T[] componentsInChildren = c.GetComponentsInChildren<T>(true);
		int num = 0;
		if (num < componentsInChildren.Length)
		{
			return componentsInChildren[num];
		}
		return (T)null;
	}

	public static T GetComponentInChildrenIncludingDisabled<T>(GameObject go) where T : Component
	{
		T[] componentsInChildren = go.GetComponentsInChildren<T>(true);
		int num = 0;
		if (num < componentsInChildren.Length)
		{
			return componentsInChildren[num];
		}
		return (T)null;
	}

	public static void EnableRenderersRecursively(GameObject go, bool on)
	{
		if (go != null)
		{
			Renderer[] componentsInChildren = go.GetComponentsInChildren<Renderer>(true);
			foreach (Renderer renderer in componentsInChildren)
			{
				renderer.enabled = on;
			}
		}
	}

	public static void EnableRenderersRecursively(Component c, bool on)
	{
		if (c != null)
		{
			Renderer[] componentsInChildren = c.GetComponentsInChildren<Renderer>(true);
			foreach (Renderer renderer in componentsInChildren)
			{
				renderer.enabled = on;
			}
		}
	}

	public static void ToggleRenderersRecursively(Component c)
	{
		if (c != null)
		{
			Renderer[] componentsInChildren = c.GetComponentsInChildren<Renderer>(true);
			foreach (Renderer renderer in componentsInChildren)
			{
				renderer.enabled = !renderer.enabled;
			}
		}
	}

	public static T[] GetComponentsInChildrenIncludingEditorPrefabs<T>(GameObject go) where T : Component
	{
		return go.GetComponentsInChildren<T>(true);
	}

	public static T GetOrAddComponent<T>(GameObject go) where T : Component
	{
		T val = go.GetComponent<T>();
		if (val == null)
		{
			val = go.AddComponent<T>();
		}
		return val;
	}

	public static T DuplicateOrReuseOnReload<T>(T prefab, bool isReloadingNow) where T : Component
	{
		if (!prefab)
		{
			return prefab;
		}
		return Object.Instantiate(prefab) as T;
	}

	public static GameObject DuplicateOrReuseOnReloadGO(GameObject prefab, bool isReloadingNow)
	{
		return Object.Instantiate(prefab) as GameObject;
	}

	public static void Immortalize(GameObject go)
	{
		if ((bool)go)
		{
			Object.DontDestroyOnLoad(go);
		}
	}

	public static Camera GetMainCamera(int layerToRender = 0)
	{
		Camera camera = Camera.main;
		if (CameraCulls(camera, layerToRender))
		{
			Camera[] allCameras = Camera.allCameras;
			foreach (Camera camera2 in allCameras)
			{
				if (!CameraCulls(camera2, layerToRender))
				{
					return camera2;
				}
				if (!camera)
				{
					camera = camera2;
				}
			}
		}
		return camera;
	}

	private static bool CameraCulls(Camera cam, int layer)
	{
		if (!cam)
		{
			return true;
		}
		return (cam.cullingMask & (1 << layer)) == 0;
	}

	public static void ActivateScene(GameObject go, bool active)
	{
		if ((bool)go)
		{
			ActivateScene(go.transform, active);
		}
	}

	public static void ActivateScene(Transform t, bool active)
	{
		if (!t)
		{
			return;
		}
		bool flag = active;
		if (flag)
		{
			if (Camera.main == null || ((bool)CordyCamera.Inst && (bool)CordyCamera.Inst.CurrentMainCam && CordyCamera.Inst.CurrentMainCam != Camera.main))
			{
				Camera[] componentsInChildren = t.GetComponentsInChildren<Camera>(true);
				foreach (Camera camera in componentsInChildren)
				{
					if (!camera.gameObject.activeInHierarchy && camera.CompareTag("MainCamera"))
					{
						if ((bool)CordyCamera.Inst && (bool)CordyCamera.Inst.CurrentMainCam)
						{
							Replace(camera, CordyCamera.Inst.CurrentMainCam);
							CordyCamera.Inst.CurrentMainCam.gameObject.SetActive(true);
						}
						else
						{
							camera.gameObject.SetActive(active);
						}
					}
				}
			}
			if ((bool)Cordy.Inst)
			{
				Cordy[] componentsInChildren2 = t.GetComponentsInChildren<Cordy>(true);
				foreach (Cordy cordy in componentsInChildren2)
				{
					if (!cordy.gameObject.activeInHierarchy && cordy != Cordy.Inst)
					{
						Replace(cordy, Cordy.Inst);
					}
				}
			}
		}
		ActivateSceneInternal(t, active);
		if (flag)
		{
			PlanarStream.StaticEnforceAll();
		}
	}

	private static void ActivateSceneInternal(Transform t, bool active)
	{
		t.gameObject.SetActive(active);
	}

	private static void Replace(Cordy from, Cordy to)
	{
		if ((bool)to.swapTarget && to.swapTarget != from)
		{
			Cordy swapTarget = to.swapTarget;
			to.swapTarget = null;
			Replace(swapTarget, to);
		}
		if ((bool)from.swapTarget && from.swapTarget != to)
		{
			Cordy swapTarget2 = from.swapTarget;
			from.swapTarget = null;
			Replace(from, swapTarget2);
		}
		Transform transform = to.transform;
		Transform transform2 = from.transform;
		Transform transform3 = to.origParent;
		Vector3 vector = to.origLocalPos;
		if (!to.Root)
		{
			transform3 = transform.parent;
			vector = transform.localPosition;
		}
		Transform transform4 = from.origParent;
		Vector3 vector2 = from.origLocalPos;
		if (!from.Root)
		{
			transform4 = transform2.parent;
			vector2 = transform2.localPosition;
		}
		to.DetachRobots(true, true);
		transform.parent = transform4;
		transform.localPosition = vector2;
		if ((bool)to.Root)
		{
			transform.parent = null;
		}
		to.ResetPlane();
		to.origParent = transform4;
		to.origLocalPos = vector2;
		CordyCamera component = to.GetComponent<CordyCamera>();
		CordyCamera component2 = from.GetComponent<CordyCamera>();
		if ((bool)component2 && (bool)component)
		{
			CordyCamera.Attribs attribs = component.attribs.Clone();
			component.attribs = component2.attribs.Clone();
			component.PopAllAttribs();
			component2.attribs = attribs;
			component2.PopAllAttribs();
		}
		transform2.parent = transform3;
		transform2.localPosition = vector;
		if ((bool)from.Root)
		{
			from.ResetPlane();
		}
		from.origParent = transform3;
		from.origLocalPos = vector;
		to.swapTarget = from;
		from.swapTarget = to;
	}

	private static void Replace(Camera from, Camera to)
	{
		Transform transform = from.transform;
		Transform transform2 = to.transform;
		Transform parent = transform2.parent;
		Vector3 localPosition = transform2.localPosition;
		Quaternion localRotation = transform2.localRotation;
		Vector3 localScale = transform2.localScale;
		transform2.parent = transform.parent;
		transform2.localPosition = transform.localPosition;
		transform2.localRotation = transform.localRotation;
		transform2.localScale = transform.localScale;
		transform.parent = parent;
		transform.localPosition = localPosition;
		transform.localRotation = localRotation;
		transform.localScale = localScale;
		float fieldOfView = to.fieldOfView;
		to.fieldOfView = from.fieldOfView;
		from.fieldOfView = fieldOfView;
		float nearClipPlane = to.nearClipPlane;
		to.nearClipPlane = from.nearClipPlane;
		from.nearClipPlane = nearClipPlane;
		float farClipPlane = to.farClipPlane;
		to.farClipPlane = from.farClipPlane;
		from.farClipPlane = farClipPlane;
		float depth = to.depth;
		to.depth = from.depth;
		from.depth = depth;
		int cullingMask = to.cullingMask;
		to.cullingMask = from.cullingMask;
		from.cullingMask = cullingMask;
		Color backgroundColor = to.backgroundColor;
		to.backgroundColor = from.backgroundColor;
		from.backgroundColor = backgroundColor;
		CameraClearFlags clearFlags = to.clearFlags;
		to.clearFlags = from.clearFlags;
		from.clearFlags = clearFlags;
		Skybox component = to.GetComponent<Skybox>();
		Skybox component2 = from.GetComponent<Skybox>();
		if (!component2 && (bool)component)
		{
			component2 = to.gameObject.AddComponent<Skybox>();
			component2.material = component.material;
			Object.Destroy(component);
		}
		else if ((bool)component2)
		{
			if (!component)
			{
				component = to.gameObject.AddComponent<Skybox>();
				component.material = component2.material;
				Object.Destroy(component2);
			}
			else
			{
				Material material = component.material;
				component.material = component2.material;
				component2.material = material;
			}
		}
	}
}
