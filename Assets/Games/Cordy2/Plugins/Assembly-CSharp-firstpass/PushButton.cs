using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("Gameplay/Push Button")]
public class PushButton : Dispatcher, IPressable
{
	public const float minPushMass = 0.02f;

	public float depressDistance = 1f;

	public float depressTime = 1f;

	public bool autoReset;

	public float resetDelay = 1f;

	private Transform mPlug;

	private PushButtonPlug mPushPlug;

	private Vector3 mInitialPosition;

	public bool pressed;

	[HideInInspector]
	public bool fullyDepressed;

	public Texture litUpTexture;

	private AudioSource mSfx;

	private Texture mDarkTexture;

	private Material mMaterial;

	private List<Collider> collidersInTrigger;

	public event Callback onPressed;

	public event Callback onReset;

	public void Press(Dispatcher sender)
	{
		UpdateMgr.Inst.StartSequence(null, OnPress(), SequenceType.Normal, true);
	}

	public void Reset(Dispatcher sender)
	{
		UpdateMgr.Inst.StartSequence(null, OnRecoil(), SequenceType.Normal, true);
	}

	public void Press()
	{
		pressed = true;
		UpdateMgr.Inst.StartSequence(null, OnPress(), SequenceType.Normal, true);
	}

	public bool ShouldDisableOnPress()
	{
		return !autoReset;
	}

	public bool CanPress(Collision presserCollision)
	{
		return !pressed && CouldPress(presserCollision);
	}

	public bool CouldPress(Collider c)
	{
		return c != null && (bool)c.attachedRigidbody && c.attachedRigidbody.mass >= 0.02f && c.gameObject.layer != 12;
	}

	public bool CouldPress(Collision c)
	{
		return CouldPress(c.collider);
	}

	private void OnTriggerEnter(Collider c)
	{
		if (CouldPress(c) && collidersInTrigger.IndexOf(c) == -1)
		{
			collidersInTrigger.Add(c);
		}
	}

	private void OnTriggerExit(Collider c)
	{
		if (CouldPress(c))
		{
			collidersInTrigger.Remove(c);
		}
	}

	protected void Start()
	{
		mSfx = GetComponent<AudioSource>();
		mPlug = base.transform.Find("Plug");
		mPushPlug = SceneHelper.GetOrAddComponent<PushButtonPlug>(mPlug.gameObject);
		mPushPlug.pushButton = this;
		mInitialPosition = mPlug.localPosition;
		if (litUpTexture != null)
		{
			Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
			foreach (Renderer renderer in componentsInChildren)
			{
				if (mMaterial == null)
				{
					mMaterial = new Material(renderer.sharedMaterial);
					mDarkTexture = mMaterial.mainTexture;
				}
				renderer.sharedMaterial = mMaterial;
			}
		}
		if (pressed)
		{
			UpdateMgr.Inst.StartSequence(null, OnPress(), SequenceType.Normal, true);
		}
	}

	private void OnDestroy()
	{
		MeshHelper.DelayDestroy(mMaterial);
		mMaterial = null;
	}

	private IEnumerator OnPress()
	{
		if (Options.Inst == null || Options.Inst.soundOn)
		{
			mSfx.Play();
		}
		float t = 0f;
		Vector3 finalPosition = mInitialPosition;
		finalPosition.y -= depressDistance;
		while (t < depressTime)
		{
			yield return null;
			t += Time.deltaTime;
			mPlug.localPosition = Vector3.Lerp(mInitialPosition, finalPosition, Mathf.Clamp01(t / depressTime));
		}
		if (litUpTexture != null)
		{
			mMaterial.mainTexture = litUpTexture;
		}
		fullyDepressed = true;
		if (onPressed != null)
		{
			onPressed(this);
		}
		if (!autoReset)
		{
			yield break;
		}
		yield return WaitTimer.Wait(resetDelay);
		while (collidersInTrigger.Count != 0)
		{
			yield return null;
			for (int i = 0; i < collidersInTrigger.Count; i++)
			{
				Collider c = collidersInTrigger[i];
				if (c == null || !c.gameObject.activeInHierarchy)
				{
					collidersInTrigger.RemoveAt(i--);
				}
			}
		}
		UpdateMgr.Inst.StartSequence(null, OnRecoil(), SequenceType.Normal, true);
	}

	private IEnumerator OnRecoil()
	{
		if ((bool)mPushPlug)
		{
			mPushPlug.enabled = true;
			fullyDepressed = false;
			pressed = false;
			if (onReset != null)
			{
				onReset(this);
			}
			if (mDarkTexture != null && mMaterial == null)
			{
				mMaterial.mainTexture = mDarkTexture;
			}
			float t = 0f;
			Vector3 currentPosition = mPlug.localPosition;
			while (t < depressTime)
			{
				yield return null;
				t += Time.deltaTime;
				mPlug.localPosition = Vector3.Lerp(currentPosition, mInitialPosition, Mathf.Clamp01(t / depressTime));
			}
			if (onReset != null)
			{
				onReset(this);
			}
		}
	}

	protected override void Awake()
	{
		base.Awake();
		collidersInTrigger = new List<Collider>();
		OnRestart();
	}

	private void OnRestart(bool firstTime = true)
	{
		if (!firstTime)
		{
			UpdateMgr.Inst.StartSequence(null, OnRecoil(), SequenceType.Normal, true);
			collidersInTrigger.Clear();
		}
	}
}
