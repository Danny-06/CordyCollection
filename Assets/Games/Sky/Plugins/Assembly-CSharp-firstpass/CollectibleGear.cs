using System.Collections;
using UnityEngine;

[AddComponentMenu("Gameplay/Collectible Gear")]
public class CollectibleGear : Dispatcher
{
	private const float particleSpawnTime = 0.15f;

	public float magnetRadius = 0.58f;

	public float radius = 0.3f;

	public SharedParticleFX collectionPFX;

	public float rotationSpeed = 0.6782122f;

	public float rotationSpeedRandomness = 0.1f;

	public bool forceRotate;

	public bool allowRotate = true;

	public int gearEarnAmount = 1;

	public bool isTapChanceToken;

	public bool isVoltToken;

	private SphereCollider mTrigger;

	private Transform mCordyTransform;

	private CordyJump mCordyJump;

	private bool mCollected;

	private float mAngle;

	private Vector3 mSpawnLocalScale;

	private Transform mTransform;

	private Rigidbody mCollector;

	private Transform mCollectorTransform;

	private float mAttraction;

	private float mMagnetizedTime;

	private bool mMagnetActive;

	private MeshRenderer[] mRenderers;

	private SharedSoundFX sfx;

	private bool mIsLiteMode;

	private bool mPendingUnspawn;

	private Spawnable mSpawnable;

	public event Callback onCollected;

	public event Callback onPreCollected;

	private void OnRestart(bool firstTime = true)
	{
		if (!firstTime)
		{
			mAttraction = 0f;
			mCollector = null;
			mCollectorTransform = null;
			mMagnetActive = false;
			mTransform.localScale = mSpawnLocalScale;
			mCollected = false;
			rotationSpeed = 0.6782122f;
			mMagnetizedTime = 0f;
			mPendingUnspawn = false;
			MeshRenderer[] array = mRenderers;
			foreach (MeshRenderer meshRenderer in array)
			{
				meshRenderer.enabled = true;
			}
			base.enabled = true;
		}
	}

	private bool OnBeforeSleep()
	{
		if (mCollector != null)
		{
			mPendingUnspawn = true;
			return false;
		}
		return true;
	}

	private void Start()
	{
		if (isVoltToken && CordyStatus.Inst != null && CordyStatus.Inst.voltTokenCount >= 9)
		{
			Spawnable spawnable = SceneHelper.SearchUpwardsForHighest<Spawnable>(base.transform);
			if (spawnable != null)
			{
				SpawnMgr.Inst.Unspawn(spawnable);
			}
			else
			{
				Object.Destroy(base.gameObject);
			}
			return;
		}
		mRenderers = GetComponentsInChildren<MeshRenderer>();
		if (Cordy.Inst != null)
		{
			mCordyTransform = Cordy.Inst.Root;
			mCordyJump = Cordy.Inst.GetController<CordyJump>();
		}
		if (mRenderers.Length != 0)
		{
			mTransform = mRenderers[0].transform;
		}
		else
		{
			mTransform = base.transform;
		}
		mSpawnLocalScale = mTransform.localScale;
		rotationSpeed += Random.Range(0f - rotationSpeedRandomness, rotationSpeedRandomness);
		sfx = base.gameObject.GetComponent<SharedSoundFX>();
		collectionPFX = base.gameObject.GetComponent<SharedParticleFX>();
		mIsLiteMode = Options.Inst != null && Options.Inst.graphicSetting == GraphicSetting.Low;
		if (!allowRotate)
		{
			mIsLiteMode = true;
		}
		if (forceRotate)
		{
			mIsLiteMode = false;
		}
		mSpawnable = Spawnable.RegisterCallbacks(this, null, OnRestart, OnBeforeSleep);
	}

	private void GetCollected()
	{
		if (!mCollected)
		{
			mCollected = true;
			rotationSpeed *= -8f;
			mAttraction *= 0.5f;
			StartCoroutine(OnGotCollected());
		}
	}

