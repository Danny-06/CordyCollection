using System.Collections;
using UnityEngine;

public class BumperFX : MonoBehaviour
{
	public Transform[] scalees;

	public Vector3 initialVelocity = new Vector3(1f, 1f, 1f);

	public Vector3 initialOffset = new Vector3(-1f, -1f, -1f);

	public float springStiffness = 0.1f;

	public float springStiffnessSlop = 0.05f;

	public float dampening = 0.1f;

	private int mBumping;

	private int mReBump;

	public void Bump(Dispatcher sender)
	{
		if (mBumping == 0)
		{
			mBumping++;
			for (int i = 0; i < scalees.Length; i++)
			{
				StartCoroutine(DoBump(scalees[i]));
			}
		}
		else
		{
			mReBump = mBumping;
		}
	}

	private void StartAnim()
	{
		Animation[] componentsInChildren = GetComponentsInChildren<Animation>();
		Animation[] array = componentsInChildren;
		foreach (Animation animation in array)
		{
			if (animation.isPlaying)
			{
				animation.Rewind();
			}
			else
			{
				animation.Play();
			}
		}
	}

	private IEnumerator DoBump(Transform child)
	{
		if (child != null)
		{
			StartAnim();
			float stiffness = springStiffness + Random.Range(0f - springStiffnessSlop, springStiffnessSlop);
			Vector3 velocity = initialVelocity;
			Vector3 initialScale = child.localScale;
			Vector3 curScale = initialScale + initialOffset;
			while ((curScale - initialScale).sqrMagnitude > 2.5E-05f || velocity.sqrMagnitude > 4.0000004E-06f)
			{
				float deltaTime = Time.deltaTime;
				if (deltaTime > 1f / 15f)
				{
					deltaTime = 1f / 15f;
				}
				velocity -= stiffness * (curScale - initialScale) * deltaTime;
				velocity -= velocity * dampening * deltaTime;
				curScale += velocity * deltaTime;
				child.localScale = curScale;
				yield return null;
				if (mReBump > 0)
				{
					mReBump--;
					velocity = initialVelocity;
					curScale = initialScale + initialOffset;
					StartAnim();
				}
				if (child == null)
				{
					mBumping--;
					yield break;
				}
			}
			child.localScale = initialScale;
		}
		mBumping--;
	}
}
