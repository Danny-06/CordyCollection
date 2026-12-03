using System;
using System.Collections;
using UnityEngine;

public class VignetteFX : ReloadableMonoBehaviour
{
	public Shader screenSpaceShader;

	public Texture2D vignette;

	private int mEffectsCount;

	private bool mEffectsShowing;

	private bool mHidePlayer;

	private float mVignetteAmount;

	private RenderTexture mSurface;

	private Material mMaterial;

	private int mWidth;

	private int mHeight;

	private Camera curCam;

	private static VignetteFX sInst;

	private bool mDoNotRender;

	public static bool disableVignetteHack;

	private int oldMask;

	private CameraClearFlags oldFlags;

	private Camera cam;

	public static bool torn;

	public static int RefCount
	{
		get
		{
			return sInst ? sInst.mEffectsCount : 0;
		}
	}

	public static bool IsShowingEffects
	{
		get
		{
			return (bool)sInst && (sInst.mEffectsCount > 0 || sInst.mEffectsShowing);
		}
	}

	public static float ShowingAmount
	{
		get
		{
			return (!IsShowingEffects) ? 0f : sInst.mVignetteAmount;
		}
	}

	public static void EnableRender(bool enable)
	{
		sInst.mDoNotRender = !enable;
		MeshRenderer component = sInst.gameObject.GetComponent<MeshRenderer>();
		if (component != null)
		{
			component.enabled = enable;
		}
	}

	public static void HidePlayer(bool flag)
	{
		if ((bool)sInst)
		{
			sInst.mHidePlayer = flag;
		}
	}

	public static void Enable(bool flag)
	{
		if ((bool)sInst)
		{
			if (flag)
			{
				sInst.StartEffects();
			}
			else
			{
				sInst.EndEffects();
			}
		}
		else if (flag)
		{
			PauseManager.Inst.Pause();
		}
		else
		{
			PauseManager.Inst.Unpause();
		}
	}

	public static void HardDisable()
	{
		if ((bool)sInst)
		{
			while (sInst.mEffectsCount > 0)
			{
				sInst.EndEffects();
			}
		}
	}

	public static void TeardownWithoutHiding()
	{
		if ((bool)sInst)
		{
			sInst.TeardownWithoutHidingInternal();
		}
	}

	public static void TeardownWithoutHiding2()
	{
		if ((bool)sInst)
		{
			sInst.TeardownWithoutHiding2Internal();
		}
	}

	public static void RedrawScreenshot()
	{
		if ((bool)sInst)
		{
			sInst.RenderSurface();
		}
	}

	private void StartEffects()
	{
		if (!disableVignetteHack)
		{
			mEffectsCount++;
			if (mEffectsCount == 1 && !mEffectsShowing)
			{
				UpdateMgr.Inst.StartSequence(null, DoEffects(), SequenceType.RealTime, true);
			}
		}
	}

	private void EndEffects()
	{
		if (mEffectsCount > 0)
		{
			mEffectsCount--;
		}
	}

	private void Awake()
	{
		if (sInst == null)
		{
			sInst = this;
		}
	}

	private void Start()
	{
		SystemPause inst = SystemPause.Inst;
		inst.onPause = (Delegates.Action<bool>)Delegate.Combine(inst.onPause, new Delegates.Action<bool>(OnSystemPause));
	}

	private void OnDestroy()
	{
		if ((bool)mSurface)
		{
			mSurface.Release();
			UnityEngine.Object.Destroy(mSurface);
			mSurface = null;
		}
		if (sInst == this)
		{
			sInst = null;
		}
		UnityEngine.Object.Destroy(mMaterial);
	}

	private void EnableSky(bool flag)
	{
		if ((bool)Camera.main)
		{
			Skybox component = Camera.main.GetComponent<Skybox>();
			if (component != null)
			{
				component.enabled = flag;
			}
		}
		if ((bool)FlareMgr.Inst)
		{
			FlareMgr.Inst.Enable(flag);
		}
	}

	public void RenderSurface()
	{
		if (mSurface != null)
		{
			if (UpdateScreenSize())
			{
				mSurface.Release();
				mSurface.width = mWidth;
				mSurface.height = mHeight;
			}
			Camera main = curCam;
			if (main == null)
			{
				main = Camera.main;
			}
			if ((bool)main)
			{
				main.targetTexture = mSurface;
				main.cullingMask = ~(0xC06000 | (mHidePlayer ? 2048 : 0));
				main.clearFlags = CameraClearFlags.Skybox;
			}
			if (main == WorldMapSequence.GetMainLevelCamera())
			{
				Options.Inst.ApplySettingsToCamera(main);
			}
			EnableSky(true);
			if ((bool)main)
			{
				main.Render();
			}
			EnableSky(false);
			if ((bool)main)
			{
				main.cullingMask = 8192;
				main.targetTexture = null;
				main.clearFlags = CameraClearFlags.Depth;
			}
			PortScreen.ApplyTo(main);
		}
	}

	private bool UpdateScreenSize()
	{
		int num = PortScreen.width;
		int num2 = PortScreen.height;
		if (Options.Inst != null && Options.Inst.graphicSetting == GraphicSetting.Low)
		{
			num = (num * 5 / 8) & -4;
			num2 = (num2 * 5 / 8) & -4;
		}
		if (mWidth != num || mHeight != num2)
		{
			mWidth = num;
			mHeight = num2;
			return true;
		}
		return false;
	}

