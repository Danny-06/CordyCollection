using System.Collections.Generic;
using UnityEngine;

public class SelectionUI : MonoBehaviour
{
	public enum Index
	{
		Menu = 0,
		Arrow = 1
	}

	public static SelectionUI Inst;

	public Anim prefab;

	public Anim arrowPrefab;

	private Dictionary<Index, SelectionFX> fx;

	public SelectionFX this[Index index]
	{
		get
		{
			return GetOrCreateFX(index);
		}
	}

	public bool IsNeededForMenus
	{
		get
		{
			return true;
		}
	}

	private void Awake()
	{
		if (Inst == null)
		{
			Inst = this;
		}
		fx = new Dictionary<Index, SelectionFX>();
	}

	private void OnDestroy()
	{
		if (Inst == this)
		{
			Inst = null;
		}
	}

	public SelectionFX GetOrCreateFX(Index index)
	{
		SelectionFX value;
		if (!fx.TryGetValue(index, out value))
		{
			Anim anim = prefab;
			if (index == Index.Arrow && arrowPrefab != null)
			{
				anim = arrowPrefab;
			}
			value = SelectionFX.Create(base.transform, anim);
			value.isForMenuNavigation = index == Index.Menu;
			fx[index] = value;
		}
		return value;
	}

	public bool Exists(Index index)
	{
		return fx.ContainsKey(index);
	}

	public void TempEnableRendering(bool enable)
	{
		foreach (SelectionFX value in fx.Values)
		{
			value.TempEnableRendering(enable);
		}
	}
}
