using System.Collections;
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

	private Vector3 mInitialPosition;

	public bool pressed;

	[HideInInspector]
	public bool fullyDepressed;

	public Texture litUpTexture;

	private AudioSource mSfx;

	private Texture mDarkTexture;

	private Material mMaterial;

	public int mObjectCountInSensor;

	public int emptyCount = 1;

	public event Callback onPressed;

	public event Callback onReset;

	public void Press(Dispatcher sender)
	{
		StartCoroutine(OnPress());
	}

	public void Reset(Dispatcher sender)
	{
		StartCoroutine(OnRecoil());
	}

	public void Press()
	{
		pressed = true;
		StartCoroutine(OnPress());
	}

	public bool ShouldDisableOnPress()
	{
		return !autoReset;
	}

	public bool CanPress(Collision presserCollision)
	{
		return !pressed;
	}

	private void OnTriggerEnter(Collider c)
	{
		if ((bool)c.attachedRigidbody && c.attachedRigidbody.mass >= 0.02f)
		{
			mObjectCountInSensor++;
		}
	}

	private void OnTriggerExit(Collider c)
	{
		if ((bool)c.attachedRigidbody && c.attachedRigidbody.mass >= 0.02f)
		{
			mObjectCountInSensor--;
		}
	}

	protected void Start()
	{
		mSfx = GetComponent<AudioSource>();
		mPlug = base.transform.Find("Plug");
		mPlug.gameObject.AddComponent<PushButtonPlug>().pushButton = this;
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
			StartCoroutine(OnPress());
		}
	}

	private IEnumerator OnPress()
	{
		mSfx.Play();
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
		if (autoReset)
		{
			yield return new WaitForSeconds(resetDelay);
			while (mObjectCountInSensor != emptyCount)
			{
				yield return null;
			}
			StartCoroutine(OnRecoil());
		}
	}

	private IEnumerator OnRecoil()
	{
		PushButtonPlug plug = mPlug.GetComponent<PushButtonPlug>();
		plug.enabled = true;
		fullyDepressed = false;
		pressed = false;
		if (onReset != null)
		{
			onReset(this);
		}
		if (mDarkTexture != null)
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
