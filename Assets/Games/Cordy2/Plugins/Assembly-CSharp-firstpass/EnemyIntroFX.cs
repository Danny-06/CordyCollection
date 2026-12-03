using System;
using System.Collections;
using UnityEngine;

public class EnemyIntroFX : MonoBehaviour
{
	[Serializable]
	public class WeakPoint
	{
		public Transform target;

		public float scale;

		[NonSerialized]
		public Anim mAnim;

		[NonSerialized]
		public Transform mMover;
	}

	private const int FOREGROUND = 4001;

	private const int kTrackAppear = 0;

	private const int kTrackIdle = 2;

	private const int kTrackWeakPoint = 3;

	private const int kTrackVanish = 4;

	private const int kWeakPointAppear = 0;

	private const int kWeakPointIdle = 2;

	private const int kWeakPointVanish = 3;

	public string enemyNameID;

	public bool boss;

	public WeakPoint[] weakPoints;

	public Anim prefab;

	public Anim weakPoint;

	public Transform target;

	public Vector3 cameraRelativePos = new Vector3(0f, 0f, 10f);

	public Vector3 targetRotation;

	public int idleLoopCount = 5;

	public int weakPointLoopCount = 3;

	public Vector3 textOffset;

	private MeshRenderer[] mRenderers;

	private Material[] mSharedMaterials;

	private Anim mAnim;

	private Transform mRotor;

	private Transform mSpinner;

	private bool mIsStarted;

	private bool mIsVignette;

	private int mOriLayer;

	private bool mFinishWeakPoint;

	private CoroutineHandle mWeakPointFlash;

	private static int sCounter;

	public static bool IsEnemyIntroFXOn()
	{
		return sCounter > 0;
	}

	public void Initialize(bool firstTime)
	{
		mIsStarted = false;
		mIsVignette = false;
	}

	public void Uninitialize()
	{
		if (mIsStarted)
		{
			sCounter--;
			if (sCounter < 0)
			{
				sCounter = 0;
			}
			if (PauseManager.Inst.mPauseCount > 0)
			{
				PauseManager.Inst.Unpause();
			}
			EnableForeground(false);
			mIsStarted = false;
			if (mAnim != null)
			{
				UnityEngine.Object.Destroy(mAnim.gameObject);
				mAnim = null;
			}
			if (mRotor != null)
			{
				target.parent = mRotor.parent;
				LayerHelper.SetLayerRecursively(base.transform, mOriLayer);
				UnityEngine.Object.Destroy(mRotor.gameObject);
				mRotor = null;
			}
			else
			{
				Cordy.Inst.Body.isKinematic = false;
				CordyInput.Inst.enabled = true;
			}
			for (int i = 0; i < weakPoints.Length; i++)
			{
				if (weakPoints[i].mAnim != null)
				{
					UnityEngine.Object.Destroy(weakPoints[i].mAnim.gameObject);
					weakPoints[i].mAnim = null;
				}
			}
		}
		if (mIsVignette)
		{
			VignetteFX.Enable(false);
			mIsVignette = false;
		}
		if (mWeakPointFlash != null)
		{
			UpdateMgr.Inst.StopSequence(mWeakPointFlash);
			mWeakPointFlash = null;
		}
	}

	private void EnableForeground(bool foreground)
	{
		if (foreground)
		{
			mRenderers = target.GetComponentsInChildren<MeshRenderer>(true);
			mSharedMaterials = new Material[mRenderers.Length];
			for (int i = 0; i < mRenderers.Length; i++)
			{
				Material orCreateMutableMaterial = BatchManager.Inst.GetOrCreateMutableMaterial(mRenderers[i].sharedMaterial, MutableType.EnemyIntro);
				orCreateMutableMaterial.renderQueue = 4001;
				mSharedMaterials[i] = mRenderers[i].sharedMaterial;
				mRenderers[i].sharedMaterial = orCreateMutableMaterial;
			}
			return;
		}
		if (mSharedMaterials == null)
		{
			Debug.Log("shared materials are not saved...");
			return;
		}
		for (int j = 0; j < mRenderers.Length; j++)
		{
			if ((bool)mRenderers[j])
			{
				mRenderers[j].sharedMaterial = mSharedMaterials[j];
			}
		}
	}

