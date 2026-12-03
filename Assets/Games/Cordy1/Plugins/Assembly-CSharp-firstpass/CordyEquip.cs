using UnityEngine;

public class CordyEquip : MonoBehaviour
{
	public GameObject dressUpPrefab;

	public void EnterInventoryUI(bool forced = false)
	{
		if (!forced)
		{
			if (((bool)MetagameHelper.Inst && MetagameHelper.Inst.Status != MetagameHelper.FlowStatus.Gameplay) || PauseUI.Inst.IsActive)
			{
				return;
			}
			CordyInput component = Cordy.Inst.GetComponent<CordyInput>();
			if (!component.enabled && MetagameHelper.loadedLevelName != "Title")
			{
				return;
			}
		}
		InventoryUI inventoryUI = SceneHelper.Find<InventoryUI>();
		if (!inventoryUI)
		{
			Object.Instantiate(dressUpPrefab);
		}
	}
}