	private void OnTriggerEnter(Collider c0)
	{
		if (!(mCollector == null) || !c0.CompareTag("Player"))
		{
			return;
		}
		Rigidbody attachedRigidbody = c0.attachedRigidbody;
		if (attachedRigidbody != null)
		{
			mCollectorTransform = Cordy.Inst.Root;
			mCollector = Cordy.Inst.Body;
			if ((bool)sfx)
			{
				sfx.Play(1f);
			}
			if ((bool)collectionPFX)
			{
				collectionPFX.Play(mTransform.position, 0.15f);
			}
			if (onPreCollected != null)
			{
				onPreCollected(this);
			}
			Update();
		}
	}

	private void Update()
	{
		bool flag = true;
		if (flag && !mIsLiteMode)
		{
			mAngle += Time.deltaTime * rotationSpeed;
			Quaternion localRotation = mTransform.localRotation;
			localRotation.z = Mathf.Sin(mAngle);
			localRotation.w = Mathf.Cos(mAngle);
			mTransform.localRotation = localRotation;
		}
		if (mCordyTransform == null)
		{
			return;
		}
		if (mCollectorTransform == null)
		{
			if (!flag)
			{
				return;
			}
			float num = 0.25f;
			float num2 = 1f;
			float num3 = 0.5f;
			if (mCordyJump.RecentlyDoubleJumped && Purchase.Inst.MagneticTouch != Purchase.Level.None)
			{
				float magneticScale = Purchase.Inst.MagneticScale;
				num = 0.5f + 0.75f * magneticScale;
				num2 = 1.25f + 0.75f * magneticScale;
				num3 = 0.5f - 0.25f * magneticScale;
			}
			else if (Volt.Inst.Boosting && Purchase.Inst.VoltMagneticTouch != Purchase.Level.None)
			{
				float voltMagneticScale = Purchase.Inst.VoltMagneticScale;
				num = 0.5f + 0.75f * voltMagneticScale;
				num2 = 1.25f + 0.75f * voltMagneticScale;
				num3 = 0.25f;
			}
			Vector3 position = mCordyTransform.position;
			float num4 = position.y + num3 - mTransform.position.y;
			if (!(num4 > 0f - num2) || !(num4 < num2))
			{
				return;
			}
			Vector3 vector = position - mTransform.position;
			vector.y = 0f;
			float sqrMagnitude = vector.sqrMagnitude;
			if (sqrMagnitude < (magnetRadius + num) * (magnetRadius + num))
			{
				mCollectorTransform = Cordy.Inst.Root;
				mCollector = Cordy.Inst.Body;
				if ((bool)sfx)
				{
					sfx.Play(1f);
				}
				if ((bool)collectionPFX)
				{
					collectionPFX.Play(mTransform.position, 0.15f);
				}
				if (onPreCollected != null)
				{
					onPreCollected(this);
				}
			}
			return;
		}
		mMagnetizedTime += Time.deltaTime;
		Vector3 vector2;
		if (isTapChanceToken)
		{
			vector2 = mCollectorTransform.position;
		}
		else
		{
			Vector3 vector3 = Camera.main.WorldToViewportPoint(Cordy.Inst.Root.localPosition + new Vector3(0f, 0f, 4f));
			Vector2 vector4 = ((!isVoltToken) ? HUD.Inst.GetGearIconViewportPos() : HUD.Inst.GetVoltButtonViewportPos());
			vector2 = Camera.main.ViewportToWorldPoint(new Vector3(vector4.x, vector4.y, vector3.z));
		}
		bool flag2 = mMagnetizedTime > 0.5f;
		if (!flag2)
		{
			float num5 = mMagnetizedTime * 2f;
			vector2 = MathUtil.Lerp(vector2, mCollectorTransform.position, 1f - num5 * num5);
		}
		Vector3 vector5 = vector2 - mTransform.position;
		if (!mCollected)
		{
			vector5 += mCollector.velocity * Time.deltaTime;
		}
		vector5.y += 0.37f;
		float sqrMagnitude2 = vector5.sqrMagnitude;
		if (sqrMagnitude2 < (radius + 0.25f) * (radius + 0.25f))
		{
			if (!mCollected && flag2)
			{
				GetCollected();
			}
			return;
		}
		if (!mMagnetActive)
		{
			mMagnetActive = true;
			return;
		}
		vector5.Normalize();
		if (!mCollected)
		{
			mAttraction += Time.deltaTime;
		}
		base.transform.position += vector5 * Mathf.Min(1f, Mathf.InverseLerp(0f, 1f, mAttraction));
	}