	private IEnumerator DoEffects()
	{
		mEffectsShowing = true;
		PauseManager.Inst.Pause();
		Options.Inst.ApplySettingsToScreen();
		cam = Camera.main;
		curCam = cam;
		if ((bool)cam)
		{
			oldMask = cam.cullingMask;
			oldFlags = cam.clearFlags;
		}
		EnableSky(false);
		Cordy cordy = Cordy.Inst;
		CordyCamera cordyCam = ((!cordy) ? null : cordy.GetComponent<CordyCamera>());
		if ((bool)cordyCam)
		{
			cordyCam.enabled = false;
		}
		base.gameObject.layer = 13;
		UpdateScreenSize();
		mSurface = new RenderTexture(mWidth, mHeight, 24);
		RenderSurface();
		mMaterial = new Material(screenSpaceShader);
		float w = mMaterial.GetFloat("_CanvasWidth");
		float h = mMaterial.GetFloat("_CanvasHeight");
		mMaterial.mainTexture = mSurface;
		mMaterial.SetTexture("_MixTex", vignette);
		mMaterial.SetFloat("_Vignette", 0f);
		Mesh billboard = new Mesh
		{
			vertices = new Vector3[4]
			{
				new Vector3(0f, 0f),
				new Vector3(w, 0f),
				new Vector3(w, 0f - h),
				new Vector3(0f, 0f - h)
			},
			uv = new Vector2[4]
			{
				new Vector2(0f, 1f),
				new Vector2(1f, 1f),
				new Vector2(1f, 0f),
				new Vector2(0f, 0f)
			},
			triangles = new int[6] { 0, 2, 1, 0, 3, 2 },
			bounds = new Bounds(Vector3.zero, new Vector3(2.1267647E+37f, 2.1267647E+37f, 2.1267647E+37f)),
			name = "screenshot_billboard"
		};
		MeshFilter filter = base.gameObject.AddComponent<MeshFilter>();
		filter.sharedMesh = billboard;
		MeshRenderer renderer = base.gameObject.AddComponent<MeshRenderer>();
		mMaterial.mainTexture = mSurface;
		renderer.sharedMaterial = mMaterial;
		if (mDoNotRender)
		{
			renderer.enabled = false;
		}
		mVignetteAmount = 0f;
		while (true)
		{
			if (mEffectsCount > 0)
			{
				if (mVignetteAmount < 1f)
				{
					mVignetteAmount += RealTime.DeltaTime * 5f;
					if (mVignetteAmount > 1f)
					{
						mVignetteAmount = 1f;
					}
					mMaterial.SetFloat("_Vignette", mVignetteAmount);
				}
			}
			else
			{
				mVignetteAmount -= RealTime.DeltaTime * 5f;
				if (mVignetteAmount < 0f)
				{
					mVignetteAmount = 0f;
				}
				mMaterial.SetFloat("_Vignette", mVignetteAmount);
				if (mVignetteAmount == 0f)
				{
					break;
				}
			}
			if (UpdateScreenSize())
			{
				RenderSurface();
			}
			yield return null;
		}
		mMaterial.mainTexture = null;
		EnableSky(true);
		mSurface.Release();
		MeshHelper.DelayDestroy(mSurface);
		if ((bool)cam)
		{
			cam.cullingMask = oldMask | (cam.cullingMask & -8193);
			cam.clearFlags = oldFlags;
		}
		if (cam == WorldMapSequence.GetMainLevelCamera())
		{
			Options.Inst.ApplySettingsToCamera(cam);
		}
		if ((bool)cordyCam)
		{
			cordyCam.enabled = true;
		}
		curCam = null;
		UnityEngine.Object.Destroy(renderer);
		MeshHelper.DelayDestroy(billboard);
		UnityEngine.Object.Destroy(filter);
		yield return null;
		PauseManager.Inst.Unpause();
		mEffectsShowing = false;
		MeshHelper.DelayDestroy(mMaterial);
		mMaterial = null;
		Options.Inst.ApplySettingsToScreen();
	}

	private void TeardownWithoutHiding2Internal()
	{
		if ((bool)cam)
		{
			cam.cullingMask = oldMask | (cam.cullingMask & -8193);
		}
	}

	private void TeardownWithoutHidingInternal()
	{
		torn = true;
		EnableSky(true);
		if ((bool)cam)
		{
			cam.clearFlags = oldFlags;
		}
		if (cam == WorldMapSequence.GetMainLevelCamera())
		{
			Options.Inst.ApplySettingsToCamera(cam);
		}
		PauseManager.Inst.Unpause();
		Options.Inst.ApplySettingsToScreen();
	}

	private void OnSystemPause(bool paused)
	{
		if (!paused)
		{
			UpdateMgr.Inst.StartSequence(null, DoRenderSurfaces(), SequenceType.RealTime);
		}
	}

	private IEnumerator DoRenderSurfaces()
	{
		for (int i = 0; i < 5; i++)
		{
			if (mEffectsShowing)
			{
				RenderSurface();
				yield return null;
			}
		}
	}
}
