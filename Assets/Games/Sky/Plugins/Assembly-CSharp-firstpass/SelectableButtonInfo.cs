using UnityEngine;

public class SelectableButtonInfo
{
	public AnimLayer layer;

	public Sprite collisionSprite;

	public Sprite excludeSprite;

	public SelectableButtonInfo up;

	public SelectableButtonInfo up2;

	public SelectableButtonInfo down;

	public SelectableButtonInfo down2;

	public SelectableButtonInfo left;

	public SelectableButtonInfo left2;

	public SelectableButtonInfo right;

	public SelectableButtonInfo right2;

	public int pressOverlayTrack;

	public int releaseOverlayTrack;

	public Delegates.Action onClicked;

	internal AnimLayer.OverlayInfo pressOverlay;

	internal AnimLayer.OverlayInfo releaseOverlay;

	public bool selected;

	public Vector3 sizeAdjust = Vector3.zero;
}
