using UnityEngine;

public class BreakableManager : ReloadableMonoBehaviour
{
	private const float BREAKABLE_INTERVAL = 0.1f;

	private static BreakableManager mInst;

	public static BreakableManager Inst
	{
		get
		{
			if (mInst == null)
			{
				GameObject gameObject = new GameObject();
				gameObject.name = "BreakableManager";
				mInst = gameObject.AddComponent<BreakableManager>();
			}
			return mInst;
		}
	}

	private void Update()
	{
	}

	public bool IsOKToBreakStuff()
	{
		return true;
	}
}
