using UnityEngine;

[RequireComponent(typeof(SpriteBatch))]
[RequireComponent(typeof(Atlas))]
public class LoadingUI : MonoBehaviour
{
	[HideInInspector]
	public bool transitionOut;

	private static int cIndex = -1;

	private static int cPrev;

	public Texture2D[] images;

	private SpriteBatch batch;

	public bool IsDone
	{
		get
		{
			return (bool)batch && !batch.autoUpdate;
		}
	}

	private int RandomIndex()
	{
		int num = Random.Range(0, images.Length);
		if (num == cPrev)
		{
			num = (num + 1) % images.Length;
		}
		return num;
	}

	private void Start()
	{
		if (!transitionOut)
		{
			if (cIndex == -1 && !ScopedPrefs.HasKey("HasSeenTutorial"))
			{
				cIndex = 9;
				ScopedPrefs.SetInt("HasSeenATutorial", 1);
			}
			else if (cIndex == -1 && ScopedPrefs.GetInt("HasSeenTutorial") < 2)
			{
				cIndex = 1;
				ScopedPrefs.SetInt("HasSeenATutorial", 2);
			}
			else
			{
				cIndex = RandomIndex();
			}
		}
		else if (cIndex < 0)
		{
			cIndex = RandomIndex();
		}
		cPrev = cIndex;
		batch = GetComponent<SpriteBatch>();
		GetComponent<Atlas>().textureSheet = images[cIndex];
		base.GetComponent<Renderer>().sharedMaterial.mainTexture = images[cIndex];
		batch.alpha = ((!transitionOut) ? 0f : 1f);
		batch.UpdateMesh();
		batch.GetTextField("txt_marketting").DrawText(Text.Inst["MarketingCopy" + cIndex]);
	}

	private void Update()
	{
		if (!transitionOut)
		{
			if (batch.alpha < 1f)
			{
				batch.alpha = Mathf.Min(batch.alpha + RealTime.DeltaTime, 1f);
			}
			else
			{
				batch.autoUpdate = false;
			}
		}
		else if (batch.alpha > 0f)
		{
			batch.alpha = Mathf.Max(batch.alpha - RealTime.DeltaTime, 0f);
		}
		else
		{
			batch.autoUpdate = false;
		}
	}
}
