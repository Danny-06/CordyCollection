using System.Collections;
using UnityEngine;

public class VignetteFX : MonoBehaviour
{
	public Shader screenSpaceShader;

	public Texture2D vignette;

	private int mEffectsCount;

	private bool mEffectsShowing;

	private bool mHideCordy;

	private RenderTexture mSurface;

	private Material mMaterial;

	private static VignetteFX sInst;

	private bool mWasDialogShowing;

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

	public static void HideCordy(bool flag)
	{
		if ((bool)sInst)
		{
			sInst.mHideCordy = flag;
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
		else if ((bool)Cordy.Inst)
		{
			if (flag)
			{
				PauseManager.Inst.Pause();
			}
			else
			{
				PauseManager.Inst.Unpause();
			}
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

	public static void RedrawScreenshot()
	{
		if ((bool)sInst)
		{
			sInst.RenderSurface();
		}
	}

	private void StartEffects()
	{
		mEffectsCount++;
		if (mEffectsCount == 1 && !mEffectsShowing)
		{
			StartCoroutine(DoEffects());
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
		sInst = this;
	}

	private void Update()
	{
		if (mEffectsCount > 0 || mEffectsShowing)
		{
			if (Dialog.IsShowing && !mWasDialogShowing)
			{
				RenderSurface();
			}
			mWasDialogShowing = Dialog.IsShowing;
		}
	}

	private void OnDestroy()
	{
		if ((bool)mSurface)
		{
			mSurface.Release();
			mSurface = null;
		}
		sInst = null;
	}

	private void EnableSky(bool flag)
	{
		Skybox component = Camera.main.GetComponent<Skybox>();
		if (component != null)
		{
			component.enabled = flag;
		}
	}

	public void RenderSurface()
	{
		if (mSurface != null)
		{
			Camera main = Camera.main;
			main.targetTexture = mSurface;
			PortScreen.ApplyTo(main);
			main.cullingMask = ~(0x6000 | (mHideCordy ? 2048 : 0));
			EnableSky(true);
			main.Render();
			EnableSky(false);
			main.cullingMask = 8192;
			main.targetTexture = null;
			PortScreen.ApplyTo(main);
		}
	}

	private IEnumerator DoEffects()
	{
		mEffectsShowing = true;
		PauseManager.Inst.Pause();
		Dialog.KillTutorials();
		Camera cam = Camera.main;
		int oldMask = cam.cullingMask;
		Cordy.Inst.GetComponent<CordyCamera>().enabled = false;
		base.gameObject.layer = 13;
		mSurface = new RenderTexture(PortScreen.width, PortScreen.height, 24);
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
			bounds = new Bounds(Vector3.zero, new Vector3(float.MaxValue, float.MaxValue, float.MaxValue)),
			name = "screenshot_billboard"
		};
		MeshFilter filter = base.gameObject.AddComponent<MeshFilter>();
		filter.sharedMesh = billboard;
		MeshRenderer renderer = base.gameObject.AddComponent<MeshRenderer>();
		mMaterial.mainTexture = mSurface;
		renderer.sharedMaterial = mMaterial;
		float vignetteAmount = 0f;
		while (true)
		{
			if (mEffectsCount > 0)
			{
				if (vignetteAmount < 1f)
				{
					vignetteAmount += RealTime.DeltaTime * 2.5f;
					if (vignetteAmount > 1f)
					{
						vignetteAmount = 1f;
					}
					mMaterial.SetFloat("_Vignette", vignetteAmount);
				}
			}
			else
			{
				vignetteAmount -= RealTime.DeltaTime * 2.5f;
				if (vignetteAmount < 0f)
				{
					vignetteAmount = 0f;
				}
				mMaterial.SetFloat("_Vignette", vignetteAmount);
				if (vignetteAmount == 0f)
				{
					break;
				}
			}
			yield return null;
		}
		mMaterial.mainTexture = null;
		EnableSky(true);
		mSurface.Release();
		cam.cullingMask = oldMask;
		if (MetagameHelper.loadedLevelName != "Title")
		{
			Cordy.Inst.GetComponent<CordyCamera>().enabled = true;
		}
		Object.Destroy(renderer);
		Object.Destroy(filter);
		yield return null;
		PauseManager.Inst.Unpause();
		mEffectsShowing = false;
		mMaterial = null;
	}
}