	private void UpdateWeakPointPos()
	{
		for (int i = 0; i < weakPoints.Length; i++)
		{
			Vector3 position = weakPoints[i].target.position;
			Vector3 position2 = Camera.main.WorldToViewportPoint(position);
			position2.x *= 1214f;
			position2.y = (position2.y - 1f) * 768f;
			position2.z = 0f;
			weakPoints[i].mMover.position = position2;
			weakPoints[i].mMover.localRotation = Quaternion.AngleAxis(weakPoints[i].target.eulerAngles.z, Vector3.forward);
			weakPoints[i].mMover.localScale = new Vector3(weakPoints[i].scale, weakPoints[i].scale, weakPoints[i].scale);
		}
	}

	private IEnumerator DoWeakPoint()
	{
		for (int i = 0; i < weakPoints.Length; i++)
		{
			weakPoints[i].mAnim = SceneHelper.Duplicate(weakPoint);
			Transform mover = new GameObject("mover").transform;
			Transform parent = weakPoints[i].mAnim.transform.GetChild(0);
			Transform[] children = parent.GetComponentsInChildren<Transform>();
			mover.parent = parent;
			mover.localPosition = Vector3.zero;
			mover.localRotation = Quaternion.identity;
			mover.localScale = Vector3.one;
			Transform[] array = children;
			foreach (Transform t in array)
			{
				if (t.parent == parent)
				{
					t.parent = mover;
				}
			}
			weakPoints[i].mMover = mover;
			weakPoints[i].mAnim.PlayTrack(0, 1f, LoopType.Clamp);
		}
		while (!weakPoints[0].mAnim.AtEnd)
		{
			UpdateWeakPointPos();
			yield return null;
		}
		while (!mFinishWeakPoint)
		{
			for (int k = 0; k < weakPoints.Length; k++)
			{
				weakPoints[k].mAnim.PlayTrack(2, 1f, LoopType.Clamp);
			}
			while (!weakPoints[0].mAnim.AtEnd)
			{
				UpdateWeakPointPos();
				yield return null;
			}
		}
		for (int l = 0; l < weakPoints.Length; l++)
		{
			weakPoints[l].mAnim.PlayTrack(3, 1f, LoopType.Clamp);
		}
		while (!weakPoints[0].mAnim.AtEnd)
		{
			UpdateWeakPointPos();
			yield return null;
		}
		for (int m = 0; m < weakPoints.Length; m++)
		{
			if (weakPoints[m].mAnim != null)
			{
				UnityEngine.Object.Destroy(weakPoints[m].mAnim.gameObject);
				weakPoints[m].mAnim = null;
			}
		}
	}

