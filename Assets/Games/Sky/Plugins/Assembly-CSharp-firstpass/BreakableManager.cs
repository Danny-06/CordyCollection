using UnityEngine;

public class BreakableManager : MonoBehaviour
{
	private const float BREAKABLE_INTERVAL = 0.1f;

	private static BreakableManager mInst;

	private float mTimer;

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
		if (mTimer > 0f)
		{
			mTimer -= Time.deltaTime;
		}
	}

	public bool IsOKToBreakStuff()
	{
		if (mTimer <= 0f)
		{
			mTimer = 0.1f;
			return true;
		}
		return false;
	}
}
