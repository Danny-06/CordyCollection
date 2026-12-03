using System;
using UnityEngine;

public class OffscreenIndicatorFX : ReloadableMonoBehaviour
{
	[NonSerialized]
	public Transform root;

	public Transform target;

	public float distFromCamera = 5f;

	public Vector3 localTipOffset;

	public Vector3 localMeshDirection = new Vector3(-1f, 1f, 0f);

	private bool visible = true;

	private void Awake()
	{
		root = base.transform;
	}

	private void LateUpdate()
	{
		bool flag = visible;
		visible = (bool)target && target.gameObject.activeInHierarchy && (!CordyInput.Inst || CordyInput.Inst.enabled);
		if (visible)
		{
			Camera mainCamera = SceneHelper.GetMainCamera(base.gameObject.layer);
			Vector3 position = target.position;
			Vector3 position2 = mainCamera.WorldToViewportPoint(position);
			position2.z = distFromCamera;
			float aspect = mainCamera.aspect;
			float num = 1f / 160f;
			float num2 = 1f / 160f * aspect;
			float max = 1f - num;
			float max2 = 1f - num2;
			if ((position2.x >= (0f - num) * 2f && position2.x <= 1f + num * 2f && position2.y >= 0f - num2 && position2.y <= 1f + num2) || (position2.x >= 0f - num && position2.x <= 1f + num && position2.y >= (0f - num2) * 2f && position2.y <= 1f + num2 * 2f))
			{
				visible = false;
			}
			else
			{
				Vector3 position3 = new Vector3(0.5f, 0.5f, position2.z);
				position3.x = MathUtil.Clamp(position2.x, num, max);
				position3.y = MathUtil.Clamp(position2.y, num2, max2);
				float num3 = 0.475f / MathUtil.Max(MathUtil.Abs(position2.x - position3.x), MathUtil.Abs(position2.y - position3.y));
				position2.x = position3.x + (position2.x - position3.x) * num3;
				position2.y = position3.y + (position2.y - position3.y) * num3;
				position2.x = MathUtil.Clamp(position2.x, num, max);
				position2.y = MathUtil.Clamp(position2.y, num2, max2);
				position = mainCamera.ViewportToWorldPoint(position2);
				Vector3 vector = mainCamera.ViewportToWorldPoint(position3);
				Vector3 toDirection = target.position - position;
				toDirection.z = 0f;
				root.rotation = Quaternion.FromToRotation(localMeshDirection, toDirection);
				root.position = position;
			}
		}
		if (visible != flag)
		{
			Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>(true);
			foreach (Renderer renderer in componentsInChildren)
			{
				renderer.enabled = visible;
			}
		}
	}
}
