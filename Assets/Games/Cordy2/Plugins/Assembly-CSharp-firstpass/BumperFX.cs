using System.Collections;
using UnityEngine;

public class BumperFX : ReloadableMonoBehaviour
{
	public Transform[] scalees;

	public Vector3 initialVelocity = new Vector3(1f, 1f, 1f);

	public Vector3 initialOffset = new Vector3(-1f, -1f, -1f);

	public float springStiffness = 0.1f;

	public float springStiffnessSlop = 0.05f;

	public float dampening = 0.1f;

	private int mBumping;

	private int mReBump;

	private Animation[] anims;

	private Vector3[] initialScale;

	private void Awake()
	{
		anims = GetComponentsInChildren<Animation>();
		initialScale = new Vector3[scalees.Length];
		for (int i = 0; i < scalees.Length; i++)
		{
			if ((bool)scalees[i])
			{
				initialScale[i] = scalees[i].localScale;
			}
		}
	}

	private void OnDisable()
	{
		mBumping = 0;
		mReBump = 0;
		ResetAnim();
	}

	public void Bump(Dispatcher sender)
	{
		if (mBumping == 0)
		{
			mBumping++;
			for (int i = 0; i < scalees.Length; i++)
			{
				UpdateMgr.Inst.StartSequence(base.gameObject, DoBump(scalees[i], initialScale[i]));
			}
		}
		else
		{
			mReBump = mBumping;
		}
	}

	private void StartAnim()
	{
		Animation[] array = anims;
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

	private void ResetAnim()
	{
		if (anims != null)
		{
			Animation[] array = anims;
			foreach (Animation animation in array)
			{
				if (!animation)
				{
					continue;
				}
				bool flag = false;
				foreach (AnimationState item in animation)
				{
					if (item.time > 0.01f)
					{
						item.time = 0f;
						flag = true;
					}
				}
				if (flag)
				{
					animation.Sample();
				}
			}
		}
		if (scalees == null)
		{
			return;
		}
		for (int j = 0; j < scalees.Length; j++)
		{
			if ((bool)scalees[j])
			{
				scalees[j].localScale = initialScale[j];
			}
		}
	}

	private IEnumerator DoBump(Transform child, Vector3 initialScale)
	{
		if (child != null)
		{
			StartAnim();
			float stiffness = springStiffness + Random.Range(0f - springStiffnessSlop, springStiffnessSlop);
			Vector3 velocity = initialVelocity;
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
