using UnityEngine;

public class SpringbotFX : ReloadableMonoBehaviour
{
	private Transform root;

	private Rigidbody mBody;

	private Rig mRig;

	private ClipState idleAnim;

	private ClipState leftAnim;

	private ClipState rightAnim;

	private Anim faceFlash;

	private Transform bodyJoint;

	private Transform legLJoint;

	private Transform legRJoint;

	private bool stomped;

	private float downAmount;

	private int curAnim;

	private bool stompedDone = true;

	private float walkAcc;

	private float stoppedTimer;

	private float timeCounter = 1f;

	private float curThresh = 0.1f;

	public bool activeAI = true;

	public float cooldownTime = 3f;

	public float minWalkAcceleration = 11f;

	public float maxWalkAcceleration = 18f;

	public float minTimeBetweenChanges = 0.5f;

	public float maxTimeBetweenChanges = 1.5f;

	private void Awake()
	{
		root = base.transform;
		mBody = SceneHelper.FastGetComponentInChildren<Rigidbody>(root);
		mRig = SceneHelper.FastGetComponentInChildren<Rig>(root);
		bodyJoint = root.Find("SpringPad/m_chr_springBot/root/body");
		legLJoint = root.Find("SpringPad/m_chr_springBot/root/legL");
		legRJoint = root.Find("SpringPad/m_chr_springBot/root/legR");
	}

	private void Start()
	{
		idleAnim = mRig.Player.GetAnimation<ClipState>("springBotIdle");
		leftAnim = mRig.Player.GetAnimation<ClipState>("springBotWalkL");
		rightAnim = mRig.Player.GetAnimation<ClipState>("springBotWalkR");
		mRig.Player.BlendTo(idleAnim);
		faceFlash = SceneHelper.FastGetComponentInChildren<Anim>(mRig.Root);
		faceFlash.PlayTrack(0, 1f, LoopType.Loop);
	}

	private void LateUpdate()
	{
		Vector3 velocity = mBody.velocity;
		if (velocity.x < 0f - curThresh)
		{
			if (curAnim != -1)
			{
				curAnim = -1;
				mRig.Player.BlendTo(leftAnim);
				if (stompedDone)
				{
					faceFlash.PlayTrack((!MathUtil.NearZero(velocity.y, 2f)) ? 1 : ((!(velocity.x < walkAcc)) ? 2 : 3), 1f, LoopType.Loop);
				}
				curThresh = 0.1f;
			}
		}
		else if (velocity.x > curThresh)
		{
			if (curAnim != 1)
			{
				curAnim = 1;
				mRig.Player.BlendTo(rightAnim);
				if (stompedDone)
				{
					faceFlash.PlayTrack((!MathUtil.NearZero(velocity.y, 2f)) ? 1 : ((!(velocity.x > walkAcc)) ? 3 : 2), 1f, LoopType.Loop);
				}
				curThresh = 0.1f;
			}
		}
		else if (curAnim != 0)
		{
			curAnim = 0;
			mRig.Player.BlendTo(idleAnim);
			if (stompedDone)
			{
				faceFlash.PlayTrack(0, 1f, LoopType.Loop);
			}
			curThresh = 1f;
		}
		if (stomped)
		{
			downAmount += Time.deltaTime * 10f;
			if (downAmount >= 1f)
			{
				downAmount = 1f;
				stomped = false;
				curAnim = -1;
			}
		}
		if (downAmount > 0f)
		{
			if (!stomped)
			{
				downAmount -= Time.deltaTime * 2f;
				if (downAmount < 0f)
				{
					downAmount = 0f;
					stompedDone = true;
					curAnim = -2;
				}
			}
			bodyJoint.localPosition += new Vector3(0f, downAmount * -0.2f, 0f);
			legLJoint.localPosition += new Vector3(downAmount * -0.3f, 0f, 0f);
			legRJoint.localPosition += new Vector3(downAmount * 0.3f, 0f, 0f);
		}
		if (!activeAI)
		{
			return;
		}
		float deltaTime = Time.deltaTime;
		timeCounter -= deltaTime;
		if (timeCounter < 0f)
		{
			timeCounter = Random.Range(minTimeBetweenChanges, maxTimeBetweenChanges);
			walkAcc = Random.Range(minWalkAcceleration, maxWalkAcceleration);
			if (stoppedTimer < cooldownTime)
			{
				walkAcc = 0f;
			}
			if (Random.value < 0.5f)
			{
				walkAcc = 0f - walkAcc;
			}
		}
		if (!MathUtil.NearZero(walkAcc))
		{
			velocity.x += walkAcc * deltaTime;
			mBody.velocity = velocity;
		}
		if (!MathUtil.NearZero(velocity.x, 0.1f))
		{
			stoppedTimer = 0f;
		}
		else
		{
			stoppedTimer += deltaTime;
		}
	}

	public void OnJumpedOn(Dispatcher sender)
	{
		stomped = true;
		stompedDone = false;
		faceFlash.PlayTrack(1, 1f, LoopType.Loop);
	}

	public void EnableSpringbotAI(Dispatcher sender)
	{
		activeAI = true;
	}

	public void DisableSpringbotAI(Dispatcher sender)
	{
		activeAI = false;
	}

	public void StopTemporarily(Dispatcher sender)
	{
		stoppedTimer = 0f;
		walkAcc = 0f;
		timeCounter = maxTimeBetweenChanges;
	}

	public void StopLonger(Dispatcher sender)
	{
		stoppedTimer = 0f;
		walkAcc = 0f;
		timeCounter = maxTimeBetweenChanges * 7.5f;
	}

	public void RunLeft(Dispatcher sender)
	{
		if (mBody.velocity.x > 0f)
		{
			mBody.velocity = new Vector3(0f, mBody.velocity.y, mBody.velocity.z);
		}
		stoppedTimer = 0f;
		walkAcc = 0f - maxWalkAcceleration;
		timeCounter = maxTimeBetweenChanges;
	}

	public void WalkLeft(Dispatcher sender)
	{
		stoppedTimer = 0f;
		walkAcc = 0f - minWalkAcceleration;
		timeCounter = minTimeBetweenChanges;
	}

	public void RunRight(Dispatcher sender)
	{
		if (mBody.velocity.x < 0f)
		{
			mBody.velocity = new Vector3(0f, mBody.velocity.y, mBody.velocity.z);
		}
		stoppedTimer = 0f;
		walkAcc = maxWalkAcceleration;
		timeCounter = maxTimeBetweenChanges;
	}

	public void WalkRight(Dispatcher sender)
	{
		stoppedTimer = 0f;
		walkAcc = minWalkAcceleration;
		timeCounter = minTimeBetweenChanges;
	}

	public void Jump(Dispatcher sender)
	{
		stoppedTimer = 0f;
		Vector3 velocity = mBody.velocity;
		velocity.y += 10f;
		mBody.velocity = velocity;
		OnJumpedOn(sender);
	}
}