	public IEnumerator DoIntro()
	{
		string lastPlayedMusic = Jukebox.Inst.LastPlayedMusic;
		Jukebox.Inst.PlayNoMusic();
		Jukebox.Inst.PlaySFX("Flourish_BoogieIntro");
		Transform cam = Camera.main.transform;
		mIsStarted = true;
		sCounter++;
		EnableForeground(true);
		GameObject go = new GameObject
		{
			name = "rotor"
		};
		GameObject go2 = new GameObject
		{
			name = "spinner"
		};
		mRotor = go.transform;
		mSpinner = go2.transform;
		mRotor.parent = target.parent;
		mSpinner.parent = mRotor;
		mOriLayer = go.layer;
		LayerHelper.SetLayerRecursively(base.transform, 13);
		mRotor.localPosition = Vector3.zero;
		mRotor.localRotation = Quaternion.identity;
		mRotor.localScale = Vector3.one;
		mSpinner.localPosition = Vector3.zero;
		mSpinner.localRotation = Quaternion.identity;
		mSpinner.localScale = Vector3.one;
		target.parent = mSpinner;
		SelectionUI.Inst.TempEnableRendering(false);
		VignetteFX.Enable(true);
		mIsVignette = true;
		PauseManager.Inst.Unpause();
		Vector3 currentPos = mRotor.position;
		Quaternion currentRot = mRotor.rotation;
		Quaternion targetSpin = Quaternion.Euler(targetRotation);
		Quaternion currentSpin = mSpinner.localRotation;
		float time;
		for (time = 0f; time < 0.5f; time += RealTime.DeltaTime)
		{
			if (!mRotor)
			{
				break;
			}
			Vector3 targetPos = cam.TransformPoint(cameraRelativePos);
			currentPos = Ease.Towards(currentPos, targetPos, 0.999f, RealTime.DeltaTime);
			mRotor.position = currentPos;
			Vector3 dir = currentPos - cam.position;
			Quaternion targetRot = Quaternion.LookRotation(dir, cam.up);
			currentRot = Ease.Towards(currentRot, targetRot, 0.999f, RealTime.DeltaTime);
			mRotor.rotation = currentRot;
			currentSpin = Ease.Towards(currentSpin, targetSpin, 0.999f, RealTime.DeltaTime);
			mSpinner.localRotation = currentSpin;
			yield return null;
		}
		Vector3 targetPos2 = cam.TransformPoint(cameraRelativePos);
		Vector3 dir2 = targetPos2 - cam.position;
		Quaternion targetRot2 = Quaternion.LookRotation(dir2, cam.up);
		time = 0f;
		for (float duration = 0.2f; time < duration; time += RealTime.DeltaTime)
		{
			if (!mRotor)
			{
				break;
			}
			float ratio = time / duration;
			mRotor.position = Vector3.Lerp(currentPos, targetPos2, ratio);
			mRotor.rotation = Quaternion.Lerp(currentRot, targetRot2, ratio);
			mSpinner.localRotation = Quaternion.Lerp(currentSpin, targetSpin, ratio);
			yield return null;
		}
		mAnim = SceneHelper.Duplicate(prefab);
		Transform textOffsetTarget = mAnim.transform.Find("TextOffset");
		textOffsetTarget.localPosition = textOffset;
		mAnim["boss_weakpoints"].EnableRendering(false);
		mAnim["weakPointTitle"].EnableRendering(false);
		AnimLayer scaler;
		if (boss)
		{
			mAnim["smallEnemy_circle1_color"].EnableRendering(false);
			mAnim["smallEnemy_circle1_stroke"].EnableRendering(false);
			mAnim["smallEnemy_circle2_color"].EnableRendering(false);
			mAnim["smallEnemy_circle2_stroke"].EnableRendering(false);
			mAnim["smallEnemy_circle3_color"].EnableRendering(false);
			mAnim["smallEnemy_circle3_stroke"].EnableRendering(false);
			mAnim["smallEnemy_circle4_color"].EnableRendering(false);
			mAnim["smallEnemy_circle4_stroke"].EnableRendering(false);
			mAnim["smallEnemyTitle"].EnableRendering(false);
			scaler = mAnim["boss_circle1_color"];
			TextField[] title = mAnim["boss_title"].Texts;
			for (int i = 0; i < title.Length; i++)
			{
				title[i].DrawLocalizedText(Text.Inst[enemyNameID]);
			}
		}
		else
		{
			mAnim["boss_circle1_color"].EnableRendering(false);
			mAnim["boss_circle1_stroke"].EnableRendering(false);
			mAnim["boss_circle2_color"].EnableRendering(false);
			mAnim["boss_circle2_color1"].EnableRendering(false);
			mAnim["boss_circle2_stroke"].EnableRendering(false);
			mAnim["boss_circle2_stroke1"].EnableRendering(false);
			mAnim["boss_circle3_color"].EnableRendering(false);
			mAnim["boss_circle3_stroke"].EnableRendering(false);
			mAnim["boss_square2_color"].EnableRendering(false);
			mAnim["boss_square2_stroke"].EnableRendering(false);
			mAnim["boss_square3_color"].EnableRendering(false);
			mAnim["boss_square3_stroke"].EnableRendering(false);
			mAnim["boss_square4_color"].EnableRendering(false);
			mAnim["boss_square4_stroke"].EnableRendering(false);
			mAnim["boss_square5_color"].EnableRendering(false);
			mAnim["boss_square5_stroke"].EnableRendering(false);
			mAnim["boss_square7_color"].EnableRendering(false);
			mAnim["boss_square7_stroke"].EnableRendering(false);
			mAnim["boss_title"].EnableRendering(false);
			scaler = mAnim["smallEnemy_circle1_color"];
			TextField[] title2 = mAnim["smallEnemyTitle"].Texts;
			for (int j = 0; j < title2.Length; j++)
			{
				title2[j].DrawLocalizedText(Text.Inst[enemyNameID]);
			}
		}
		mAnim.PlayTrack(0, 1f, LoopType.Clamp);
		while (!mAnim.AtEnd)
		{
			yield return null;
		}
		int tapCount = 0;
		bool wantsToSkip = false;
		Delegates.Action tapCb = () =>
		{
			if (++tapCount >= 2)
			{
				wantsToSkip = true;
			}
		};
		ChainOfCommand.Callback touchCb = (TouchRef touchRef) =>
		{
			tapCb();
			return true;
		};
		InputMgr.Inst.onTouchBegin.Subscribe(touchCb, 20038, string.Empty);
		for (int i2 = 0; i2 < idleLoopCount; i2++)
		{
			if (wantsToSkip)
			{
				break;
			}
			mAnim.PlayTrack(2, 1f, LoopType.Clamp);
			while (!mAnim.AtEnd && (bool)mSpinner)
			{
				float scale = scaler.transform.localScale.x;
				mSpinner.localScale = new Vector3(scale, scale, scale);
				yield return null;
				if (ButtonMgr.Inst.confirmButton.IsJustPressed)
				{
					tapCb();
				}
			}
		}
		wantsToSkip = false;
		if (weakPoints.Length > 0)
		{
			mAnim.PlayTrack(2, 1f, LoopType.Clamp);
			AnimLayer txtTitle;
			AnimLayer txtWeakPoint;
			if (boss)
			{
				txtTitle = mAnim["boss_title"];
				txtWeakPoint = mAnim["boss_weakpoints"];
			}
			else
			{
				txtTitle = mAnim["smallEnemyTitle"];
				txtWeakPoint = mAnim["weakPointTitle"];
			}
			txtWeakPoint.EnableRendering(true);
			TextField[] title3 = txtWeakPoint.Texts;
			for (int i3 = 0; i3 < title3.Length; i3++)
			{
				title3[i3].DrawLocalizedText(Text.Inst["WeakPoint"]);
			}
			txtWeakPoint.trackOverride = 3;
			txtWeakPoint.OverridePlay();
			txtTitle.trackOverride = 3;
			txtTitle.OverridePlay();
			mFinishWeakPoint = false;
			EnemyBody eb = ((!this) ? null : GetComponent<EnemyBody>());
			if ((bool)eb)
			{
				mWeakPointFlash = UpdateMgr.Inst.StartSequence(eb.gameObject, DoWeakPoint(), SequenceType.RealTime, true);
			}
			while (!mAnim.AtEnd && (bool)mSpinner)
			{
				float scale2 = scaler.transform.localScale.x;
				mSpinner.localScale = new Vector3(scale2, scale2, scale2);
				yield return null;
			}
			for (int i4 = 0; i4 < weakPointLoopCount - 1; i4++)
			{
				if (wantsToSkip)
				{
					break;
				}
				mAnim.PlayTrack(2, 1f, LoopType.Clamp);
				while (!mAnim.AtEnd && (bool)mSpinner)
				{
					float scale3 = scaler.transform.localScale.x;
					mSpinner.localScale = new Vector3(scale3, scale3, scale3);
					yield return null;
					if (ButtonMgr.Inst.confirmButton.IsJustPressed)
					{
						tapCb();
					}
					if (!mFinishWeakPoint && i4 == weakPointLoopCount - 2 && mAnim.time > 0.55f)
					{
						mFinishWeakPoint = true;
					}
				}
			}
			if (wantsToSkip && mWeakPointFlash != null)
			{
				UpdateMgr.Inst.StopSequence(mWeakPointFlash);
				mWeakPointFlash = null;
				for (int i5 = 0; i5 < weakPoints.Length; i5++)
				{
					if (weakPoints[i5].mAnim != null)
					{
						UnityEngine.Object.Destroy(weakPoints[i5].mAnim.gameObject);
						weakPoints[i5].mAnim = null;
					}
				}
			}
			mFinishWeakPoint = true;
			mWeakPointFlash = null;
			txtWeakPoint.trackOverride.HasValue = false;
			txtTitle.trackOverride.HasValue = false;
		}
		InputMgr.Inst.onTouchBegin.Unsubscribe(touchCb);
		mAnim.PlayTrack(4, 1f, LoopType.Clamp);
		while (!mAnim.AtEnd)
		{
			yield return null;
		}
		if ((bool)mRotor)
		{
			currentPos = mRotor.localPosition;
			currentRot = mRotor.localRotation;
			currentSpin = mSpinner.localRotation;
			for (time = 0f; time < 0.8f; time += RealTime.DeltaTime)
			{
				if (!mRotor)
				{
					break;
				}
				currentPos = Ease.Towards(currentPos, Vector3.zero, 0.999f, RealTime.DeltaTime);
				mRotor.localPosition = currentPos;
				currentRot = Ease.Towards(currentRot, Quaternion.identity, 0.999f, RealTime.DeltaTime);
				mRotor.localRotation = currentRot;
				currentSpin = Ease.Towards(currentSpin, Quaternion.identity, 0.999f, RealTime.DeltaTime);
				mSpinner.localRotation = currentSpin;
				yield return null;
			}
		}
		PauseManager.Inst.Pause();
		VignetteFX.Enable(false);
		mIsVignette = false;
		while (VignetteFX.IsShowingEffects)
		{
			yield return null;
		}
		SelectionUI.Inst.TempEnableRendering(true);
		Uninitialize();
		Jukebox.Inst.PlayMusic(lastPlayedMusic);
	}
}