	private IEnumerator OnGotCollected()
	{
		yield return null;
		Purchase.Inst.EarnGears(gearEarnAmount, false, false, false, false);
		if (onCollected != null)
		{
			onCollected(this);
		}
		yield return null;
		if (isTapChanceToken)
		{
			CordyStatus.Inst.EarnTapChanceGameToken(1);
			TapTokensPopUpUI.Inst.Show();
			if ((bool)FlurryHelper.Inst)
			{
				FlurryHelper.Inst.savedData.tapTokenCollectedThisGame++;
				FlurryHelper.Inst.savedData.tapTokenCollectedLifetime++;
				FlurryHelper.Inst.flurryLogEvent("Gameplay_TapToken", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.CurrentHeight(), FlurryHelper.Inst.RecordHeight(), FlurryHelper.Inst.Boosters(), FlurryHelper.Inst.Blasters(), FlurryHelper.Inst.Bubbles(), FlurryHelper.Inst.TapTokenCollectedThisGame(), FlurryHelper.Inst.TapTokenCollectedLifetime(), FlurryHelper.Inst.LastLoadedTrackerName()));
			}
		}
		if (isVoltToken)
		{
			CordyStatus.Inst.EarnVoltToken(1);
			if ((bool)FlurryHelper.Inst)
			{
				FlurryHelper.Inst.savedData.voltTokenCollectedThisGame++;
				FlurryHelper.Inst.savedData.voltTokenCollectedLifetime++;
				FlurryHelper.Inst.flurryLogEvent("Gameplay_VoltToken", FlurryHelper.Inst.paramListMaker(FlurryHelper.Inst.Spender(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.CurrentHeight(), FlurryHelper.Inst.RecordHeight(), FlurryHelper.Inst.Boosters(), FlurryHelper.Inst.Blasters(), FlurryHelper.Inst.Bubbles(), FlurryHelper.Inst.VoltTokenCollectedThisGame(), FlurryHelper.Inst.VoltTokenCollectedLifetime(), FlurryHelper.Inst.LastLoadedTrackerName()));
			}
		}
		for (float t = 0f; t < 0.5f; t += Time.deltaTime)
		{
			float u = (0.5f - t) / 0.5f;
			mTransform.localScale = mSpawnLocalScale * u;
			yield return null;
		}
		MeshRenderer[] array = mRenderers;
		foreach (MeshRenderer r in array)
		{
			r.enabled = false;
		}
		mCollectorTransform = null;
		base.enabled = false;
		yield return null;
		DisableMe();
		if (mPendingUnspawn)
		{
			SpawnMgr.Inst.Unspawn(mSpawnable);
		}
		else
		{
			base.gameObject.SetActiveRecursively(false);
		}
	}

	private void DisableMe()
	{
		mAttraction = 0f;
		mCollector = null;
		mCollectorTransform = null;
		mMagnetActive = false;
		if (mTransform != null)
		{
			mTransform.localScale = mSpawnLocalScale;
		}
		mCollected = false;
		rotationSpeed = 0.6782122f;
	}

	private void OnDisable()
	{
		if (mCollectorTransform != null)
		{
			if (Purchase.InstExists)
			{
				Purchase.Inst.EarnGears(gearEarnAmount, false, false, false, false);
			}
			if (onCollected != null)
			{
				onCollected(this);
			}
			DisableMe();
		}
	}
}
