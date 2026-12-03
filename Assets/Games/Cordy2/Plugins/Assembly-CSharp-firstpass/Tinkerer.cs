using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tinkerer : ReloadableMonoBehaviour
{
	public float updateInterval = 0.5f;

	private float accum;

	private int frames;

	private float timeleft;

	private float curFPS;

	private GraphicSettingOverride curOverride;

	private int autoPlanesIndex;

	private List<float> lastFewFPS;

	private PlanarInstantiator[] planes;

	private int planeIndex;

	private void Awake()
	{
		lastFewFPS = new List<float>();
	}

	private void Start()
	{
		planes = (PlanarInstantiator[])UnityEngine.Object.FindObjectsOfType(typeof(PlanarInstantiator));
		Array.Sort(planes, (PlanarInstantiator a, PlanarInstantiator b) => b.transform.position.z.CompareTo(a.transform.position.z));
		curOverride = GraphicSettingOverride.Auto;
		if ((bool)UpdateMgr.Inst)
		{
			UpdateMgr.Inst.StartSequence(base.gameObject, DoUpdate(), SequenceType.RealTime);
		}
	}

	private IEnumerator DoUpdate()
	{
		IEnumerator experiments = DoExperiments();
		while (true)
		{
			if (CheckOverrides())
			{
				yield return null;
				continue;
			}
			if (updateInterval <= 0f)
			{
				yield return null;
				continue;
			}
			timeleft = updateInterval;
			accum = 0f;
			frames = 0;
			while (timeleft > 0f)
			{
				timeleft -= Time.deltaTime;
				accum += Time.timeScale / Time.deltaTime;
				frames++;
				yield return null;
				if (!CheckOverrides())
				{
				}
			}
			curFPS = accum / (float)frames;
			if (!experiments.MoveNext())
			{
				break;
			}
		}
		while (true)
		{
			CheckOverrides();
			yield return null;
		}
	}

	private bool CheckOverrides()
	{
		GraphicSettingOverride graphicSettingOverride = Options.Inst.graphicSettingOverride;
		if (curOverride != graphicSettingOverride)
		{
			GraphicSettingOverride graphicSettingOverride2 = curOverride;
			curOverride = graphicSettingOverride;
			if (graphicSettingOverride2 == GraphicSettingOverride.Auto)
			{
				autoPlanesIndex = planeIndex;
			}
			int num;
			switch (graphicSettingOverride)
			{
			default:
				num = autoPlanesIndex;
				break;
			case GraphicSettingOverride.Low:
				num = planes.Length;
				break;
			case GraphicSettingOverride.High:
				num = 0;
				break;
			}
			while (planeIndex != num)
			{
				if (planeIndex < num)
				{
					RemovePlane(true);
				}
				else
				{
					RestorePlane(true);
				}
			}
			VignetteFX.RedrawScreenshot();
		}
		return graphicSettingOverride != GraphicSettingOverride.Auto;
	}

	private IEnumerator DoExperiments()
	{
		float targetMinimum = 40f;
		int count = 6;
		while (true)
		{
			if (UntilFPSBelow(count, targetMinimum))
			{
				yield return null;
				continue;
			}
			if (!RemovePlane())
			{
				break;
			}
			targetMinimum -= 5f;
			count += 2;
			yield return null;
		}
	}

	private bool UntilFPSBelow(int count = 5, float thresh = 30f, float varianceThresh = 8f)
	{
		while (lastFewFPS.Count >= count)
		{
			lastFewFPS.RemoveAt(0);
		}
		lastFewFPS.Add(curFPS);
		if (lastFewFPS.Count < count)
		{
			return true;
		}
		for (int i = 0; i < count; i++)
		{
			if (lastFewFPS[i] >= thresh)
			{
				return true;
			}
		}
		float num = 0f;
		for (int j = 0; j < count; j++)
		{
			num += lastFewFPS[j];
		}
		num *= 1f / (float)count;
		float num2 = 0f;
		for (int k = 0; k < count; k++)
		{
			float num3 = lastFewFPS[k];
			num2 += (num3 - num) * (num3 - num);
		}
		num2 *= 1f / (float)count;
		float num4 = Mathf.Sqrt(num2);
		if (num4 >= varianceThresh)
		{
			return true;
		}
		lastFewFPS.Clear();
		return false;
	}

	private bool RemovePlane(bool immediate = false)
	{
		if (planeIndex < planes.Length)
		{
			PlanarInstantiator planarInstantiator = planes[planeIndex];
			float num = 999999.9f;
			if ((bool)planarInstantiator)
			{
				num = planarInstantiator.GetZ();
				if (planarInstantiator.isDecoration)
				{
					planarInstantiator.HidePlane();
					if (immediate)
					{
						planarInstantiator.ForceImmediateUpdate();
					}
				}
			}
			planeIndex++;
			if (planeIndex < planes.Length)
			{
				planarInstantiator = planes[planeIndex];
				if ((bool)planarInstantiator)
				{
					float z = planarInstantiator.GetZ();
					if (z >= num - 11f)
					{
						if (planarInstantiator.isDecoration)
						{
							planarInstantiator.HidePlane();
							if (immediate)
							{
								planarInstantiator.ForceImmediateUpdate();
							}
						}
						planeIndex++;
					}
				}
			}
			return true;
		}
		return false;
	}

	private bool RestorePlane(bool immediate = false)
	{
		if (planeIndex > 0)
		{
			planeIndex--;
			PlanarInstantiator planarInstantiator = planes[planeIndex];
			float num = 999999.9f;
			if ((bool)planarInstantiator)
			{
				num = planarInstantiator.GetZ();
				if (planarInstantiator.isDecoration)
				{
					planarInstantiator.ShowPlane();
					if (immediate)
					{
						planarInstantiator.ForceImmediateUpdate();
					}
				}
			}
			if (planeIndex > 0)
			{
				planarInstantiator = planes[planeIndex - 1];
				if ((bool)planarInstantiator)
				{
					float z = planarInstantiator.GetZ();
					if (z < num + 11f)
					{
						planeIndex--;
						if (planarInstantiator.isDecoration)
						{
							planarInstantiator.ShowPlane();
							if (immediate)
							{
								planarInstantiator.ForceImmediateUpdate();
							}
						}
					}
				}
			}
			return true;
		}
		return false;
	}
}
