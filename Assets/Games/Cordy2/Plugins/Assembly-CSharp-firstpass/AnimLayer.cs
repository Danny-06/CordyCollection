using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimLayer : FlashElement
{
	public class OverlayInfo
	{
		public int track;

		public float time;

		public Vector3 basePosition;

		public float baseRotationAngle;

		public Vector3 baseScale;

		public Color baseColor;

		public bool done;

		internal CoroutineHandle coroutine;
	}

	private const float epsilon = 1E-05f;

	public AnimTrack[] tracks;

	public AnimLayerLibrary tracksRef;

	public int tracksRefIndex = -1;

	[HideInInspector]
	public FastNullable<float> timeOverride;

	[HideInInspector]
	public FastNullable<int> trackOverride;

	[HideInInspector]
	public int childCountForLoading;

	internal Anim mAnim;

	internal Sprite[] mSprites;

	internal TextField[] mTextFields;

	internal Transform mRoot;

	private float updateThresholdDistSq;

	private float updateThresholdScaleSq;

	private float updateThresholdAngle;

	private float prevLocalPosX;

	private float prevLocalPosY;

	private float prevLocalRotationAngle;

	private float prevLocalScaleX;

	private float prevLocalScaleY;

	private Color prevColor;

	private float mPrevTime = -1f;

	private int mPrevTrack = -1;

	private CoroutineHandle mActiveOverride;

	private bool mRenderingEnabled = true;

	private bool mTempHidden;

	private List<OverlayInfo> mOverlays;

	public Sprite[] Sprites
	{
		get
		{
			return mSprites;
		}
		set
		{
			mSprites = value;
		}
	}

	public TextField[] Texts
	{
		get
		{
			return mTextFields;
		}
	}

	public float CurrentTrackLength
	{
		get
		{
			if (!trackOverride.HasValue)
			{
				return mAnim.length;
			}
			return tracks[trackOverride.Value].length;
		}
	}

	public bool AtEnd
	{
		get
		{
			return ((!timeOverride.HasValue) ? mAnim.time : timeOverride.Value) >= CurrentTrackLength - 1E-05f;
		}
	}

	public bool AtStart
	{
		get
		{
			return ((!timeOverride.HasValue) ? mAnim.time : timeOverride.Value) <= 1E-05f;
		}
	}

	public Sprite KeySprite
	{
		get
		{
			return mSprites[0];
		}
	}

	public TextField KeyTextField
	{
		get
		{
			return mTextFields[0];
		}
	}

	public Transform Root
	{
		get
		{
			return mRoot;
		}
	}

	public Anim GetAnim()
	{
		return mAnim;
	}

	public void Hide()
	{
		timeOverride = 0f;
		for (int i = 0; i < mSprites.Length; i++)
		{
			mSprites[i].visible = false;
		}
		for (int j = 0; j < mTextFields.Length; j++)
		{
			mTextFields[j].EnableRendering(false);
		}
		mRenderingEnabled = false;
	}

	public void Unhide()
	{
		timeOverride.HasValue = false;
		for (int i = 0; i < mSprites.Length; i++)
		{
			mSprites[i].visible = true;
		}
		for (int j = 0; j < mTextFields.Length; j++)
		{
			mTextFields[j].EnableRendering(true);
		}
		mRenderingEnabled = true;
	}

	public void OverridePlay()
	{
		if (!timeOverride.HasValue)
		{
			timeOverride = 0f;
		}
		UpdateMgr.Inst.StartSequence(ref mActiveOverride, null, DoPlay(), SequenceType.RealTime, true);
	}

	private IEnumerator DoPlay()
	{
		if (!mAnim)
		{
			yield return null;
		}
		while (timeOverride.Value < CurrentTrackLength)
		{
			timeOverride = Mathf.Min(timeOverride.Value + RealTime.DeltaFor(mAnim.timeType), CurrentTrackLength);
			yield return null;
		}
	}

	public void OverrideRewind()
	{
		if (!timeOverride.HasValue)
		{
			timeOverride = CurrentTrackLength;
		}
		UpdateMgr.Inst.StartSequence(ref mActiveOverride, null, DoRewind(), SequenceType.RealTime, true);
	}

	private IEnumerator DoRewind()
	{
		if (!mAnim)
		{
			yield return null;
		}
		while (timeOverride.Value > 0f)
		{
			timeOverride = Mathf.Max(timeOverride.Value - RealTime.DeltaFor(mAnim.timeType), 0f);
			yield return null;
		}
	}

	public void OverrideSeesaw()
	{
		if (!timeOverride.HasValue)
		{
			timeOverride = 0f;
		}
		UpdateMgr.Inst.StartSequence(ref mActiveOverride, null, DoSeesaw(), SequenceType.RealTime, true);
	}

	private IEnumerator DoSeesaw()
	{
		if (!mAnim)
		{
			yield return null;
		}
		IEnumerator coroutine = DoPlay();
		while (coroutine.MoveNext())
		{
			yield return null;
		}
		coroutine = DoRewind();
		while (coroutine.MoveNext())
		{
			yield return null;
		}
	}

	public void OverrideLoopForever(float rate = 1f)
	{
		if (!(CurrentTrackLength <= 0f))
		{
			if (!timeOverride.HasValue)
			{
				timeOverride = 0f;
			}
			UpdateMgr.Inst.StartSequence(ref mActiveOverride, null, DoLoopForever(rate), SequenceType.RealTime, true);
		}
	}

	private IEnumerator DoLoopForever(float rate)
	{
		if (!mAnim)
		{
			yield return null;
		}
		while (true)
		{
			timeOverride = 0f;
			while (timeOverride.Value < CurrentTrackLength)
			{
				timeOverride = Mathf.Min(timeOverride.Value + RealTime.DeltaFor(mAnim.timeType) * rate, CurrentTrackLength);
				yield return null;
			}
		}
	}

	public void OverridePlayAtRate(float rate)
	{
		if (!timeOverride.HasValue)
		{
			timeOverride = 0f;
		}
		UpdateMgr.Inst.StartSequence(ref mActiveOverride, null, DoPlayAtRate(rate), SequenceType.RealTime, true);
	}

	private IEnumerator DoPlayAtRate(float rate)
	{
		if (!mAnim)
		{
			yield return null;
		}
		while (timeOverride.Value < CurrentTrackLength)
		{
			timeOverride = Mathf.Min(timeOverride.Value + RealTime.DeltaFor(mAnim.timeType) * rate, CurrentTrackLength);
			yield return null;
		}
	}

	public void OverrideFreeze()
	{
		if (!timeOverride.HasValue)
		{
			timeOverride = mPrevTime;
		}
		if (!trackOverride.HasValue)
		{
			trackOverride = mPrevTrack;
		}
		if (mAnim.speed != 0f)
		{
			if (mAnim.loopType == LoopType.Loop)
			{
				OverrideLoopForever(mAnim.speed);
			}
			else if (mAnim.loopType == LoopType.Clamp)
			{
				OverridePlayAtRate(mAnim.speed);
			}
		}
	}

	public void DeactivateOverrides()
	{
		trackOverride.HasValue = false;
		timeOverride.HasValue = false;
		if (mActiveOverride != null)
		{
			if ((bool)UpdateMgr.Inst)
			{
				UpdateMgr.Inst.StopSequence(mActiveOverride);
			}
			mActiveOverride = null;
		}
	}

	private OverlayInfo CreateOverlayInfo(int track, float baseTime, float startTime)
	{
		OverlayInfo overlayInfo = new OverlayInfo();
		overlayInfo.track = track;
		overlayInfo.time = startTime;
		overlayInfo.basePosition = new Vector3(tracks[track].positionX.Evaluate(baseTime), tracks[track].positionY.Evaluate(baseTime));
		overlayInfo.baseRotationAngle = tracks[track].rotation.Evaluate(baseTime);
		overlayInfo.baseScale = new Vector3(tracks[track].scaleX.Evaluate(baseTime), tracks[track].scaleY.Evaluate(baseTime), 1f);
		Color baseColor = default(Color);
		baseColor.r = tracks[track].r.Evaluate(baseTime);
		baseColor.g = tracks[track].g.Evaluate(baseTime);
		baseColor.b = tracks[track].b.Evaluate(baseTime);
		baseColor.a = tracks[track].alpha.Evaluate(baseTime);
		overlayInfo.baseColor = baseColor;
		return overlayInfo;
	}

	private OverlayInfo AddOverlay(int track, float baseTime, float startTime)
	{
		if (mOverlays == null)
		{
			mOverlays = new List<OverlayInfo>();
		}
		OverlayInfo overlayInfo = CreateOverlayInfo(track, baseTime, startTime);
		mOverlays.Add(overlayInfo);
		return overlayInfo;
	}

	public void RemoveOverlay(OverlayInfo info)
	{
		if (info == null)
		{
			return;
		}
		if (!info.done)
		{
			info.done = true;
			UpdateMgr.Inst.StopSequence(info.coroutine);
			info.coroutine = null;
		}
		if (mOverlays != null)
		{
			mOverlays.Remove(info);
			if (mOverlays.Count == 0)
			{
				mOverlays = null;
			}
		}
	}

	public void RemoveOverlays()
	{
		if (mOverlays == null)
		{
			return;
		}
		foreach (OverlayInfo mOverlay in mOverlays)
		{
			if (!mOverlay.done)
			{
				mOverlay.done = true;
				if ((bool)UpdateMgr.Inst)
				{
					UpdateMgr.Inst.StopSequence(mOverlay.coroutine);
				}
				mOverlay.coroutine = null;
			}
		}
		mOverlays = null;
	}

	public OverlayInfo OverlayPlay(int track, bool holdLastFrame = false)
	{
		OverlayInfo overlayInfo = AddOverlay(track, 0f, 0f);
		overlayInfo.coroutine = UpdateMgr.Inst.StartSequence(null, DoPlayOverlay(overlayInfo, holdLastFrame), SequenceType.RealTime, true);
		return overlayInfo;
	}

	public OverlayInfo OverlayRewind(int track, bool holdLastFrame = false)
	{
		OverlayInfo overlayInfo = AddOverlay(track, 0f, tracks[track].length);
		overlayInfo.coroutine = UpdateMgr.Inst.StartSequence(null, DoRewindOverlay(overlayInfo, holdLastFrame), SequenceType.RealTime, true);
		return overlayInfo;
	}

	public OverlayInfo OverlayPlayReverse(int track, bool holdLastFrame = false)
	{
		OverlayInfo overlayInfo = AddOverlay(track, tracks[track].length, tracks[track].length);
		overlayInfo.coroutine = UpdateMgr.Inst.StartSequence(null, DoRewindOverlay(overlayInfo, holdLastFrame), SequenceType.RealTime, true);
		return overlayInfo;
	}

	public OverlayInfo OverlayRewindReverse(int track, bool holdLastFrame = false)
	{
		OverlayInfo overlayInfo = AddOverlay(track, tracks[track].length, 0f);
		overlayInfo.coroutine = UpdateMgr.Inst.StartSequence(null, DoPlayOverlay(overlayInfo, holdLastFrame), SequenceType.RealTime, true);
		return overlayInfo;
	}

	public OverlayInfo OverlayLoop(int track, float startTime, int baseTrack = -1, float baseTime = 0f, float rate = 1f)
	{
		if (baseTrack == -1)
		{
			baseTrack = track;
		}
		if (baseTime < 0f)
		{
			baseTime = startTime;
		}
		OverlayInfo overlayInfo = AddOverlay(baseTrack, baseTime, startTime);
		overlayInfo.track = track;
		overlayInfo.coroutine = UpdateMgr.Inst.StartSequence(null, DoLoopOverlay(overlayInfo, rate), SequenceType.RealTime, true);
		return overlayInfo;
	}

	private IEnumerator DoPlayOverlay(OverlayInfo info, bool holdLastFrame)
	{
		if (!mAnim)
		{
			yield return null;
		}
		float length = tracks[info.track].length;
		while (info.time < length)
		{
			info.time = MathUtil.Min(info.time + RealTime.DeltaFor(mAnim.timeType), length);
			yield return null;
		}
		info.done = true;
		if (!holdLastFrame)
		{
			RemoveOverlay(info);
		}
	}

	private IEnumerator DoRewindOverlay(OverlayInfo info, bool holdLastFrame)
	{
		if (!mAnim)
		{
			yield return null;
		}
		while (info.time > 0f)
		{
			info.time = MathUtil.Max(info.time - RealTime.DeltaFor(mAnim.timeType), 0f);
			yield return null;
		}
		info.done = true;
		if (!holdLastFrame)
		{
			RemoveOverlay(info);
		}
	}

	private IEnumerator DoLoopOverlay(OverlayInfo info, float rate)
	{
		float length = tracks[info.track].length;
		if (!mAnim)
		{
			yield return null;
		}
		while (true)
		{
			info.time = MathUtil.Wrap0N(info.time + RealTime.DeltaFor(mAnim.timeType) * rate, length);
			yield return null;
		}
	}

	private void OnDisable()
	{
		DeactivateOverrides();
		RemoveOverlays();
	}

	public Sprite FindSprite(string name)
	{
		for (int i = 0; i < mSprites.Length; i++)
		{
			if (mSprites[i].name == name)
			{
				return mSprites[i];
			}
		}
		return null;
	}

	public TextField FindTextField(string name)
	{
		for (int i = 0; i < mTextFields.Length; i++)
		{
			if (mTextFields[i].name == name)
			{
				return mTextFields[i];
			}
		}
		return null;
	}

	public Sprite GetFirstVisibleSprite(Sprite exclude = null)
	{
		for (int i = 0; i < mSprites.Length; i++)
		{
			if (mSprites[i].visible && mSprites[i] != exclude)
			{
				return mSprites[i];
			}
		}
		return null;
	}

	internal void Initialize()
	{
		mRoot = base.transform;
		mAnim = SceneHelper.SearchUpwardsFor<Anim>(mRoot);
		mSprites = GetComponentsInChildren<Sprite>(true);
		mTextFields = GetComponentsInChildren<TextField>(true);
		SpriteBatch spriteBatch = SceneHelper.SearchUpwardsFor<SpriteBatch>(mRoot);
		if ((bool)spriteBatch)
		{
			if (spriteBatch.updateThresholdDist <= 0f)
			{
				updateThresholdDistSq = -1f;
			}
			else
			{
				updateThresholdDistSq = spriteBatch.updateThresholdDist * spriteBatch.updateThresholdDist;
			}
			if (spriteBatch.updateThresholdScale <= 0f)
			{
				updateThresholdScaleSq = -1f;
			}
			else
			{
				updateThresholdScaleSq = spriteBatch.updateThresholdScale * spriteBatch.updateThresholdScale;
			}
			updateThresholdAngle = spriteBatch.updateThresholdAngle;
		}
		else
		{
			updateThresholdDistSq = 4f;
			updateThresholdScaleSq = 0.0004f;
			updateThresholdAngle = 1f;
		}
		prevLocalPosX = mRoot.localPosition.x;
		prevLocalPosY = mRoot.localPosition.y;
		prevLocalScaleX = mRoot.localScale.x;
		prevLocalScaleY = mRoot.localScale.y;
		prevColor = Color.white;
	}

	internal void UpdateNode(int currentTrack)
	{
		currentTrack = (trackOverride.HasValue ? trackOverride.Value : currentTrack);
		if (currentTrack < 0 || currentTrack >= tracks.Length)
		{
			return;
		}
		float num = mAnim.time;
		if (timeOverride.HasValue)
		{
			num = (trackOverride.HasValue ? timeOverride.Value : Mathf.Min(num, timeOverride.Value));
		}
		if (currentTrack == mPrevTrack && num == mPrevTime && mOverlays == null)
		{
			return;
		}
		mPrevTrack = currentTrack;
		mPrevTime = num;
		Vector3 position = new Vector3(tracks[currentTrack].positionX.Evaluate(num), tracks[currentTrack].positionY.Evaluate(num));
		float rotationAngle = tracks[currentTrack].rotation.Evaluate(num);
		Vector3 scale = new Vector3(tracks[currentTrack].scaleX.Evaluate(num), tracks[currentTrack].scaleY.Evaluate(num), 1f);
		Color color = default(Color);
		color.r = tracks[currentTrack].r.Evaluate(num);
		color.g = tracks[currentTrack].g.Evaluate(num);
		color.b = tracks[currentTrack].b.Evaluate(num);
		color.a = tracks[currentTrack].alpha.Evaluate(num);
		if (mOverlays != null)
		{
			int count = mOverlays.Count;
			for (int i = 0; i < count; i++)
			{
				ApplyAdditiveOverlay(mOverlays[i], ref position, ref rotationAngle, ref scale, ref color);
			}
		}
		if (prevColor.a < 0.005f && color.a < 0.02f)
		{
			return;
		}
		bool flag = false;
		if (mTempHidden)
		{
			scale = Vector3.zero;
		}
		else
		{
			float num2 = position.x - prevLocalPosX;
			float num3 = position.y - prevLocalPosY;
			if (num2 * num2 + num3 * num3 > updateThresholdDistSq)
			{
				mRoot.localPosition = position;
				prevLocalPosX = position.x;
				prevLocalPosY = position.y;
				flag = true;
			}
			if (MathUtil.Dist(prevLocalRotationAngle, rotationAngle) > updateThresholdAngle)
			{
				mRoot.localRotation = Quaternion.AngleAxis(rotationAngle, Vector3.forward);
				prevLocalRotationAngle = rotationAngle;
				flag = true;
			}
		}
		float num4 = scale.x - prevLocalScaleX;
		float num5 = scale.y - prevLocalScaleY;
		if (num4 * num4 + num5 * num5 > updateThresholdScaleSq)
		{
			mRoot.localScale = scale;
			prevLocalScaleX = scale.x;
			prevLocalScaleY = scale.y;
			flag = true;
		}
		if (!flag)
		{
			float num6 = color.r - prevColor.r;
			float num7 = color.g - prevColor.g;
			float num8 = color.b - prevColor.b;
			float num9 = color.a - prevColor.a;
			if (num6 * num6 + num7 * num7 + num8 * num8 + num9 * num9 <= 0.0004f)
			{
				return;
			}
		}
		prevColor = color;
		for (int j = 0; j < mSprites.Length; j++)
		{
			Sprite sprite = mSprites[j];
			sprite.animColor = color;
			sprite.dirty = true;
		}
		for (int k = 0; k < mTextFields.Length; k++)
		{
			mTextFields[k].animColor = color;
		}
	}

	private void ApplyAdditiveOverlay(OverlayInfo info, ref Vector3 position, ref float rotationAngle, ref Vector3 scale, ref Color color)
	{
		float time = info.time;
		int track = info.track;
		Vector3 basePosition = info.basePosition;
		float baseRotationAngle = info.baseRotationAngle;
		Vector3 baseScale = info.baseScale;
		Color baseColor = info.baseColor;
		Vector3 vector = new Vector3(tracks[track].positionX.Evaluate(time), tracks[track].positionY.Evaluate(time));
		float num = tracks[track].rotation.Evaluate(time);
		Vector3 vector2 = new Vector3(tracks[track].scaleX.Evaluate(time), tracks[track].scaleY.Evaluate(time), 1f);
		Color color2 = default(Color);
		color2.r = tracks[track].r.Evaluate(time);
		color2.g = tracks[track].g.Evaluate(time);
		color2.b = tracks[track].b.Evaluate(time);
		color2.a = tracks[track].alpha.Evaluate(time);
		position += vector - basePosition;
		rotationAngle += num - baseRotationAngle;
		if (!MathUtil.NearZero(baseScale.x))
		{
			scale.x *= vector2.x / baseScale.x;
		}
		else
		{
			scale.x = MathUtil.Max(vector2.x, baseScale.x);
		}
		if (!MathUtil.NearZero(baseScale.y))
		{
			scale.y *= vector2.y / baseScale.y;
		}
		else
		{
			scale.y = MathUtil.Max(vector2.y, baseScale.y);
		}
		if (!MathUtil.NearZero(baseColor.r))
		{
			color.r *= color2.r / baseColor.r;
		}
		else
		{
			color.r = MathUtil.Max(color2.r, baseColor.r);
		}
		if (!MathUtil.NearZero(baseColor.g))
		{
			color.g *= color2.g / baseColor.g;
		}
		else
		{
			color.g = MathUtil.Max(color2.g, baseColor.g);
		}
		if (!MathUtil.NearZero(baseColor.b))
		{
			color.b *= color2.b / baseColor.b;
		}
		else
		{
			color.b = MathUtil.Max(color2.b, baseColor.b);
		}
		if (!MathUtil.NearZero(baseColor.a))
		{
			color.a *= color2.a / baseColor.a;
		}
		else
		{
			color.a = MathUtil.Max(color2.a, baseColor.a);
		}
	}

	public void ResetNode(float t)
	{
		int num = 0;
		mRoot.localPosition = new Vector3(tracks[num].positionX.Evaluate(t), tracks[num].positionY.Evaluate(t));
		mRoot.localRotation = Quaternion.AngleAxis(tracks[num].rotation.Evaluate(t), Vector3.forward);
		mRoot.localScale = new Vector3(tracks[num].scaleX.Evaluate(t), tracks[num].scaleY.Evaluate(t), 1f);
		Color color = default(Color);
		color.r = tracks[num].r.Evaluate(t);
		color.g = tracks[num].g.Evaluate(t);
		color.b = tracks[num].b.Evaluate(t);
		color.a = tracks[num].alpha.Evaluate(t);
		for (int i = 0; i < mSprites.Length; i++)
		{
			mSprites[i].animColor = color;
		}
		for (int j = 0; j < mTextFields.Length; j++)
		{
			mTextFields[j].animColor = color;
		}
		mPrevTime = -1f;
		mPrevTrack = -1;
	}

	public override void EnableRendering(bool enable)
	{
		if (mRenderingEnabled != enable)
		{
			mRenderingEnabled = enable;
			for (int i = 0; i < mTextFields.Length; i++)
			{
				mTextFields[i].EnableRendering(enable);
			}
			for (int j = 0; j < mSprites.Length; j++)
			{
				mSprites[j].visible = enable;
			}
		}
	}

	public void EnableRenderingWithoutScrewingUpSprites(bool enable)
	{
		mTempHidden = !enable;
	}

	public bool IsRenderingenabled()
	{
		return mRenderingEnabled;
	}

	public Vector2 GetNormalizedCenterPos(SpriteBatch batch)
	{
		Vector3 position = mRoot.position;
		position.x /= batch.canvasWidth;
		position.y = 1f + position.y / batch.canvasHeight;
		return new Vector2(position.x, position.y);
	}

	public bool IsRightOfCenter(Vector2 normalizedScreenPoint, SpriteBatch batch)
	{
		return normalizedScreenPoint.x > GetNormalizedCenterPos(batch).x;
	}

	private void Awake()
	{
		ApplyTracksRef();
	}

	public void ApplyTracksRef()
	{
		if (tracksRefIndex >= 0 && tracksRef != null && tracksRefIndex < tracksRef.data.Length)
		{
			tracks = tracksRef.data[tracksRefIndex].data;
		}
	}
}
