using System.Collections.Generic;
using UnityEngine;

public class PlanarWindows : ReloadableMonoBehaviour
{
	private class WallOrWindow
	{
		public Bounds bounds;

		public bool isWindow;
	}

	public static PlanarWindows Inst;

	private List<WallOrWindow> wows;

	private Camera cam;

	private Transform camTrans;

	private void Awake()
	{
		cam = Camera.main;
		camTrans = cam.transform;
		wows = new List<WallOrWindow>();
		foreach (Transform item in base.transform)
		{
			if (item.gameObject.activeInHierarchy)
			{
				if (item.name.ToLower().StartsWith("window"))
				{
					wows.Add(new WallOrWindow
					{
						bounds = new Bounds(item.position, item.lossyScale),
						isWindow = true
					});
				}
				else if (item.name.ToLower().StartsWith("wall"))
				{
					wows.Add(new WallOrWindow
					{
						bounds = new Bounds(item.position, item.lossyScale)
					});
				}
			}
		}
		if (!Inst)
		{
			SortWows();
			Inst = this;
		}
		else
		{
			Inst.wows.AddRange(wows.ToArray());
			Inst.SortWows();
			Object.Destroy(base.gameObject);
		}
	}

	private void OnDestroy()
	{
		if (Inst == this)
		{
			Inst = null;
		}
	}

	private static int CompareWows(WallOrWindow a, WallOrWindow b)
	{
		float num = a.bounds.center.z;
		if (a.isWindow)
		{
			num += 5f;
		}
		float num2 = b.bounds.center.z;
		if (b.isWindow)
		{
			num2 += 5f;
		}
		return num.CompareTo(num2);
	}

	private void SortWows()
	{
		wows.Sort(CompareWows);
	}

	public static bool GetViewportRays(ref Ray bottomLeftWorldRay_initial, ref Ray bottomRightWorldRay_initial, ref Ray topLeftWorldRay_initial, ref Ray topRightWorldRay_initial, out Ray bottomLeftWorldRay_output, out Ray bottomRightWorldRay_output, out Ray topLeftWorldRay_output, out Ray topRightWorldRay_output, float maxZ)
	{
		PlanarWindows inst = Inst;
		if ((bool)inst)
		{
			List<WallOrWindow> list = inst.wows;
			int count = list.Count;
			if (count != 0)
			{
				Camera camera = inst.cam;
				Transform transform = inst.camTrans;
				float z = transform.position.z;
				maxZ -= 5f;
				float num = 0f;
				float num2 = 1f;
				float num3 = 1f;
				float num4 = 0f;
				for (int i = 0; i < count; i++)
				{
					WallOrWindow wallOrWindow = list[i];
					Bounds bounds = wallOrWindow.bounds;
					Vector3 min = bounds.min;
					Vector3 max = bounds.max;
					if (min.z > maxZ || max.z < z)
					{
						continue;
					}
					min = camera.WorldToViewportPoint(min);
					max = camera.WorldToViewportPoint(max);
					if (wallOrWindow.isWindow)
					{
						if (!(min.x >= 1f) && !(max.x <= 0f) && !(min.y >= 1f) && !(max.y <= 0f))
						{
							if (min.x < num)
							{
								num = MathUtil.Max(0f, min.x);
							}
							if (min.y < num4)
							{
								num4 = MathUtil.Max(0f, min.y);
							}
							if (max.x > num3)
							{
								num3 = MathUtil.Min(1f, max.x);
							}
							if (max.y > num2)
							{
								num2 = MathUtil.Min(1f, max.y);
							}
						}
					}
					else
					{
						if (max.x >= num3 && max.y >= num2 && min.y <= num4 && min.x < num3)
						{
							num3 = min.x;
						}
						if (min.x <= num && max.y >= num2 && min.y <= num4 && max.x > num)
						{
							num = max.x;
						}
						if (max.y >= num2 && max.x >= num3 && min.x <= num && min.y < num2)
						{
							num2 = min.y;
						}
						if (min.y <= num4 && max.x >= num3 && min.x <= num && max.y > num4)
						{
							num4 = max.y;
						}
					}
				}
				bottomLeftWorldRay_output = camera.ViewportPointToRay(new Vector3(num, num4, 0f));
				bottomRightWorldRay_output = camera.ViewportPointToRay(new Vector3(num3, num4, 0f));
				topLeftWorldRay_output = camera.ViewportPointToRay(new Vector3(num, num2, 0f));
				topRightWorldRay_output = camera.ViewportPointToRay(new Vector3(num3, num2, 0f));
				return num3 > num && num2 > num4;
			}
		}
		bottomLeftWorldRay_output = bottomLeftWorldRay_initial;
		bottomRightWorldRay_output = bottomRightWorldRay_initial;
		topLeftWorldRay_output = topLeftWorldRay_initial;
		topRightWorldRay_output = topRightWorldRay_initial;
		return true;
	}

	private void Update()
	{
	}
}
