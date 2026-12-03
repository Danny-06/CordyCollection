using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class CordyRig : Rig
{
	public SkinnedMeshRenderer body;

	public MeshRenderer screen;

	public Transform rootJoint;

	public Transform headJoint;

	public Transform chestJoint;

	public Transform rightHandJoint;

	public Transform leftHandJoint;

	[HideInInspector]
	public Texture2D defaultScreenImage;

	private Material mScreenMaterial;

	private Material mOrigBodyMaterial;

	private Texture2D mBaseImage;

	private Texture2D mModalImage;

	private Transform mProp;

	[CompilerGenerated]
	private static Dictionary<string, int> _003C_003Ef__switch_0024map0;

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
		mScreenMaterial = new Material(screen.sharedMaterial);
		mOrigBodyMaterial = new Material(body.sharedMaterial);
		body.sharedMaterial = mOrigBodyMaterial;
		screen.sharedMaterial = mScreenMaterial;
		if ((bool)Cordy.Inst && Cordy.Inst.Rig.defaultScreenImage != null)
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
		Purchase.Inst.ApplyColor();
		Purchase.Inst.ApplyHat();
	}

	public void SetBaseScreenImage(Texture2D image)
	{
		mBaseImage = image;
		if (mModalImage == null)
		{
			mScreenMaterial.mainTexture = mBaseImage;
		}
	}

	public void SetModalScreenImage(Texture2D image)
	{
		mModalImage = image;
		mScreenMaterial.mainTexture = mModalImage;
	}

	public void ClearModalScreenImage()
	{
		if (mModalImage != null)
		{
			mModalImage = null;
			mScreenMaterial.mainTexture = mBaseImage;
		}
	}

	private void OnDestroy()
	{
		mScreenMaterial.mainTexture = defaultScreenImage;
	}

	public void SetCustomProp(GameObject prefab)
	{
		if (mProp != null)
		{
			Object.Destroy(mProp.gameObject);
		}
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
		mProp.localPosition = Vector3.zero;
		mProp.localRotation = Quaternion.identity;
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
		int layer = base.gameObject.layer;
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].gameObject.layer = layer;
		}
	}

	public void SetCustomMaterial(Material m)
	{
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
			Object.Destroy(mProp.gameObject);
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
}
