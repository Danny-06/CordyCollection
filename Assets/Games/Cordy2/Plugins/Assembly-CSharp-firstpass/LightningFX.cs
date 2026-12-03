using System;
using UnityEngine;

public class LightningFX : ReloadableMonoBehaviour
{
	private struct Anchor
	{
		public Vector3 origin;

		public Vector3 offset;

		public Vector3 initialOffset;

		public void Update(float dt, float k)
		{
			offset += dt * UnityEngine.Random.Range(-25f, 25f) * initialOffset;
			initialOffset *= 1f - k;
		}
	}

	public float minRadius = 0.5f;

	public float maxRadius = 1f;

	public float minPeriod = 0.01f;

	public float maxPeriod = 0.05f;

	public Material lightningMaterial;

	public Color startColor = Color.white;

	public Color endColor = Color.white;

	public float startThickness = 0.1f;

	public float endThickness;

	public float damp = 1f;

	public bool doInnerEasing;

	private Transform mRoot;

	private Transform mCamRoot;

	private Transform mInner;

	private LineRenderer mLine;

	private Anchor[] mAnchors;

	private int mStartIndex;

	private Vector3 mPrevPosition;

	private Vector3 mPrevInnerPosition = Vector3.zero;

	private float mTimer;

	private float mNextPeriod;

	private Vector2 mPrevDelta = Vector2.zero;

	private bool mIsLiteMode;

	public void UniformlySpaceAnchorsOverLine(Vector3 start, Vector3 end)
	{
		if (mAnchors != null)
		{
			for (int i = 0; i < mAnchors.Length; i++)
			{
				float t = (float)i / ((float)mAnchors.Length - 1f);
				mAnchors[i].origin = Vector3.Lerp(start, end, t);
			}
		}
	}

	private void Awake()
	{
		mRoot = base.transform;
		mCamRoot = Camera.main.transform;
		mInner = mRoot.Find("Inner");
		if (mInner != null)
		{
			SceneHelper.GetOrAddComponent<LineRenderer>(mInner.gameObject);
		}
		else
		{
			GameObject gameObject = new GameObject("Inner", typeof(LineRenderer));
			mInner = gameObject.transform;
			mInner.parent = base.transform;
			mInner.localPosition = Vector3.zero;
			mInner.localRotation = Quaternion.identity;
			mInner.localScale = 1f / base.transform.localScale.x * Vector3.one;
		}
		int num = 16;
		if (Options.Inst != null && Options.Inst.graphicSetting == GraphicSetting.Low)
		{
			num = 6;
			minPeriod *= 2f;
			maxPeriod *= 2f;
			mIsLiteMode = true;
		}
		mAnchors = new Anchor[num];
		mLine = mInner.GetComponent<LineRenderer>();
		mLine.SetWidth(startThickness, endThickness);
		mLine.sharedMaterial = lightningMaterial;
		mLine.SetColors(startColor, endColor);
		mLine.SetVertexCount(mAnchors.Length);
		Initialize();
	}

	public void Initialize()
	{
		mPrevInnerPosition = (mPrevPosition = mRoot.position);
		mStartIndex = 0;
		ComputeNextPosition(mRoot.position, out mAnchors[0], out mAnchors[1]);
		for (int i = 2; i < mAnchors.Length; i++)
		{
			mAnchors[i] = mAnchors[i - 1];
		}
		Draw();
	}

	private void Update()
	{
		float deltaTime = RealTime.DeltaTime;
		Vector3 forward = mRoot.position - mPrevPosition;
		float magnitude = forward.magnitude;
		mTimer += deltaTime;
		if (doInnerEasing)
		{
			mInner.position = mPrevInnerPosition;
			mInner.localPosition = Ease.Towards(mInner.localPosition, Vector3.zero, 0.999f);
			mPrevInnerPosition = mInner.position;
		}
		if (mTimer > mNextPeriod)
		{
			if (!mIsLiteMode)
			{
				float dt = deltaTime;
				float k = Ease.AdjustRate(0.5f, deltaTime);
				for (int i = 0; i < mAnchors.Length; i++)
				{
					mAnchors[i].Update(dt, k);
				}
			}
			if (magnitude < 0.001f)
			{
				forward = -mCamRoot.forward;
			}
			else
			{
				forward.Normalize();
			}
			mInner.rotation = Quaternion.LookRotation(forward);
			mTimer -= mNextPeriod;
			mNextPeriod = UnityEngine.Random.Range(minPeriod, maxPeriod);
			mStartIndex--;
			if (mStartIndex < 0)
			{
				mStartIndex = mAnchors.Length - 1;
			}
			int num = mStartIndex + 1;
			if (num >= mAnchors.Length)
			{
				num = 0;
			}
			ComputeNextPosition(mInner.position, out mAnchors[mStartIndex], out mAnchors[num]);
			Draw();
		}
		mPrevPosition = mRoot.position;
	}

	private void ComputeNextPosition(Vector3 pos, out Anchor p0, out Anchor p1)
	{
		p1.origin = (p0.origin = pos);
		p0.offset = mPrevDelta.y * mInner.up + mPrevDelta.x * mInner.right;
		float f = UnityEngine.Random.Range(0f, (float)Math.PI * 2f);
		float num = damp * UnityEngine.Random.Range(minRadius, maxRadius);
		mPrevDelta.x = num * Mathf.Cos(f);
		mPrevDelta.y = num * Mathf.Sin(f);
		p1.offset = mPrevDelta.y * mInner.up + mPrevDelta.x * mInner.right;
		p0.initialOffset = p0.offset;
		p1.initialOffset = p1.offset;
	}

	private void Draw()
	{
		int num = 0;
		for (int i = mStartIndex; i < mAnchors.Length; i++)
		{
			mLine.SetPosition(num, mAnchors[i].origin + mAnchors[i].offset);
			num++;
		}
		for (int j = 0; j < mStartIndex; j++)
		{
			mLine.SetPosition(num, mAnchors[j].origin + mAnchors[j].offset);
			num++;
		}
	}
}
