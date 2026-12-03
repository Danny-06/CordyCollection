using UnityEngine;

public class AutoActivatorOnVisibilityHelper : MonoBehaviour
{
	private AutoActivatorOnVisibility owner;

	public AutoActivatorOnVisibility Owner
	{
		get
		{
			return owner;
		}
		set
		{
			owner = value;
		}
	}

	private void OnBecameVisible()
	{
		if (owner != null)
		{
			owner.OnChildBecameVisible();
		}
	}

	private void OnBecameInvisible()
	{
		if (owner != null)
		{
			owner.OnChildBecameInvisible();
		}
	}
}
