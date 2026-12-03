using UnityEngine;

public class BundleTest : MonoBehaviour
{
	private void Start()
	{
		foreach (InventoryMgr.Record material in InventoryMgr.Inst.Materials)
		{
			Debug.Log("Mat: " + material.id);
		}
	}
}
