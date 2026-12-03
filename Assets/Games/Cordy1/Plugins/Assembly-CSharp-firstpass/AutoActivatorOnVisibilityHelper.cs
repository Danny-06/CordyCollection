using UnityEngine;

public class AutoActivatorOnVisibilityHelper : MonoBehaviour
{
	private AutoActivatorOnVisibility owner;

	private bool visible;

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
		if (!visible)
		{
			visible = true;
			if (owner != null)
			{
				owner.OnChildBecameVisible();
			}
		}
	}

	private void OnBecameInvisible()
	{
		if (visible)
		{
			visible = false;
			if (owner != null)
			{
				owner.OnChildBecameInvisible();
			}
		}
	}
}
