using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class DialogFX : ReloadableMonoBehaviour
{
	public bool activeByDefault = true;

	public Texture2D image;

	public float scaleFactor = 1f;

	public bool flipText = true;

	public bool autoTapIndicator;

	public string textKey = "goldGear01";

	public float lockedness = 1f;

	public Transform bubbleOrigin;

	public Vector3 bubbleOriginOffset;

	public Vector3 bubbleBaseOffset;

	private Anim anim;

	private Transform mRoot;

	private Camera mCamera;

	private Transform mCameraRoot;

	private AudioSource mSource;

	private bool mIsShowing;

	public static int dialogShowingCount;

	private Transform mOffsetRoot;

	private Transform mBase;

	private Transform[] mBubbles;

	private Sprite[] mBubbleSprites;

	private bool mPointAtIsBotHackInitialized;

	private bool mPointAtIsBotHackValue;

	private CoroutineHandle coro;

	private bool wasShowingOnDisable;

	public void Remove(Dispatcher d)
	{
		if ((bool)this)
		{
			if (mIsShowing)
			{
				mIsShowing = false;
				dialogShowingCount--;
			}
			UpdateMgr.Inst.StopSequence(coro);
			Object.Destroy(base.gameObject);
		}
	}

	public void Disable(Dispatcher d)
	{
		if ((bool)this)
		{
			if (mIsShowing)
			{
				mIsShowing = false;
				dialogShowingCount--;
			}
			if (base.gameObject.activeInHierarchy)
			{
				UpdateMgr.Inst.StartSequence(ref coro, base.gameObject, UnPlayAnimation());
			}
		}
	}

	public void Enable(Dispatcher d)
	{
		if ((bool)this)
		{
			if (!mIsShowing)
			{
				mIsShowing = true;
				dialogShowingCount++;
			}
			if ((bool)mSource && mSource.clip != null)
			{
				mSource.Play();
			}
			base.gameObject.SetActive(true);
			if (base.gameObject.activeInHierarchy)
			{
				UpdateMgr.Inst.StartSequence(ref coro, base.gameObject, PlayAnimation(), SequenceType.Normal, true);
			}
			else
			{
				UpdateMgr.Inst.StopSequence(coro);
			}
		}
	}

	private void OnDisable()
	{
		if (!this)
		{
			return;
		}
		if (mIsShowing)
		{
			wasShowingOnDisable = true;
			mIsShowing = false;
			dialogShowingCount--;
			if (anim != null)
			{
				anim.time = 0f;
			}
		}
		if (coro != null && (bool)UpdateMgr.Inst)
		{
			UpdateMgr.Inst.StopSequence(coro);
		}
	}

	private void OnEnable()
	{
		if (wasShowingOnDisable)
		{
			wasShowingOnDisable = false;
			Enable(null);
		}
	}

	private IEnumerator PlayAnimation()
	{
		if (!(anim != null))
		{
			yield break;
		}
		if (anim.Layers == null || anim.Layers.Length == 0)
		{
			yield return null;
		}
		anim.PlayTrack(0, 1f, LoopType.Clamp);
		AnimLayer textLayer = anim["txt_dialogueSpeech"];
		if ((bool)textLayer)
		{
			textLayer.trackOverride.HasValue = false;
			textLayer.timeOverride.HasValue = false;
			if (flipText)
			{
				if (textLayer.Texts.Length != 0)
				{
					Transform t = textLayer.KeyTextField.transform;
					t.localRotation = Quaternion.AngleAxis(180f, Vector3.up) * t.localRotation;
					t.localPosition = new Vector3(0f - t.localPosition.x, t.localPosition.y, t.localPosition.z);
				}
				flipText = false;
			}
		}
		while (!anim.AtEnd)
		{
			yield return null;
		}
		if ((bool)textLayer && textLayer.Texts.Length != 0)
		{
			if (textKey.Length != 0)
			{
				textLayer.KeyTextField.DrawLocalizedText(Text.Inst[textKey]);
			}
			textLayer.trackOverride = 1;
			textLayer.timeOverride = 0f;
			if (autoTapIndicator)
			{
				yield return null;
				textLayer.KeyTextField.ShowTapIndicatorIfAny();
			}
		}
	}

	private IEnumerator UnPlayAnimation()
	{
		if (anim != null)
		{
			AnimLayer textLayer = anim["txt_dialogueSpeech"];
			if ((bool)textLayer)
			{
				textLayer.trackOverride.HasValue = false;
				textLayer.timeOverride.HasValue = false;
			}
			anim.speed = -1f;
			while (!anim.AtStart)
			{
				yield return null;
			}
		}
		base.gameObject.SetActive(false);
	}

	private void Awake()
	{
		mRoot = base.transform;
		mSource = GetComponent<AudioSource>();
		mSource.loop = false;
		MeshRenderer componentInChildrenIncludingDisabled = SceneHelper.GetComponentInChildrenIncludingDisabled<MeshRenderer>(mRoot);
		if ((bool)image)
		{
			componentInChildrenIncludingDisabled.material.mainTexture = image;
		}
		if ((bool)componentInChildrenIncludingDisabled)
		{
			componentInChildrenIncludingDisabled.castShadows = false;
			componentInChildrenIncludingDisabled.receiveShadows = false;
		}
		anim = SceneHelper.GetComponentInChildrenIncludingDisabled<Anim>(mRoot);
		mCamera = Camera.main;
		mCameraRoot = mCamera.transform;
		mOffsetRoot = mRoot.Find("offset");
	}

	private void Start()
	{
		if (!activeByDefault)
		{
			base.gameObject.SetActive(false);
		}
		UpdateMgr.Inst.StartSequence(ref coro, base.gameObject, PlayAnimation(), SequenceType.Normal, true);
		if (!anim)
		{
			anim = SceneHelper.GetComponentInChildrenIncludingDisabled<Anim>(mRoot);
		}
		if ((bool)anim && (bool)anim["dialogueBase"])
		{
			mBase = anim["dialogueBase"].transform;
			mBubbles = new Transform[3]
			{
				anim["dialogueBubble1"].transform,
				anim["dialogueBubble2"].transform,
				anim["dialogueBubble3"].transform
			};
			mBubbleSprites = new Sprite[3]
			{
				anim["dialogueBubble1"].KeySprite,
				anim["dialogueBubble2"].KeySprite,
				anim["dialogueBubble3"].KeySprite
			};
		}
	}

	private void LateUpdate()
	{
		if (!mIsShowing)
		{
			return;
		}
		if (mCamera == null)
		{
			mCamera = Camera.main;
		}
		Vector3 vector = PortScreen.WorldToScreenPoint(mCamera, mRoot.position);
		float num = scaleFactor * vector.z * 0.1f;
		mRoot.localScale = new Vector3(num, num, num);
		mRoot.rotation = Quaternion.LookRotation(-mCameraRoot.forward);
		if ((bool)mOffsetRoot)
		{
			Vector3 position = mRoot.position;
			float z = Camera.main.WorldToViewportPoint(position).z;
			float num2 = Camera.main.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, z)).x - position.x;
			Vector3 localPosition = mOffsetRoot.localPosition;
			localPosition.x = (0f - lockedness) * num2 + 1f;
			mOffsetRoot.localPosition = localPosition;
		}
		Transform parent = mRoot;
		if ((bool)bubbleOrigin)
		{
			parent = bubbleOrigin;
		}
		else
		{
			if ((bool)parent)
			{
				parent = parent.parent;
			}
			if ((bool)parent && (bool)parent.parent)
			{
				if (!mPointAtIsBotHackInitialized)
				{
					mPointAtIsBotHackInitialized = true;
					mPointAtIsBotHackValue = parent.parent.name.ToLower().Contains("bot");
				}
				if (mPointAtIsBotHackValue)
				{
					parent = parent.parent;
				}
			}
		}
		if (!parent || !mBase || mBubbles == null)
		{
			return;
		}
		Vector3 vector2 = mBase.position + bubbleBaseOffset;
		Vector3 vector3 = parent.position + bubbleOriginOffset;
		Vector3 vector4 = vector3 - vector2;
		for (int i = 0; i < 3; i++)
		{
			Vector3 position2 = mBubbles[i].position;
			float num3 = (position2.y - vector2.y) / vector4.y;
			float num4 = vector2.x + vector4.x * num3;
			num4 = (num4 - vector3.x) * 2f * (1f - num3) + vector3.x;
			if (MathUtil.Dist(num4, position2.x) > 0.01f && num4 < float.MaxValue && num4 > float.MinValue)
			{
				mBubbles[i].position = new Vector3(num4, position2.y, vector2.z);
				mBubbleSprites[i].dirty = true;
			}
		}
	}
}
