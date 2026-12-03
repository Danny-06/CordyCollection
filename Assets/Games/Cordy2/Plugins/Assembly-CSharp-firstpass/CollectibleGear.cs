using System;
using System.Collections;
using UnityEngine;

[AddComponentMenu("Gameplay/Collectible Gear")]
public class CollectibleGear : Dispatcher
{
	public float magnetRadius = 0.58f;

	public float radius = 0.3f;

	public float rotationSpeed = 0.6782122f;

	public float rotationSpeedRandomness = 0.1f;

	public bool forceRotate;

	public bool allowRotate = true;

	public int gearEarnAmount = 1;

	public Rigidbody rigidbodyToDisableOnCollection;

	private SphereCollider mTrigger;

	private Transform mCordyTransform;

	private CordyJump mCordyJump;

	private bool mCollected;

	private float mAngle;

	private Vector3 mSpawnLocalScale;

	private Transform mTransform;

	private Transform mActualTransform;

	private Rigidbody mCollector;

	private Transform mCollectorTransform;

	private float mAttraction;

	private float mMagnetizedTime;

	private bool mMagnetActive;

	private MeshRenderer[] mRenderers;

	private static int gearSfxIndex;

	private bool mIsLiteMode;

	private bool mNonPlayerCollector;

	[NonSerialized]
	public float spawnedTime;

