using UnityEngine;

public class DespawnLineFX : MonoBehaviour
{
	private Transform mRoot;

	private Renderer mRenderer;

	private bool mShouldRender;

	private float mCachedDespawnHeight;

	private void Awake()
	{
		mRoot = base.transform;
		mRenderer = SceneHelper.FastGetComponentInChildren<Renderer>(mRoot);
		mRenderer.enabled = false;
	}

	private void Update()
	{
		bool flag = Cordy.Inst != null;
		float num = ((!flag) ? 0f : Cordy.Inst.GetCurrentDespawnHeight());
		float num2 = ((!flag) ? 0f : Cordy.Inst.HiddenVelocity.y);
		bool flag2 = num > 50f && num2 <= 2f;
		if (mShouldRender != flag2)
		{
			mShouldRender = flag2;
			mRenderer.enabled = flag2;
		}
		if (flag2 && mCachedDespawnHeight != num)
		{
			mCachedDespawnHeight = num;
			mRoot.localPosition = new Vector3(0f, num, 0f);
		}
	}
}
