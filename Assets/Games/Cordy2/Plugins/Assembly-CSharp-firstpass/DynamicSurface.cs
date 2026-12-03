using System.Collections.Generic;
using UnityEngine;

public abstract class DynamicSurface
{
	public Vector3 worldOffsetToCenter;

	public float halfWidth = 5f;

	public float inverseHalfWidth = 0.2f;

	public List<ContactBody> contactBodies;

	public float WorldToLocalX(float worldX)
	{
		return (worldX - worldOffsetToCenter.x) * inverseHalfWidth;
	}

	public float LocalToWorldX(float localX)
	{
		return localX * halfWidth + worldOffsetToCenter.x;
	}

	public float LocalToWorldY(float localY)
	{
		return localY + worldOffsetToCenter.y;
	}

	public float GetWorldYAt(float worldX)
	{
		return LocalToWorldY(GetLocalYAt(WorldToLocalX(worldX)));
	}

	public abstract float GetLocalYAt(float localX);

	public virtual Vector3 GetDerivAt(float localX)
	{
		float localYAt = GetLocalYAt(localX + -1f / 64f);
		float localYAt2 = GetLocalYAt(localX + 1f / 64f);
		return new Vector3(1f / 32f, localYAt2 - localYAt, 0f);
	}

	public Vector3 GetNormalAt(float localX)
	{
		Vector3 derivAt = GetDerivAt(localX);
		derivAt.x *= halfWidth;
		return Vector3.Cross(Vector3.forward, derivAt).normalized;
	}
}
