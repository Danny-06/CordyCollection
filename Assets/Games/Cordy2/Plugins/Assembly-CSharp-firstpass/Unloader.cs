using UnityEngine;

public class Unloader : ReloadableMonoBehaviour
{
	public Object[] objectsToUnload;

	public bool unloadOnAwake = true;

	private void Awake()
	{
		if (unloadOnAwake)
		{
			Unload();
		}
	}

	public void Unload(Dispatcher sender = null)
	{
		Object[] array = objectsToUnload;
		foreach (Object obj in array)
		{
			if ((bool)obj)
			{
				PortCompat.UnloadAsset(obj);
			}
		}
	}
}
