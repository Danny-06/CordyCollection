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

		public PseudoComponents pseudoGameObjectOwner;

		public int pseudoGameObjectIndex;

		public PseudoGameObject pseudoGameObject
		{
			get
			{
				if (pseudoGameObjectOwner == null)
				{
					return null;
				}
				return pseudoGameObjectOwner.pseudoRoots[pseudoGameObjectIndex];
			}
		}
	}

	private class Axis
	{
		public AxisDirection forward = new AxisDirection(true);

		public AxisDirection backward = new AxisDirection(false);

		public Vector3 vector;

		public Axis(Vector2 directionVector)
		{
			vector = directionVector.normalized;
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
			ArrayHelper.AddRange(ref entries, array);
			Array.Sort(entries, (AxisEntry axisEntry, AxisEntry axisEntry2) => axisEntry.edge.CompareTo(axisEntry2.edge));
			nextIndex = 1;
			next = entries[nextIndex];
			prev = entries[nextIndex - 1];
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

		public PseudoGameObject pseudoTransform;
	}

	private class StreamObject
	{
		public SpawnInfo spawnInfo;

		public TransformInfo[] transformInfos;

		public int numAxesEntered;

		public void OnAxisEnter()
		{
			if (++numAxesEntered == 4)
			{
				Spawn();
			}
		}

		public void OnAxisExit()
		{
			if (numAxesEntered-- == 4)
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
				if (transformInfo.transform != null)
				{
					GameObject gameObject = transformInfo.transform.gameObject;
					if (!gameObject.active && transformInfo.active)
					{
						gameObject.active = true;
					}
				}
				if (transformInfo.pseudoTransform != null && !transformInfo.pseudoTransform.active && transformInfo.active)
				{
					transformInfo.pseudoTransform.active = true;
				}
			}
		}

		public void Despawn(bool isEnforce = false)
		{
			int num = transformInfos.Length;
			for (int i = 0; i < num; i++)
			{
				TransformInfo transformInfo = transformInfos[i];
				if (transformInfo.transform != null)
				{
					GameObject gameObject = transformInfo.transform.gameObject;
					if (gameObject.active)
					{
						if (!GetDisableDespawnTag(transformInfo.transform))
						{
							gameObject.active = false;
						}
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
				if (transformInfo.pseudoTransform == null)
				{
					continue;
				}
				if (transformInfo.pseudoTransform.active)
				{
					transformInfo.pseudoTransform.active = false;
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
			if (numAxesEntered == 4)
			{
				Spawn();
			}
			else
			{
				Despawn(true);
			}
		}
	}

	public const int NUM_AXES = 2;

	public const int NUM_DIRECTIONS = 2;

	public const string disableAutoDespawnTag = "NoAutoDespawn";

	public const int kLayerNoAutoDespawn = 20;

	private Axis X = new Axis(new Vector2(1f, 0f));

	private Axis Y = new Axis(new Vector2(0f, 1f));

	private Axis YL10 = new Axis(new Vector2(-0.18f, 1f));

	private Axis YR10 = new Axis(new Vector2(0.18f, 1f));

	private Matrix4x4 worldToLocal;

	private int alternator;

	public readonly int streamId;

	private static int nextStreamId;

	private static PlanarStream[] allStreams;

	private static Dictionary<Transform, StreamObject> streamObjectLookup;

	private PlanarStream savedStream;

	private static PlanarStream pushedStream;

	internal static int lastUpdateCacheFrameCount;

	internal static Ray bottomLeftWorldRay;

	internal static Ray bottomRightWorldRay;

	internal static Ray topLeftWorldRay;

	internal static Ray topRightWorldRay;

	private bool despawnAll;

	public PlanarStream(Transform root)
	{
		worldToLocal = root.worldToLocalMatrix;
		streamId = nextStreamId++;
		alternator = streamId;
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
	}

	~PlanarStream()
	{
		if (allStreams != null)
		{
			ArrayHelper.Remove(ref allStreams, this);
		}
	}

	public void Clear()
	{
		if (despawnAll)
		{
			despawnAll = false;
			EnterAll();
		}
		for (int i = 0; i < 2; i++)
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
			if (spawnInfo != null && ((!(spawnInfo.prefab == null) && spawnInfo.prefab.gameObject.active) || (spawnInfo.pseudoGameObject != null && spawnInfo.pseudoGameObject.active)))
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
			array[j] = new StreamObject
			{
				spawnInfo = spawnInfo2,
				transformInfos = CreateTransformInfosIfInstantiated(spawnInfo2)
			};
		}
		for (int k = 0; k < 2; k++)
		{
			GetAxis(k).Add(infos, array);
		}
	}

	private static TransformInfo[] CreateTransformInfosIfInstantiated(SpawnInfo info)
	{
		TransformInfo[] array;
		if (info.prefab != null)
		{
			Transform[] componentsInChildren = info.prefab.GetComponentsInChildren<Transform>(true);
			int num = componentsInChildren.Length;
			array = new TransformInfo[num];
			for (int i = 0; i < num; i++)
			{
				Transform transform = componentsInChildren[i];
				array[i] = new TransformInfo
				{
					transform = transform,
					active = transform.gameObject.active
				};
			}
			TransformInfo[] array2 = array;
			for (int j = 0; j < array2.Length; j++)
			{
				TransformInfo transformInfo = array2[j];
				if (transformInfo.active && !GetDisableDespawnTag(transformInfo.transform))
				{
					transformInfo.transform.gameObject.active = false;
				}
			}
		}
		else if (info.pseudoGameObject != null)
		{
			array = new TransformInfo[1]
			{
				new TransformInfo
				{
					pseudoTransform = info.pseudoGameObject,
					active = info.pseudoGameObject.active
				}
			};
			TransformInfo[] array3 = array;
			for (int k = 0; k < array3.Length; k++)
			{
				TransformInfo transformInfo2 = array3[k];
				if (transformInfo2.active)
				{
					transformInfo2.pseudoTransform.active = false;
				}
			}
		}
		else
		{
			array = new TransformInfo[0];
		}
		return array;
	}

	private static void CacheUpdateValues()
	{
		int frameCount = Time.frameCount;
		if (lastUpdateCacheFrameCount != frameCount)
		{
			lastUpdateCacheFrameCount = frameCount;
			Camera main = Camera.main;
			bottomLeftWorldRay = main.ViewportPointToRay(new Vector3(0f, 0f, 0f));
			bottomRightWorldRay = main.ViewportPointToRay(new Vector3(1f, 0f, 0f));
			topLeftWorldRay = main.ViewportPointToRay(new Vector3(0f, 1f, 0f));
			topRightWorldRay = main.ViewportPointToRay(new Vector3(1f, 1f, 0f));
		}
	}

	public void UpdateByCamera()
	{
		CacheUpdateValues();
		FastRay fastRay = new FastRay(worldToLocal.MultiplyPoint3x4(bottomLeftWorldRay.origin), worldToLocal.MultiplyVector(bottomLeftWorldRay.direction));
		FastRay fastRay2 = new FastRay(worldToLocal.MultiplyPoint3x4(bottomRightWorldRay.origin), worldToLocal.MultiplyVector(bottomRightWorldRay.direction));
		FastRay fastRay3 = new FastRay(worldToLocal.MultiplyPoint3x4(topLeftWorldRay.origin), worldToLocal.MultiplyVector(topLeftWorldRay.direction));
		FastRay fastRay4 = new FastRay(worldToLocal.MultiplyPoint3x4(topRightWorldRay.origin), worldToLocal.MultiplyVector(topRightWorldRay.direction));
		float num = fastRay.LocalRayCast();
		float num2 = fastRay2.LocalRayCast();
		float num3 = fastRay3.LocalRayCast();
		float num4 = fastRay4.LocalRayCast();
		if (((num > 0f) ? 1 : 0) + ((num2 > 0f) ? 1 : 0) + ((num3 > 0f) ? 1 : 0) + ((num4 > 0f) ? 1 : 0) > 1)
		{
			Vector2 bottomLeftPos = ((!(num > 0f)) ? new Vector2(-1.7014117E+38f, -1.7014117E+38f) : fastRay.GetPoint2D(num));
			Vector2 bottomRightPos = ((!(num2 > 0f)) ? new Vector2(1.7014117E+38f, -1.7014117E+38f) : fastRay2.GetPoint2D(num2));
			Vector2 topLeftPos = ((!(num3 > 0f)) ? new Vector2(-1.7014117E+38f, 1.7014117E+38f) : fastRay3.GetPoint2D(num3));
			Vector2 topRightPos = ((!(num4 > 0f)) ? new Vector2(1.7014117E+38f, 1.7014117E+38f) : fastRay4.GetPoint2D(num4));
			Update(bottomLeftPos, bottomRightPos, topLeftPos, topRightPos);
		}
		else
		{
			DespawnAll();
		}
	}

	public void Update(Vector2 bottomLeftPos, Vector2 bottomRightPos, Vector2 topLeftPos, Vector2 topRightPos)
	{
		alternator++;
		PushStream();
		if ((alternator & 1) == 0)
		{
			Y.Update(MathUtil.Min(bottomLeftPos.y, bottomRightPos.y), MathUtil.Max(topLeftPos.y, topRightPos.y));
		}
		if ((alternator & 7) == 3)
		{
			X.Update(MathUtil.Min(bottomLeftPos.x, topLeftPos.x), MathUtil.Max(bottomRightPos.x, topRightPos.x));
		}
		if (despawnAll)
		{
			despawnAll = false;
			EnterAll();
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

	public static bool DisableAutomaticDespawn(Transform t)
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
			if (!transform.gameObject.active)
			{
				transform.gameObject.active = true;
			}
		}
		return disableDespawnTag;
	}

	public static void ReEnableAutomaticDespawn(Transform t)
	{
		if (t == null)
		{
			return;
		}
		Transform[] componentsInChildren = t.GetComponentsInChildren<Transform>(true);
		foreach (Transform transform in componentsInChildren)
		{
			ClearDisableDespawnTag(transform);
			if (transform.gameObject.active)
			{
				StreamObject orFindAndCacheStreamObject = GetOrFindAndCacheStreamObject(transform);
				if (orFindAndCacheStreamObject != null)
				{
					orFindAndCacheStreamObject.Enforce();
				}
			}
		}
	}

	public static void CacheStreamObjectLookup(Transform t)
	{
		GetOrFindAndCacheStreamObject(t);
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

	private void EnforceAll()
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
			value = planarStream.FindStreamObject(t);
			if (value != null)
			{
				streamObjectLookup[t] = value;
				return value;
			}
		}
		return null;
	}

	private static IEnumerator StaticDoEnforceAll()
	{
		if (allStreams != null)
		{
			for (int i = 0; i < allStreams.Length; i++)
			{
				PlanarStream stream = allStreams[i];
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
			else
			{
				gameObject.layer = 20;
			}
		}
	}

	internal static void ClearDisableDespawnTag(Transform t)
	{
		GameObject gameObject = t.gameObject;
		if (gameObject.CompareTag("NoAutoDespawn"))
		{
			gameObject.tag = "Untagged";
		}
		if (gameObject.layer == 20)
		{
			gameObject.layer = 0;
		}
	}

	internal static bool GetDisableDespawnTag(Transform t)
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
