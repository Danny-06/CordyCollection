using System.Collections.Generic;
using UnityEngine;

public class IndicatorUI : ReloadableMonoBehaviour
{
	public enum Index
	{
		Tap = 0,
		Swipe = 1,
		MAX_INDEX = 2
	}

	public static IndicatorUI Inst;

	public Anim prefab;

	private Dictionary<Index, IndicatorFX> fx;

	public IndicatorTarget testTarget;

	public float testIndicatorDuration = 1f;

	public IndicatorFX this[Index index]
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
		fx = new Dictionary<Index, IndicatorFX>();
	}

	private void OnDestroy()
	{
		if (Inst == this)
		{
			Inst = null;
		}
	}

	public IndicatorFX GetOrCreateFX(Index index)
	{
		if (!base.enabled || DeviceInfo.IsTV)
		{
			return null;
		}
		IndicatorFX value;
		if (!fx.TryGetValue(index, out value))
		{
			Anim anim = prefab;
			int trackIndex = 0;
			if (index == Index.Swipe)
			{
				trackIndex = 1;
			}
			value = IndicatorFX.Create(base.transform, anim, trackIndex);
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
		foreach (IndicatorFX value in fx.Values)
		{
			value.TempEnableRendering(enable);
		}
	}

	public void ShowButtonTap(ControlUI.ButtonName buttonName, float repeatCount = 2f, float holdTime = 0f)
	{
		if (buttonName != ControlUI.ButtonName.NullButton && base.enabled && !DeviceInfo.IsTV)
		{
			IndicatorTarget indicatorTarget = new IndicatorTarget();
			indicatorTarget.targetAbsolute = true;
			indicatorTarget.offset = new Vector3(599f, -230.15f);
			IndicatorFX orCreateFX = Inst.GetOrCreateFX(Index.Tap);
			orCreateFX.TrackIndicator(indicatorTarget, 0.93f * repeatCount, holdTime);
			indicatorTarget.targetAbsolute = false;
			indicatorTarget.offset = Vector3.zero;
			indicatorTarget.targetLayer = ControlUI.Inst.GetButtonLayer(buttonName);
		}
	}

	public void HideAll()
	{
		for (int i = 0; i < 2; i++)
		{
			if (Exists((Index)i))
			{
				GetOrCreateFX((Index)i).UnTrackIndicator();
			}
		}
	}

	private void OnLevelWasLoaded(int level)
	{
		for (int i = 0; i < 2; i++)
		{
			if (Exists((Index)i))
			{
				GetOrCreateFX((Index)i).InstantForceHide();
			}
		}
		Object[] array = Object.FindObjectsOfType(typeof(IndicatorFX));
		for (int j = 0; j < array.Length; j++)
		{
			IndicatorFX indicatorFX = (IndicatorFX)array[j];
			indicatorFX.InstantForceHide();
		}
	}
}
