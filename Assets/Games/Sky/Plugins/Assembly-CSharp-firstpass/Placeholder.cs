using UnityEngine;

public class Placeholder : MonoBehaviour
{
	public Object[] list;

	private void Start()
	{
		Object.DontDestroyOnLoad(this);
	}
}
