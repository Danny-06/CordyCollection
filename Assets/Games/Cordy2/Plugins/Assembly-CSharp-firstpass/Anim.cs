using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using UnityEngine;

public class Anim : ReloadableMonoBehaviour, IDisposable, IDynamicActor
{
	private sealed class ListDynamicActions_003Ec__IteratorBF : IEnumerable<string>, IEnumerator<string>, IDisposable, IEnumerator, IEnumerable
	{
		internal AnimLayer[] _003Clayers_003E__0;

		internal int _003CnumTracks_003E__1;

		internal int _003Ci_003E__2;

		internal int _003Ci_003E__3;

		internal int _0024PC;

		internal string _0024current;

		internal Anim _003C_003Ef__this;

		string IEnumerator<string>.Current
		{
			[DebuggerHidden]
			get
			{
				return System_002ECollections_002EGeneric_002EIEnumerator_003Cstring_003E_002Eget_Current();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _0024current;
			}
		}

		[DebuggerHidden]
		private string System_002ECollections_002EGeneric_002EIEnumerator_003Cstring_003E_002Eget_Current()
		{
			return _0024current;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<string>)this).GetEnumerator();
		}

		[DebuggerHidden]
		IEnumerator<string> IEnumerable<string>.GetEnumerator()
		{
			if (Interlocked.CompareExchange(ref _0024PC, 0, -2) == -2)
			{
				return this;
			}
			ListDynamicActions_003Ec__IteratorBF obj = new ListDynamicActions_003Ec__IteratorBF();
			obj._003C_003Ef__this = _003C_003Ef__this;
			return obj;
		}

		public bool MoveNext()
		{
			uint num = (uint)_0024PC;
			_0024PC = -1;
			switch (num)
			{
			case 0u:
				if ((bool)_003C_003Ef__this)
				{
					_003Clayers_003E__0 = _003C_003Ef__this.mLayers;
					if (_003Clayers_003E__0 == null || _003Clayers_003E__0.Length == 0)
					{
						_003Clayers_003E__0 = SceneHelper.GetComponentsInChildrenIncludingEditorPrefabs<AnimLayer>(_003C_003Ef__this.gameObject);
					}
					if (_003Clayers_003E__0 != null && _003Clayers_003E__0.Length != 0)
					{
						_003CnumTracks_003E__1 = _003Clayers_003E__0[0].tracks.Length;
						_003Ci_003E__2 = 0;
						goto IL_00e4;
					}
				}
				goto IL_0149;
			case 1u:
				_003Ci_003E__2++;
				goto IL_00e4;
			case 2u:
				_003Ci_003E__3++;
				goto IL_0138;
			default:
				{
					return false;
				}
				IL_0138:
				if (_003Ci_003E__3 < _003CnumTracks_003E__1)
				{
					_0024current = "EnqueueTrack" + (_003Ci_003E__3 + 1);
					_0024PC = 2;
					break;
				}
				goto IL_0149;
				IL_0149:
				_0024PC = -1;
				goto default;
				IL_00e4:
				if (_003Ci_003E__2 < _003CnumTracks_003E__1)
				{
					_0024current = "PlayTrack" + (_003Ci_003E__2 + 1);
					_0024PC = 1;
					break;
				}
				_003Ci_003E__3 = 0;
				goto IL_0138;
			}
			return true;
		}

		[DebuggerHidden]
		public void Dispose()
		{
			_0024PC = -1;
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}
	}

	public LoopType loopType;

	public int currentTrackIndex;

	[NonSerialized]
	public float length = 1f;

	public float speed = 1f;

	public float time;

	public TimeCategory timeType;

	private SpriteBatch mBatch;

	private AnimLayer[] mLayers;

	private Dictionary<string, AnimLayer> mLayerDict;

	private bool mRenderEnabled = true;

	private bool enqueued;

	private int nextTrack = -1;

	private float nextTrackSpeed;

	private LoopType nextLoopType;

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
				if ((bool)mLayers[i] && mLayers[i].name == layerName)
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

	[DebuggerHidden]
	IEnumerable<string> IDynamicActor.ListDynamicActions()
	{
		ListDynamicActions_003Ec__IteratorBF obj = new ListDynamicActions_003Ec__IteratorBF();
		obj._003C_003Ef__this = this;
		obj._0024PC = -2;
		return obj;
	}

	void IDynamicActor.DoAction(Dispatcher sender, string action)
	{
		if (action.StartsWith("PlayTrack"))
		{
			int index = int.Parse(action.Substring("PlayTrack".Length)) - 1;
			PlayTrack(index, speed, loopType);
		}
		else if (action.StartsWith("EnqueueTrack"))
		{
			int track = int.Parse(action.Substring("EnqueueTrack".Length)) - 1;
			UpdateMgr.Inst.StartSequence(null, EnqueueTrack(track, speed, loopType), SequenceType.Normal, true);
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

	public void EnableRendering(bool enable, bool setLayers = true)
	{
		mRenderEnabled = enable;
		mBatch.Activate(enable, !setLayers);
		if (setLayers)
		{
			AnimLayer[] layers = Layers;
			foreach (AnimLayer animLayer in layers)
			{
				animLayer.EnableRendering(enable);
			}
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
		if (mLayers == null || mLayers.Length == 0)
		{
			return;
		}
		AnimTrack[] tracks = mLayers[0].tracks;
		if (tracks != null && index < tracks.Length && index >= 0)
		{
			length = tracks[index].length;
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
	}

	public void SetTrackIndex(int index)
	{
		currentTrackIndex = index;
	}

	public int FindTrackIndex(string trackName)
	{
		if (mLayers.Length != 0)
		{
			int num = 0;
			AnimTrack[] tracks = mLayers[0].tracks;
			foreach (AnimTrack animTrack in tracks)
			{
				if (animTrack.name.Equals(trackName, StringComparison.InvariantCultureIgnoreCase))
				{
					return num;
				}
				num++;
			}
		}
		return -1;
	}

	public void Reset(float time)
	{
		AnimLayer[] layers = Layers;
		foreach (AnimLayer animLayer in layers)
		{
			animLayer.ResetNode(time);
		}
	}

	public void RestartTrack(Dispatcher sender)
	{
		PlayTrack(currentTrackIndex, speed, loopType);
	}

	public void EnableLooping(Dispatcher sender)
	{
		loopType = LoopType.Loop;
	}

	public void DisableLooping(Dispatcher sender)
	{
		loopType = LoopType.Clamp;
	}

	public void SetSpeedForward(Dispatcher sender)
	{
		speed = 1f;
	}

	public void SetSpeedPaused(Dispatcher sender)
	{
		speed = 0f;
	}

	public void SetSpeedBackward(Dispatcher sender)
	{
		speed = -1f;
	}

	public IEnumerator EnqueueTrack(int track, float speed, LoopType loopType)
	{
		while (enqueued)
		{
			yield return null;
		}
		enqueued = true;
		while ((!(speed > 0f)) ? (!AtStart) : (!AtEnd))
		{
			yield return null;
		}
		PlayTrack(track, speed, loopType);
		enqueued = false;
	}

	public void SetNextTrack(int track, float speed, LoopType loopType)
	{
		bool flag = nextTrack != -1;
		nextTrack = track;
		nextTrackSpeed = speed;
		nextLoopType = loopType;
		if (!flag)
		{
			UpdateMgr.Inst.StartSequence(null, DoWaitAndPlayNextTrack(), SequenceType.Normal, true);
		}
	}

	private IEnumerator DoWaitAndPlayNextTrack()
	{
		while ((!(speed > 0f)) ? (!AtStart) : (!AtEnd))
		{
			yield return null;
		}
		if (nextTrack != -1)
		{
			PlayTrack(nextTrack, nextTrackSpeed, nextLoopType);
			nextTrack = -1;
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
		mLayers = GetComponentsInChildren<AnimLayer>(true);
		mLayerDict = new Dictionary<string, AnimLayer>();
		for (int i = 0; i < mLayers.Length; i++)
		{
			mLayers[i].Initialize();
		}
		if (mLayers.Length > 0 && currentTrackIndex >= 0 && currentTrackIndex < mLayers[0].tracks.Length)
		{
			length = mLayers[0].tracks[currentTrackIndex].length;
		}
		UpdateLayers();
	}

	internal void UpdateTime()
	{
		time += speed * RealTime.DeltaFor(timeType);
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
		if (currentTrackIndex >= 0 && mLayers != null)
		{
			AnimLayer[] array = mLayers;
			foreach (AnimLayer animLayer in array)
			{
				animLayer.UpdateNode(currentTrackIndex);
			}
		}
	}
}
