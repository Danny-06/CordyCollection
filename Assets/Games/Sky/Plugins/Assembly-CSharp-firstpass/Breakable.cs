using System;
using UnityEngine;

public class Breakable : MonoBehaviour
{
	[Serializable]
	public class BrokenPiece
	{
		public GameObject source;

		public PhysicMaterial physicsMaterial;

		public Material renderMaterial;

		public float mass = 0.1f;

		public float drag = 0.1f;
	}

	private enum State
	{
		Idle = 0,
		Break = 1,
		Broken = 2,
		Rewind = 3
	}

	public BrokenPiece pieceImportParam;

	public float selfBreakPower = 2f;

	public float cordyBreakPower = 9.5f;

	public float otherBreakPower = 4f;

	private BreakablePiece[] mPieces;

	private Whole mWhole;

	private State mState;

	private bool mUrgent;

	private Vector3 mExplosionPosition;

	private float mExplosionPower;

	private float mExplosionRadius;

	private SharedSoundFX sfx;

	private BreakableManager mBreakableManager;

	public void Rewind(Dispatcher sender)
	{
		Rewind();
	}

	public void Break(Dispatcher sender)
	{
		if (sender != null)
		{
			if (mState != State.Break && (bool)sfx)
			{
				sfx.Play(1f);
			}
			mUrgent = true;
		}
		Break(4f, mWhole.transform.position, 2f);
	}

	public void Break(float explosionPower, Vector3 explosionPosition, float explosionRadius)
	{
		if ((bool)mWhole)
		{
			mWhole.WakeUp();
		}
		mState = State.Break;
		mExplosionPosition = explosionPosition;
		mExplosionPower = explosionPower;
		mExplosionRadius = explosionRadius;
	}

	public void Rewind()
	{
		mState = State.Rewind;
	}

	private void FixedUpdate()
	{
		if (mState == State.Rewind)
		{
			mState = State.Idle;
			if ((bool)mWhole)
			{
				mWhole.Rewind();
			}
			BreakablePiece[] array = mPieces;
			foreach (BreakablePiece breakablePiece in array)
			{
				breakablePiece.Rewind();
			}
		}
		else if (mState == State.Break && (mBreakableManager.IsOKToBreakStuff() || mUrgent))
		{
			Transform parent = base.transform.parent;
			if (parent != null && parent.GetComponent<SimpleSpin>() != null)
			{
				parent = null;
			}
			if ((bool)mWhole)
			{
				mWhole.Break();
			}
			mState = State.Broken;
			Vector3 position = mWhole.transform.position;
			Quaternion rotation = mWhole.transform.rotation;
			BreakablePiece[] array2 = mPieces;
			foreach (BreakablePiece breakablePiece2 in array2)
			{
				breakablePiece2.Break(position, rotation, mExplosionPower, mExplosionPosition, mExplosionRadius);
			}
		}
	}

	private void Start()
	{
		mState = State.Idle;
		mPieces = GetComponentsInChildren<BreakablePiece>();
		mWhole = GetComponentInChildren<Whole>();
		mWhole.Initialize();
		int num = 1;
		if (Options.Inst.graphicSetting == GraphicSetting.Low)
		{
			num = 2;
		}
		int num2 = 0;
		int num3 = 0;
		for (int num4 = mPieces.Length - 1; num4 >= 0; num4--)
		{
			if (num3 < num)
			{
				UnityEngine.Object.Destroy(mPieces[num4].gameObject);
				mPieces[num4] = null;
				num3++;
			}
			else
			{
				num2++;
				num3 = 0;
			}
		}
		BreakablePiece[] array = new BreakablePiece[num2];
		int num5 = 0;
		BreakablePiece[] array2 = mPieces;
		foreach (BreakablePiece breakablePiece in array2)
		{
			if (breakablePiece != null)
			{
				array[num5++] = breakablePiece;
			}
		}
		mPieces = array;
		BreakablePiece[] array3 = mPieces;
		foreach (BreakablePiece breakablePiece2 in array3)
		{
			breakablePiece2.Initialize();
		}
		sfx = base.gameObject.GetComponent<SharedSoundFX>();
		mBreakableManager = BreakableManager.Inst;
		Spawnable spawnable = SceneHelper.SearchUpwardsFor<Spawnable>(base.transform);
		if (spawnable != null)
		{
			spawnable.onBeforeSleep = (Delegates.ActionWithReturn<bool>)Delegate.Combine(spawnable.onBeforeSleep, new Delegates.ActionWithReturn<bool>(OnRestart));
			spawnable.onAfterWake = (Delegates.Action<bool>)Delegate.Combine(spawnable.onAfterWake, new Delegates.Action<bool>(OnAfterWake));
		}
	}

	private bool OnRestart()
	{
		Rewind();
		FixedUpdate();
		return true;
	}

	private void OnAfterWake(bool firstTime = true)
	{
		if (!firstTime)
		{
			Start();
		}
	}
}
