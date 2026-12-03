using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StoreUI2 : MonoBehaviour
{
	[Serializable]
	public class CostumePair
	{
		public Transform prefabA;

		public Transform prefabB;
	}

	public enum Category
	{
		Costume = 0,
		Color = 1,
		CostumeAndColor = 2,
		CombinedCostume = 3
	}

	[Serializable]
	public class CostumeOrColor
	{
		public string ID;

		public Category category;

		public Transform costume;

		public Material color;

		public string animName;

		public CordyRig.FacialExpression expression = CordyRig.FacialExpression.Cheerful;
	}

	[Serializable]
	public class StoreItem
	{
		public string ID;

		public CostumeOrColor[] theGoods;

		public bool isFree;

		public bool hiddenUnlessPurchased;

		[NonSerialized]
		public bool purchased;

		private int recursionGuard;

		public bool IsPurchased
		{
			get
			{
				return true;
			}
		}

		public string PID
		{
			get
			{
				return string.Empty + ID;
			}
		}

		public Category category
		{
			get
			{
				CostumeOrColor[] array = theGoods;
				int num = 0;
				if (num < array.Length)
				{
					CostumeOrColor costumeOrColor = array[num];
					return costumeOrColor.category;
				}
				return Category.Costume;
			}
		}

		public CostumeOrColor first
		{
			get
			{
				return (theGoods.Length == 0) ? null : theGoods[0];
			}
		}

		public CostumeOrColor last
		{
			get
			{
				return (theGoods.Length == 0) ? null : theGoods[theGoods.Length - 1];
			}
		}

		public void Buy(StoreUI2 owner)
		{
			if (IsPurchased)
			{
				return;
			}
			if (!isFree && Purchase.Inst[ID] != null)
			{
				Purchase.Inst.Buy(PID, (bool bought) =>
				{
					FlurryHelper.Inst.flurryLogEvent((!bought) ? "Store_Buy_Cancel" : "Store_Buy_Confirm", FlurryHelper.Inst.LastLoadedLevelName(), FlurryHelper.Inst.DaysSinceFirstPlay(), FlurryHelper.Inst.DaysSinceLastPlay(), FlurryHelper.Inst.MaxLevelUnlocked(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.TotalStars(), FlurryHelper.Inst.Paid(), FlurryHelper.Inst.CustomParam("PackSelected", ID), FlurryHelper.Inst.PurchasesPurchased());
					if (bought)
					{
						purchased = true;
						Purchase.Inst.BuyPurchase(ID);
						EquipOnCordy(owner);
						Purchase.Inst.Save();
					}
				});
			}
			else
			{
				FlurryHelper.Inst.flurryLogEvent("Store_Get_Free", FlurryHelper.Inst.LastLoadedLevelName(), FlurryHelper.Inst.DaysSinceFirstPlay(), FlurryHelper.Inst.DaysSinceLastPlay(), FlurryHelper.Inst.MaxLevelUnlocked(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.TotalStars(), FlurryHelper.Inst.Paid(), FlurryHelper.Inst.CustomParam("PackSelected", ID), FlurryHelper.Inst.PurchasesPurchased());
				purchased = true;
				Purchase.Inst.BuyPurchase(ID);
				UpdateMgr.Inst.StartSequence(null, DoEquipAfterDelay(this, owner), SequenceType.RealTime);
				Purchase.Inst.Save();
			}
		}

		private static IEnumerator DoEquipAfterDelay(StoreItem item, StoreUI2 owner)
		{
			NewDialog.EnableSpinner(true);
			yield return 2f;
			NewDialog.EnableSpinner(false);
			item.EquipOnCordy(owner);
		}

		public void EquipOnCordy(StoreUI2 owner, int focusedSubIndex = 0)
		{
			if (theGoods.Length == 0 || recursionGuard != 0)
			{
				return;
			}
			CostumeOrColor costumeOrColor = theGoods[focusedSubIndex];
			recursionGuard++;
			switch (costumeOrColor.category)
			{
			case Category.Costume:
			case Category.CombinedCostume:
				Purchase.Inst.NotifyEquippedCostume(ID, costumeOrColor.ID);
				break;
			case Category.Color:
				Purchase.Inst.NotifyEquippedColor(ID, costumeOrColor.ID);
				break;
			case Category.CostumeAndColor:
				Purchase.Inst.NotifyEquippedCostume(ID, costumeOrColor.ID);
				Purchase.Inst.NotifyEquippedColor(ID, costumeOrColor.ID);
				break;
			}
			recursionGuard--;
			if (!Cordy.Inst)
			{
				return;
			}
			owner.EquipRig(Cordy.Inst.Rig, costumeOrColor, this, false, true);
			ReloadTextures(costumeOrColor);
			if (owner.focusRigs == null)
			{
				return;
			}
			owner.EquipRigs(false);
			SelectableButtonInfo selectableButtonInfo = null;
			CordyRig cordyRig = null;
			if (owner.reorder != null)
			{
				for (int i = 0; i < theGoods.Length; i++)
				{
					if (owner.reorder[i] != focusedSubIndex)
					{
						continue;
					}
					cordyRig = owner.focusRigs[i];
					Transform transform = cordyRig.Root.Find("SelectorTarget");
					if (!transform)
					{
						break;
					}
					Sprite component = transform.GetComponent<Sprite>();
					SelectionFX selectionFX = SelectionUI.Inst[SelectionUI.Index.Menu];
					if (!selectionFX)
					{
						break;
					}
					SelectableButtonInfo[] currentMenuSelection = selectionFX.GetCurrentMenuSelection();
					if (currentMenuSelection == null)
					{
						break;
					}
					SelectableButtonInfo[] array = currentMenuSelection;
					foreach (SelectableButtonInfo selectableButtonInfo2 in array)
					{
						if (selectableButtonInfo2.collisionSprite == component)
						{
							selectableButtonInfo = selectableButtonInfo2;
							break;
						}
					}
					break;
				}
			}
			if ((bool)cordyRig)
			{
				cordyRig.Player.BlendTo("dance3");
				cordyRig.SetFacialExpression(CordyRig.FacialExpression.Cheerful);
			}
			if (selectableButtonInfo == null)
			{
				selectableButtonInfo = SelectionUI.Inst[SelectionUI.Index.Menu].GetCurrentActiveButton();
			}
			SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(owner.CreateSelectableButtonArray(), selectableButtonInfo);
			VignetteFX.RedrawScreenshot();
		}

		public StoreItem Clone()
		{
			return (StoreItem)MemberwiseClone();
		}
	}

	private const int kTrackAppear = 0;

	private const int kTrackPulse = 1;

	private const int kTrackPress = 2;

	private const int kTrackRelease = 3;

	private const int kTrackVanish = 4;

	public Anim costumeFlashPrefab;

	public CordyRig cordyRigPrefab;

	public CostumePair[] permissiblePairs;

	public StoreItem[] storeItems;

	private StoreItem[] savedData;

	private int focusedIndex;

	private int focusedSubIndex;

	private CordyRig leftRig;

	private CordyRig rightRig;

	private List<CordyRig> focusRigs;

	private List<ParticleEmitter> allEmitters;

	private List<ParticleSystem> allSystems;

	private Anim anim;

	private bool mVisible;

	private bool mHideRequested;

	private static StoreUI2 sInst;

	[NonSerialized]
	public bool waitForStoreItem;

	[NonSerialized]
	public bool backedOut;

	private int[] reorder;

	private StoreItem pendingClickedItem;

	private int pendingClickedSubItem;

	private SelectableButtonInfo select_btn_buy;

	private SelectableButtonInfo select_btn_buyFullGame;

	private SelectableButtonInfo select_btn_continue;

	private SelectableButtonInfo select_btn_arrowPrevious;

	private SelectableButtonInfo select_btn_arrowNext;

	public static StoreUI2 Inst
	{
		get
		{
			return sInst;
		}
	}

	public bool IsActive
	{
		get
		{
			return mVisible;
		}
	}

	public CoroutineHandle Show(Dispatcher sender = null)
	{
		if (!mVisible)
		{
			return UpdateMgr.Inst.StartSequence(null, DoShow(), SequenceType.RealTime, true);
		}
		return null;
	}

	public void Hide(Dispatcher sender = null)
	{
		mHideRequested = true;
	}

	public void ToggleShowMenu(Dispatcher sender = null)
	{
		if (mVisible)
		{
			Hide(sender);
		}
		else
		{
			Show(sender);
		}
	}

	public void EquipByIds(string id, string subId)
	{
		StoreItem[] array = storeItems;
		foreach (StoreItem storeItem in array)
		{
			if (!(storeItem.ID == id))
			{
				continue;
			}
			for (int j = 0; j < storeItem.theGoods.Length; j++)
			{
				if (storeItem.theGoods[j].ID == subId)
				{
					storeItem.EquipOnCordy(this, j);
					return;
				}
			}
		}
	}

	private void Awake()
	{
		if (sInst == null)
		{
			sInst = this;
		}
		savedData = new StoreItem[storeItems.Length];
		for (int i = 0; i < storeItems.Length; i++)
		{
			savedData[i] = storeItems[i].Clone();
		}
	}

	private void Start()
	{
		UnloadTextures((!Cordy.Inst) ? null : Cordy.Inst.Root);
	}

	private void OnDestroy()
	{
		if (sInst == this)
		{
			sInst = null;
		}
	}

	private void OnLevelWasLoaded(int level)
	{
		UnloadTextures((!Cordy.Inst) ? null : Cordy.Inst.Root);
	}

	public void RestoreData()
	{
		for (int i = 0; i < storeItems.Length; i++)
		{
			storeItems[i] = savedData[i].Clone();
		}
	}

	private IEnumerator DoUnloadTexturesAfter1Frame(Transform excludeRoot)
	{
		yield return null;
		UnloadTextures(excludeRoot);
	}

	private void UnloadTextures(Transform excludeRoot = null)
	{
		Texture[] array = null;
		Mesh[] array2 = null;
		DummyReferences[] array3 = (DummyReferences[])UnityEngine.Object.FindObjectsOfType(typeof(DummyReferences));
		if ((bool)excludeRoot || array3.Length != 0)
		{
			List<Texture> list = new List<Texture>();
			List<Mesh> list2 = new List<Mesh>();
			if ((bool)excludeRoot)
			{
				Renderer[] componentsInChildren = excludeRoot.GetComponentsInChildren<Renderer>(true);
				foreach (Renderer renderer in componentsInChildren)
				{
					if ((bool)renderer.sharedMaterial && renderer.sharedMaterial.HasProperty("_MainTex") && (bool)renderer.sharedMaterial.mainTexture)
					{
						list.Add(renderer.sharedMaterial.mainTexture);
					}
				}
				MeshFilter[] componentsInChildren2 = excludeRoot.GetComponentsInChildren<MeshFilter>(true);
				foreach (MeshFilter meshFilter in componentsInChildren2)
				{
					if ((bool)meshFilter.sharedMesh)
					{
						list2.Add(meshFilter.sharedMesh);
					}
				}
			}
			DummyReferences[] array4 = array3;
			foreach (DummyReferences dummyReferences in array4)
			{
				UnityEngine.Object[] references = dummyReferences.references;
				foreach (UnityEngine.Object obj in references)
				{
					if (obj is Texture)
					{
						list.Add((Texture)obj);
					}
					if (obj is Mesh)
					{
						list2.Add((Mesh)obj);
					}
				}
			}
			array = list.ToArray();
			array2 = list2.ToArray();
		}
		StoreItem[] array5 = storeItems;
		foreach (StoreItem storeItem in array5)
		{
			for (int n = 0; n < storeItem.theGoods.Length; n++)
			{
				CostumeOrColor costumeOrColor = storeItem.theGoods[n];
				Material color = costumeOrColor.color;
				if ((bool)color && color.HasProperty("_MainTex") && (bool)color.mainTexture && (array == null || Array.IndexOf(array, color.mainTexture) == -1))
				{
					PortCompat.UnloadAsset(color.mainTexture);
				}
				if (!costumeOrColor.costume)
				{
					continue;
				}
				MeshFilter[] componentsInChildren3 = costumeOrColor.costume.GetComponentsInChildren<MeshFilter>(true);
				foreach (MeshFilter meshFilter2 in componentsInChildren3)
				{
					if ((bool)meshFilter2 && (bool)meshFilter2.sharedMesh && (array2 == null || Array.IndexOf(array2, meshFilter2.sharedMesh) == -1))
					{
						PortCompat.UnloadAsset(meshFilter2.sharedMesh);
					}
				}
				Renderer[] componentsInChildren4 = costumeOrColor.costume.GetComponentsInChildren<Renderer>(true);
				foreach (Renderer renderer2 in componentsInChildren4)
				{
					Material[] sharedMaterials = renderer2.sharedMaterials;
					foreach (Material material in sharedMaterials)
					{
						if ((bool)material && material.HasProperty("_MainTex") && (bool)material.mainTexture && (array == null || Array.IndexOf(array, material.mainTexture) == -1))
						{
							PortCompat.UnloadAsset(material.mainTexture);
						}
					}
				}
			}
		}
	}

	private static void ReloadTextures(CostumeOrColor coc)
	{
		Material color = coc.color;
		if ((bool)color && color.HasProperty("_MainTex") && (bool)color.mainTexture)
		{
			color.mainTexture = color.mainTexture;
		}
		if (!coc.costume)
		{
			return;
		}
		MeshFilter[] componentsInChildren = coc.costume.GetComponentsInChildren<MeshFilter>(true);
		foreach (MeshFilter meshFilter in componentsInChildren)
		{
			if ((bool)meshFilter && (bool)meshFilter.sharedMesh)
			{
				Mesh sharedMesh = meshFilter.sharedMesh;
				meshFilter.sharedMesh = null;
				meshFilter.sharedMesh = sharedMesh;
			}
		}
		Renderer[] componentsInChildren2 = coc.costume.GetComponentsInChildren<Renderer>(true);
		foreach (Renderer renderer in componentsInChildren2)
		{
			Material[] sharedMaterials = renderer.sharedMaterials;
			foreach (Material material in sharedMaterials)
			{
				if ((bool)material && material.HasProperty("_MainTex") && (bool)material.mainTexture)
				{
					material.mainTexture = material.mainTexture;
				}
			}
		}
	}

	private void ReloadTextures()
	{
		StoreItem[] array = storeItems;
		foreach (StoreItem storeItem in array)
		{
			for (int j = 0; j < storeItem.theGoods.Length; j++)
			{
				CostumeOrColor coc = storeItem.theGoods[j];
				ReloadTextures(coc);
			}
		}
	}

	private static GameObject TransformToGO(Transform t)
	{
		if ((bool)t)
		{
			return t.gameObject;
		}
		return null;
	}

	private static IAnimationState GetAnim(CordyRig rig, CostumeOrColor coc, bool allowCustomAnim = true)
	{
		string text = coc.animName;
		bool flag = text == "RUN";
		if (text == null || text.Length == 0 || !allowCustomAnim || flag)
		{
			text = "Move";
		}
		IAnimationState animationState = rig.Player.GetAnimation(text);
		MoveState moveState = rig.Player.GetAnimation("Move") as MoveState;
		if (animationState == null)
		{
			animationState = moveState;
		}
		if ((bool)moveState)
		{
			moveState.speed = ((!flag) ? 0f : 6f);
		}
		return animationState;
	}

	private void EquipRig(CordyRig rig, CostumeOrColor coc, StoreItem item, bool allowCustomAnim, bool isReal)
	{
		if (!rig)
		{
			return;
		}
		switch (coc.category)
		{
		case Category.Costume:
			rig.SetCustomProp(TransformToGO(coc.costume));
			rig.SetCustomMaterial(Cordy.Inst.Rig.body.sharedMaterial);
			break;
		case Category.Color:
			rig.SetCustomMaterial(coc.color);
			rig.SetCustomProp(TransformToGO(Cordy.Inst.Rig.GetCustomProp()));
			break;
		case Category.CostumeAndColor:
			rig.SetCustomProp(TransformToGO(coc.costume));
			rig.SetCustomMaterial(coc.color);
			break;
		case Category.CombinedCostume:
		{
			rig.SetCustomProp(TransformToGO(coc.costume));
			CostumeOrColor[] theGoods = item.theGoods;
			foreach (CostumeOrColor costumeOrColor in theGoods)
			{
				if (costumeOrColor.category == Category.Costume)
				{
					rig.AddAuxiliaryCustomProp(TransformToGO(costumeOrColor.costume));
				}
			}
			rig.SetCustomMaterial(Cordy.Inst.Rig.body.sharedMaterial);
			break;
		}
		}
		if (isReal)
		{
			return;
		}
		IAnimationState animationState = GetAnim(rig, coc, allowCustomAnim);
		if (animationState != null)
		{
			rig.Player.BlendTo(animationState);
			if (animationState is MoveState || (animationState is ClipState && ((ClipState)animationState).wrapMode == WrapMode.Loop))
			{
				animationState.SetNormalizedTime(UnityEngine.Random.value);
			}
		}
		if (allowCustomAnim)
		{
			rig.SetFacialExpression(coc.expression);
		}
	}

	private CordyRig CreateRig()
	{
		CordyRig cordyRig = SceneHelper.Duplicate(cordyRigPrefab);
		cordyRig.autoApplyEquippedOnStart = false;
		Anim[] componentsInChildren = cordyRig.GetComponentsInChildren<Anim>();
		foreach (Anim anim in componentsInChildren)
		{
			LayerHelper.SetLayerRecursively(anim.transform, 13);
			anim.timeType = TimeCategory.Real;
			anim.time = UnityEngine.Random.value * anim.length;
		}
		return cordyRig;
	}

	private bool IsValidDisplayIndex(int i)
	{
		if (i < 0 || i >= storeItems.Length)
		{
			return false;
		}
		StoreItem storeItem = storeItems[i];
		if (storeItem == null)
		{
			return false;
		}
		if (storeItem.hiddenUnlessPurchased && !storeItem.IsPurchased)
		{
			return false;
		}
		return true;
	}

	private int GetNextDisplayIndex(int prev)
	{
		int n = storeItems.Length;
		int num = MathUtil.Wrap0N(prev + 1, n);
		while (!IsValidDisplayIndex(num))
		{
			num = MathUtil.Wrap0N(num + 1, n);
			if (num == prev)
			{
				break;
			}
		}
		return num;
	}

	private int GetPrevDisplayIndex(int next)
	{
		int n = storeItems.Length;
		int num = MathUtil.Wrap0N(next - 1, n);
		while (!IsValidDisplayIndex(num))
		{
			num = MathUtil.Wrap0N(num - 1, n);
			if (num == next)
			{
				break;
			}
		}
		return num;
	}

	private void EquipRigs(bool allowAnims = true)
	{
		if (focusRigs == null)
		{
			return;
		}
		int prevDisplayIndex = GetPrevDisplayIndex(focusedIndex);
		int nextDisplayIndex = GetNextDisplayIndex(focusedIndex);
		StoreItem storeItem = ((focusedIndex < 0 || focusedIndex >= storeItems.Length) ? null : storeItems[focusedIndex]);
		StoreItem storeItem2 = ((prevDisplayIndex < 0 || prevDisplayIndex >= storeItems.Length) ? null : storeItems[prevDisplayIndex]);
		StoreItem storeItem3 = ((nextDisplayIndex < 0 || nextDisplayIndex >= storeItems.Length) ? null : storeItems[nextDisplayIndex]);
		CostumeOrColor coc = ((storeItem2 == null) ? null : storeItem2.first);
		CostumeOrColor coc2 = ((storeItem3 == null) ? null : storeItem3.first);
		EquipRig(leftRig, coc, storeItem2, false, false);
		EquipRig(rightRig, coc2, storeItem3, false, false);
		int num = ((storeItem != null) ? storeItem.theGoods.Length : 0);
		while (focusRigs.Count < num)
		{
			CordyRig cordyRig = CreateRig();
			cordyRig.Root.parent = Camera.main.transform;
			focusRigs.Add(cordyRig);
		}
		for (int i = 0; i < focusRigs.Count; i++)
		{
			CordyRig cordyRig2 = focusRigs[i];
			bool flag = i < num;
			if (cordyRig2.gameObject.activeInHierarchy != flag)
			{
				cordyRig2.gameObject.SetActive(flag);
			}
		}
		reorder = new int[num];
		for (int j = 0; j < num; j++)
		{
			reorder[j] = j;
			int num2 = j - 1;
			while (num2 * 2 >= num - 1)
			{
				int num3 = num - 2 - num2;
				int num4 = reorder[num2];
				reorder[num2] = reorder[num3];
				reorder[num3] = num4;
				num2--;
			}
		}
		Category category = storeItem.category;
		for (int k = 0; k < num; k++)
		{
			CordyRig cordyRig3 = focusRigs[k];
			bool flag2 = allowAnims;
			if (!flag2)
			{
				IAnimationState animationState = GetAnim(cordyRig3, storeItem.theGoods[reorder[k]]);
				if (animationState is MoveState || (animationState is ClipState && ((ClipState)animationState).wrapMode == WrapMode.Loop))
				{
					flag2 = true;
				}
			}
			EquipRig(cordyRig3, storeItem.theGoods[reorder[k]], storeItem, flag2, false);
			bool flag3 = (category == Category.Color && !Cordy.Inst.Rig.GetCustomProp()) || category == Category.CostumeAndColor;
			float num5 = ((num != 1) ? ((float)k / (float)(num - 1)) : 0.5f);
			float num6 = (float)num * 0.5f + 0.5f;
			switch (num)
			{
			case 2:
				num5 = MathUtil.Lerp(num5, 0.5f, (!flag3) ? 0.25f : 0.5f);
				break;
			case 4:
				if (flag3)
				{
					num6 *= 0.875f;
				}
				break;
			}
			cordyRig3.Root.localPosition = new Vector3((num5 - 0.5f) * num6, -0.8f, 3.5f - num5 * (1f - num5) * 4f * 0.75f);
			cordyRig3.Root.localRotation = Quaternion.AngleAxis(180f - (num5 - 0.5f) * 30f, Vector3.up);
			Transform transform = cordyRig3.Root.Find("SelectorTarget");
			if (!transform)
			{
				transform = new GameObject("SelectorTarget").transform;
				transform.parent = cordyRig3.Root;
				transform.localPosition = Vector3.zero;
				transform.localRotation = Quaternion.identity;
				transform.localScale = Vector3.one;
			}
			Sprite orAddComponent = SceneHelper.GetOrAddComponent<Sprite>(transform.gameObject);
			SpriteBatch spriteBatch = transform.GetComponent<SpriteBatch>();
			if (!spriteBatch)
			{
				Atlas orAddComponent2 = SceneHelper.GetOrAddComponent<Atlas>(transform.gameObject);
				orAddComponent2.symbols = new Symbol[1]
				{
					new Symbol
					{
						size = new Vector2(50f, 100f),
						pivot = new Vector2(25f, 50f)
					}
				};
				spriteBatch = transform.gameObject.AddComponent<SpriteBatch>();
				spriteBatch.canvasWidth = 1214f;
				spriteBatch.canvasHeight = 768f;
			}
			orAddComponent.Initialize(spriteBatch);
			Vector3 vector = PortScreen.WorldToScreenPoint(Camera.main, cordyRig3.headJoint.position);
			Vector3 vector2 = PortScreen.WorldToScreenPoint(Camera.main, cordyRig3.Root.position);
			vector = new Vector3(vector.x * 1214f / (float)PortScreen.width, -768f + vector.y * 768f / (float)PortScreen.height, 0f);
			vector2 = new Vector3(vector2.x * 1214f / (float)PortScreen.width, -768f + vector2.y * 768f / (float)PortScreen.height, 0f);
			float num7 = MathUtil.Dist(vector.y, vector2.y);
			spriteBatch.GetAtlas().symbols[0].size = new Vector2(num7, num7 * 2f);
			spriteBatch.GetAtlas().symbols[0].pivot = spriteBatch.GetAtlas().symbols[0].size * 0.5f;
			orAddComponent.root.position = vector;
		}
		if ((bool)anim && storeItem != null)
		{
			anim["txt_outfits"].KeyTextField.DrawLocalizedText(Purchase.Inst.GetTitle(storeItem.ID));
			anim["txt_description"].KeyTextField.DrawLocalizedText(Purchase.Inst.GetDescription(storeItem.ID));
			string atext = "???";
			int num8 = 0;
			if (storeItem.IsPurchased)
			{
				atext = string.Empty;
			}
			else if (Purchase.Inst[storeItem.ID] != null)
			{
				num8 = Purchase.Inst[storeItem.ID].Price;
				if (num8 > 0 && storeItem.isFree)
				{
					num8 = 0;
				}
				if (num8 == 0)
				{
					atext = Text.Inst["FREE!"];
				}
				else if (num8 < 0)
				{
					atext = string.Empty;
					storeItem.purchased = true;
				}
				else
				{
					string realPrice = Purchase.Inst[storeItem.ID].RealPrice;
					if (realPrice != null && realPrice.Length != 0)
					{
						atext = realPrice;
					}
				}
			}
			else
			{
				atext = Text.Inst["FREE!"];
			}
			anim["txt_price"].KeyTextField.DrawLocalizedText(atext);
			if (!storeItem.purchased)
			{
				anim["btn_buy"].KeyTextField.DrawNonLocalizedText((num8 <= 0) ? "GET_IT!" : "BUY");
			}
			anim["btn_buy"].EnableRendering(!storeItem.IsPurchased);
			anim["btn_buy"].KeySprite.dirty = true;
			anim["icon_shoppingCart"].EnableRendering(!storeItem.IsPurchased && Purchase.Inst.IsPreviouslyPurchased());
			anim["icon_shoppingCart"].KeySprite.dirty = true;
		}
		allEmitters = new List<ParticleEmitter>();
		allSystems = new List<ParticleSystem>();
		if ((bool)leftRig)
		{
			ParticleEmitter[] componentsInChildren = leftRig.GetComponentsInChildren<ParticleEmitter>();
			foreach (ParticleEmitter item in componentsInChildren)
			{
				allEmitters.Add(item);
			}
			ParticleSystem[] componentsInChildren2 = leftRig.GetComponentsInChildren<ParticleSystem>();
			foreach (ParticleSystem item2 in componentsInChildren2)
			{
				allSystems.Add(item2);
			}
		}
		if ((bool)rightRig)
		{
			ParticleEmitter[] componentsInChildren3 = rightRig.GetComponentsInChildren<ParticleEmitter>();
			foreach (ParticleEmitter item3 in componentsInChildren3)
			{
				allEmitters.Add(item3);
			}
			ParticleSystem[] componentsInChildren4 = rightRig.GetComponentsInChildren<ParticleSystem>();
			foreach (ParticleSystem item4 in componentsInChildren4)
			{
				allSystems.Add(item4);
			}
		}
		foreach (CordyRig focusRig in focusRigs)
		{
			ParticleEmitter[] componentsInChildren5 = focusRig.GetComponentsInChildren<ParticleEmitter>();
			foreach (ParticleEmitter item5 in componentsInChildren5)
			{
				allEmitters.Add(item5);
			}
			ParticleSystem[] componentsInChildren6 = focusRig.GetComponentsInChildren<ParticleSystem>();
			foreach (ParticleSystem item6 in componentsInChildren6)
			{
				allSystems.Add(item6);
			}
		}
	}

	private SelectableButtonInfo[] CreateSelectableButtonArray()
	{
		List<SelectableButtonInfo> list = new List<SelectableButtonInfo>();
		list.Add(select_btn_buy);
		list.Add(select_btn_buyFullGame);
		list.Add(select_btn_continue);
		list.Add(select_btn_arrowPrevious);
		list.Add(select_btn_arrowNext);
		SelectableButtonInfo selectableButtonInfo = null;
		StoreItem item = ((focusedIndex < 0 || focusedIndex >= storeItems.Length) ? null : storeItems[focusedIndex]);
		if (item != null)
		{
			int num = item.theGoods.Length;
			int num2 = num >> 1;
			for (int i = 0; i < num; i++)
			{
				CordyRig cordyRig = focusRigs[i];
				Transform transform = cordyRig.Root.Find("SelectorTarget");
				if (!transform)
				{
					continue;
				}
				Sprite component = transform.GetComponent<Sprite>();
				if (!component)
				{
					continue;
				}
				int ii = i;
				SelectableButtonInfo selectableButtonInfo2 = new SelectableButtonInfo();
				selectableButtonInfo2.collisionSprite = component;
				selectableButtonInfo2.layer = SceneHelper.GetOrAddComponent<AnimLayer>(transform.gameObject);
				selectableButtonInfo2.pressOverlayTrack = -1;
				selectableButtonInfo2.releaseOverlayTrack = -1;
				selectableButtonInfo2.onClicked = () =>
				{
					pendingClickedItem = item;
					pendingClickedSubItem = ii;
				};
				SelectableButtonInfo selectableButtonInfo3 = selectableButtonInfo2;
				list.Add(selectableButtonInfo3);
				selectableButtonInfo3.right = select_btn_arrowNext;
				selectableButtonInfo3.down = select_btn_buy;
				selectableButtonInfo3.down2 = select_btn_continue;
				if (selectableButtonInfo != null)
				{
					selectableButtonInfo3.left = selectableButtonInfo;
					selectableButtonInfo.right = selectableButtonInfo3;
					if (i == num2)
					{
						select_btn_buy.up = selectableButtonInfo3;
					}
				}
				else
				{
					selectableButtonInfo3.left = select_btn_arrowPrevious;
					select_btn_arrowPrevious.right = selectableButtonInfo3;
					select_btn_buy.up = selectableButtonInfo3;
				}
				select_btn_arrowNext.left = selectableButtonInfo3;
				select_btn_continue.left2 = selectableButtonInfo3;
				selectableButtonInfo = selectableButtonInfo3;
			}
		}
		return list.ToArray();
	}

	private void IndicateTap()
	{
		IndicatorFX orCreateFX = IndicatorUI.Inst.GetOrCreateFX(IndicatorUI.Index.Tap);
		StoreItem storeItem = ((focusedIndex < 0 || focusedIndex >= storeItems.Length) ? null : storeItems[focusedIndex]);
		if (storeItem == null || !storeItem.IsPurchased)
		{
			orCreateFX.UnTrackIndicator();
			return;
		}
		int num = storeItem.theGoods.Length;
		IndicatorTarget indicatorTarget = new IndicatorTarget();
		indicatorTarget.targetAbsolute = true;
		indicatorTarget.offset = new Vector3(599f + (float)(((num & 1) == 0) ? (-80) : 0), -400f);
		indicatorTarget.textId = "TAP_TO_EQUIP";
		orCreateFX.TrackIndicator(indicatorTarget, 0.93f);
	}

	private IEnumerator DoShow()
	{
		if ((bool)Cordy.Inst && Cordy.Inst.respawning)
		{
			yield break;
		}
		MaterialSwitchTrigger matSwitchTrig = null;
		if ((bool)Cordy.Inst)
		{
			matSwitchTrig = Cordy.Inst.activeMaterialSwitchTrigger;
		}
		if ((bool)matSwitchTrig && (bool)Cordy.Inst && (bool)Cordy.Inst.Body)
		{
			matSwitchTrig.DeactivateWithin(Cordy.Inst.Body);
		}
		backedOut = false;
		VignetteFX.Enable(true);
		focusRigs = new List<CordyRig>();
		leftRig = CreateRig();
		rightRig = CreateRig();
		leftRig.Root.parent = Camera.main.transform;
		leftRig.Root.localPosition = new Vector3(-7.255157f, 0.104838f, 10.66858f);
		leftRig.Root.localRotation = Quaternion.AngleAxis(180f, Vector3.up);
		((MoveState)leftRig.Player.GetAnimation("Move")).speed = 2.5f;
		rightRig.Root.parent = Camera.main.transform;
		rightRig.Root.localPosition = new Vector3(7.255157f, 0.104838f, 10.66858f);
		rightRig.Root.localRotation = Quaternion.AngleAxis(180f, Vector3.up);
		((MoveState)rightRig.Player.GetAnimation("Move")).speed = 2.5f;
		anim = UnityEngine.Object.Instantiate(costumeFlashPrefab) as Anim;
		UIButtonInfo btn_buy = new UIButtonInfo(anim["btn_buy"], 2, 3, 0.5f, 0.5f, 0.5f, 0.5f);
		UIButtonInfo btn_buyFullGame = new UIButtonInfo(anim["btn_buyFullGame"], 2, 3, 0.3f, 0.3f, 0.2f, 0.2f);
		UIButtonInfo btn_continue = new UIButtonInfo(anim["btn_continue"], 2, 3, 0.5f, 0.5f, 0.5f, 0.5f);
		UIButtonInfo btn_arrowPrevious = new UIButtonInfo(anim["btn_arrowPrevious"], 2, 3, 0.5f, 0.5f, 0.5f, 0.5f);
		UIButtonInfo btn_arrowNext = new UIButtonInfo(anim["btn_arrowNext"], 2, 3, 0.5f, 0.5f, 0.5f, 0.5f);
		UIButtonInfo[] buttons = new UIButtonInfo[5] { btn_buy, btn_buyFullGame, btn_continue, btn_arrowPrevious, btn_arrowNext };
		select_btn_buy = btn_buy.CreateSelectableInfo();
		select_btn_buyFullGame = btn_buyFullGame.CreateSelectableInfo();
		select_btn_continue = btn_continue.CreateSelectableInfo();
		select_btn_arrowPrevious = btn_arrowPrevious.CreateSelectableInfo();
		select_btn_arrowNext = btn_arrowNext.CreateSelectableInfo();
		select_btn_buy.right = select_btn_continue;
		select_btn_buy.up2 = select_btn_arrowPrevious;
		select_btn_continue.left = select_btn_buy;
		select_btn_continue.up = select_btn_arrowNext;
		select_btn_arrowNext.left2 = select_btn_arrowPrevious;
		select_btn_arrowNext.down = select_btn_continue;
		select_btn_arrowPrevious.right2 = select_btn_arrowNext;
		select_btn_arrowPrevious.down = select_btn_buy;
		select_btn_arrowPrevious.up = select_btn_buyFullGame;
		select_btn_arrowNext.up = select_btn_buyFullGame;
		select_btn_buyFullGame.down = select_btn_arrowPrevious;
		select_btn_buyFullGame.right = select_btn_arrowNext;
		ReloadTextures();
		yield return null;
		SetPreviewRigPositions(btn_arrowPrevious, btn_arrowNext);
		int prevPreviewScreenWidth = PortScreen.width;
		int prevPreviewScreenHeihgt = PortScreen.height;
		EquipRigs();
		SelectableButtonInfo[] selectInfos = CreateSelectableButtonArray();
		UIButtonInfo[] array = buttons;
		foreach (UIButtonInfo button in array)
		{
			button.onPressStarted = (Delegates.Action)Delegate.Combine(button.onPressStarted, (Delegates.Action)(() =>
			{
				Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
			}));
			button.onPressPaused = (Delegates.Action)Delegate.Combine(button.onPressPaused, (Delegates.Action)(() =>
			{
				Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
			}));
			if (button != btn_continue)
			{
				button.onPressConfirmed = (Delegates.Action)Delegate.Combine(button.onPressConfirmed, (Delegates.Action)(() =>
				{
					Jukebox.Inst.PlaySFX("SFX_CS_ButtonConfirm");
				}));
			}
			else
			{
				button.onPressConfirmed = (Delegates.Action)Delegate.Combine(button.onPressConfirmed, (Delegates.Action)(() =>
				{
					Jukebox.Inst.PlaySFX("SFX_CS_ButtonBack");
				}));
			}
		}
		SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_continue);
		ChainOfCommand.Callback touchCb = UIButtonInfo.MakeTouchCallback(buttons);
		InputMgr.Inst.onTouchBegin.Subscribe(touchCb, 19986, string.Empty);
		ChainOfCommand.Callback rigTouchCb = (TouchRef touchRef) =>
		{
			StoreItem storeItem = ((focusedIndex < 0 || focusedIndex >= storeItems.Length) ? null : storeItems[focusedIndex]);
			if (storeItem != null)
			{
				int num = storeItem.theGoods.Length;
				for (int j = 0; j < num; j++)
				{
					CordyRig cordyRig = focusRigs[j];
					Vector2 vector = PortScreen.WorldToScreenPoint(Camera.main, cordyRig.headJoint.position);
					Vector2 vector2 = PortScreen.WorldToScreenPoint(Camera.main, cordyRig.Root.position);
					float num2 = MathUtil.Dist(vector.y, vector2.y);
					float sqrMagnitude = (vector - (Vector2)touchRef.position).sqrMagnitude;
					if (sqrMagnitude < num2 * num2)
					{
						pendingClickedItem = storeItem;
						pendingClickedSubItem = j;
					}
				}
			}
			return false;
		};
		InputMgr.Inst.onTouchBegin.Subscribe(rigTouchCb, 19985, string.Empty);
		bool wasPurchased = Purchase.Inst.IsPreviouslyPurchased();
		btn_buyFullGame.layer.EnableRendering(!wasPurchased);
		anim["icon_shoppingCart2"].EnableRendering(!wasPurchased);
		int setPreviewPosCounter = 10;
		mHideRequested = false;
		while (!mHideRequested)
		{
			if (ButtonMgr.Inst.cancelButton.IsJustPressed)
			{
				backedOut = true;
				break;
			}
			if (btn_continue.clicked)
			{
				btn_continue.clicked = false;
				break;
			}
			UpdateStuff();
			setPreviewPosCounter--;
			if (prevPreviewScreenWidth != PortScreen.width || prevPreviewScreenHeihgt != PortScreen.height || setPreviewPosCounter == 0)
			{
				prevPreviewScreenWidth = PortScreen.width;
				prevPreviewScreenHeihgt = PortScreen.height;
				setPreviewPosCounter = 30;
				SetPreviewRigPositions(btn_arrowPrevious, btn_arrowNext);
			}
			if (btn_arrowPrevious.clicked)
			{
				btn_arrowPrevious.clicked = false;
				if (storeItems.Length != 0)
				{
					focusedIndex = GetPrevDisplayIndex(focusedIndex);
					focusedSubIndex = 0;
					EquipRigs();
					IndicateTap();
					SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(CreateSelectableButtonArray(), select_btn_arrowPrevious);
				}
			}
			if (btn_arrowNext.clicked)
			{
				btn_arrowNext.clicked = false;
				if (storeItems.Length != 0)
				{
					focusedIndex = GetNextDisplayIndex(focusedIndex);
					focusedSubIndex = 0;
					EquipRigs();
					IndicateTap();
					SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(CreateSelectableButtonArray(), select_btn_arrowNext);
				}
			}
			if (pendingClickedItem != null)
			{
				StoreItem item = pendingClickedItem;
				pendingClickedItem = null;
				focusedSubIndex = pendingClickedSubItem;
				if (item != null && item.IsPurchased)
				{
					btn_buy.clicked = true;
				}
				else
				{
					for (int i2 = 0; i2 < item.theGoods.Length; i2++)
					{
						if (i2 == focusedSubIndex)
						{
							CordyRig rig = focusRigs[i2];
							rig.Player.BlendTo("electrifiedReaction1");
							rig.SetFacialExpression(CordyRig.FacialExpression.Cheerful);
						}
					}
				}
			}
			if (btn_buy.clicked)
			{
				StoreItem item2 = ((focusedIndex < 0 || focusedIndex >= storeItems.Length) ? null : storeItems[focusedIndex]);
				if (item2 != null)
				{
					if (item2.IsPurchased)
					{
						item2.EquipOnCordy(this, reorder[focusedSubIndex]);
						FlurryHelper.Inst.flurryLogEvent("Store_Item_Equip", FlurryHelper.Inst.LastLoadedLevelName(), FlurryHelper.Inst.DaysSinceFirstPlay(), FlurryHelper.Inst.DaysSinceLastPlay(), FlurryHelper.Inst.MaxLevelUnlocked(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.TotalStars(), FlurryHelper.Inst.Paid(), FlurryHelper.Inst.CustomParam("PackSelected", item2.ID), FlurryHelper.Inst.PurchasesPurchased());
					}
					else
					{
						FlurryHelper.Inst.flurryLogEvent("Store_Buy_Select", FlurryHelper.Inst.LastLoadedLevelName(), FlurryHelper.Inst.DaysSinceFirstPlay(), FlurryHelper.Inst.DaysSinceLastPlay(), FlurryHelper.Inst.MaxLevelUnlocked(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.TotalStars(), FlurryHelper.Inst.Paid(), FlurryHelper.Inst.CustomParam("PackSelected", item2.ID), FlurryHelper.Inst.PurchasesPurchased());
						item2.Buy(this);
						int numFocusRigs = focusRigs.Count;
						for (int i3 = 0; i3 < numFocusRigs; i3++)
						{
							CordyRig rig2 = focusRigs[i3];
							rig2.Player.BlendTo("dance6");
							rig2.SetFacialExpression(CordyRig.FacialExpression.Cheerful);
						}
					}
				}
				btn_buy.clicked = false;
			}
			if (btn_buyFullGame.clicked)
			{
				btn_buyFullGame.clicked = false;
				FlurryHelper.Inst.flurryLogEvent("FullGame_Store_Select", FlurryHelper.Inst.FirstTime(), FlurryHelper.Inst.DaysSinceFirstPlay(), FlurryHelper.Inst.DaysSinceLastPlay(), FlurryHelper.Inst.MaxLevelUnlocked(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.TotalStars(), FlurryHelper.Inst.LastLoadedLevelName());
				SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
				anim.PlayTrack(4, 1f, LoopType.Clamp);
				while (!anim.AtEnd)
				{
					yield return null;
				}
				bool isDone = false;
				bool purchased = Purchase.Inst.IsPreviouslyPurchased();
				Delegates.Action<bool> OnResult = (bool aresult) =>
				{
					isDone = true;
				};
				Purchase.Inst.BuyFullGame(false, OnResult);
				while (!isDone)
				{
					yield return null;
				}
				FlurryHelper.Inst.flurryLogEvent((purchased == Purchase.Inst.IsPreviouslyPurchased()) ? "FullGame_Store_Cancel" : "FullGame_Store_Confirm", FlurryHelper.Inst.FirstTime(), FlurryHelper.Inst.DaysSinceFirstPlay(), FlurryHelper.Inst.DaysSinceLastPlay(), FlurryHelper.Inst.MaxLevelUnlocked(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.TotalStars(), FlurryHelper.Inst.LastLoadedLevelName());
				anim.PlayTrack(4, -1f, LoopType.Clamp);
				purchased = Purchase.Inst.IsPreviouslyPurchased();
				btn_buyFullGame.layer.EnableRendering(!wasPurchased);
				anim["icon_shoppingCart2"].EnableRendering(!wasPurchased);
				yield return null;
				SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, select_btn_continue);
			}
			bool purchased2 = Purchase.Inst.IsPreviouslyPurchased();
			if (wasPurchased != purchased2)
			{
				wasPurchased = purchased2;
				btn_buyFullGame.layer.EnableRendering(!wasPurchased);
				anim["icon_shoppingCart2"].EnableRendering(!wasPurchased);
				EquipRigs();
			}
			yield return null;
		}
		InputMgr.Inst.onTouchBegin.Unsubscribe(touchCb);
		InputMgr.Inst.onTouchBegin.Unsubscribe(rigTouchCb);
		SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
		VignetteFX.Enable(false);
		if (VignetteFX.RefCount == 0)
		{
			while (VignetteFX.IsShowingEffects)
			{
				yield return null;
			}
		}
		UnityEngine.Object.Destroy(anim.gameObject);
		anim = null;
		if ((bool)matSwitchTrig && (bool)Cordy.Inst && (bool)Cordy.Inst.Body)
		{
			matSwitchTrig.ActivateWithin(Cordy.Inst.Body);
		}
		UnityEngine.Object.Destroy(leftRig.gameObject);
		leftRig = null;
		UnityEngine.Object.Destroy(rightRig.gameObject);
		rightRig = null;
		int numFocusRigs2 = focusRigs.Count;
		for (int i4 = 0; i4 < numFocusRigs2; i4++)
		{
			UnityEngine.Object.Destroy(focusRigs[i4].gameObject);
		}
		focusRigs = null;
		UnloadTextures((!Cordy.Inst) ? null : Cordy.Inst.Root);
	}

	private void UpdateStuff()
	{
		if (!PauseManager.Inst.IsPaused())
		{
			return;
		}
		int count = allEmitters.Count;
		for (int i = 0; i < count; i++)
		{
			ParticleEmitter particleEmitter = allEmitters[i];
			if ((bool)particleEmitter && particleEmitter.gameObject.activeInHierarchy)
			{
				particleEmitter.Simulate(RealTime.DeltaTime);
			}
		}
		int count2 = allSystems.Count;
		for (int j = 0; j < count2; j++)
		{
			ParticleSystem particleSystem = allSystems[j];
			if ((bool)particleSystem && particleSystem.gameObject.activeInHierarchy)
			{
				particleSystem.Simulate(RealTime.DeltaTime, true, false);
			}
		}
	}

	private void SetPreviewRigPositions(UIButtonInfo btn_arrowPrevious, UIButtonInfo btn_arrowNext)
	{
		Vector3 vector = new Vector3(0f, 0f, 0f);
		vector.z = leftRig.Root.localPosition.z;
		Vector3 position = vector;
		position.x = Camera.main.pixelWidth - position.x;
		position.z = rightRig.Root.localPosition.z;
		Vector3 vector2 = PortScreen.ScreenToWorldPoint(Camera.main, vector) - Camera.main.transform.position;
		Vector3 vector3 = PortScreen.ScreenToWorldPoint(Camera.main, position) - Camera.main.transform.position;
		float num = 1.75f;
		if ((float)PortScreen.width / (float)PortScreen.height < 1.3f)
		{
			num = 0.75f;
		}
		if ((float)PortScreen.width / (float)PortScreen.height < 1f)
		{
			num = 0.75f;
		}
		leftRig.Root.localPosition = new Vector3(vector2.x + num, leftRig.Root.localPosition.y, leftRig.Root.localPosition.z);
		rightRig.Root.localPosition = new Vector3(vector3.x - num, rightRig.Root.localPosition.y, rightRig.Root.localPosition.z);
	}
}
