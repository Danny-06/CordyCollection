using UnityEngine;

public class GizmoHelper
{
	private const int CircleResolution = 20;

	private const int CHAR_TEXTURE_HEIGHT = 12;

	private const int CHAR_TEXTURE_WIDTH = 8;

	private const string characters = "abcdefghijklmnopqrstuvwxyz0123456789";

	public static void DrawCircleX(float radius, float startDegrees = 0f, float endDegrees = 360f)
	{
	}

	public static void DrawCircleY(float radius, float startDegrees = 0f, float endDegrees = 360f)
	{
	}

	public static void DrawCircleZ(float radius, float startDegrees = 0f, float endDegrees = 360f)
	{
	}

	public static void DrawRectY(Rect rect)
	{
	}

	public static void DrawRectZ(Rect rect)
	{
	}

	public static void DrawArrowXZ(Vector3 start, Vector3 direction, float length)
	{
	}

	public static void DrawArrowXY(Vector3 start, Vector3 direction, float length)
	{
	}

	public static void DrawArrowCapXY(Vector3 start, Vector3 direction, float length)
	{
	}

	public static Matrix4x4 LocalToWorldNoScale(Transform t)
	{
		return Matrix4x4.TRS(t.position, t.rotation, Vector3.one);
	}

	public static void DrawText(Vector3 position, string text)
	{
	}
}
