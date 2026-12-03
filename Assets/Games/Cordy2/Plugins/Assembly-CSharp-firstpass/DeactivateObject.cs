using UnityEngine;

public class DeactivateObject : MonoBehaviour
{
	public Activator.Style style;

	public bool recursive = true;

	private void Awake()
	{
		Activator.ActivateObject(base.gameObject, false, style, recursive, base.transform, base.gameObject.GetComponent<Dispatcher>());
		DeactivateObject[] components = GetComponents<DeactivateObject>();
		foreach (DeactivateObject deactivateObject in components)
		{
			deactivateObject.style = Activator.Style.DoNothing;
		}
	}
}
