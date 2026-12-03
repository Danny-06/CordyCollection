using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WorldMapWorld : ReloadableMonoBehaviour
{
	private const int kTrackAppear = 0;

	private const int kTrackPulse = 1;

	private const int kTrackIdle = 2;

	private const int kTrackUnlock = 3;

	private const int kTrackTap = 4;

	private const int kTrackRelease = 5;

	private const int kTrackVanish = 6;

	public Anim levelSelectFlashPrefab;

	public Transform root;

	public Transform unlocked;

	public Transform levelSelectStuff;

	public Transform titleRoot;

	public bool isGrayed;

	public float radius = 22f;

	public string worldId = "world1";

	private bool isActive;

	private bool skipIntroWait;

	private int starLockedTaps;

	private int gearLockedTaps;

	[NonSerialized]
	public WorldMapSequence worldMapSequence;

	[NonSerialized]
	public Anim titleAnim;

	private List<Transform> tempIcons;

	private GameObject animGoToKill;

	public event Delegates.Action<bool> onActiveChanged;

	public event Delegates.Action onLevelSelectShow;

	private void Awake()
	{
		if (!root)
		{
			root = base.transform;
		}
		if (!unlocked)
		{
			unlocked = root.Find("unlocked");
		}
		if (!levelSelectStuff)
		{
			levelSelectStuff = root.Find("levels");
		}
		if (!titleRoot)
		{
			titleRoot = root.Find("title");
		}
		CalculateGrayed();
		if ((bool)titleRoot)
		{
			titleAnim = SceneHelper.GetComponentInChildrenIncludingDisabled<Anim>(titleRoot);
			if ((bool)titleAnim && (bool)titleAnim.Batch)
			{
				TitleAnimInit();
			}
			else if ((bool)titleAnim)
			{
				UpdateMgr.Inst.StartSequence(null, PostponedTitleInit(), SequenceType.RealTime);
			}
		}
		SetVisibleState();
	}

	private IEnumerator PostponedTitleInit()
	{
		yield return null;
		TitleAnimInit();
		SetTitleVisibleState();
	}

	private void TitleAnimInit()
	{
		titleAnim.EnableRendering(false, false);
		titleAnim["txt_landTitle"].KeyTextField.DrawNonLocalizedText(worldId);
		int num = 0;
		for (int i = 0; i < worldId.Length; i++)
		{
			char c = worldId[i];
			if (c >= '0' && c <= '9')
			{
				num = num * 10 + (c - 48);
			}
		}
		if (num != 0)
		{
			titleAnim["icon_circle"].KeyTextField.DrawLocalizedText(num.ToString());
		}
		else
		{
			titleAnim["icon_circle"].KeyTextField.EnableRendering(false);
		}
	}

	public void SetTitleVisibleState()
	{
		if ((bool)titleAnim && (bool)titleAnim.Batch)
		{
			titleAnim["icon_circle"].FindSprite("icon_lock").EnableRendering(isGrayed);
			titleAnim["icon_circle"].FindSprite("icon_glowingCircle").EnableRendering(!isGrayed);
			titleAnim["icon_circle"].KeyTextField.EnableRendering(!isGrayed);
			titleAnim["txt_description"].KeyTextField.EnableRendering(!isGrayed);
		}
	}

	public void SetVisibleState()
	{
		SetTitleVisibleState();
		if (isActive)
		{
			skipIntroWait = true;
		}
		ActivateLevelSelect(isActive);
	}

	public void ActivateLevelSelect(bool active)
	{
		if (isGrayed && active)
		{
			return;
		}
		if (isActive != active)
		{
			isActive = active;
			if (onActiveChanged != null)
			{
				onActiveChanged(active);
			}
		}
		if (active)
		{
			UpdateMgr.Inst.StartSequence(base.gameObject, DoLevelSelectUI(), SequenceType.RealTime);
		}
		else if ((bool)levelSelectStuff && levelSelectStuff.gameObject.activeInHierarchy != active)
		{
			levelSelectStuff.gameObject.SetActive(active);
		}
		IndicatorUI.Inst.HideAll();
	}

	private void AddUnlockedSpritesAndText(Anim anim, int isBonus, LevelStatusData lsd, Transform parent, WorldMapLevelNode level, List<AnimLayer> levelAllLayersEntry, bool enable, Transform parent2)
	{
		bool flag = GameStatus.Inst.IsLevelReached(level.levelName);
		AnimLayer animLayer = anim[(isBonus == 0) ? "level_stars" : "bonus_star"];
		Transform transform = SceneHelper.Duplicate(animLayer.transform);
		transform.gameObject.name = level.levelName + ":" + transform.gameObject.name;
		transform.parent = parent;
		transform.localPosition = Vector3.zero;
		transform.localRotation = Quaternion.identity;
		transform.localScale = Vector3.one;
		animLayer = transform.GetComponent<AnimLayer>();
		levelAllLayersEntry.Add(animLayer);
		animLayer.Initialize();
		animLayer.EnableRendering(enable || (isBonus != 0 && flag));
		if (!enable && isBonus != 0)
		{
			animLayer.FindSprite("star_completionEmpty").modColor = new Color(0.875f, 0.725f, 0.65f, 1f);
		}
		Sprite[] array = animLayer.Sprites;
		bool flag2 = lsd != null && lsd.collected;
		bool flag3 = lsd != null && lsd.completed;
		bool flag4 = lsd != null && lsd.speeded;
		for (int i = 0; i < array.Length; i++)
		{
			Sprite sprite = array[i];
			bool flag5 = false;
			switch (sprite.gameObject.name)
			{
			case "star_zapsFull":
				flag5 = flag2;
				break;
			case "star_completionFull":
				flag5 = flag3;
				break;
			case "star_timeFull":
				flag5 = flag4;
				break;
			case "star_zapsEmpty":
				flag5 = !flag2;
				break;
			case "star_completionEmpty":
				flag5 = !flag3;
				break;
			case "star_timeEmpty":
				flag5 = !flag4;
				break;
			}
			if (!flag5)
			{
				if (array.Length != 1)
				{
					UnityEngine.Object.DestroyImmediate(sprite.gameObject);
					ArrayHelper.RemoveAt(ref array, i--);
				}
				else
				{
					sprite.visible = false;
				}
			}
		}
		animLayer.Sprites = array;
		if (isBonus == 0)
		{
			AnimLayer animLayer2 = anim["txt_level_unlocked"];
			Transform transform2 = SceneHelper.Duplicate(animLayer2.transform);
			transform2.gameObject.name = level.levelName + ":" + transform2.gameObject.name;
			transform2.parent = parent2;
			transform2.localPosition = Vector3.zero;
			transform2.localRotation = Quaternion.identity;
			transform2.localScale = Vector3.one;
			TextField textField = SceneHelper.FastGetComponentInChildren<TextField>(transform2);
			textField.Initialize(anim.Batch);
			textField.text = "NOLOC:" + level.displayText;
			if (level.root.localScale.y < 1f)
			{
				textField.fontSize = (int)((float)textField.fontSize / level.root.localScale.y);
			}
			textField.EnableRendering(enable);
			levelAllLayersEntry.Add(transform2.GetComponent<AnimLayer>());
		}
	}

	private IEnumerator DoLevelSelectUI()
	{
		if (FlurryHelper.Inst.drivenFrom == "Title")
		{
			FlurryHelper.Inst.flurryLogEvent("Funnel_LevelSelectScreen", FlurryHelper.Inst.Paid(), FlurryHelper.Inst.DaysSinceFirstPlay(), FlurryHelper.Inst.DaysSinceLastPlay(), FlurryHelper.Inst.CustomParam("SelectedWorld", FlurryHelper.Inst.selectedWorld));
		}
		if ((bool)levelSelectStuff)
		{
			levelSelectStuff.gameObject.SetActive(true);
			SceneHelper.EnableRenderersRecursively(levelSelectStuff, false);
			yield return null;
			SceneHelper.EnableRenderersRecursively(levelSelectStuff, false);
		}
		if ((bool)animGoToKill)
		{
			UnityEngine.Object.Destroy(animGoToKill);
			animGoToKill = null;
		}
		if (!skipIntroWait)
		{
			yield return WaitTimer.Wait(1f);
		}
		else
		{
			skipIntroWait = false;
		}
		if (onLevelSelectShow != null)
		{
			onLevelSelectShow();
		}
		starLockedTaps = 0;
		gearLockedTaps = 0;
		bool loadedLevel = false;
		bool resetWholeMenu = false;
		bool wasPurchased = Purchase.Inst.IsPreviouslyPurchased();
		if ((bool)levelSelectFlashPrefab)
		{
			if (VignetteFX.torn)
			{
				VignetteFX.torn = false;
				while (VignetteFX.RefCount > 0)
				{
					VignetteFX.Enable(false);
				}
				if (VignetteFX.RefCount == 0)
				{
					while (VignetteFX.IsShowingEffects)
					{
						yield return null;
					}
				}
				VignetteFX.Enable(true);
				VignetteFX.Enable(false);
				if (VignetteFX.RefCount == 0)
				{
					while (VignetteFX.IsShowingEffects)
					{
						yield return null;
					}
				}
			}
			VignetteFX.Enable(true);
			Anim anim = SceneHelper.Duplicate(levelSelectFlashPrefab);
			yield return null;
			Dictionary<TubeFX, float> maxTubeRatios = new Dictionary<TubeFX, float>();
			WorldMapLevelNode[] levels = root.GetComponentsInChildren<WorldMapLevelNode>();
			List<AnimLayer> levelButtonLayers = new List<AnimLayer>();
			List<Transform> levelMovers = new List<Transform>();
			List<AnimLayer>[] levelAllLayers = new List<AnimLayer>[levels.Length];
			for (int i = 0; i < levels.Length; i++)
			{
				levelAllLayers[i] = new List<AnimLayer>();
			}
			int levelIndex = -1;
			WorldMapLevelNode[] array = levels;
			foreach (WorldMapLevelNode level in array)
			{
				levelIndex++;
				TwoDeeFX twoDFX = SceneHelper.SearchUpwardsFor<TwoDeeFX>(level.root);
				float canvasWidth = anim.Batch.canvasWidth;
				float canvasHeight = twoDFX.minCanvas.y * canvasWidth / twoDFX.minCanvas.x;
				float canvasHeightMax = twoDFX.maxCanvas.y * canvasWidth / twoDFX.maxCanvas.x;
				GameObject mover = new GameObject(level.displayText + " mover");
				Transform parent = mover.transform;
				levelMovers.Add(parent);
				GameObject mover2 = new GameObject(level.displayText + " mover2");
				Transform parent2 = mover2.transform;
				GameObject mover3 = new GameObject(level.displayText + " mover3");
				Transform parent3 = mover3.transform;
				string theme = ((level.themeOverride.Length == 0) ? worldId : level.themeOverride);
				bool unlocked = PortCompat.AllLevelsUnlocked || GameStatus.Inst.IsLevelReached(level.levelName);
				if (!unlocked)
				{
					theme = "locked";
				}
				if (unlocked)
				{
					TubeFX tube = SceneHelper.SearchUpwardsFor<TubeFX>(level.root);
					if ((bool)tube)
					{
						if (maxTubeRatios.ContainsKey(tube))
						{
							maxTubeRatios[tube] = MathUtil.Max(maxTubeRatios[tube], level.tubeRatio);
						}
						else
						{
							maxTubeRatios.Add(tube, level.tubeRatio);
						}
					}
				}
				LevelStatusData lsd = GameStatusData.Inst.GetExistingLevelStatus(LevelDatabase.GetSceneName(level.levelName));
				LevelData levelData = LevelDatabase.Inst[level.levelName];
				level.worldSet_locked = !unlocked;
				level.worldSet_levelData = levelData;
				level.worldSet_lsd = lsd;
				int isBonus = level.isBonus;
				AnimLayer btn = anim[(isBonus == 0) ? "level_panel" : "bonus_panel"];
				Transform trans = SceneHelper.Duplicate(btn.transform);
				trans.gameObject.name = level.levelName + ":panel";
				parent.parent = btn.transform.parent;
				parent.localPosition = twoDFX.TransformPoint2D(level.root.position, canvasWidth, canvasHeight, (canvasHeight - anim.Batch.canvasHeight) * 0.5f);
				parent.localScale = Vector3.one;
				parent2.parent = btn.transform.parent;
				parent2.localPosition = twoDFX.TransformPoint2D(level.root.position, canvasWidth, canvasHeight, (canvasHeight - anim.Batch.canvasHeight) * 0.5f) + new Vector2(-5f, 2f);
				parent2.localScale = Vector3.one;
				parent3.parent = btn.transform.parent;
				parent3.localPosition = twoDFX.TransformPoint2D(level.root.position, canvasWidth, canvasHeight, (canvasHeight - anim.Batch.canvasHeight) * 0.5f) + new Vector2(20f, 6f);
				parent3.localScale = Vector3.one;
				trans.parent = parent;
				trans.localPosition = Vector3.zero;
				trans.localRotation = Quaternion.identity;
				trans.localScale = Vector3.one;
				btn = trans.GetComponent<AnimLayer>();
				btn.Initialize();
				levelButtonLayers.Add(btn);
				levelAllLayers[levelIndex].Add(btn);
				Sprite[] sprites = btn.Sprites;
				for (int k = 0; k < sprites.Length; k++)
				{
					Sprite sprite = sprites[k];
					if (sprite.gameObject.name != theme)
					{
						if (sprites.Length != 1)
						{
							UnityEngine.Object.DestroyImmediate(sprite.gameObject);
							ArrayHelper.RemoveAt(ref sprites, k--);
						}
						else
						{
							sprite.visible = false;
						}
						continue;
					}
					switch (isBonus)
					{
					case 1:
						if (unlocked)
						{
							sprite.modColor = new Color(1f, 1f, 0.75f, 1f);
						}
						else
						{
							sprite.modColor = new Color(0.875f, 0.725f, 0.48749998f, 1f);
						}
						break;
					case 2:
						if (unlocked)
						{
							sprite.modColor = new Color(1f, 0.75f, 1f, 1f);
						}
						else
						{
							sprite.modColor = new Color(0.875f, 0.54375005f, 0.65f, 1f);
						}
						break;
					default:
						if (!unlocked)
						{
							sprite.modColor = new Color(0.875f, 0.725f, 0.65f, 1f);
						}
						break;
					}
				}
				btn.Sprites = sprites;
				if (!wasPurchased && (levelData == null || !levelData.isFree) && levelData != null)
				{
					AddUnlockedSpritesAndText(anim, isBonus, lsd, parent, level, levelAllLayers[levelIndex], false, parent2);
					AnimLayer btn2 = anim["banner_gear"];
					Transform trans2 = SceneHelper.Duplicate(btn2.transform);
					trans2.gameObject.name = level.levelName + ":" + trans2.gameObject.name;
					trans2.parent = parent;
					trans2.localPosition = Vector3.zero;
					trans2.localRotation = Quaternion.identity;
					trans2.localScale = Vector3.one;
					btn2 = trans2.GetComponent<AnimLayer>();
					levelAllLayers[levelIndex].Add(btn2);
					if (!unlocked)
					{
						btn2.Initialize();
						btn2.KeySprite.modColor = new Color(0.875f, 0.725f, 0.65f, 0.5f);
					}
					AnimLayer txt = anim["txt_needs"];
					Transform trans3 = SceneHelper.Duplicate(txt.transform);
					trans3.gameObject.name = level.levelName + ":" + trans3.gameObject.name;
					trans3.parent = parent;
					trans3.localPosition = Vector3.zero;
					trans3.localRotation = Quaternion.identity;
					trans3.localScale = Vector3.one;
					TextField ktf = SceneHelper.FastGetComponentInChildren<TextField>(trans3);
					ktf.Initialize(anim.Batch);
					if (level.root.localScale.y < 1f)
					{
						ktf.fontSize = (int)((float)ktf.fontSize / level.root.localScale.y);
					}
					if (!unlocked)
					{
						ktf.modColor = new Color(0.875f, 0.725f, 0.65f, 0.5f);
					}
					levelAllLayers[levelIndex].Add(trans3.GetComponent<AnimLayer>());
					AnimLayer txt2 = anim["txt_starNum"];
					Transform trans4 = SceneHelper.Duplicate(txt2.transform);
					trans4.gameObject.name = level.levelName + ":" + trans4.gameObject.name;
					trans4.parent = parent3;
					trans4.localPosition = Vector3.zero;
					trans4.localRotation = Quaternion.identity;
					trans4.localScale = Vector3.one;
					TextField ktf2 = SceneHelper.FastGetComponentInChildren<TextField>(trans4);
					ktf2.Initialize(anim.Batch);
					ktf2.text = "NOLOC:" + Text.Inst["FULL_GAME"];
					ktf2.fontSize -= 8;
					if (level.root.localScale.y < 1f)
					{
						ktf2.fontSize = (int)((float)ktf2.fontSize / level.root.localScale.y);
					}
					if (!unlocked)
					{
						ktf2.modColor = new Color(0.875f, 0.725f, 0.65f, 0.5f);
					}
					levelAllLayers[levelIndex].Add(trans4.GetComponent<AnimLayer>());
				}
				else if (levelData != null && levelData.starsRequired > 0 && (lsd == null || !lsd.removedBanner) && !PortCompat.AllLevelsUnlocked)
				{
					AddUnlockedSpritesAndText(anim, isBonus, lsd, parent, level, levelAllLayers[levelIndex], false, parent2);
					AnimLayer btn3 = anim["banner_star"];
					Transform trans5 = SceneHelper.Duplicate(btn3.transform);
					trans5.gameObject.name = level.levelName + ":" + trans5.gameObject.name;
					trans5.parent = parent;
					trans5.localPosition = Vector3.zero;
					trans5.localRotation = Quaternion.identity;
					trans5.localScale = Vector3.one;
					btn3 = trans5.GetComponent<AnimLayer>();
					levelAllLayers[levelIndex].Add(btn3);
					if (!unlocked)
					{
						btn3.Initialize();
						btn3.KeySprite.modColor = new Color(0.875f, 0.725f, 0.65f, 0.5f);
					}
					AnimLayer btn4 = anim["icon_star"];
					Transform trans6 = SceneHelper.Duplicate(btn4.transform);
					trans6.gameObject.name = level.levelName + ":" + trans6.gameObject.name;
					trans6.parent = parent;
					trans6.localPosition = Vector3.zero;
					trans6.localRotation = Quaternion.identity;
					trans6.localScale = Vector3.one;
					btn4 = trans6.GetComponent<AnimLayer>();
					levelAllLayers[levelIndex].Add(btn4);
					if (!unlocked)
					{
						btn4.Initialize();
						btn4.KeySprite.modColor = new Color(0.875f, 0.725f, 0.65f, 0.5f);
					}
					AnimLayer txt3 = anim["txt_needs"];
					Transform trans7 = SceneHelper.Duplicate(txt3.transform);
					trans7.gameObject.name = level.levelName + ":" + trans7.gameObject.name;
					trans7.parent = parent;
					trans7.localPosition = Vector3.zero;
					trans7.localRotation = Quaternion.identity;
					trans7.localScale = Vector3.one;
					TextField ktf3 = SceneHelper.FastGetComponentInChildren<TextField>(trans7);
					ktf3.Initialize(anim.Batch);
					if (level.root.localScale.y < 1f)
					{
						ktf3.fontSize = (int)((float)ktf3.fontSize / level.root.localScale.y);
					}
					if (!unlocked)
					{
						ktf3.modColor = new Color(0.875f, 0.725f, 0.65f, 0.5f);
					}
					levelAllLayers[levelIndex].Add(trans7.GetComponent<AnimLayer>());
					AnimLayer txt4 = anim["txt_starNum"];
					Transform trans8 = SceneHelper.Duplicate(txt4.transform);
					trans8.gameObject.name = level.levelName + ":" + trans8.gameObject.name;
					trans8.parent = parent;
					trans8.localPosition = Vector3.zero;
					trans8.localRotation = Quaternion.identity;
					trans8.localScale = Vector3.one;
					TextField ktf4 = SceneHelper.FastGetComponentInChildren<TextField>(trans8);
					ktf4.Initialize(anim.Batch);
					ktf4.text = "NOLOC:" + levelData.starsRequired;
					if (level.root.localScale.y < 1f)
					{
						ktf4.fontSize = (int)((float)ktf4.fontSize / level.root.localScale.y);
					}
					if (!unlocked)
					{
						ktf4.modColor = new Color(0.875f, 0.725f, 0.65f, 0.5f);
					}
					levelAllLayers[levelIndex].Add(trans8.GetComponent<AnimLayer>());
				}
				else if (levelData != null && levelData.gearCost > 0 && (lsd == null || !lsd.removedBanner) && !PortCompat.AllLevelsUnlocked)
				{
					AddUnlockedSpritesAndText(anim, isBonus, lsd, parent, level, levelAllLayers[levelIndex], false, parent2);
					AnimLayer btn5 = anim["banner_gear"];
					Transform trans9 = SceneHelper.Duplicate(btn5.transform);
					trans9.gameObject.name = level.levelName + ":" + trans9.gameObject.name;
					trans9.parent = parent;
					trans9.localPosition = Vector3.zero;
					trans9.localRotation = Quaternion.identity;
					trans9.localScale = Vector3.one;
					btn5 = trans9.GetComponent<AnimLayer>();
					levelAllLayers[levelIndex].Add(btn5);
					if (!unlocked)
					{
						btn5.Initialize();
						btn5.KeySprite.modColor = new Color(0.875f, 0.725f, 0.65f, 0.5f);
					}
					AnimLayer btn6 = anim["icon_gear"];
					Transform trans10 = SceneHelper.Duplicate(btn6.transform);
					trans10.gameObject.name = level.levelName + ":" + trans10.gameObject.name;
					trans10.parent = parent;
					trans10.localPosition = Vector3.zero;
					trans10.localRotation = Quaternion.identity;
					trans10.localScale = Vector3.one;
					btn6 = trans10.GetComponent<AnimLayer>();
					levelAllLayers[levelIndex].Add(btn6);
					if (!unlocked)
					{
						btn6.Initialize();
						btn6.KeySprite.modColor = new Color(0.875f, 0.725f, 0.65f, 0.5f);
					}
					AnimLayer txt5 = anim["txt_cost"];
					Transform trans11 = SceneHelper.Duplicate(txt5.transform);
					trans11.gameObject.name = level.levelName + ":" + trans11.gameObject.name;
					trans11.parent = parent;
					trans11.localPosition = Vector3.zero;
					trans11.localRotation = Quaternion.identity;
					trans11.localScale = Vector3.one;
					TextField ktf5 = SceneHelper.FastGetComponentInChildren<TextField>(trans11);
					ktf5.Initialize(anim.Batch);
					if (level.root.localScale.y < 1f)
					{
						ktf5.fontSize = (int)((float)ktf5.fontSize / level.root.localScale.y);
					}
					if (!unlocked)
					{
						ktf5.modColor = new Color(0.875f, 0.725f, 0.65f, 0.5f);
					}
					levelAllLayers[levelIndex].Add(trans11.GetComponent<AnimLayer>());
					AnimLayer txt6 = anim["txt_gearNum"];
					Transform trans12 = SceneHelper.Duplicate(txt6.transform);
					trans12.gameObject.name = level.levelName + ":" + trans12.gameObject.name;
					trans12.parent = parent;
					trans12.localPosition = Vector3.zero;
					trans12.localRotation = Quaternion.identity;
					trans12.localScale = Vector3.one;
					TextField ktf6 = SceneHelper.FastGetComponentInChildren<TextField>(trans12);
					ktf6.Initialize(anim.Batch);
					ktf6.text = "NOLOC:" + levelData.gearCost;
					if (level.root.localScale.y < 1f)
					{
						ktf6.fontSize = (int)((float)ktf6.fontSize / level.root.localScale.y);
					}
					if (!unlocked)
					{
						ktf6.modColor = new Color(0.875f, 0.725f, 0.65f, 0.5f);
					}
					levelAllLayers[levelIndex].Add(trans12.GetComponent<AnimLayer>());
				}
				else if (unlocked)
				{
					AddUnlockedSpritesAndText(anim, isBonus, lsd, parent, level, levelAllLayers[levelIndex], true, parent2);
				}
				else if (isBonus == 0)
				{
					AnimLayer txt7 = anim["txt_level_unlocked"];
					Transform trans13 = SceneHelper.Duplicate(txt7.transform);
					trans13.gameObject.name = level.levelName + ":" + trans13.gameObject.name;
					trans13.parent = parent2;
					trans13.localPosition = Vector3.zero;
					trans13.localRotation = Quaternion.identity;
					trans13.localScale = Vector3.one;
					TextField ktf7 = SceneHelper.FastGetComponentInChildren<TextField>(trans13);
					ktf7.Initialize(anim.Batch);
					ktf7.text = "NOLOC:" + level.displayText;
					if (level.root.localScale.y < 1f)
					{
						ktf7.fontSize = (int)((float)ktf7.fontSize / level.root.localScale.y);
					}
					ktf7.modColor = new Color(ktf7.modColor.r, ktf7.modColor.g, ktf7.modColor.b, ktf7.modColor.a * 0.25f);
					levelAllLayers[levelIndex].Add(trans13.GetComponent<AnimLayer>());
				}
				if (unlocked && (lsd == null || !lsd.completed))
				{
					foreach (AnimLayer layer in levelAllLayers[levelIndex])
					{
						if (!layer.name.Contains("banner"))
						{
							layer.OverlayLoop(1, 0f, 1, 0f, 0.25f);
						}
					}
				}
				RescaleScreenFX rescaler = SceneHelper.SearchUpwardsFor<RescaleScreenFX>(parent);
				rescaler.xAnchor = RescaleScreenFX.XAnchor.Center;
				rescaler.yAnchor = RescaleScreenFX.YAnchor.Center;
				rescaler.maxFactor = 32f;
				rescaler.minCanvas = new Vector2(canvasWidth, canvasHeightMax);
				rescaler.MarkDirty();
			}
			foreach (KeyValuePair<TubeFX, float> kvp in maxTubeRatios)
			{
				kvp.Key.SetGlowRatio(kvp.Value);
			}
			maxTubeRatios = null;
			int defaultIndex = -1;
			int prevLevelIndex = -1;
			int justClickedLevelIndex = -1;
			int currentLevelIndex = -1;
			int bestStarsAvailable = 0;
			int bestGearCost = 0;
			levelIndex = -1;
			WorldMapLevelNode[] array2 = levels;
			foreach (WorldMapLevelNode level2 in array2)
			{
				levelIndex++;
				bool unlocked2 = PortCompat.AllLevelsUnlocked || GameStatus.Inst.IsLevelReached(level2.levelName);
				if (MetagameHelper.loadedLevelName == level2.levelName)
				{
					if (MetagameHelper.Inst.Status == MetagameHelper.FlowStatus.Gameplay)
					{
						currentLevelIndex = levelIndex;
					}
					else
					{
						prevLevelIndex = levelIndex;
					}
				}
				if (!unlocked2)
				{
					continue;
				}
				LevelStatusData lsd2 = GameStatusData.Inst.GetExistingLevelStatus(LevelDatabase.GetSceneName(level2.levelName));
				LevelData levelData2 = LevelDatabase.Inst[level2.levelName];
				if (levelData2 == null || !GameStatus.Inst || (GameStatus.Inst.gearCount >= levelData2.gearCost && GameStatus.Inst.starCount >= levelData2.starsRequired))
				{
					int isBonus2 = level2.isBonus;
					int completionStarsAvailable = ((lsd2 == null || !lsd2.completed) ? 3 : 0);
					int collectionStarsAvailable = ((isBonus2 == 0 && (lsd2 == null || !lsd2.collected)) ? 1 : 0);
					int speedStarsAvailable = ((isBonus2 == 0 && (lsd2 == null || !lsd2.speeded)) ? 1 : 0);
					int starsAvailable = completionStarsAvailable + collectionStarsAvailable + speedStarsAvailable;
					if (starsAvailable > bestStarsAvailable || (defaultIndex == -1 && isBonus2 == 0) || (defaultIndex == -1 && currentLevelIndex == levelIndex && starsAvailable == bestStarsAvailable) || (isBonus2 != 0 && starsAvailable == bestStarsAvailable && levelData2 != null && levelData2.gearCost < bestGearCost))
					{
						bestStarsAvailable = starsAvailable;
						bestGearCost = ((levelData2 != null) ? levelData2.gearCost : 0);
						defaultIndex = levelIndex;
					}
				}
			}
			if (prevLevelIndex == -1)
			{
				string prevLevelName = ScopedPrefs.GetString("LastLevelPlayed");
				if (prevLevelName != string.Empty && prevLevelName != null)
				{
					levelIndex = -1;
					WorldMapLevelNode[] array3 = levels;
					foreach (WorldMapLevelNode level3 in array3)
					{
						levelIndex++;
						if (level3.levelName == prevLevelName)
						{
							prevLevelIndex = levelIndex;
							break;
						}
					}
				}
			}
			IndicateIcon((defaultIndex >= 0) ? levelAllLayers[defaultIndex][0] : anim["btn_back"], 0.75f);
			anim["btn_buyFullGame"].EnableRendering(!wasPurchased);
			anim["icon_buyFullGame"].EnableRendering(!wasPurchased);
			anim["level_panel"].EnableRendering(false);
			anim["bonus_panel"].EnableRendering(false);
			anim["txt_level_unlocked"].EnableRendering(false);
			anim["banner_star"].EnableRendering(false);
			anim["icon_star"].EnableRendering(false);
			anim["txt_needs"].EnableRendering(false);
			anim["txt_starNum"].EnableRendering(false);
			anim["level_stars"].EnableRendering(false);
			anim["bonus_star"].EnableRendering(false);
			anim["banner_gear"].EnableRendering(false);
			anim["icon_gear"].EnableRendering(false);
			anim["txt_cost"].EnableRendering(false);
			anim["txt_gearNum"].EnableRendering(false);
			anim["txt_title"].KeyTextField.text = "NOLOC:" + Text.Inst[worldId];
			anim["txt_totalGearNum"].KeyTextField.text = "NOLOC:" + (GameStatus.Inst ? GameStatus.Inst.gearCount : 0);
			anim["txt_totalStarNum"].KeyTextField.text = "NOLOC:" + (GameStatus.Inst ? GameStatus.Inst.starCount : 0);
			anim.Batch.Reinitialize();
			UIButtonInfo btn_back = new UIButtonInfo(anim["btn_back"], 4, 5, 0.5f, 0.5f, 0.1f, 0.1f);
			UIButtonInfo btn_buyFullGame = new UIButtonInfo(anim["btn_buyFullGame"], 4, 5, 0.5f, 0.5f, 0.1f, 0.1f);
			UIButtonInfo[] nonLevelButtons = new UIButtonInfo[2] { btn_back, btn_buyFullGame };
			UIButtonInfo[] levelButtons = new UIButtonInfo[levelButtonLayers.Count];
			for (int n = 0; n < levelButtons.Length; n++)
			{
				if (!levels[n].worldSet_locked)
				{
					levelButtons[n] = new UIButtonInfo(levelButtonLayers[n], 4, 5, 0.5f, 0.5f, 0.1f, 0.1f);
					levelButtons[n].collisionSprite = levelButtonLayers[n].FindSprite("level_panel");
					if (!levelButtons[n].collisionSprite)
					{
						levelButtons[n].collisionSprite = levelButtonLayers[n].FindSprite("bonus_panel");
					}
				}
				else
				{
					levelButtons[n] = new UIButtonInfo(null, 4, 5, 0.5f, 0.5f, 0.1f, 0.1f);
				}
			}
			UIButtonInfo[] buttons = new UIButtonInfo[nonLevelButtons.Length + levelButtons.Length];
			Array.Copy(nonLevelButtons, 0, buttons, 0, nonLevelButtons.Length);
			Array.Copy(levelButtons, 0, buttons, nonLevelButtons.Length, levelButtons.Length);
			SelectableButtonInfo select_btn_back = btn_back.CreateSelectableInfo();
			SelectableButtonInfo select_btn_buyFullGame = btn_buyFullGame.CreateSelectableInfo();
			SelectableButtonInfo[] nonLevelSelectableButtonInfo = new SelectableButtonInfo[2] { select_btn_back, select_btn_buyFullGame };
			SelectableButtonInfo[] levelSelectableButtonInfo = new SelectableButtonInfo[levelButtons.Length];
			for (int num = 0; num < levelButtons.Length; num++)
			{
				levelSelectableButtonInfo[num] = levelButtons[num].CreateSelectableInfo();
			}
			SelectableButtonInfo[] selectInfos = new SelectableButtonInfo[nonLevelSelectableButtonInfo.Length + levelSelectableButtonInfo.Length];
			Array.Copy(nonLevelSelectableButtonInfo, 0, selectInfos, 0, nonLevelSelectableButtonInfo.Length);
			Array.Copy(levelSelectableButtonInfo, 0, selectInfos, nonLevelSelectableButtonInfo.Length, levelSelectableButtonInfo.Length);
			SelectableButtonInfo.AutoConnectSelectables(selectInfos);
			UIButtonInfo[] array4 = buttons;
			foreach (UIButtonInfo button in array4)
			{
				button.onPressStarted = (Delegates.Action)Delegate.Combine(button.onPressStarted, (Delegates.Action)(() =>
				{
					Jukebox.Inst.PlaySFX("SFX_CS_ButtonDown");
				}));
				button.onPressPaused = (Delegates.Action)Delegate.Combine(button.onPressPaused, (Delegates.Action)(() =>
				{
					Jukebox.Inst.PlaySFX("SFX_CS_ButtonLetgo");
				}));
				if (button != btn_back)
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
			anim.PlayTrack(0, 1f, LoopType.Clamp);
			yield return null;
			yield return WaitTimer.Wait(0.41415927f);
			int curOrPrevLevelIndex = currentLevelIndex;
			if (curOrPrevLevelIndex == -1)
			{
				curOrPrevLevelIndex = prevLevelIndex;
			}
			if (curOrPrevLevelIndex != -1)
			{
				WorldMapLevelNode level4 = levels[curOrPrevLevelIndex];
				if ((bool)worldMapSequence)
				{
					if (worldMapSequence.worldMapCordy == null)
					{
						worldMapSequence.worldMapCordy = SceneHelper.Duplicate(worldMapSequence.worldMapCordyPrefab);
					}
					if ((bool)worldMapSequence.worldMapCordy)
					{
						Transform t = worldMapSequence.worldMapCordy.Root;
						Vector3 localPosition = t.localPosition;
						Quaternion localRotation = t.localRotation;
						Vector3 localScale = t.localScale;
						t.parent = level4.root;
						t.localPosition = localPosition;
						t.localRotation = localRotation;
						t.localScale = localScale;
						if ((bool)Camera.main)
						{
							t.position += Camera.main.ViewportPointToRay(Camera.main.WorldToViewportPoint(t.position)).direction * -1f;
						}
						if (currentLevelIndex == -1)
						{
							if (UnityEngine.Random.value < 0.5f)
							{
								worldMapSequence.worldMapCordy.Player.BlendTo("dance3");
							}
							else
							{
								worldMapSequence.worldMapCordy.Player.BlendTo((!(UnityEngine.Random.value < 0.5f)) ? "dance1" : "dance2");
							}
						}
						else if (UnityEngine.Random.value < 0.1f)
						{
							worldMapSequence.worldMapCordy.Player.BlendTo("dance5");
						}
						else
						{
							MoveState moveState = (MoveState)worldMapSequence.worldMapCordy.Player.GetAnimation("Move");
							worldMapSequence.worldMapCordy.Player.BlendTo(moveState);
							moveState.speed = 2.5f;
						}
						int focusIndex = justClickedLevelIndex;
						if (focusIndex == -1)
						{
							focusIndex = defaultIndex;
						}
						if (focusIndex != -1 && focusIndex != curOrPrevLevelIndex)
						{
							MiniCordyLookAt(focusIndex, currentLevelIndex == -1, levels, levelAllLayers, t);
						}
					}
				}
			}
			if ((bool)worldMapSequence && (bool)worldMapSequence.bullyIconPrefab && Purchase.InstExists && Purchase.Inst.IsPreviouslyPurchased())
			{
				WorldMapLevelNode[] array5 = levels;
				foreach (WorldMapLevelNode level5 in array5)
				{
					if (level5.worldSet_locked)
					{
						continue;
					}
					LevelData levelData3 = LevelDatabase.Inst[level5.levelName];
					if (levelData3 == null)
					{
						continue;
					}
					string SceneName = levelData3.sceneName;
					LevelStatusData lsd3 = GameStatusData.Inst.GetExistingLevelStatus(levelData3.sceneName);
					if (lsd3 != null && lsd3.completed && LiveOps.CheckTag(SceneName, "arena") != -1 && Array.IndexOf(lsd3.tagStars, LiveOps.GetActiveTagID(SceneName, "arena")) == -1)
					{
						Transform trans14 = SceneHelper.Duplicate(worldMapSequence.bullyIconPrefab);
						if (tempIcons == null)
						{
							tempIcons = new List<Transform>();
						}
						trans14.parent = level5.root;
						trans14.localPosition = worldMapSequence.bullyIconPrefab.localPosition;
						trans14.localRotation = worldMapSequence.bullyIconPrefab.localRotation;
						trans14.localScale = worldMapSequence.bullyIconPrefab.localScale;
						trans14.parent = trans14.parent.parent;
						tempIcons.Add(trans14);
					}
				}
			}
			if ((bool)levelSelectStuff)
			{
				SceneHelper.EnableRenderersRecursively(levelSelectStuff, true);
			}
			SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, (defaultIndex == -1) ? null : levelSelectableButtonInfo[defaultIndex]);
			ChainOfCommand.Callback touchCb = UIButtonInfo.MakeTouchCallback(buttons);
			InputMgr.Inst.onTouchBegin.Subscribe(touchCb, 19995, string.Empty);
			while (isActive && !loadedLevel && !resetWholeMenu)
			{
				if (ButtonMgr.Inst.cancelButton.IsJustPressed || WorldMapSequence.forceAutoRotateQueuedIndex != 0)
				{
					btn_back.clicked = true;
					yield return UpdateMgr.Inst.StartSequence(null, btn_back.DoFakePress(), SequenceType.RealTime, true);
				}
				if (btn_back.clicked)
				{
					break;
				}
				if (btn_buyFullGame.clicked)
				{
					btn_buyFullGame.clicked = false;
					FlurryHelper.Inst.flurryLogEvent("FullGame_LevelMenu_Select", FlurryHelper.Inst.FirstTime(), FlurryHelper.Inst.DaysSinceFirstPlay(), FlurryHelper.Inst.DaysSinceLastPlay(), FlurryHelper.Inst.MaxLevelUnlocked(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.TotalStars(), FlurryHelper.Inst.LastLoadedLevelName());
					InputMgr.Inst.onTouchBegin.Unsubscribe(touchCb);
					SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
					bool purchased = Purchase.Inst.IsPreviouslyPurchased();
					bool isDone = false;
					Delegates.Action<bool> OnResult = (bool aresult) =>
					{
						isDone = true;
					};
					Purchase.Inst.BuyFullGame(false, OnResult);
					while (!isDone)
					{
						yield return null;
					}
					FlurryHelper.Inst.flurryLogEvent((purchased == Purchase.Inst.IsPreviouslyPurchased()) ? "FullGame_LevelMenu_Cancel" : "FullGame_LevelMenu_Confirm", FlurryHelper.Inst.FirstTime(), FlurryHelper.Inst.DaysSinceFirstPlay(), FlurryHelper.Inst.DaysSinceLastPlay(), FlurryHelper.Inst.MaxLevelUnlocked(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.TotalStars(), FlurryHelper.Inst.LastLoadedLevelName());
					purchased = Purchase.Inst.IsPreviouslyPurchased();
					btn_buyFullGame.layer.EnableRendering(!purchased);
					anim["icon_buyFullGame"].EnableRendering(!purchased);
					SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, (!purchased) ? select_btn_buyFullGame : ((defaultIndex == -1) ? null : levelSelectableButtonInfo[defaultIndex]));
					InputMgr.Inst.onTouchBegin.Subscribe(touchCb, 19995, string.Empty);
				}
				if (wasPurchased != Purchase.Inst.IsPreviouslyPurchased())
				{
					resetWholeMenu = true;
					break;
				}
				for (int i2 = 0; i2 < levelButtons.Length; i2++)
				{
					UIButtonInfo button2 = levelButtons[i2];
					if (!button2.clicked)
					{
						continue;
					}
					button2.clicked = false;
					if (i2 >= levels.Length)
					{
						continue;
					}
					WorldMapLevelNode level6 = levels[i2];
					if (level6.worldSet_locked)
					{
						continue;
					}
					LevelData levelData4 = LevelDatabase.Inst[levels[i2].levelName];
					if (levelData4 == null)
					{
						continue;
					}
					if (!wasPurchased && !levelData4.isFree)
					{
						if (i2 != prevLevelIndex)
						{
							MiniCordyLookAt(i2, false, levels, levelAllLayers, null);
						}
						wasPurchased = Purchase.Inst.IsPreviouslyPurchased();
						if (!wasPurchased)
						{
							FlurryHelper.Inst.flurryLogEvent("FullGame_HardUpsell_Select", FlurryHelper.Inst.FirstTime(), FlurryHelper.Inst.DaysSinceFirstPlay(), FlurryHelper.Inst.DaysSinceLastPlay(), FlurryHelper.Inst.MaxLevelUnlocked(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.TotalStars(), FlurryHelper.Inst.LastLoadedLevelName());
							InputMgr.Inst.onTouchBegin.Unsubscribe(touchCb);
							SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
							bool isDone2 = false;
							Delegates.Action<bool> OnResult2 = (bool aresult) =>
							{
								isDone2 = true;
							};
							Purchase.Inst.BuyFullGame(false, OnResult2);
							while (!isDone2)
							{
								yield return null;
							}
							FlurryHelper.Inst.flurryLogEvent((wasPurchased == Purchase.Inst.IsPreviouslyPurchased()) ? "FullGame_HardUpsell_Cancel" : "FullGame_HardUpsell_Confirm", FlurryHelper.Inst.FirstTime(), FlurryHelper.Inst.DaysSinceFirstPlay(), FlurryHelper.Inst.DaysSinceLastPlay(), FlurryHelper.Inst.MaxLevelUnlocked(), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.TotalStars(), FlurryHelper.Inst.LastLoadedLevelName());
							wasPurchased = Purchase.Inst.IsPreviouslyPurchased();
							if (!wasPurchased)
							{
								SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, (defaultIndex == -1) ? null : levelSelectableButtonInfo[defaultIndex]);
								InputMgr.Inst.onTouchBegin.Subscribe(touchCb, 19995, string.Empty);
								continue;
							}
						}
						resetWholeMenu = true;
						break;
					}
					if (levelData4.gearCost > 0 || levelData4.starsRequired > 0)
					{
						LevelStatusData lsd4 = GameStatusData.Inst.GetOrCreateLevelStatus(levelData4.sceneName);
						if (lsd4 != null && !lsd4.removedBanner)
						{
							if (levelData4.gearCost > 0 && !PortCompat.AllLevelsUnlocked)
							{
								AnimLayer.OverlayInfo overlayInfo = null;
								int gearCount = (GameStatus.Inst ? GameStatus.Inst.gearCount : 0);
								if (gearCount < levelData4.gearCost)
								{
									yield return WaitTimer.Wait(0.2f);
									for (int j2 = 0; j2 < 2; j2++)
									{
										overlayInfo = anim["icon_gears"].OverlayPlay(1);
										overlayInfo = anim["panel_gears"].OverlayPlay(1);
										overlayInfo = anim["txt_totalGearNum"].OverlayPlay(1);
										foreach (AnimLayer layer2 in levelAllLayers[i2])
										{
											if (!layer2.name.Contains("panel"))
											{
												overlayInfo = layer2.OverlayPlay(1);
											}
										}
										if (overlayInfo != null)
										{
											while (!overlayInfo.done)
											{
												yield return null;
											}
										}
									}
									if (++gearLockedTaps >= 2)
									{
										gearLockedTaps = 0;
										yield return UpdateMgr.Inst.StartSequence(base.gameObject, DoAlert("needGearsTitle", "needGearsDescription", levelData4.gearCost - gearCount, "ok", touchCb, selectInfos, levelSelectableButtonInfo[i2]), SequenceType.RealTime, true);
									}
									continue;
								}
								if (i2 != prevLevelIndex)
								{
									MiniCordyLookAt(i2, false, levels, levelAllLayers, null);
								}
								overlayInfo = anim["icon_gears"].OverlayPlay(1);
								overlayInfo = anim["panel_gears"].OverlayPlay(1);
								overlayInfo = anim["txt_totalGearNum"].OverlayPlay(1);
								foreach (AnimLayer layer3 in levelAllLayers[i2])
								{
									overlayInfo = layer3.OverlayPlay(3);
								}
								if (overlayInfo != null)
								{
									while (!overlayInfo.done)
									{
										yield return null;
									}
								}
								GameStatus.Inst.EarnGear(-levelData4.gearCost);
								Purchase.Inst.EarnGears(-levelData4.gearCost, true, true, true, true);
								lsd4.removedBanner = true;
								GameStatusData.Inst.Save();
								Purchase.Inst.Save();
								foreach (AnimLayer layer4 in levelAllLayers[i2])
								{
									if (layer4.name.Contains("banner") || layer4.name.Contains("gear") || layer4.name.Contains("icon") || layer4.name.Contains("Num") || layer4.name.Contains("cost") || layer4.name.Contains("needs"))
									{
										layer4.RemoveOverlays();
										layer4.EnableRendering(false);
										Sprite[] sprites2 = layer4.Sprites;
										foreach (Sprite sprite2 in sprites2)
										{
											sprite2.dirty = true;
										}
									}
								}
								foreach (AnimLayer layer5 in levelAllLayers[i2])
								{
									if (layer5.name.Contains("bonus_star") || layer5.name.Contains("level_stars") || layer5.name.Contains("txt_level_unlocked"))
									{
										layer5.EnableRendering(true);
										layer5.OverlayRewind(6);
									}
								}
								int newGearCount = GameStatus.Inst.gearCount;
								TextField tf = anim["txt_totalGearNum"].KeyTextField;
								for (float t2 = 0f; t2 < 0.7f; t2 += RealTime.DeltaTime)
								{
									tf.DrawLocalizedText(((int)MathUtil.Lerp(gearCount, newGearCount, t2 * 1.4285715f)).ToString());
									yield return null;
								}
								tf.DrawLocalizedText(newGearCount.ToString());
								continue;
							}
							if (levelData4.starsRequired > 0 && !PortCompat.AllLevelsUnlocked)
							{
								AnimLayer.OverlayInfo overlayInfo2 = null;
								int starCount = (GameStatus.Inst ? GameStatus.Inst.starCount : 0);
								if (starCount < levelData4.starsRequired)
								{
									yield return WaitTimer.Wait(0.2f);
									for (int j3 = 0; j3 < 2; j3++)
									{
										overlayInfo2 = anim["icon_stars"].OverlayPlay(1);
										overlayInfo2 = anim["panel_stars"].OverlayPlay(1);
										overlayInfo2 = anim["txt_totalStarNum"].OverlayPlay(1);
										foreach (AnimLayer layer6 in levelAllLayers[i2])
										{
											if (!layer6.name.Contains("panel"))
											{
												overlayInfo2 = layer6.OverlayPlay(1);
											}
										}
										if (overlayInfo2 != null)
										{
											while (!overlayInfo2.done)
											{
												yield return null;
											}
										}
									}
									if (++starLockedTaps >= 2)
									{
										starLockedTaps = 0;
										yield return UpdateMgr.Inst.StartSequence(base.gameObject, DoAlert("needStarsTitle", "needStarsDescription", levelData4.starsRequired - starCount, "ok", touchCb, selectInfos, levelSelectableButtonInfo[i2]), SequenceType.RealTime, true);
									}
									continue;
								}
								if (i2 != prevLevelIndex)
								{
									MiniCordyLookAt(i2, false, levels, levelAllLayers, null);
								}
								overlayInfo2 = anim["icon_stars"].OverlayPlay(1);
								overlayInfo2 = anim["panel_stars"].OverlayPlay(1);
								overlayInfo2 = anim["txt_totalStarNum"].OverlayPlay(1);
								foreach (AnimLayer layer7 in levelAllLayers[i2])
								{
									overlayInfo2 = layer7.OverlayPlay(3);
								}
								if (overlayInfo2 != null)
								{
									while (!overlayInfo2.done)
									{
										yield return null;
									}
								}
								lsd4.removedBanner = true;
								GameStatusData.Inst.Save();
								foreach (AnimLayer layer8 in levelAllLayers[i2])
								{
									if (layer8.name.Contains("banner") || layer8.name.Contains("gear") || layer8.name.Contains("icon") || layer8.name.Contains("Num") || layer8.name.Contains("cost") || layer8.name.Contains("needs"))
									{
										layer8.RemoveOverlays();
										layer8.EnableRendering(false);
										Sprite[] sprites3 = layer8.Sprites;
										foreach (Sprite sprite3 in sprites3)
										{
											sprite3.dirty = true;
										}
									}
								}
								foreach (AnimLayer layer9 in levelAllLayers[i2])
								{
									if (layer9.name.Contains("bonus_star") || layer9.name.Contains("level_stars") || layer9.name.Contains("txt_level_unlocked"))
									{
										if (layer9.name.Contains("txt_level_unlocked"))
										{
											string text = layer9.KeyTextField.text;
											layer9.KeyTextField.text = null;
											layer9.KeyTextField.DrawNonLocalizedText(text);
											layer9.KeyTextField.EnableRendering(true);
										}
										layer9.EnableRendering(true);
										layer9.OverlayRewind(6);
									}
								}
								continue;
							}
						}
					}
					if (MetagameHelper.loadedLevelName == levels[i2].levelName && MetagameHelper.Inst.Status == MetagameHelper.FlowStatus.Gameplay)
					{
						SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
						InputMgr.Inst.onTouchBegin.Unsubscribe(touchCb);
						bool resume = false;
						bool restart = false;
						bool cancel = false;
						CoroutineHandle confirm = NewDialog.Choice(callback: (int result) =>
						{
							resume = result == 0;
							restart = result == 1;
							cancel = result == 2;
						}, title: Text.Inst["resumeLevelTitle"], msg: Text.Inst["resumeLevelDescription"], rightLabel: Text.Inst["resumeLevelYes"], middleLabel: Text.Inst["resumeLevelNo"], leftLabel: Text.Inst["resumeLevelCancel"], showIcon: DialogIcon.Alert);
						while (!resume && !restart && !cancel)
						{
							yield return null;
						}
						if (cancel)
						{
							while (!confirm.IsDone)
							{
								yield return null;
							}
							InputMgr.Inst.onTouchBegin.Subscribe(touchCb, 19995, string.Empty);
							SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, levelSelectableButtonInfo[i2]);
							continue;
						}
						if (restart)
						{
							while (!confirm.IsDone)
							{
								yield return null;
							}
							if (FlurryHelper.Inst != null)
							{
								LevelData currentLevelData = MetagameHelper.Inst.GetCurrentLevelData();
								string levelName = ((currentLevelData == null) ? Application.loadedLevelName : currentLevelData.levelName);
								FlurryHelper.Inst.flurryLogEvent("Pause_Restart_" + levelName, FlurryHelper.Inst.FirstTime(), FlurryHelper.Inst.Paid(), FlurryHelper.Inst.DaysSinceFirstPlay(), FlurryHelper.Inst.DaysSinceLastPlay(), FlurryHelper.Inst.MaxLevelUnlocked(), FlurryHelper.Inst.TimesLevelPlayed(levelName), FlurryHelper.Inst.LevelStars(levelName), FlurryHelper.Inst.Zaps(levelName), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.LevelsPlayedThisSession());
							}
						}
						if (resume)
						{
							UnityEngine.Object.Destroy(anim.gameObject);
							VignetteFX.Enable(false);
							if (VignetteFX.RefCount == 0 && !loadedLevel && !resetWholeMenu)
							{
								while (VignetteFX.IsShowingEffects)
								{
									yield return null;
								}
							}
							VignetteFX.torn = true;
							if (tempIcons != null)
							{
								int count = tempIcons.Count;
								for (int j4 = 0; j4 < count; j4++)
								{
									UnityEngine.Object.Destroy(tempIcons[j4].gameObject);
								}
								tempIcons = null;
							}
							if ((bool)worldMapSequence && (bool)worldMapSequence.worldMapCordy)
							{
								UnityEngine.Object.Destroy(worldMapSequence.worldMapCordy.gameObject);
								worldMapSequence.worldMapCordy = null;
							}
							skipIntroWait = false;
							yield return null;
							if ((bool)worldMapSequence)
							{
								worldMapSequence.Stop(null);
							}
							if ((bool)worldMapSequence)
							{
								Jukebox.Inst.PlayMusic(worldMapSequence.musicBefore);
							}
							HUD.Inst.Show();
							if ((bool)IndicatorUI.Inst && IndicatorUI.Inst.Exists(IndicatorUI.Index.Tap))
							{
								IndicatorUI.Inst.GetOrCreateFX(IndicatorUI.Index.Tap).InstantForceHide();
							}
							yield break;
						}
						InputMgr.Inst.onTouchBegin.Subscribe(touchCb, 19995, string.Empty);
						SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, levelSelectableButtonInfo[i2]);
					}
					if (FlurryHelper.Inst != null)
					{
						if (FlurryHelper.Inst.drivenFrom == "Pause")
						{
							LevelData currentLevelData2 = MetagameHelper.Inst.GetCurrentLevelData();
							string levelName2 = ((currentLevelData2 == null) ? Application.loadedLevelName : currentLevelData2.levelName);
							FlurryHelper.Inst.flurryLogEvent("LevelQuit_" + levelName2, FlurryHelper.Inst.FirstTime(), FlurryHelper.Inst.Paid(), FlurryHelper.Inst.DaysSinceFirstPlay(), FlurryHelper.Inst.DaysSinceLastPlay(), FlurryHelper.Inst.MaxLevelUnlocked(), FlurryHelper.Inst.TimesLevelPlayed(levelName2), FlurryHelper.Inst.LevelStars(levelName2), FlurryHelper.Inst.Zaps(levelName2), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.LevelsPlayedThisSession());
						}
						FlurryHelper.Inst.flurryLogEvent("GameStart_LevelSelected_" + levels[i2].levelName.ToString(), FlurryHelper.Inst.DrivenFrom(), FlurryHelper.Inst.Paid(), FlurryHelper.Inst.DaysSinceFirstPlay(), FlurryHelper.Inst.DaysSinceLastPlay(), FlurryHelper.Inst.MaxLevelUnlocked(), FlurryHelper.Inst.TimesLevelPlayed(levelData4.levelName), FlurryHelper.Inst.LevelStars(levelData4.levelName), FlurryHelper.Inst.Zaps(levelData4.levelName), FlurryHelper.Inst.CurrentGears(), FlurryHelper.Inst.LevelsPlayedThisSession());
					}
					Transform cordyRoot = null;
					if ((bool)worldMapSequence && (bool)worldMapSequence.worldMapCordy)
					{
						cordyRoot = worldMapSequence.worldMapCordy.Root;
					}
					if ((bool)cordyRoot)
					{
						Vector3 source = cordyRoot.position;
						Vector3 dest = levels[i2].root.position;
						if ((source - dest).sqrMagnitude > 4f)
						{
							if ((bool)Camera.main)
							{
								dest += Camera.main.ViewportPointToRay(Camera.main.WorldToViewportPoint(dest)).direction * -1f;
							}
							worldMapSequence.worldMapCordy.Player.BlendTo("getApp");
							for (float t3 = 0f; t3 < 0.5f; t3 += RealTime.DeltaTime)
							{
								float u = t3 * 2f;
								float extraHeight = (1f - (u + u - 1f) * (u + u - 1f)) * 2f;
								cordyRoot.position = MathUtil.Lerp(source, dest, u) + new Vector3(0f, extraHeight, 0f);
								yield return null;
							}
							for (float t4 = 0f; t4 < 0.125f; t4 += RealTime.DeltaTime)
							{
								cordyRoot.position = dest;
								yield return null;
							}
						}
					}
					if ((bool)worldMapSequence)
					{
						worldMapSequence.OnLevelWillLoad(levels[i2]);
					}
					MetagameHelper.Inst.onExitLevel += OnLevelWillUnload;
					MetagameHelper.Inst.JumpToLevel(levels[i2].levelName);
					loadedLevel = true;
					PauseManager.Inst.Unpause();
				}
				yield return null;
			}
			InputMgr.Inst.onTouchBegin.Unsubscribe(touchCb);
			SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
			anim.PlayTrack(6, 1f, LoopType.Clamp);
			if (!loadedLevel && !resetWholeMenu)
			{
				if ((bool)levelSelectStuff)
				{
					levelSelectStuff.gameObject.SetActive(false);
				}
				while (!anim.AtEnd)
				{
					yield return null;
				}
			}
			if (!loadedLevel)
			{
				UnityEngine.Object.Destroy(anim.gameObject);
			}
			else
			{
				animGoToKill = anim.gameObject;
			}
			if (!loadedLevel)
			{
				VignetteFX.Enable(false);
				if (VignetteFX.RefCount == 0 && !loadedLevel && !resetWholeMenu)
				{
					while (VignetteFX.IsShowingEffects)
					{
						yield return null;
					}
				}
			}
			else
			{
				VignetteFX.TeardownWithoutHiding();
			}
		}
		if (tempIcons != null)
		{
			int count2 = tempIcons.Count;
			for (int j5 = 0; j5 < count2; j5++)
			{
				UnityEngine.Object.Destroy(tempIcons[j5].gameObject);
			}
			tempIcons = null;
		}
		if ((bool)worldMapSequence && (bool)worldMapSequence.worldMapCordy)
		{
			UnityEngine.Object.Destroy(worldMapSequence.worldMapCordy.gameObject);
			worldMapSequence.worldMapCordy = null;
			if (loadedLevel && (bool)levelSelectStuff && levelSelectStuff.gameObject.activeInHierarchy)
			{
				levelSelectStuff.gameObject.SetActive(false);
			}
			yield return null;
		}
		if (!loadedLevel && !resetWholeMenu)
		{
			ActivateLevelSelect(false);
		}
		skipIntroWait = false;
		if (resetWholeMenu)
		{
			resetWholeMenu = false;
			skipIntroWait = true;
			UpdateMgr.Inst.StartSequence(base.gameObject, DoLevelSelectUI(), SequenceType.RealTime);
		}
	}

	private IEnumerator DoAlert(string titleKey, string descriptionKey, int descriptionFormatNumber, string buttonKey, ChainOfCommand.Callback touchCb, SelectableButtonInfo[] selectInfos, SelectableButtonInfo selectWhenDone)
	{
		SelectionUI.Inst[SelectionUI.Index.Menu].DeactivateMenuSelection();
		InputMgr.Inst.onTouchBegin.Unsubscribe(touchCb);
		NewDialog.Alert(msg: string.Format(Text.Inst[descriptionKey], descriptionFormatNumber).Replace("1 MORE STARS", "1 MORE STAR").Replace("1 MORE GEARS", "1 MORE GEAR"), title: Text.Inst[titleKey], btnLabel: Text.Inst[buttonKey], showIcon: DialogIcon.None);
		while (NewDialog.IsShowing)
		{
			yield return null;
		}
		InputMgr.Inst.onTouchBegin.Subscribe(touchCb, 19995, string.Empty);
		SelectionUI.Inst[SelectionUI.Index.Menu].ActivateMenuSelection(selectInfos, selectWhenDone);
	}

	private void OnLevelWillUnload(Dispatcher sender)
	{
		if (isActive && (bool)levelSelectStuff && !levelSelectStuff.gameObject.activeInHierarchy)
		{
			levelSelectStuff.gameObject.SetActive(true);
		}
		if ((bool)animGoToKill)
		{
			UnityEngine.Object.Destroy(animGoToKill);
			animGoToKill = null;
		}
		VignetteFX.TeardownWithoutHiding2();
		root.root.gameObject.SetActive(false);
		if ((bool)worldMapSequence && (bool)worldMapSequence.levelCamera)
		{
			worldMapSequence.levelCamera.gameObject.SetActive(true);
		}
	}

	private void MiniCordyLookAt(int focusIndex, bool doPoint, WorldMapLevelNode[] levels, List<AnimLayer>[] levelAllLayers, Transform cordyRoot)
	{
		if (focusIndex == -1)
		{
			return;
		}
		if (!cordyRoot && (bool)worldMapSequence && (bool)worldMapSequence.worldMapCordy)
		{
			cordyRoot = worldMapSequence.worldMapCordy.Root;
		}
		if (!cordyRoot)
		{
			return;
		}
		WorldMapLevelNode worldMapLevelNode = levels[focusIndex];
		if (!worldMapLevelNode)
		{
			return;
		}
		PoiResponder component = cordyRoot.GetComponent<PoiResponder>();
		if ((bool)component)
		{
			float delay = worldMapSequence.worldMapCordy.Player.CurrentAnimState.GetLength() + 0.5f;
			component.ForceSetTarget(worldMapLevelNode.root, delay);
			if (doPoint)
			{
				UpdateMgr.Inst.StartSequence(null, DoIndicateIconAfterDelay(levelAllLayers[focusIndex][0], delay), SequenceType.RealTime);
			}
		}
	}

	private void IndicateIcon(AnimLayer animLayer, float delay)
	{
		if ((bool)animLayer && (bool)this)
		{
			IndicatorTarget indicatorTarget = new IndicatorTarget();
			indicatorTarget.targetAbsolute = true;
			indicatorTarget.offset = new Vector3(599f, -230.15f);
			IndicatorFX orCreateFX = IndicatorUI.Inst.GetOrCreateFX(IndicatorUI.Index.Tap);
			if (orCreateFX != null)
			{
				orCreateFX.preTrackingDelay = delay;
				orCreateFX.TrackIndicator(indicatorTarget, 0.93f);
			}
			indicatorTarget.targetAbsolute = false;
			indicatorTarget.offset = Vector3.zero;
			indicatorTarget.targetLayer = animLayer;
		}
	}

	private IEnumerator DoIndicateIconAfterDelay(AnimLayer animLayer, float delay)
	{
		for (float t = 0f; t < delay; t += RealTime.DeltaTime)
		{
			yield return null;
		}
		IndicateIcon(animLayer, 0f);
	}

	public void CalculateGrayed()
	{
		WorldMapLevelNode[] componentsInChildren = root.GetComponentsInChildren<WorldMapLevelNode>(true);
		WorldMapLevelNode[] array = componentsInChildren;
		foreach (WorldMapLevelNode worldMapLevelNode in array)
		{
			if (PortCompat.AllLevelsUnlocked || GameStatus.Inst.IsLevelReached(worldMapLevelNode.levelName))
			{
				isGrayed = false;
				return;
			}
		}
		isGrayed = true;
	}
}
