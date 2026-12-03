using UnityEngine;

public class SpawnMgr : MonoBehaviour
{
	public static SpawnMgr Inst;

	public bool pauseSpawn;

	private Transform mRoot;

	public Transform Root
	{
		get
		{
			return mRoot;
		}
	}

	public T SpawnObject<T>(T prefab, Vector3 location, Vector3 rotation, BeforeWake<T> beforeWake = null) where T : Spawnable
	{
		if (pauseSpawn)
		{
			return (T)null;
		}
		bool flag = prefab.next == null;
		T val;
		if (flag)
		{
			val = (T)Object.Instantiate(prefab);
		}
		else
		{
			val = (T)prefab.next;
			prefab.next = prefab.next.next;
			if (val.sleepCount == -1)
			{
				val.sleepCount = 1;
				flag = true;
			}
		}
		val.next = prefab;
		val.Root.localPosition = location;
		val.Root.localRotation = Quaternion.Euler(rotation);
		if (beforeWake != null)
		{
			beforeWake(val, flag);
		}
		if (flag)
		{
			val.Create();
			val.Root.parent = mRoot;
		}
		else
		{
			val.WakeUp();
		}
		return val;
	}

	public void Unspawn(Spawnable instance)
	{
		if (instance.sleeping || !instance.PreSleep())
		{
			return;
		}
		if (instance.next != null)
		{
			if (instance.usePooling)
			{
				Spawnable next = instance.next;
				instance.next = next.next;
				next.next = instance;
			}
			else
			{
				instance.next.next = null;
			}
		}
		instance.Sleep();
	}

	public void PreAllocate(Spawnable prefab, bool byPreallocator = false)
	{
		Spawnable spawnable = (Spawnable)Object.Instantiate(prefab);
		spawnable.next = prefab;
		spawnable.OnPreAllocated();
		spawnable.Root.parent = mRoot;
		Transform[] componentsInChildren = spawnable.GetComponentsInChildren<Transform>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i].tag == "StaticRoot")
			{
				Debug.Log("hi");
				StaticBatchingUtility.Combine(componentsInChildren[i].gameObject);
			}
		}
	}

	private void Awake()
	{
		if (Inst == null)
		{
			Inst = this;
			GameObject gameObject = new GameObject();
			gameObject.name = "SpawnObjects";
			mRoot = gameObject.transform;
		}
	}

	public void Initialize()
	{
	}

	private void OnDestroy()
	{
		if (Inst == this)
		{
			Inst = null;
		}
	}
}
