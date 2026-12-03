using UnityEngine;

public class Globals : ReloadableMonoBehaviour
{
	public static Globals Inst;

	public Mesh xzPlaneMesh;

	public Mesh xyPlaneMesh;

	public Mesh xyFlashPlaneMesh;

	public Mesh xyHalfPlaneMesh;

	public Shader screenSpaceIconShader;

	public Shader worldSpaceIconShader;

	public CollectibleGear collectibleGearReward;

	public CollectibleGear collectibleGearRewardBig;

	public CollectibleGear collectibleGearRewardHuge;

	public CollectibleGear collectibleGearRewardGigantic;

	private void Awake()
	{
		if (Inst == null)
		{
			Inst = this;
		}
	}

	private void OnDestroy()
	{
		if (Inst == this)
		{
			Inst = null;
		}
	}
}