	public bool IsBeingCollected
	{
		get
		{
			return mCollected || (bool)mCollectorTransform;
		}
	}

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
			MeshRenderer[] array = mRenderers;
			foreach (MeshRenderer meshRenderer in array)
			{
				meshRenderer.enabled = true;
			}
			base.enabled = true;
		}
	}

	private void Start()
	{
		mRenderers = GetComponentsInChildren<MeshRenderer>();
		mActualTransform = base.transform;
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
			mTransform = mActualTransform;
		}
		mSpawnLocalScale = mTransform.localScale;
		rotationSpeed += UnityEngine.Random.Range(0f - rotationSpeedRandomness, rotationSpeedRandomness);
		mIsLiteMode = Options.Inst != null && Options.Inst.graphicSetting == GraphicSetting.Low;
		if (!allowRotate)
		{
			mIsLiteMode = true;
		}
		if (forceRotate)
		{
			mIsLiteMode = false;
		}
		OnRestart();
	}

	private void GetCollected()
	{
		if (!mCollected)
		{
			mCollected = true;
			rotationSpeed *= -8f;
			mAttraction *= 0.5f;
			UpdateMgr.Inst.StartSequence(base.gameObject, OnGotCollected(), SequenceType.Normal, true);
		}
	}

	private void OnTriggerEnter(Collider c)
	{
		if (mCollector != null)
		{
			return;
		}
		if (c.CompareTag("Player"))
		{
			if (Cordy.Inst.CurrentController is CordyStunned || (mNonPlayerCollector && (bool)mCollectorTransform))
			{
				return;
			}
			Rigidbody attachedRigidbody = c.attachedRigidbody;
			if (!(attachedRigidbody != null) || !(spawnedTime > ((!rigidbodyToDisableOnCollection) ? 0.125f : 0.4f)))
			{
				return;
			}
			if ((bool)mActualTransform.parent)
			{
				mActualTransform.parent = null;
			}
			PlanarStream.DisableAutomaticDespawn(mActualTransform);
			mCollectorTransform = mCordyTransform;
			mCollector = Cordy.Inst.Body;
			PlaySoundAndParticles(mTransform.position);
			if ((bool)rigidbodyToDisableOnCollection)
			{
				rigidbodyToDisableOnCollection.isKinematic = true;
				rigidbodyToDisableOnCollection.gameObject.layer = 8;
				SelfDestruct component = GetComponent<SelfDestruct>();
				if ((bool)component)
				{
					component.enabled = false;
				}
			}
			if (onPreCollected != null)
			{
				onPreCollected(this);
			}
			Update();
		}
		else if (c.CompareTag("Kill"))
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	private void Update()
	{
		bool flag = true;
		float deltaTime = Time.deltaTime;
		spawnedTime += deltaTime;
		if (mTransform == null)
		{
			return;
		}
		if (flag && !mIsLiteMode)
		{
			mAngle += deltaTime * rotationSpeed;
			Quaternion localRotation = mTransform.localRotation;
			localRotation.z = Mathf.Sin(mAngle);
			localRotation.w = Mathf.Cos(mAngle);
			mTransform.localRotation = localRotation;
		}
		if (mCordyTransform == null)
		{
			return;
		}
		Vector3 position = mTransform.position;
		if (mCollectorTransform == null)
		{
			if (!flag)
			{
				return;
			}
			float num = 0.25f;
			float num2 = 1f;
			float num3 = 0.5f;
			bool recentlyDoubleJumped = mCordyJump.RecentlyDoubleJumped;
			bool magnetOn = Cordy.Inst.magnetOn;
			if (recentlyDoubleJumped || magnetOn)
			{
				float num4 = ((!recentlyDoubleJumped || !magnetOn) ? 1.5f : 3.5f);
				num = 0.5f + 0.75f * num4;
				num2 = 1.25f + 0.75f * num4;
				num3 = 0.5f - 0.25f * num4;
			}
			Vector3 position2 = mCordyTransform.position;
			position2.y += num3;
			float num5 = position2.y - position.y;
			bool flag2 = false;
			if (num5 > 0f - num2 && num5 < num2)
			{
				Vector3 vector = position2 - position;
				vector.y = 0f;
				float sqrMagnitude = vector.sqrMagnitude;
				if (sqrMagnitude < (magnetRadius + num) * (magnetRadius + num) && !(Cordy.Inst.CurrentController is CordyStunned) && spawnedTime > ((!rigidbodyToDisableOnCollection) ? 0.125f : 0.4f))
				{
					mCollectorTransform = mCordyTransform;
					mCollector = Cordy.Inst.Body;
					if ((bool)mActualTransform.parent)
					{
						mActualTransform.parent = null;
					}
					PlanarStream.DisableAutomaticDespawn(mActualTransform);
					PlaySoundAndParticles(position);
					if ((bool)rigidbodyToDisableOnCollection)
					{
						rigidbodyToDisableOnCollection.isKinematic = true;
						rigidbodyToDisableOnCollection.gameObject.layer = 8;
						SelfDestruct component = GetComponent<SelfDestruct>();
						if ((bool)component)
						{
							component.enabled = false;
						}
					}
					if (onPreCollected != null)
					{
						onPreCollected(this);
					}
					flag2 = true;
				}
			}
			if (flag2 || !(SmashBot.Inst != null) || !SmashBot.Inst.Smashing || !(rigidbodyToDisableOnCollection == null) || !((position - position2).sqrMagnitude < 4f))
			{
				return;
			}
			rigidbodyToDisableOnCollection = base.gameObject.AddComponent<Rigidbody>();
			if ((bool)rigidbodyToDisableOnCollection)
			{
				rigidbodyToDisableOnCollection.mass = 0.1f;
				rigidbodyToDisableOnCollection.angularDrag = 0f;
				rigidbodyToDisableOnCollection.constraints = (RigidbodyConstraints)56;
			}
			SphereCollider sphereCollider = base.gameObject.AddComponent<SphereCollider>();
			if ((bool)sphereCollider)
			{
				if ((bool)sphereCollider.material)
				{
					sphereCollider.material.bounceCombine = PhysicMaterialCombine.Maximum;
					sphereCollider.material.bounciness = 0.75f;
				}
				sphereCollider.radius = 0.3f;
			}
			base.gameObject.layer = 12;
			if ((bool)mActualTransform.parent)
			{
				mActualTransform.parent = null;
			}
			PlanarStream.DisableAutomaticDespawn(mActualTransform);
			SelfDestruct component2 = base.gameObject.GetComponent<SelfDestruct>();
			if (!component2)
			{
				component2 = base.gameObject.AddComponent<SelfDestruct>();
				component2.timeToLive = 8f;
			}
			return;
		}
		mMagnetizedTime += deltaTime;
		Vector3 vector2 = Camera.main.WorldToViewportPoint(mCordyTransform.localPosition + new Vector3(0f, 0f, 4f));
		Vector2 gearIconViewportPos = HUD.Inst.GetGearIconViewportPos();
		Vector3 vector3 = Camera.main.ViewportToWorldPoint(new Vector3(gearIconViewportPos.x, gearIconViewportPos.y, vector2.z));
		bool flag3 = mMagnetizedTime > 0.5f && (!mNonPlayerCollector || !mCollectorTransform);
		if (!flag3)
		{
			float num6 = mMagnetizedTime * 2f;
			vector3 = MathUtil.Lerp(vector3, mCollectorTransform.position, 1f - num6 * num6);
		}
		Vector3 vector4 = vector3 - position;
		if (!mCollected && (bool)mCollector)
		{
			vector4 += mCollector.velocity * deltaTime;
		}
		vector4.y += 0.37f;
		float sqrMagnitude2 = vector4.sqrMagnitude;
		if (sqrMagnitude2 < (radius + 0.25f) * (radius + 0.25f))
		{
			if (mCollected)
			{
				return;
			}
			if (flag3)
			{
				GetCollected();
			}
			else
			{
				if (!mNonPlayerCollector)
				{
					return;
				}
				if ((bool)mCollector)
				{
					EnemyBody component3 = mCollector.GetComponent<EnemyBody>();
					if ((bool)component3)
					{
						component3.StealGear(base.gameObject, this);
					}
				}
				mCollectorTransform = null;
				mCollector = null;
				mNonPlayerCollector = false;
			}
		}
		else if (!mMagnetActive)
		{
			mMagnetActive = true;
		}
		else
		{
			vector4.Normalize();
			if (!mCollected)
			{
				mAttraction += deltaTime;
			}
			base.transform.position += vector4 * Mathf.Min(1f, Mathf.InverseLerp(0f, 1f, mAttraction));
		}
	}

	private IEnumerator OnGotCollected()
	{
		yield return null;
		GameStatus.Inst.EarnGear(gearEarnAmount);
		Purchase.Inst.EarnGears(gearEarnAmount, false, false, false, false);
		if (onCollected != null)
		{
			onCollected(this);
		}
		yield return null;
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
		base.gameObject.SetActive(false);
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
			if (Purchase.InstExists && (bool)GameStatus.Inst)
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

	public void SetCollector(Transform collectorTransform)
	{
		mCollector = SceneHelper.SearchUpwardsFor<Rigidbody>(collectorTransform);
		if ((bool)mCollector)
		{
			mNonPlayerCollector = true;
			mCollectorTransform = collectorTransform;
		}
	}

	private void PlaySoundAndParticles(Vector3 pos)
	{
		Jukebox inst = Jukebox.Inst;
		if ((bool)inst)
		{
			bool flag = gearEarnAmount <= 10;
			float num = ((gearSfxIndex == 0) ? (2f / 3f) : ((gearSfxIndex != 1) ? 1f : (8f / 9f)));
			inst.PlaySFX((!flag) ? "SFX_bigGearGather" : "SFX_gearGather", (!flag) ? (num * 0.9375f) : num);
			if (++gearSfxIndex == 3)
			{
				gearSfxIndex = 0;
			}
		}
		GlobalEmitters inst2 = GlobalEmitters.Inst;
		if ((bool)inst2)
		{
			bool flag2 = gearEarnAmount < 5;
			inst2.EmitAt((!flag2) ? inst2.bigGearGet : inst2.gearGet, pos);
		}
	}
}
