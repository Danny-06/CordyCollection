using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class CordyRig : Rig
{
	public enum FacialExpression
	{
		Faceless = 0,
		Cheerful = 1,
		VeryHappy = 2,
		Yelling = 3,
		Sad = 4,
		Angry = 5,
		Worried = 6,
		Smug = 7
	}

	public SkinnedMeshRenderer body;

	public MeshRenderer screen;

	public Transform rootJoint;

	public Transform headJoint;

	public Transform chestJoint;

	public Transform rightHandJoint;

	public Transform leftHandJoint;

	public Texture2D defaultScreenImage;

	[NonSerialized]
	public Anim faceFlash;

	private int cheerfulExpressionTrack;

	private int veryHappyExpressionTrack;

	private int yellingExpressionTrack;

	private int sadExpressionTrack;

	private int angryExpressionTrack;

	private int curExpressionTrack;

	private FacialExpression curExpression;

	public Texture2D cheerfulFaceTexture;

	public Texture2D smugFaceTexture;

	public Texture2D sadFaceTexture;

	public Texture2D worriedFaceTexture;

	public Texture2D blankFaceTexture;

	[NonSerialized]
	public bool autoApplyEquippedOnStart = true;

	private Material mScreenMaterial;

	private Material mOrigBodyMaterial;

	private Texture2D mBaseImage;

	public Vector4 blankScreenSpeed = new Vector4(0f, 0.2f, 0f, 0f);

	private Transform mProp;

	private List<Transform> mAuxProps;

	private bool manualFx_InputWasEnabled = true;

	[CompilerGenerated]
	private static Dictionary<string, int> _003C_003Ef__switch_0024map0;

	[CompilerGenerated]
	private static Dictionary<string, int> _003C_003Ef__switch_0024map1;

	public Vector3 BetweenHands
	{
		get
		{
			return 0.5f * (rightHandJoint.position + leftHandJoint.position);
		}
	}

	public Vector3 CordAttachPosition
	{
		get
		{
			return rightHandJoint.position;
		}
	}

	public Material OrigBodyMaterial
	{
		get
		{
			return mOrigBodyMaterial;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		mAuxProps = new List<Transform>();
		mScreenMaterial = new Material(screen.sharedMaterial);
		mOrigBodyMaterial = new Material(body.sharedMaterial);
		body.sharedMaterial = mOrigBodyMaterial;
		screen.sharedMaterial = mScreenMaterial;
		if ((bool)Cordy.Inst && Cordy.Inst.Rig.defaultScreenImage != null && Cordy.Inst.Rig == this)
		{
			defaultScreenImage = Cordy.Inst.Rig.defaultScreenImage;
			mBaseImage = defaultScreenImage;
			mScreenMaterial.mainTexture = defaultScreenImage;
		}
		else
		{
			defaultScreenImage = mScreenMaterial.mainTexture as Texture2D;
			mBaseImage = defaultScreenImage;
		}
		EquipMgr.Inst.OnRigAwake(this);
		UnloadTexture(cheerfulFaceTexture);
		UnloadTexture(smugFaceTexture);
		UnloadTexture(sadFaceTexture);
		UnloadTexture(worriedFaceTexture);
		UnloadTexture(blankFaceTexture);
	}

	private void UnloadTexture(Texture2D tex)
	{
		if ((!mScreenMaterial || tex != mScreenMaterial.mainTexture) && (bool)tex && (!Cordy.Inst || !Cordy.Inst.Rig || tex != Cordy.Inst.Rig.mScreenMaterial.mainTexture))
		{
			PortCompat.UnloadAsset(tex);
		}
	}

	private void Start()
	{
		if (autoApplyEquippedOnStart)
		{
			Purchase.Inst.ApplyEquipped();
		}
		faceFlash = SceneHelper.FastGetComponentInChildren<Anim>(base.Root);
		cheerfulExpressionTrack = ((!faceFlash) ? (-1) : faceFlash.FindTrackIndex("idle"));
		veryHappyExpressionTrack = ((!faceFlash) ? (-1) : faceFlash.FindTrackIndex("happy"));
		yellingExpressionTrack = ((!faceFlash) ? (-1) : faceFlash.FindTrackIndex("surprise"));
		sadExpressionTrack = ((!faceFlash) ? (-1) : faceFlash.FindTrackIndex("sad"));
		angryExpressionTrack = ((!faceFlash) ? (-1) : faceFlash.FindTrackIndex("angry"));
		FacialExpression facialExpression = curExpression;
		SetFacialExpression(FacialExpression.Faceless);
		SetFacialExpression(facialExpression);
	}

	public void SetFacialExpression(FacialExpression expression)
	{
		if (expression != curExpression)
		{
			switch (expression)
			{
			case FacialExpression.Faceless:
				SetFacialExpressionTrack(-1);
				SetFacialTexture(blankFaceTexture);
				break;
			case FacialExpression.Cheerful:
				SetFacialTexture((!SetFacialExpressionTrack(cheerfulExpressionTrack)) ? cheerfulFaceTexture : blankFaceTexture);
				break;
			case FacialExpression.VeryHappy:
				SetFacialTexture((!SetFacialExpressionTrack(veryHappyExpressionTrack)) ? cheerfulFaceTexture : blankFaceTexture);
				break;
			case FacialExpression.Yelling:
				SetFacialTexture((!SetFacialExpressionTrack(yellingExpressionTrack)) ? worriedFaceTexture : blankFaceTexture);
				break;
			case FacialExpression.Sad:
				SetFacialTexture((!SetFacialExpressionTrack(sadExpressionTrack)) ? sadFaceTexture : blankFaceTexture);
				break;
			case FacialExpression.Angry:
				SetFacialTexture((!SetFacialExpressionTrack(angryExpressionTrack)) ? sadFaceTexture : blankFaceTexture);
				break;
			case FacialExpression.Worried:
				SetFacialExpressionTrack(-1);
				SetFacialTexture(worriedFaceTexture);
				break;
			case FacialExpression.Smug:
				SetFacialExpressionTrack(-1);
				SetFacialTexture(smugFaceTexture);
				break;
			}
			curExpression = expression;
		}
	}

	private bool SetFacialExpressionTrack(int expressionTrack)
	{
		if (!faceFlash)
		{
			return false;
		}
		if (expressionTrack == curExpressionTrack)
		{
			return true;
		}
		if (expressionTrack < 0)
		{
			faceFlash.EnableRendering(false);
		}
		else
		{
			if (curExpressionTrack < 0)
			{
				faceFlash.EnableRendering(true);
			}
			faceFlash.PlayTrack(expressionTrack, 1f, LoopType.Loop);
		}
		curExpressionTrack = expressionTrack;
		return expressionTrack >= 0;
	}

	public void SetFacialTexture(Texture2D image)
	{
		if (mBaseImage == image)
		{
			return;
		}
		mBaseImage = image;
		if ((bool)mScreenMaterial)
		{
			mScreenMaterial.mainTexture = mBaseImage;
			if (mScreenMaterial.HasProperty("_Speed"))
			{
				mScreenMaterial.SetVector("_Speed", (!(image == blankFaceTexture)) ? Vector4.zero : blankScreenSpeed);
			}
		}
	}

	private void OnDestroy()
	{
		if ((bool)mScreenMaterial)
		{
			mScreenMaterial.mainTexture = defaultScreenImage;
		}
	}

	public void Hide(Dispatcher sender = null)
	{
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>(true);
		foreach (Renderer renderer in componentsInChildren)
		{
			renderer.enabled = false;
		}
	}

	public void Show(Dispatcher sender = null)
	{
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>(true);
		foreach (Renderer renderer in componentsInChildren)
		{
			renderer.enabled = true;
		}
	}

	public void SetCustomProp(GameObject prefab)
	{
		if (mAuxProps != null)
		{
			int count = mAuxProps.Count;
			for (int i = 0; i < count; i++)
			{
				UnityEngine.Object.DestroyImmediate(mAuxProps[i].gameObject);
			}
			mAuxProps.Clear();
		}
		if (mProp != null)
		{
			if (mProp.gameObject == prefab)
			{
				return;
			}
			UnityEngine.Object.DestroyImmediate(mProp.gameObject);
		}
		if (prefab == null)
		{
			mProp = null;
			return;
		}
		Vector3 localPosition = prefab.transform.localPosition;
		Quaternion localRotation = prefab.transform.localRotation;
		Vector3 localScale = prefab.transform.localScale;
		mProp = SceneHelper.Duplicate(prefab).transform;
		Transform parent = headJoint;
		UserData component = mProp.GetComponent<UserData>();
		if (component != null && component.stringValue.Length > 0)
		{
			string stringValue = component.stringValue;
			if (stringValue != null)
			{
				if (_003C_003Ef__switch_0024map0 == null)
				{
					_003C_003Ef__switch_0024map0 = new Dictionary<string, int>(0);
				}
				int value;
				if (!_003C_003Ef__switch_0024map0.TryGetValue(stringValue, out value))
				{
				}
			}
		}
		mProp.parent = parent;
		mProp.localPosition = localPosition;
		mProp.localRotation = localRotation;
		mProp.localScale = localScale;
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
		int layer = base.gameObject.layer;
		for (int j = 0; j < componentsInChildren.Length; j++)
		{
			componentsInChildren[j].gameObject.layer = layer;
		}
		MaterialSwitchTrigger materialSwitchTrigger = null;
		if ((bool)Cordy.Inst)
		{
			materialSwitchTrigger = Cordy.Inst.activeMaterialSwitchTrigger;
		}
		if ((bool)materialSwitchTrigger && (bool)Cordy.Inst && (bool)Cordy.Inst.Body)
		{
			materialSwitchTrigger.DeactivateWithin(Cordy.Inst.Body);
			materialSwitchTrigger.ActivateWithin(Cordy.Inst.Body);
		}
	}

	public void AddAuxiliaryCustomProp(GameObject prefab)
	{
		if (prefab == null)
		{
			return;
		}
		Vector3 localPosition = prefab.transform.localPosition;
		Quaternion localRotation = prefab.transform.localRotation;
		Vector3 localScale = prefab.transform.localScale;
		Transform transform = SceneHelper.Duplicate(prefab).transform;
		Transform parent = headJoint;
		UserData component = transform.GetComponent<UserData>();
		if (component != null && component.stringValue.Length > 0)
		{
			string stringValue = component.stringValue;
			if (stringValue != null)
			{
				if (_003C_003Ef__switch_0024map1 == null)
				{
					_003C_003Ef__switch_0024map1 = new Dictionary<string, int>(0);
				}
				int value;
				if (!_003C_003Ef__switch_0024map1.TryGetValue(stringValue, out value))
				{
				}
			}
		}
		transform.parent = parent;
		transform.localPosition = localPosition;
		transform.localRotation = localRotation;
		transform.localScale = localScale;
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
		int layer = base.gameObject.layer;
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].gameObject.layer = layer;
		}
		mAuxProps.Add(transform);
	}

	public void SetCustomMaterial(Material m)
	{
		if (!m)
		{
			ClearCustomMaterial();
			return;
		}
		if (m.HasProperty("_MainTex"))
		{
			m.mainTexture = m.mainTexture;
		}
		body.sharedMaterial = m;
		if ((bool)Cordy.Inst && this == SceneHelper.FastGetComponentInChildren<Rig>(Cordy.Inst))
		{
			Cordy.Inst.GetComponent<CordyChargeFX>().OnGotNewMaterial();
		}
	}

	public void ClearCustomProp()
	{
		if (mProp != null)
		{
			UnityEngine.Object.DestroyImmediate(mProp.gameObject);
			mProp = null;
		}
	}

	public void ClearCustomMaterial()
	{
		body.sharedMaterial = mOrigBodyMaterial;
		if ((bool)Cordy.Inst && this == SceneHelper.FastGetComponentInChildren<Rig>(Cordy.Inst))
		{
			Cordy.Inst.GetComponent<CordyChargeFX>().OnGotNewMaterial();
		}
	}

	public Transform GetCustomProp()
	{
		return mProp;
	}

	public void BeginManualFX(Dispatcher sender)
	{
		manualFx_InputWasEnabled = CordyInput.Inst.enabled;
		CordyInput.Inst.enabled = false;
		Cordy.Inst.GetComponent<CordyFX>().disableAllFX = true;
	}

	public void EndManualFX(Dispatcher sender)
	{
		CordyInput.Inst.enabled = manualFx_InputWasEnabled;
		manualFx_InputWasEnabled = true;
		CordyFX component = Cordy.Inst.GetComponent<CordyFX>();
		component.disableAllFX = false;
		component.PlayCurrentStateAnim();
	}
}
