using UnityEngine;

public class LiteModeSettings : ReloadableMonoBehaviour
{
	public bool hideSkybox = true;

	public bool overrideFog = true;

	public bool allowFogIfNotOverriden;

	public Color fogColor = new Color(0.05f, 0.05f, 0.1f, 1f);

	public float fogStartDist = 10f;

	public float fogEndDist = 15f;

	public bool setClipPlane = true;

	public float farClipPlane = 15.5f;

	public bool hideDecorations = true;

	public int liteShaderLOD = 42;
}
