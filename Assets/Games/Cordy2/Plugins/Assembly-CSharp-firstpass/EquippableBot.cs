using System;
using System.Collections;
using UnityEngine;

public abstract class EquippableBot : Dispatcher
{
	[Serializable]
	public class MatDesc
	{
		public Material original;

		public Material transparent;
	}

	[NonSerialized]
	public Transform Root;

	public Transform swingTarget;

	protected Renderer[] mRenderers;

	protected Rig mRig;

	protected Quaternion mOrigRotation;

	protected Vector3 mOriginalPosition;

	protected Vector3 mOriginalLocalPosition;

	protected Transform mOriginalParent;

	[NonSerialized]
	public bool isAttachedToCordy;

	protected bool canAttachToCordy = true;

	protected bool skipDetachShow;

	protected Quaternion rotationAttachedQ;

	protected Vector3 positionAttached;

	protected Cordy mCordy;

	protected CordyFX fx;

	public MatDesc[] materialReplacements;

	protected bool isTransparent;

	[NonSerialized]
	public bool forceSkipAttachShow;

	public Rig Rig
	{
		get
		{
			return mRig;
		}
	}

	protected new void Awake()
	{
		Root = base.transform;
		base.Awake();
		mOriginalPosition = Root.position;
		mOriginalLocalPosition = Root.localPosition;
		mOriginalParent = Root.parent;
		if (!swingTarget)
		{
			swingTarget = Root.Find("SwingTarget");
		}
	}

	protected void SetupBase(Vector3 positionAttached, Vector3 rotationAttached, bool startTransparent)
	{
		mOriginalPosition = Root.position;
		mOriginalLocalPosition = Root.localPosition;
		mOriginalParent = Root.parent;
		mCordy = Cordy.Inst;
		fx = mCordy.GetComponent<CordyFX>();
		mRenderers = GetComponentsInChildren<Renderer>();
		mRig = GetComponentInChildren<Rig>();
		rotationAttachedQ = Quaternion.Euler(rotationAttached);
		this.positionAttached = positionAttached;
		mOrigRotation = Root.localRotation;
		if (startTransparent)
		{
			GoTransparent();
		}
		else
		{
			GoOpaque();
		}
	}

	private void OnTriggerEnter(Collider c)
	{
		if (!canAttachToCordy || c.gameObject.layer != 11 || !c.CompareTag("Player") || mCordy.attachingRobot)
		{
			return;
		}
		if (!isTransparent)
		{
			AttachToCordy();
			return;
		}
		EquippableBot equippableBot = FindInst();
		bool flag = equippableBot != null || forceSkipAttachShow;
		if (!flag)
		{
			UpdateMgr.Inst.StartSequence(null, DoAttachToCordy(flag), SequenceType.Normal, true);
		}
	}

	protected virtual EquippableBot FindInst()
	{
		UnityEngine.Object[] array = UnityEngine.Object.FindObjectsOfType(GetType());
		for (int i = 0; i < array.Length; i++)
		{
			EquippableBot equippableBot = (EquippableBot)array[i];
			if (equippableBot.isAttachedToCordy)
			{
				return equippableBot;
			}
		}
		return null;
	}

	private void OnEnable()
	{
		if ((bool)mCordy && (bool)UpdateMgr.Inst)
		{
			UpdateMgr.Inst.StartSequence(base.gameObject, DoOnEnable());
		}
	}

	private IEnumerator DoOnEnable()
	{
		if ((bool)FindInst() && !isAttachedToCordy)
		{
			GoTransparent();
		}
		else
		{
			GoOpaque();
		}
		yield break;
	}

	public void AttachToCordy(Dispatcher sender = null)
	{
		if (!base.gameObject.activeInHierarchy)
		{
			base.gameObject.SetActive(true);
		}
		UpdateMgr.Inst.StartSequence(null, DoAttachToCordy(forceSkipAttachShow), SequenceType.Normal, true);
	}

	public void Detach(Dispatcher sender = null)
	{
		DetachFromCordy();
	}

	public abstract void DetachFromCordy(bool skipShow = false);

	protected abstract IEnumerator DoAttachToCordy(bool skipShow = false);

	protected IEnumerator DoReturnToOriginalPosition(float speed, float yArc, float zArc)
	{
		Vector3 to = mOriginalPosition;
		if (!skipDetachShow)
		{
			zArc = 0f - zArc;
			Vector3 from = Root.position;
			float totalDist = (to - from).magnitude;
			float increment = speed / totalDist;
			for (float f = 0f; f < 1f; f += increment * Time.deltaTime)
			{
				if (skipDetachShow)
				{
					break;
				}
				float sine = Mathf.Sin(f * (float)Math.PI);
				Vector3 extra = new Vector3(0f, sine * yArc, sine * zArc);
				Root.position = MathUtil.Lerp(from, to, f) + extra;
				yield return null;
			}
		}
		skipDetachShow = false;
		Root.parent = mOriginalParent;
		Root.localPosition = mOriginalLocalPosition;
		if ((bool)FindInst() && !isAttachedToCordy)
		{
			GoTransparent();
		}
		else
		{
			GoOpaque();
		}
	}

	public void ForceSkipExistingDetach()
	{
		skipDetachShow = true;
	}

	public void Hide()
	{
		Renderer[] array = mRenderers;
		foreach (Renderer renderer in array)
		{
			renderer.enabled = false;
		}
	}

	public void Show()
	{
		Renderer[] array = mRenderers;
		foreach (Renderer renderer in array)
		{
			renderer.enabled = true;
		}
	}

	public static void SetTransparency(Type botType, EquippableBot equipped)
	{
		UnityEngine.Object[] array = UnityEngine.Object.FindObjectsOfType(botType);
		for (int i = 0; i < array.Length; i++)
		{
			EquippableBot equippableBot = (EquippableBot)array[i];
			if (equippableBot == equipped || equipped == null)
			{
				equippableBot.GoOpaque();
			}
			else
			{
				equippableBot.GoTransparent();
			}
		}
	}

	protected void GoTransparent()
	{
		if (isTransparent || materialReplacements == null || materialReplacements.Length == 0)
		{
			return;
		}
		isTransparent = true;
		if ((bool)swingTarget)
		{
			swingTarget.gameObject.SetActive(canAttachToCordy && !isTransparent);
		}
		Renderer[] array = mRenderers;
		foreach (Renderer renderer in array)
		{
			if ((bool)renderer)
			{
				renderer.enabled = false;
			}
		}
	}

	protected void GoOpaque()
	{
		if (!isTransparent || materialReplacements == null || materialReplacements.Length == 0)
		{
			return;
		}
		isTransparent = false;
		if ((bool)swingTarget)
		{
			swingTarget.gameObject.SetActive(canAttachToCordy && !isTransparent);
		}
		Renderer[] array = mRenderers;
		foreach (Renderer renderer in array)
		{
			if ((bool)renderer)
			{
				renderer.enabled = true;
			}
		}
	}
}
