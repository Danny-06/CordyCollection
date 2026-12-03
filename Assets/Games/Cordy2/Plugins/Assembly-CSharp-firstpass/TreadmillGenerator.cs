using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(PlayerTrigger))]
public class TreadmillGenerator : Dispatcher
{
	public float speedFactor = 1f;

	public float minimumSpeed;

	public float stopDriftFactor;

	public float resistanceFactor = 0.5f;

	public float slideSpeedFactor = 1f;

	public bool wrapAround;

	public bool requireGrounded = true;

	public bool requireMagnet;

	public bool paused;

	public Parametric parametricSpeedHint;

	private float speedFactorMultiplier = 1f;

	[NonSerialized]
	public Transform Root;

	private CoroutineHandle updateCoro;

	private bool playerInside;

	private float origRatio;

	private bool slideToStart;

	private bool slideToEnd;

	public bool permaSlide;

	public float ratio;

	public float Ratio
	{
		get
		{
			return ratio;
		}
	}

	public event Callback onReachEnd;

	public event Callback onReachStart;

	public void SetToStart(Dispatcher sender)
	{
		ratio = 0f;
	}

	public void SetToEnd(Dispatcher sender)
	{
		ratio = 1f;
	}

	public void SlideToStart(Dispatcher sender)
	{
		slideToStart = true;
		slideToEnd = false;
	}

	public void SlideToEnd(Dispatcher sender)
	{
		slideToEnd = true;
		slideToStart = false;
	}

	public void StopSliding(Dispatcher sender)
	{
		slideToEnd = false;
		slideToStart = false;
	}

	public void Pause(Dispatcher sender)
	{
		paused = true;
	}

	public void Unpause(Dispatcher sender)
	{
		paused = false;
	}

	private void OnEnable()
	{
		if (updateCoro != null)
		{
			UpdateMgr.Inst.ResumeSequence(updateCoro);
		}
	}

	protected override void Awake()
	{
		origRatio = ratio;
		Root = base.transform;
		base.Awake();
		PlayerTrigger component = Root.GetComponent<PlayerTrigger>();
		component.onTriggered += OnPlayerEnter;
		component.onExited += OnPlayerExit;
	}

	private void Start()
	{
		OnAfterWake();
		if (parametricSpeedHint != null)
		{
			speedFactorMultiplier = 1f / parametricSpeedHint.GetArcLength();
		}
	}

	private void OnAfterWake(bool firstTime = true)
	{
		updateCoro = UpdateMgr.Inst.StartSequence(base.gameObject, DoUpdate());
		if (!base.gameObject.activeInHierarchy)
		{
			UpdateMgr.Inst.StopSequence(updateCoro);
		}
		ratio = origRatio;
	}

	private void OnPlayerEnter(Dispatcher sender)
	{
		playerInside = true;
		if (updateCoro != null)
		{
			UpdateMgr.Inst.ResumeSequence(updateCoro);
		}
	}

	private void OnPlayerExit(Dispatcher sender)
	{
		playerInside = false;
	}

	private IEnumerator DoUpdate()
	{
		yield return null;
		Cordy mCordy = Cordy.Inst;
		float prevRatio = ratio;
		float prevRatioVelocity = 0f;
		while (true)
		{
			yield return null;
			if (Time.deltaTime == 0f)
			{
				continue;
			}
			if (slideToStart)
			{
				prevRatioVelocity = MathUtil.Min(prevRatioVelocity, 0f - slideSpeedFactor);
			}
			if (slideToEnd)
			{
				prevRatioVelocity = MathUtil.Max(prevRatioVelocity, slideSpeedFactor);
			}
			bool ratioChanged = false;
			if (!paused && playerInside && (!requireGrounded || (mCordy.IsGrounded && mCordy.CurrentController is CordyWalk)) && (!requireMagnet || mCordy.magnetOn))
			{
				float run = Vector3.Dot(mCordy.Body.velocity, mCordy.Rig.Rotor.right);
				ratio += run * (speedFactor * speedFactorMultiplier) * Time.deltaTime;
				if (!MathUtil.NearZero(resistanceFactor) && !mCordy.Body.isKinematic)
				{
					mCordy.Body.velocity = MathUtil.Rescale(mCordy.Body.velocity, mCordy.Body.velocity.magnitude * (1f - resistanceFactor * Time.deltaTime));
				}
				ratioChanged = true;
			}
			else if (stopDriftFactor > 0f && !MathUtil.NearZero(prevRatioVelocity))
			{
				ratio = MathUtil.Lerp(to: prevRatio + prevRatioVelocity * Time.deltaTime, from: ratio, t: stopDriftFactor);
				ratioChanged = true;
			}
			if (!wrapAround && ratioChanged)
			{
				if (ratio >= 1f)
				{
					ratio = 1f;
					if (prevRatio < 1f)
					{
						if (onReachEnd != null)
						{
							onReachEnd(this);
						}
						if (!permaSlide)
						{
							slideToEnd = false;
						}
					}
				}
				else if (ratio <= 0f)
				{
					ratio = 0f;
					if (prevRatio > 1f)
					{
						if (onReachStart != null)
						{
							onReachStart(this);
						}
						if (!permaSlide)
						{
							slideToStart = false;
						}
					}
				}
			}
			float ratioVelocity = (ratio - prevRatio) / Time.deltaTime;
			if (wrapAround && ratioChanged)
			{
				if (ratio > 1f)
				{
					ratio = MathUtil.Wrap01(ratio);
					if (onReachEnd != null)
					{
						onReachEnd(this);
					}
				}
				else if (ratio < 0f)
				{
					ratio = MathUtil.Wrap01(ratio);
					if (onReachStart != null)
					{
						onReachStart(this);
					}
				}
			}
			prevRatio = ratio;
			prevRatioVelocity = ratioVelocity;
		}
	}
}
