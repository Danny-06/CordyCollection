using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryUI : MonoBehaviour
{
	private struct JointPair
	{
		public Transform fromJoint;

		public Transform toJoint;

		public void Ease(float k)
		{
			if ((bool)fromJoint && (bool)toJoint)
			{
				toJoint.localPosition = Vector3.Lerp(toJoint.localPosition, fromJoint.localPosition, k);
				toJoint.localRotation = Quaternion.Lerp(toJoint.localRotation, fromJoint.localRotation, k);
			}
		}
	}

	public Vector3 offsetFromCamera;

	private Anim mUI;

	private bool mDollying;

	private bool mBackButtonPressed;

	private CordyRig mRig;

	private float mTwist;

	private float mEasedTwist;

	private PushBtn mBtnLeft;

	private PushBtn mBtnRight;

	private PushBtn mBtnBuy;

	private ToggleBtn mBtnMat;

	private ToggleBtn mBtnProp;

	private TextField mTxtDescription;

	private TextField mTxtPrice;

	private InventoryMgr.Record mEnqueuedRecord;

	private int mIndex = -1;

	private int mOtherIndex = -1;

	private List<InventoryMgr.Record> mRecords;

	private bool mHasBeenTerminatedExternally;

	private bool mTemporaryRedactHack;

	private static List<InventoryMgr.Record> sCurrentCategory;

	private static InventoryUI sInst;

	private bool mAfterDialogHack;

	private JointPair[] mPairs;

	public static bool IsShowing
	{
		get
		{
			return sInst;
		}
	}

	public static InventoryUI Inst
	{
		get
		{
			return sInst;
		}
	}

	public InventoryMgr.Record Record
	{
		get
		{
			return mRecords[mIndex];
		}
	}

	public bool LookingAtProps
	{
		get
		{
			return sCurrentCategory == InventoryMgr.Inst.Props;
		}
	}

	public bool LookingAtMaterials
	{
		get
		{
			return sCurrentCategory == InventoryMgr.Inst.Materials;
		}
	}

	public static void SetInitialCategory(List<InventoryMgr.Record> cat)
	{
		if (sInst == null)
		{
			sCurrentCategory = cat;
		}
	}

	public static void RequestClose()
	{
		if ((bool)sInst)
		{
			sInst.mHasBeenTerminatedExternally = true;
		}
	}

	public void Enqueue(InventoryMgr.Record invItem)
	{
		mEnqueuedRecord = invItem;
	}

	public void OnRedactCurrentRecord()
	{
		mTemporaryRedactHack = true;
	}

	private void Awake()
	{
		sInst = this;
	}

	private IEnumerator Start()
	{
		mUI = GetComponentInChildren<Anim>();
		mUI.speed = 0f;
		mBtnLeft = new PushBtn(mUI["btn_previous"].KeySprite, mUI["btn_orangeRingLeft"]);
		mBtnRight = new PushBtn(mUI["btn_next"].KeySprite, mUI["btn_orangeRingRight"]);
		mBtnBuy = new PushBtn(mUI["btn_equip"].KeySprite, mUI["btn_greenRingAction"]);
		mBtnMat = new ToggleBtn(mUI["btn_materials"].KeySprite, mUI["btn_activeRingMaterials"]);
		mBtnProp = new ToggleBtn(mUI["btn_costumes"].KeySprite, mUI["btn_activeRingCostumes"]);
		mTxtDescription = mUI["txt_title"].KeyTextField;
		mTxtPrice = mUI["txt_price"].KeyTextField;
		AnimLayer sale = mUI["sale"];
		if (PortCompat.GameUnlocked && sale != null)
		{
			// Port: there is no store (see PortCompat.GameUnlocked), so no "SALE!!" badge.
			foreach (AnimLayer part in sale.GetComponentsInChildren<AnimLayer>(true))
			{
				part.Hide();
			}
		}
		mTxtDescription.DrawText(string.Empty);
		mTxtPrice.DrawText(string.Empty);
		mUI["btn_blueRingJump"].timeOverride = 0f;
		mBackButtonPressed = false;
		UIButtonInfo btn_resume = new UIButtonInfo(mUI["btn_resume"], 0f, 0f);
		UIButtonInfo btn_equip = new UIButtonInfo(mUI["btn_equip"], 0f, 0f);
		UIButtonInfo btn_previous = new UIButtonInfo(mUI["btn_previous"], 0f, 0f);
		UIButtonInfo btn_next = new UIButtonInfo(mUI["btn_next"], 0f, 0f);
		UIButtonInfo btn_materials = new UIButtonInfo(mUI["btn_materials"], 0f, 0f);
		UIButtonInfo btn_costumes = new UIButtonInfo(mUI["btn_costumes"], 0f, 0f);
		UIButtonInfo[] buttons = new UIButtonInfo[6] { btn_resume, btn_equip, btn_previous, btn_next, btn_materials, btn_costumes };
		SelectableButtonInfo select_btn_resume = btn_resume.CreateSelectableInfoFromUIInfo();
		SelectableButtonInfo select_btn_equip = btn_equip.CreateSelectableInfoFromUIInfo();
		SelectableButtonInfo select_btn_previous = btn_previous.CreateSelectableInfoFromUIInfo();
		SelectableButtonInfo select_btn_next = btn_next.CreateSelectableInfoFromUIInfo();
		SelectableButtonInfo select_btn_materials = btn_materials.CreateSelectableInfoFromUIInfo();
		SelectableButtonInfo select_btn_costumes = btn_costumes.CreateSelectableInfoFromUIInfo();
		select_btn_resume.left = select_btn_equip;
		select_btn_resume.right = select_btn_previous;
		select_btn_resume.up = select_btn_costumes;
		select_btn_equip.left = select_btn_next;
		select_btn_equip.right = select_btn_resume;
		select_btn_equip.up = select_btn_costumes;
		select_btn_next.left = select_btn_previous;
		select_btn_next.right = select_btn_equip;
		select_btn_next.up = select_btn_materials;
		select_btn_previous.left = select_btn_resume;
		select_btn_previous.right = select_btn_next;
		select_btn_previous.up = select_btn_materials;
		select_btn_materials.down = select_btn_next;
		select_btn_materials.left = select_btn_previous;
		select_btn_materials.right = select_btn_costumes;
		select_btn_costumes.down = select_btn_equip;
		select_btn_costumes.left = select_btn_materials;
		select_btn_costumes.right = select_btn_resume;
		SelectableButtonInfo[] selectInfos = new SelectableButtonInfo[6] { select_btn_resume, select_btn_equip, select_btn_previous, select_btn_next, select_btn_materials, select_btn_costumes };
		mRig = GetComponentInChildren<CordyRig>();
		Renderer[] renderers = mRig.GetComponentsInChildren<Renderer>();
		for (int i = 0; i < renderers.Length; i++)
		{
			renderers[i].enabled = false;
		}
		SetRotorJoint();
		mRig.Root.position = Cordy.Inst.Rig.Root.position;
		mRig.Root.rotation = Cordy.Inst.Rig.Root.rotation;
		VignetteFX.HideCordy(true);
		VignetteFX.Enable(true);
		if (VignetteFX.RefCount > 1)
		{
			VignetteFX.RedrawScreenshot();
		}
		Dialog.Inst.transitionIn.Play();
		if (sCurrentCategory == null)
		{
			SetCategory(InventoryMgr.Inst.Materials);
		}
		else
		{
			List<InventoryMgr.Record> cat = sCurrentCategory;
			sCurrentCategory = null;
			SetCategory(cat);
		}
		float tempCameraNear = 0.3f;
		float prevCameraNear = Camera.main.nearClipPlane;
		if (prevCameraNear > tempCameraNear)
		{
			Camera.main.nearClipPlane = tempCameraNear;
		}
		StartCoroutine(DoCenterOnScreen(mRig.Root));
		for (int j = 0; j < renderers.Length; j++)
		{
			renderers[j].enabled = true;
		}
		for (float t = 0f; t < 0.75f; t += RealTime.DeltaTime)
		{
			yield return null;
		}
		mUI.speed = 1f;
		for (float t2 = 0f; t2 < 0.5f; t2 += RealTime.DeltaTime)
		{
			yield return null;
		}
		bool ignoreNetowrk = false;
		ListingMgr.FullGameRecord fullGameListing = ListingMgr.Inst.GetListingForFullGame() as ListingMgr.FullGameRecord;
		// Port: there is no store to ask for prices (see PortCompat.GameUnlocked).
		if (fullGameListing == null && !PortCompat.GameUnlocked)
		{
			Dialog.EnableSpinner(true);
			IEnumerator process = ListingMgr.Inst.Load();
			while (process.MoveNext())
			{
				yield return null;
			}
			fullGameListing = ListingMgr.Inst.GetListingForFullGame() as ListingMgr.FullGameRecord;
			Dialog.EnableSpinner(false);
		}
		if (fullGameListing == null && !PortCompat.GameUnlocked)
		{
			if (!ignoreNetowrk)
			{
				yield return Dialog.Alert(Text.Inst["atSorry"], Text.Inst["cmPurchaseNoNetwork"], Text.Inst["continue"]);
			}
		}
		else if (sCurrentCategory == null)
		{
			SetCategory(InventoryMgr.Inst.Materials);
		}
		else
		{
			List<InventoryMgr.Record> cat2 = sCurrentCategory;
			sCurrentCategory = null;
			SetCategory(cat2);
		}
		mEasedTwist = (mTwist = 0f);
		Transform twist = new GameObject
		{
			name = "twist"
		}.GetComponent<Transform>();
		twist.parent = mRig.Root;
		twist.localPosition = Vector3.zero;
		twist.localRotation = Quaternion.identity;
		Transform root = mRig.Root.Find("root");
		root.parent = twist;
		SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_resume);
		TouchRef touch = null;
		Coroutine pendingTask = null;
		ChainOfCommand.Callback callback = (TouchRef touchRef) =>
		{
			touch = touchRef;
			UIButtonInfo.OnTouched(buttons, touchRef);
			return false;
		};
		InputMgr.Inst.onTouchBegin.Subscribe(callback, 19999);
		AndroidSystemCallHandler sysHandler = AndroidSystemCallHandler.FindInst();
		if ((bool)sysHandler)
		{
			sysHandler.onBackButton = (Action)Delegate.Combine(sysHandler.onBackButton, new Action(OnBackOrMenuButton));
			sysHandler.onMenuButton = (Action)Delegate.Combine(sysHandler.onMenuButton, new Action(OnBackOrMenuButton));
		}
		while (!mHasBeenTerminatedExternally)
		{
			yield return null;
			while (Dialog.IsShowing)
			{
				yield return null;
			}
			if (mAfterDialogHack)
			{
				SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_resume);
				mAfterDialogHack = false;
			}
			mRig.Root.localPosition = Ease.Towards(mRig.Root.localPosition, Vector3.zero, 0.95f, RealTime.DeltaTime);
			mEasedTwist = Ease.Towards(mEasedTwist, mTwist, 0.95f, RealTime.DeltaTime);
			twist.localRotation = Quaternion.AngleAxis(mEasedTwist, Vector3.up);
			if (mTemporaryRedactHack)
			{
				pendingTask = SetRecord(mIndex + 1);
				mTemporaryRedactHack = false;
			}
			bool wantsEquipAfter = false;
			if (pendingTask == null)
			{
				if (!mDollying)
				{
					if (btn_resume.clicked)
					{
						break;
					}
					if (btn_previous.clicked && mBtnLeft.CanClick())
					{
						mBtnLeft.OnClicked();
						Dialog.Inst.buttonTap.Play();
						pendingTask = SetRecord(mIndex - 1);
					}
					else if (btn_next.clicked && mBtnRight.CanClick())
					{
						mBtnRight.OnClicked();
						Dialog.Inst.buttonTap.Play();
						pendingTask = SetRecord(mIndex + 1);
					}
					else if ((!Record.HasResource || Record.Resource.IsLoaded) && btn_equip.clicked && mBtnBuy.CanClick())
					{
						mBtnBuy.OnClicked();
						if (Record.isUnlocked)
						{
							Dialog.Inst.buttonTap.Play();
							EquipCurrentRecord();
						}
						else
						{
							Dialog.Inst.buttonTap.Play();
							pendingTask = RequestPurchase();
						}
					}
					else if (btn_costumes.clicked && mBtnProp.CanClick())
					{
						mBtnProp.OnClicked();
						Dialog.Inst.buttonTap.Play();
						SetCategory(InventoryMgr.Inst.Props);
					}
					else if (btn_materials.clicked && mBtnMat.CanClick())
					{
						mBtnMat.OnClicked();
						Dialog.Inst.buttonTap.Play();
						SetCategory(InventoryMgr.Inst.Materials);
					}
					else if (!mDollying && touch != null)
					{
						mDollying = true;
						StartCoroutine(DoDolly(touch));
					}
				}
				touch = null;
				btn_resume.clicked = false;
				btn_equip.clicked = false;
				btn_previous.clicked = false;
				btn_next.clicked = false;
				btn_materials.clicked = false;
				btn_costumes.clicked = false;
				if (mBackButtonPressed)
				{
					break;
				}
				if (mEnqueuedRecord != null)
				{
					if (mEnqueuedRecord.isUnlocked)
					{
						if (InventoryMgr.Inst.IsProp(mEnqueuedRecord))
						{
							if (!LookingAtProps)
							{
								SetCategory(InventoryMgr.Inst.Props);
							}
						}
						else if (!LookingAtMaterials)
						{
							SetCategory(InventoryMgr.Inst.Materials);
						}
						pendingTask = SetRecord(mRecords.IndexOf(mEnqueuedRecord));
						wantsEquipAfter = true;
					}
					mEnqueuedRecord = null;
				}
			}
			if (pendingTask != null)
			{
				StartCoroutine("DoDimUI");
				Dialog.EnableSpinner(true);
				mRig.Player.Pause();
				VignetteFX.RedrawScreenshot();
				yield return pendingTask;
				Dialog.EnableSpinner(false);
				VignetteFX.RedrawScreenshot();
				mRig.Player.Unpause();
				StopCoroutine("DoDimUI");
				mUI.Batch.tint = Color.white;
				pendingTask = null;
			}
			if (!mTemporaryRedactHack && wantsEquipAfter)
			{
				EquipCurrentRecord();
			}
		}
		InputMgr.Inst.onTouchBegin.Unsubscribe(callback);
		SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
		if ((bool)sysHandler)
		{
			sysHandler.onBackButton = (Action)Delegate.Remove(sysHandler.onBackButton, new Action(OnBackOrMenuButton));
			sysHandler.onMenuButton = (Action)Delegate.Remove(sysHandler.onMenuButton, new Action(OnBackOrMenuButton));
		}
		mUI.time = 0.35f;
		mUI.speed = -1f;
		Transform ct = Cordy.Inst.Rig.Root;
		VignetteFX.Enable(false);
		VignetteFX.HideCordy(false);
		if (VignetteFX.RefCount > 0)
		{
			VignetteFX.RedrawScreenshot();
		}
		Dialog.Inst.transitionOut.Play();
		mRig.Player.Pause();
		mRig.GetComponent<Animation>().enabled = false;
		if (EquipMgr.Inst.PropId == null)
		{
			mRig.ClearCustomProp();
		}
		else
		{
			mRig.SetCustomProp(EquipMgr.Inst.dressUpPropPrefab);
		}
		if (EquipMgr.Inst.MaterialId == null)
		{
			mRig.ClearCustomMaterial();
		}
		else
		{
			mRig.SetCustomMaterial(EquipMgr.Inst.dressUpMaterial);
		}
		if (SettingsMgr.Inst.Mode == RenderMode.HD)
		{
			mPairs = BuildJointPairs();
		}
		while (VignetteFX.IsShowingEffects && VignetteFX.RefCount == 0)
		{
			twist.localRotation = Ease.SlerpTowards(twist.localRotation, Quaternion.identity, 0.95f, RealTime.DeltaTime);
			mRig.Root.rotation = Ease.SlerpTowards(mRig.Root.rotation, ct.rotation, 0.95f, RealTime.DeltaTime);
			mRig.Root.position = Ease.Towards(mRig.Root.position, ct.position, 0.95f, RealTime.DeltaTime);
			mUI["btn_blueRingJump"].timeOverride = mUI["btn_blueRingJump"].timeOverride.Value + RealTime.DeltaTime;
			yield return null;
		}
		if (Camera.main.nearClipPlane == tempCameraNear)
		{
			Camera.main.nearClipPlane = prevCameraNear;
		}
		sInst = null;
		mPairs = null;
		UnityEngine.Object.Destroy(base.gameObject);
		if (mEnqueuedRecord != null)
		{
			CordyEquip cordyEquip = SceneHelper.Find<CordyEquip>();
			if (cordyEquip != null)
			{
				cordyEquip.EnterInventoryUI();
				sInst.mEnqueuedRecord = mEnqueuedRecord;
			}
		}
	}

	private void SetRotorJoint()
	{
		Transform rotor = mRig.Rotor;
		Transform transform = Camera.main.transform;
		Vector3 position = offsetFromCamera;
		rotor.position = transform.TransformPoint(position);
	}

	private void LateUpdate()
	{
		if (mPairs != null)
		{
			for (int i = 0; i < mPairs.Length; i++)
			{
				float k = Ease.AdjustRate(0.95f, RealTime.DeltaTime);
				mPairs[i].Ease(k);
			}
		}
	}

	private JointPair[] BuildJointPairs()
	{
		List<JointPair> list = new List<JointPair>();
		VisitTransform(list, string.Empty, mRig.rootJoint, Cordy.Inst.Rig.Root);
		return list.ToArray();
	}

	private void VisitTransform(List<JointPair> result, string prefix, Transform localJoint, Transform fromRoot)
	{
		if (localJoint == null)
		{
			return;
		}
		JointPair item = default(JointPair);
		item.toJoint = localJoint;
		string prefix2 = prefix + ((prefix.Length != 0) ? "/" : string.Empty) + localJoint.name;
		item.fromJoint = fromRoot.Find(prefix2);
		if ((bool)item.toJoint && (bool)item.fromJoint)
		{
			result.Add(item);
		}
		foreach (Transform item2 in localJoint)
		{
			VisitTransform(result, prefix2, item2, fromRoot);
		}
	}

	private void SetCategory(List<InventoryMgr.Record> category)
	{
		if (category == sCurrentCategory)
		{
			return;
		}
		if (mIndex >= 0)
		{
			if (LookingAtProps)
			{
				if (EquipMgr.Inst.PropId == null)
				{
					mRig.ClearCustomProp();
				}
				else if (EquipMgr.Inst.PropId != Record.id)
				{
					mRig.SetCustomProp(EquipMgr.Inst.dressUpPropPrefab);
				}
			}
			else if (EquipMgr.Inst.MaterialId == null)
			{
				mRig.ClearCustomMaterial();
			}
			else if (EquipMgr.Inst.MaterialId != Record.id)
			{
				mRig.SetCustomMaterial(EquipMgr.Inst.dressUpMaterial);
			}
		}
		sCurrentCategory = category;
		mRecords = category.FindAll((InventoryMgr.Record record) => record.ShouldDisplay);
		mRecords.Sort((InventoryMgr.Record x, InventoryMgr.Record y) =>
		{
			if (x.sortIndex < y.sortIndex)
			{
				return -1;
			}
			return (x.sortIndex > y.sortIndex) ? 1 : 0;
		});
		mBtnProp.Toggle(LookingAtProps);
		mBtnMat.Toggle(LookingAtMaterials);
		int num = mIndex;
		mIndex = mOtherIndex;
		mOtherIndex = num;
		if (mIndex == -1)
		{
			if (LookingAtProps)
			{
				mIndex = mRecords.FindIndex((InventoryMgr.Record record) => record.id == EquipMgr.Inst.PropId);
			}
			else
			{
				mIndex = mRecords.FindIndex((InventoryMgr.Record record) => record.id == EquipMgr.Inst.MaterialId);
			}
		}
		Coroutine coroutine = SetRecord(mIndex);
		if (coroutine == null)
		{
		}
	}

	private Coroutine SetRecord(int index)
	{
		index %= mRecords.Count;
		if (index < 0)
		{
			index += mRecords.Count;
		}
		mIndex = index;
		mTxtDescription.DrawText(Record.description);
		RefreshPriceText();
		mUI["btn_equip"].KeyTextField.EnableRendering(Record.isUnlocked);
		mUI["btn_buy"].KeyTextField.EnableRendering(!Record.isUnlocked);
		if (!Record.HasResource || Record.Resource.IsFailed)
		{
			if (LookingAtProps)
			{
				mRig.ClearCustomProp();
			}
			else
			{
				mRig.ClearCustomMaterial();
			}
		}
		else
		{
			if (!Record.Resource.IsLoaded)
			{
				return StartCoroutine(DoLoadAndShow(Record.Resource));
			}
			ShowResource(Record.Resource);
		}
		return null;
	}

	private void RefreshPriceText()
	{
		if (!Record.isUnlocked)
		{
			mTxtPrice.DrawText(ListingMgr.Inst.GetListingFor(Record.id.ToLower()).price.ReadableText);
			mTxtPrice.EnableRendering(true);
		}
		else if ((LookingAtProps && Record.id == EquipMgr.Inst.PropId) || (LookingAtMaterials && Record.id == EquipMgr.Inst.MaterialId))
		{
			mTxtPrice.DrawText(Text.Inst["equipped"]);
			mTxtPrice.EnableRendering(true);
		}
		else
		{
			mTxtPrice.EnableRendering(false);
		}
		mBtnBuy.EnableShade(IsCurrentRecordEquipped());
	}

	private bool IsCurrentRecordEquipped()
	{
		if (Record.isUnlocked)
		{
			if (LookingAtProps)
			{
				if (EquipMgr.Inst.PropId == Record.id)
				{
					return true;
				}
			}
			else if (EquipMgr.Inst.MaterialId == Record.id)
			{
				return true;
			}
		}
		return false;
	}

	private void ShowResource(Resource res)
	{
		if (LookingAtProps)
		{
			mRig.SetCustomProp((res as AssetResource<GameObject>).Asset);
		}
		else
		{
			mRig.SetCustomMaterial((res as AssetResource<Material>).Asset);
		}
		CheckMyselfOut();
	}

	private void EquipCurrentRecord()
	{
		if (mTemporaryRedactHack)
		{
			return;
		}
		if (Record.HasResource)
		{
			if (LookingAtProps)
			{
				EquipMgr.Inst.SetProp((Record.Resource as AssetResource<GameObject>).Asset);
			}
			else
			{
				EquipMgr.Inst.SetMaterial((Record.Resource as AssetResource<Material>).Asset);
			}
		}
		else if (LookingAtProps)
		{
			EquipMgr.Inst.SetProp(null);
		}
		else
		{
			EquipMgr.Inst.SetMaterial(null);
		}
		RefreshPriceText();
		ShakeBooty();
	}

	private Coroutine RequestPurchase()
	{
		if (!Record.IsListed)
		{
			return null;
		}
		return StartCoroutine(DoPurchase(Record.Listing));
	}

	private void ShakeBooty()
	{
		int num = UnityEngine.Random.Range(0, 3) + 1;
		mRig.Player.BlendTo("dance" + num);
	}

	private void CheckMyselfOut()
	{
		int num = UnityEngine.Random.Range(0, 3);
		mRig.Player.BlendTo("change" + num);
	}

	private IEnumerator DoPurchase(ListingMgr.Record listing)
	{
		bool success = false;
		yield return PurchaseUI.Inst.RequestPurchase(listing, (bool asuccess) =>
		{
			success = asuccess;
		});
		if (!success)
		{
			yield break;
		}
		RefreshPriceText();
		mUI["btn_equip"].KeyTextField.EnableRendering(true);
		mUI["btn_buy"].KeyTextField.EnableRendering(false);
		yield return Dialog.Confirm(Text.Inst["ctPurchase"], string.Format(Text.Inst["cmPurchase"], Record.description), Text.Inst["yes"], Text.Inst["no"], (bool equipNow) =>
		{
			if (equipNow)
			{
				EquipCurrentRecord();
			}
		});
		mAfterDialogHack = true;
	}

	private IEnumerator DoDolly(TouchRef touch)
	{
		float x = touch.NormalizedPosition.x;
		while (touch.active)
		{
			yield return null;
			if (touch.Moved)
			{
				float nx = touch.NormalizedPosition.x;
				mTwist += 720f * (x - nx);
				x = nx;
			}
		}
		mDollying = false;
	}

	private IEnumerator DoLoadAndShow(Resource resource)
	{
		resource.Retain();
		while (resource.IsPending)
		{
			yield return null;
		}
		if (resource.IsFailed)
		{
			if (LookingAtProps)
			{
				mRig.ClearCustomProp();
			}
			else
			{
				mRig.ClearCustomMaterial();
			}
		}
		else
		{
			ShowResource(resource);
		}
	}

	private IEnumerator DoCenterOnScreen(Transform joint)
	{
		for (float t = 0f; t < 1.25f; t += RealTime.DeltaTime)
		{
			Vector3 dir = -Camera.main.transform.forward;
			joint.rotation = Ease.SlerpTowards(target: Quaternion.LookRotation(dir), curr: joint.rotation, rate: 0.95f, dt: RealTime.DeltaTime);
			joint.localPosition = Ease.Towards(joint.localPosition, Vector3.zero, 0.95f, RealTime.DeltaTime);
			yield return null;
		}
	}

	private IEnumerator DoDimUI()
	{
		Color target = new Color(0.5f, 0.5f, 0.65f);
		for (float t = 0f; t < 0.5f; t += RealTime.DeltaTime)
		{
			yield return null;
		}
		while (true)
		{
			mUI.Batch.tint = Ease.Towards(mUI.Batch.tint, target, 0.6f, RealTime.DeltaTime);
			yield return null;
		}
	}

	public void OnBackOrMenuButton()
	{
		mBackButtonPressed = true;
	}
}
