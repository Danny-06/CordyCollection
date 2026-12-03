using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Anim : MonoBehaviour, IDisposable
{
	public LoopType loopType;

	public int currentTrackIndex;

	[NonSerialized]
	public float length = 1f;

	public float speed = 1f;

	public float time;

	private SpriteBatch mBatch;

	private AnimLayer[] mLayers;

	private Dictionary<string, AnimLayer> mLayerDict;

	private bool mRenderEnabled = true;

	public SpriteBatch Batch
	{
		get
		{
			return mBatch;
		}
	}

	public int TrackCount
	{
		get
		{
			return mLayers[0].tracks.Length;
		}
	}

	public IEnumerable<AnimTrack> AllTracks
	{
		get
		{
			AnimTrack[] tracks = mLayers[0].tracks;
			for (int i = 0; i < tracks.Length; i++)
			{
				yield return tracks[i];
			}
		}
	}

	public AnimLayer[] Layers
	{
		get
		{
			return mLayers;
		}
	}

	public AnimLayer this[string layerName]
	{
		get
		{
			if (mLayerDict.ContainsKey(layerName))
			{
				return mLayerDict[layerName];
			}
			for (int i = 0; i < mLayers.Length; i++)
			{
				if (mLayers[i].name == layerName)
				{
					mLayerDict.Add(layerName, mLayers[i]);
					return mLayers[i];
				}
			}
			return null;
		}
	}

	public bool AtStart
	{
		get
		{
			return speed < -1E-30f && time <= 1E-30f;
		}
	}

	public bool AtEnd
	{
		get
		{
			return speed > 1E-30f && time >= length - 1E-30f;
		}
	}

	public IEnumerator TransitionIn()
	{
		speed = Mathf.Abs(speed);
		while (time < length)
		{
			yield return null;
		}
	}

	public IEnumerator TransitionOut()
	{
		speed = 0f - Mathf.Abs(speed);
		while (time > 0f)
		{
			yield return null;
		}
	}

	public bool IsRenderingEnabled()
	{
		return mRenderEnabled;
	}

	public void EnableRendering(bool enable)
	{
		mRenderEnabled = enable;
		mBatch.Activate(enable);
		AnimLayer[] layers = Layers;
		foreach (AnimLayer animLayer in layers)
		{
			animLayer.EnableRendering(enable);
		}
	}

	public void SetAnimTrack(Anim anim, AnimTrack[] tracks, int index)
	{
		anim.length = tracks[index].length;
		anim.time = 0f;
		anim.speed = 1f;
		anim.currentTrackIndex = index;
	}

	public void PlayTrack(int index, float speed, LoopType loopType)
	{
		length = mLayers[0].tracks[index].length;
		this.speed = speed;
		if (speed >= 0f)
		{
			time = 0f;
		}
		else
		{
			time = length;
		}
		this.loopType = loopType;
		currentTrackIndex = index;
	}

	public void SetTrackIndex(int index)
	{
		currentTrackIndex = index;
	}

	public void Reset(float time)
	{
		AnimLayer[] layers = Layers;
		foreach (AnimLayer animLayer in layers)
		{
			animLayer.ResetNode(time);
		}
	}

	private void Update()
	{
		UpdateTime();
		UpdateLayers();
	}

	public void Dispose()
	{
		if ((bool)base.gameObject)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	public void Initialize(SpriteBatch batch)
	{
		mBatch = batch;
		mLayers = GetComponentsInChildren<AnimLayer>();
		mLayerDict = new Dictionary<string, AnimLayer>();
		for (int i = 0; i < mLayers.Length; i++)
		{
			mLayers[i].Initialize();
		}
		UpdateLayers();
	}

	internal void UpdateTime()
	{
		time += speed * RealTime.DeltaTime;
		switch (loopType)
		{
		default:
			return;
		case LoopType.Clamp:
			time = Mathf.Clamp(time, 0f, length);
			return;
		case LoopType.Loop:
			while (time < 0f)
			{
				time += length;
			}
			while (time > length)
			{
				time -= length;
			}
			return;
		case LoopType.PingPong:
			break;
		}
		while (time < 0f || time > length)
		{
			if (time < 0f)
			{
				time = 0f - time;
			}
			else
			{
				time = length - (time - length);
			}
			speed *= -1f;
		}
	}

	internal void UpdateLayers()
	{
		if (currentTrackIndex >= 0)
		{
			AnimLayer[] array = mLayers;
			foreach (AnimLayer animLayer in array)
			{
				animLayer.UpdateNode(currentTrackIndex);
			}
		}
	}
}
