using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlanarStream
{
	[Serializable]
	public class SpawnInfo
	{
		public Transform prefab;

		public Vector3 localBoundsCenter;

		public Vector3 localBoundsExtents = Vector3.one;
	}

	private class Axis
	{
		public AxisDirection forward = new AxisDirection(true);

		public AxisDirection backward = new AxisDirection(false);

		public List<AxisDirection> forwardSecondary;

		public List<AxisDirection> backwardSecondary;

		public Vector3 vector;

		public Axis(Vector2 directionVector, bool initSecondary)
		{
			vector = directionVector.normalized;
			if (initSecondary)
			{
				forwardSecondary = new List<AxisDirection>();
				backwardSecondary = new List<AxisDirection>();
			}
		}

		private AxisDirection GetDirection(int index)
		{
			return (index != 0) ? backward : forward;
		}

		public void Clear()
		{
			for (int i = 0; i < 2; i++)
			{
				GetDirection(i).Clear();
			}
		}

		public void Add(SpawnInfo[] infos, StreamObject[] streamObjects)
		{
			for (int i = 0; i < 2; i++)
			{
				GetDirection(i).Add(infos, streamObjects, vector);
			}
			if (backwardSecondary != null)
			{
				int count = backwardSecondary.Count;
				for (int j = 0; j < count; j++)
				{
					backwardSecondary[j].FixupSubAxisAfterAdd(backward);
				}
				for (int k = 0; k < count; k++)
				{
					forwardSecondary[k].FixupSubAxisAfterAdd(forward);
				}
			}
		}

		public void Update(float minCoord, float maxCoord)
		{
			backward.AdvanceEdge(0f - minCoord);
			forward.AdvanceEdge(maxCoord);
		}

		public void Update(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3)
		{
			float num = p0.x * vector.x + p0.y * vector.y;
			float num2 = p1.x * vector.x + p1.y * vector.y;
			float num3 = p2.x * vector.x + p2.y * vector.y;
			float num4 = p3.x * vector.x + p3.y * vector.y;
			float num5 = num;
			float num6 = num;
			if (num2 < num)
			{
				num5 = num2;
			}
			else
			{
				num6 = num2;
			}
			if (num3 < num5)
			{
				num5 = num3;
			}
			else if (num3 > num6)
			{
				num6 = num3;
			}
			if (num4 < num5)
			{
				num5 = num4;
			}
			else if (num4 > num6)
			{
				num6 = num4;
			}
			Update(num5, num6);
		}

		public void UpdateSecondary(int i, float minCoord, float maxCoord)
		{
			backwardSecondary[i].AdvanceEdgeSecondary(0f - minCoord, 4 << i * 3, 1 << i * 3, 7 << i * 3);
			forwardSecondary[i].AdvanceEdgeSecondary(maxCoord, 4 << i * 3, 1 << i * 3, 7 << i * 3);
		}

		public void EnterAll()
		{
			GetDirection(0).EnterAll();
		}

		public void ExitAll()
		{
			GetDirection(0).ExitAll();
		}

		public void EnforceAll()
		{
			GetDirection(0).EnforceAll();
		}

		public StreamObject FindStreamObject(Transform t)
		{
			return GetDirection(0).FindStreamObject(t);
		}
	}

	private class AxisDirection
	{
		public AxisEntry[] entries;

		public int nextIndex;

		public readonly bool isForward;

		private AxisEntry next;

		private AxisEntry prev;

		public AxisDirection(bool forward)
		{
			isForward = forward;
		}

		public void AdvanceEdge(float coord)
		{
			if (coord >= next.edge)
			{
				do
				{
					next.obj.OnAxisEnter();
					nextIndex++;
					next = entries[nextIndex];
				}
				while (coord >= next.edge);
				prev = entries[nextIndex - 1];
			}
			else if (coord < prev.edge)
			{
				do
				{
					prev.obj.OnAxisExit();
					nextIndex--;
					prev = entries[nextIndex - 1];
				}
				while (coord < prev.edge);
				next = entries[nextIndex];
			}
		}

		public void AdvanceEdgeSecondary(float coord, int limit, int increment, int mask)
		{
			if (coord >= next.edge)
			{
				do
				{
					next.obj.OnSubAxisEnter(limit, increment, mask);
					nextIndex++;
					next = entries[nextIndex];
				}
				while (coord >= next.edge);
				prev = entries[nextIndex - 1];
			}
			else if (coord < prev.edge)
			{
				do
				{
					prev.obj.OnSubAxisExit(limit, increment, mask);
					nextIndex--;
					prev = entries[nextIndex - 1];
				}
				while (coord < prev.edge);
				next = entries[nextIndex];
			}
		}

		public void Clear()
		{
			entries = new AxisEntry[2]
			{
				new AxisEntry
				{
					edge = float.NegativeInfinity
				},
				new AxisEntry
				{
					edge = float.PositiveInfinity
				}
			};
			nextIndex = 1;
			next = entries[nextIndex];
			prev = entries[nextIndex - 1];
		}

		public void Add(SpawnInfo[] infos, StreamObject[] streamObjects, Vector3 vector)
		{
			int num = entries.Length - 1;
			for (int i = 1; i < num; i++)
			{
				StreamObject obj = entries[i].obj;
				while (obj.numAxesEntered > 0)
				{
					obj.OnAxisExit();
				}
			}
			int num2 = infos.Length;
			AxisEntry[] array = new AxisEntry[num2];
			for (int j = 0; j < num2; j++)
			{
				SpawnInfo spawnInfo = infos[j];
				float num3 = Vector3.Dot(spawnInfo.localBoundsCenter, vector);
				float a = Vector3.Dot(vector, spawnInfo.localBoundsExtents);
				float a2 = Vector3.Dot(vector, new Vector3(0f - spawnInfo.localBoundsExtents.x, spawnInfo.localBoundsExtents.y, spawnInfo.localBoundsExtents.z));
				float a3 = Vector3.Dot(vector, new Vector3(spawnInfo.localBoundsExtents.x, 0f - spawnInfo.localBoundsExtents.y, spawnInfo.localBoundsExtents.z));
				float b = Vector3.Dot(vector, new Vector3(0f - spawnInfo.localBoundsExtents.x, 0f - spawnInfo.localBoundsExtents.y, spawnInfo.localBoundsExtents.z));
				float edge;
				if (isForward)
				{
					edge = num3 + MathUtil.Min(a, MathUtil.Min(a2, MathUtil.Min(a3, b)));
				}
				else
				{
					edge = num3 + MathUtil.Max(a, MathUtil.Max(a2, MathUtil.Max(a3, b)));
					edge = 0f - edge;
				}
				array[j] = new AxisEntry
				{
					edge = edge,
					obj = streamObjects[j]
				};
			}
			AddRange(ref entries, array);
			Array.Sort(entries, EdgeCompare);
			nextIndex = 1;
			next = entries[nextIndex];
			prev = entries[nextIndex - 1];
		}

		private static int EdgeCompare(AxisEntry a, AxisEntry b)
		{
			return a.edge.CompareTo(b.edge);
		}

		public void FixupSubAxisAfterAdd(AxisDirection underlying)
		{
			entries = underlying.entries;
			nextIndex = 1;
			next = entries[nextIndex];
			prev = entries[nextIndex - 1];
		}

		private static void AddRange(ref AxisEntry[] array, AxisEntry[] newElements)
		{
			if (newElements.Length != 0)
			{
				AxisEntry[] array2 = new AxisEntry[array.Length + newElements.Length];
				Array.Copy(array, 0, array2, 0, array.Length);
				Array.Copy(newElements, 0, array2, array.Length, newElements.Length);
				array = array2;
			}
		}

		public void EnterAll()
		{
			int num = entries.Length - 1;
			for (int i = 1; i < num; i++)
			{
				entries[i].obj.OnAxisEnter();
			}
		}

		public void ExitAll()
		{
			int num = entries.Length - 1;
			for (int i = 1; i < num; i++)
			{
				entries[i].obj.OnAxisExit();
			}
		}

		public void EnforceAll()
		{
			int num = entries.Length - 1;
			for (int i = 1; i < num; i++)
			{
				entries[i].obj.Enforce();
			}
		}

		public StreamObject FindStreamObject(Transform t)
		{
			int num = entries.Length - 1;
			for (int i = 1; i < num; i++)
			{
				StreamObject obj = entries[i].obj;
				TransformInfo[] transformInfos = obj.transformInfos;
				for (int j = 0; j < transformInfos.Length; j++)
				{
					TransformInfo transformInfo = transformInfos[j];
					if (transformInfo.transform == t)
					{
						return obj;
					}
				}
			}
			return null;
		}
	}

	private struct AxisEntry
	{
		public float edge;

		public StreamObject obj;
	}

	private struct TransformInfo
	{
		public Transform transform;

		public bool active;
	}

	private class StreamObject
	{
		public TransformInfo[] transformInfos;

		public int numAxesEntered;

		public int onscreenCount;

		public int subAxesEntered;

		public void OnAxisEnter()
		{
			if (++numAxesEntered == 8 && ++onscreenCount == 1)
			{
				Spawn();
			}
		}

		public void OnAxisExit()
		{
			if (numAxesEntered-- == 8 && onscreenCount-- == 1)
			{
				Despawn();
			}
		}

		public void OnSubAxisEnter(int limit, int increment, int mask)
		{
			int num = (subAxesEntered + increment) & mask;
			subAxesEntered = num | (subAxesEntered & ~mask);
			if (num == limit && ++onscreenCount == 1)
			{
				Spawn();
			}
		}

		public void OnSubAxisExit(int limit, int decrement, int mask)
		{
			int num = subAxesEntered & mask;
			subAxesEntered = ((subAxesEntered - decrement) & mask) | (subAxesEntered & ~mask);
			if (num == limit && onscreenCount-- == 1)
			{
				Despawn();
			}
		}

		public void Spawn()
		{
			int num = transformInfos.Length;
			for (int i = 0; i < num; i++)
			{
				TransformInfo transformInfo = transformInfos[i];
				if ((bool)transformInfo.transform)
				{
					GameObject gameObject = transformInfo.transform.gameObject;
					if (!gameObject.activeSelf && transformInfo.active && !GetDisableDespawnTag(transformInfo.transform))
					{
						gameObject.SetActive(true);
					}
				}
			}
		}

		public void Despawn(bool isEnforce = false)
		{
			int num = transformInfos.Length;
			for (int i = 0; i < num; i++)
			{
				TransformInfo transformInfo = transformInfos[i];
				if (!transformInfo.transform || GetDisableDespawnTag(transformInfo.transform))
				{
					continue;
				}
				GameObject gameObject = transformInfo.transform.gameObject;
				if (gameObject.activeSelf)
				{
					gameObject.SetActive(false);
					if (!transformInfo.active && !isEnforce)
					{
						transformInfo.active = true;
						transformInfos[i] = transformInfo;
					}
				}
				else if (transformInfo.active && !isEnforce)
				{
					transformInfo.active = false;
					transformInfos[i] = transformInfo;
				}
			}
		}

		public void Enforce()
		{
			if (onscreenCount >= 1)
			{
				Spawn();
			}
			else
			{
				Despawn(true);
			}
		}
	}

	public const int NUM_AXES = 4;

	public const int NUM_DIRECTIONS = 2;

	public const int NUM_AXES_SECONDARY = 2;

	public const int NUM_BITS_SECONDARY = 3;

	public const string disableAutoDespawnTag = "NoAutoDespawn";

	public const int kLayerNoAutoDespawn = 20;

	private Axis X = new Axis(new Vector2(1f, 0f), true);

	private Axis Y = new Axis(new Vector2(0f, 1f), true);

	private Axis YL10 = new Axis(new Vector2(-0.18f, 1f), false);

	private Axis YR10 = new Axis(new Vector2(0.18f, 1f), false);

	private Transform root;

	private Vector3 origin;

	private Plane worldPlane;

	private Matrix4x4 worldToLocal;

	private bool alternator;

	public readonly int streamId;

	private static int nextStreamId;

	private static PlanarStream[] allStreams;

	private static Dictionary<Transform, StreamObject> streamObjectLookup;

	private static Transform[] vitalTransforms;

	private PlanarStream savedStream;

	private static PlanarStream pushedStream;

	internal static int lastUpdateCacheFrameCount;

	internal static Ray s_bottomLeftWorldRay;

	internal static Ray s_bottomRightWorldRay;

	internal static Ray s_topLeftWorldRay;

	internal static Ray s_topRightWorldRay;

	internal Ray bottomLeftWorldRay;

	internal Ray bottomRightWorldRay;

	internal Ray topLeftWorldRay;

	internal Ray topRightWorldRay;

	private bool despawnAll;

	private bool hidePlane;

	public PlanarStream(Transform root)
	{
		this.root = root;
		origin = root.position;
		worldPlane = new Plane(-root.forward, origin);
		worldToLocal = root.worldToLocalMatrix;
		streamId = nextStreamId++;
		alternator = (streamId & 1) != 0;
		Clear();
		if (streamObjectLookup == null)
		{
			streamObjectLookup = new Dictionary<Transform, StreamObject>();
		}
		if (allStreams == null)
		{
			allStreams = new PlanarStream[1] { this };
		}
		else
		{
			ArrayHelper.Add(ref allStreams, this);
		}
		if (vitalTransforms == null)
		{
			vitalTransforms = new Transform[0];
		}
	}

	public void OnDestroy()
	{
		if (allStreams == null)
		{
			allStreams = new PlanarStream[0];
		}
		if (streamObjectLookup != null)
		{
			streamObjectLookup.Clear();
		}
		if (vitalTransforms != null)
		{
			vitalTransforms = new Transform[0];
		}
		nextStreamId = 0;
		pushedStream = null;
	}

	public void Clear()
	{
		if (despawnAll)
		{
			despawnAll = false;
			EnterAll();
		}
		for (int i = 0; i < 4; i++)
		{
			GetAxis(i).Clear();
		}
	}

	public void Add(SpawnInfo[] infos)
	{
		if (infos == null)
		{
			return;
		}
		if (despawnAll)
		{
			despawnAll = false;
			EnterAll();
		}
		List<SpawnInfo> list = new List<SpawnInfo>();
		foreach (SpawnInfo spawnInfo in infos)
		{
			if (spawnInfo != null && !(spawnInfo.prefab == null) && spawnInfo.prefab.gameObject.activeSelf)
			{
				list.Add(spawnInfo);
			}
		}
		infos = list.ToArray();
		list = null;
		StreamObject[] array = new StreamObject[infos.Length];
		for (int j = 0; j < infos.Length; j++)
		{
			SpawnInfo spawnInfo2 = infos[j];
			Transform[] array2 = (spawnInfo2.prefab.CompareTag("NestingStreamObj") ? new Transform[1] { spawnInfo2.prefab.transform } : spawnInfo2.prefab.GetComponentsInChildren<Transform>(true));
			int num = array2.Length;
			TransformInfo[] array3 = new TransformInfo[num];
			for (int k = 0; k < num; k++)
			{
				Transform transform = array2[k];
				array3[k] = new TransformInfo
				{
					transform = transform,
					active = transform.gameObject.activeSelf
				};
			}
			array[j] = new StreamObject
			{
				transformInfos = array3
			};
		}
		for (int l = 0; l < 4; l++)
		{
			GetAxis(l).Add(infos, array);
		}
		for (int m = 0; m < 2; m++)
		{
			UpdateByCamera();
		}
		EnforceAll();
	}

	private static void CacheUpdateValues()
	{
		int frameCount = Time.frameCount;
		if (lastUpdateCacheFrameCount != frameCount)
		{
			lastUpdateCacheFrameCount = frameCount;
			Camera main = Camera.main;
			if ((bool)main)
			{
				s_bottomLeftWorldRay = main.ViewportPointToRay(new Vector3(0f, 0f, 0f));
				s_bottomRightWorldRay = main.ViewportPointToRay(new Vector3(1f, 0f, 0f));
				s_topLeftWorldRay = main.ViewportPointToRay(new Vector3(0f, 1f, 0f));
				s_topRightWorldRay = main.ViewportPointToRay(new Vector3(1f, 1f, 0f));
			}
		}
	}

	public static Bounds GetWorldBoundsOfScreen(Vector3 pointInPlane)
	{
		CacheUpdateValues();
		Plane plane = new Plane(Vector3.forward, pointInPlane);
		float enter;
		plane.Raycast(s_bottomLeftWorldRay, out enter);
		float enter2;
		plane.Raycast(s_bottomRightWorldRay, out enter2);
		float enter3;
		plane.Raycast(s_topLeftWorldRay, out enter3);
		float enter4;
		plane.Raycast(s_topRightWorldRay, out enter4);
		Bounds result = new Bounds(s_bottomLeftWorldRay.GetPoint(enter), Vector3.zero);
		result.Encapsulate(s_bottomRightWorldRay.GetPoint(enter2));
		result.Encapsulate(s_topLeftWorldRay.GetPoint(enter3));
		result.Encapsulate(s_topRightWorldRay.GetPoint(enter4));
		return result;
	}

	public void UpdateByCamera()
	{
		if (hidePlane)
		{
			DespawnAll();
			return;
		}
		CacheUpdateValues();
		PlanarWindows.GetViewportRays(ref s_bottomLeftWorldRay, ref s_bottomRightWorldRay, ref s_topLeftWorldRay, ref s_topRightWorldRay, out bottomLeftWorldRay, out bottomRightWorldRay, out topLeftWorldRay, out topRightWorldRay, origin.z);
		FastRay fastRay = new FastRay(worldToLocal.MultiplyPoint3x4(bottomLeftWorldRay.origin), worldToLocal.MultiplyVector(bottomLeftWorldRay.direction));
		FastRay fastRay2 = new FastRay(worldToLocal.MultiplyPoint3x4(bottomRightWorldRay.origin), worldToLocal.MultiplyVector(bottomRightWorldRay.direction));
		FastRay fastRay3 = new FastRay(worldToLocal.MultiplyPoint3x4(topLeftWorldRay.origin), worldToLocal.MultiplyVector(topLeftWorldRay.direction));
		FastRay fastRay4 = new FastRay(worldToLocal.MultiplyPoint3x4(topRightWorldRay.origin), worldToLocal.MultiplyVector(topRightWorldRay.direction));
		bool flag = false;
		Vector3 inPt = Vector3.zero;
		Cordy inst = Cordy.Inst;
		if (inst != null && !inst.Body.isKinematic)
		{
			inPt = inst.Root.localPosition;
			if (MathUtil.Abs(worldPlane.GetDistanceToPoint(inPt)) < 5f)
			{
				inPt += origin;
				flag = true;
			}
		}
		float num = fastRay.LocalRayCast();
		float num2 = fastRay2.LocalRayCast();
		float num3 = fastRay3.LocalRayCast();
		float num4 = fastRay4.LocalRayCast();
		int num5 = ((num > 0f) ? 1 : 0) + ((num2 > 0f) ? 1 : 0) + ((num3 > 0f) ? 1 : 0) + ((num4 > 0f) ? 1 : 0);
		if (num5 >= 4 || flag)
		{
			Vector2 bottomLeftPos = ((!(num > 0f)) ? new Vector2(-1.7014117E+38f, -1.7014117E+38f) : fastRay.GetPoint2D(num));
			Vector2 bottomRightPos = ((!(num2 > 0f)) ? new Vector2(1.7014117E+38f, -1.7014117E+38f) : fastRay2.GetPoint2D(num2));
			Vector2 topLeftPos = ((!(num3 > 0f)) ? new Vector2(-1.7014117E+38f, 1.7014117E+38f) : fastRay3.GetPoint2D(num3));
			Vector2 topRightPos = ((!(num4 > 0f)) ? new Vector2(1.7014117E+38f, 1.7014117E+38f) : fastRay4.GetPoint2D(num4));
			if (flag)
			{
				bottomLeftPos.x = MathUtil.Min(bottomLeftPos.x, inPt.x - 1f);
				topRightPos.x = MathUtil.Max(topRightPos.x, inPt.x + 1f);
				bottomLeftPos.y = MathUtil.Min(bottomLeftPos.y, inPt.y - 1f);
				topRightPos.y = MathUtil.Max(topRightPos.y, inPt.y + 1f);
			}
			Update(bottomLeftPos, bottomRightPos, topLeftPos, topRightPos);
		}
		else if (num5 <= 0)
		{
			DespawnAll();
		}
	}

	public void Update(Vector2 bottomLeftPos, Vector2 bottomRightPos, Vector2 topLeftPos, Vector2 topRightPos)
	{
		alternator = !alternator;
		PushStream();
		X.Update(MathUtil.Min(bottomLeftPos.x, topLeftPos.x), MathUtil.Max(bottomRightPos.x, topRightPos.x));
		if (alternator)
		{
			Y.Update(MathUtil.Min(bottomLeftPos.y, bottomRightPos.y), MathUtil.Max(topLeftPos.y, topRightPos.y));
			YL10.Update(bottomLeftPos, bottomRightPos, topLeftPos, topRightPos);
			YR10.Update(bottomLeftPos, bottomRightPos, topLeftPos, topRightPos);
		}
		if (despawnAll)
		{
			despawnAll = false;
			EnterAll();
		}
		PopStream();
	}

	public static void UpdateAllSecondary(int index, Vector3 pos, float extent)
	{
		float xMin = pos.x - extent;
		float yMin = pos.y - extent;
		float xMax = pos.x + extent;
		float yMax = pos.y + extent;
		for (int i = 0; i < allStreams.Length; i++)
		{
			PlanarStream planarStream = allStreams[i];
			if ((bool)planarStream.root && planarStream.root.gameObject.activeInHierarchy && MathUtil.Abs(planarStream.worldPlane.GetDistanceToPoint(pos)) < 5f)
			{
				planarStream.UpdateSecondary(index, xMin, yMin, xMax, yMax);
			}
		}
	}

	public void UpdateSecondary(int index, float xMin, float yMin, float xMax, float yMax)
	{
		PushStream();
		X.UpdateSecondary(index, xMin, xMax);
		if (!alternator)
		{
			Y.UpdateSecondary(index, yMin, yMax);
		}
		PopStream();
	}

	public void DespawnAll()
	{
		if (!despawnAll)
		{
			despawnAll = true;
			PushStream();
			ExitAll();
			PopStream();
		}
	}

	public static bool DisableAutomaticDespawn(Transform t, bool active = true)
	{
		if (t == null)
		{
			return true;
		}
		bool disableDespawnTag = GetDisableDespawnTag(t);
		Transform[] componentsInChildren = t.GetComponentsInChildren<Transform>(true);
		foreach (Transform transform in componentsInChildren)
		{
			SetDisableDespawnTag(transform);
			if (transform.gameObject.activeSelf != active)
			{
				transform.gameObject.SetActive(active);
			}
		}
		Transform parent = t.parent;
		while (parent != null)
		{
			SetDisableDespawnTag(parent);
			if (active)
			{
				parent.gameObject.SetActive(active);
			}
			parent = parent.parent;
		}
		return disableDespawnTag;
	}

	public static void ReEnableAutomaticDespawn(Transform t, bool reactivate = false)
	{
		if (t == null)
		{
			return;
		}
		if (streamObjectLookup != null)
		{
			Transform[] componentsInChildren = t.GetComponentsInChildren<Transform>(true);
			foreach (Transform t2 in componentsInChildren)
			{
				ClearDisableDespawnTag(t2, true);
			}
			Transform parent = t.parent;
			while (parent != null && GetDisableDespawnTag(parent))
			{
				ClearDisableDespawnTag(parent, !parent.gameObject.activeSelf);
				parent = parent.parent;
			}
		}
		if (reactivate)
		{
			t.gameObject.SetActive(true);
		}
	}

	public static void CacheStreamObjectLookup(Transform t)
	{
		if (streamObjectLookup == null || t == null)
		{
			return;
		}
		Transform[] componentsInChildren = t.GetComponentsInChildren<Transform>(true);
		foreach (Transform transform in componentsInChildren)
		{
			if (GetOrFindAndCacheStreamObject(transform) == null)
			{
				streamObjectLookup[transform] = null;
			}
		}
	}

	public void HidePlane(bool hide)
	{
		hidePlane = hide;
	}

	public static int RegisterVitalTransform(Transform t)
	{
		if (!t)
		{
			return -1;
		}
		DisableAutomaticDespawn(t);
		if (vitalTransforms.Length >= 10)
		{
			return -1;
		}
		ArrayHelper.Add(ref vitalTransforms, t);
		for (int i = 0; i < allStreams.Length; i++)
		{
			PlanarStream planarStream = allStreams[i];
			if ((bool)planarStream.root && planarStream.root.gameObject.activeInHierarchy)
			{
				for (int j = 0; j < 2; j++)
				{
					Axis axis = planarStream.GetAxis(j);
					AxisDirection axisDirection = new AxisDirection(true);
					AxisDirection axisDirection2 = new AxisDirection(false);
					axisDirection.FixupSubAxisAfterAdd(axis.forward);
					axisDirection2.FixupSubAxisAfterAdd(axis.backward);
					axis.forwardSecondary.Add(axisDirection);
					axis.backwardSecondary.Add(axisDirection2);
				}
			}
		}
		return vitalTransforms.Length - 1;
	}

	private Axis GetAxis(int index)
	{
		switch (index)
		{
		case 0:
			return X;
		case 1:
			return Y;
		case 2:
			return YL10;
		default:
			return YR10;
		}
	}

	private void EnterAll()
	{
		GetAxis(0).EnterAll();
	}

	private void ExitAll()
	{
		GetAxis(0).ExitAll();
	}

	public void EnforceAll()
	{
		GetAxis(0).EnforceAll();
	}

	private StreamObject FindStreamObject(Transform t)
	{
		return GetAxis(0).FindStreamObject(t);
	}

	private static StreamObject GetOrFindAndCacheStreamObject(Transform t)
	{
		StreamObject value;
		if (streamObjectLookup.TryGetValue(t, out value))
		{
			return value;
		}
		for (int i = 0; i < allStreams.Length; i++)
		{
			PlanarStream planarStream = allStreams[i];
			if ((bool)planarStream.root && planarStream.root.gameObject.activeInHierarchy)
			{
				value = planarStream.FindStreamObject(t);
				if (value != null)
				{
					streamObjectLookup[t] = value;
					return value;
				}
			}
		}
		return null;
	}

	public static void StaticEnforceAll()
	{
		UpdateMgr.Inst.StartSequence(null, StaticDoEnforceAll());
	}

	private static IEnumerator StaticDoEnforceAll()
	{
		if (allStreams == null)
		{
			yield break;
		}
		for (int i = 0; i < allStreams.Length; i++)
		{
			PlanarStream stream = allStreams[i];
			if ((bool)stream.root && stream.root.gameObject.activeInHierarchy)
			{
				stream.EnforceAll();
				yield return null;
			}
		}
	}

	internal static void SetDisableDespawnTag(Transform t)
	{
		if (!GetDisableDespawnTag(t))
		{
			GameObject gameObject = t.gameObject;
			if (gameObject.CompareTag("Untagged"))
			{
				gameObject.tag = "NoAutoDespawn";
			}
			else if (!gameObject.CompareTag("Player"))
			{
				gameObject.layer = 20;
			}
		}
	}

	internal static void ClearDisableDespawnTag(Transform t, bool allowEnforce)
	{
		bool flag = false;
		GameObject gameObject = t.gameObject;
		if (gameObject.CompareTag("NoAutoDespawn"))
		{
			gameObject.tag = "Untagged";
			flag = true;
		}
		if (gameObject.layer == 20)
		{
			gameObject.layer = 0;
			flag = true;
		}
		if (flag && allowEnforce)
		{
			StreamObject orFindAndCacheStreamObject = GetOrFindAndCacheStreamObject(t);
			if (orFindAndCacheStreamObject != null)
			{
				orFindAndCacheStreamObject.Enforce();
			}
		}
	}

	public static bool GetDisableDespawnTag(Transform t)
	{
		GameObject gameObject = t.gameObject;
		return gameObject.CompareTag("NoAutoDespawn") || gameObject.layer == 20;
	}

	private void PushStream()
	{
		savedStream = pushedStream;
		pushedStream = this;
	}

	private void PopStream()
	{
		pushedStream = savedStream;
		savedStream = null;
	}
}
