using UnityEngine;

public class HoverbotFX : ReloadableMonoBehaviour
{
	private Transform root;

	private Rigidbody mBody;

	private Rig mRig;

	private ClipState activateAnim;

	private ClipState idleAnim;

	private ClipState leftAnim;

	private ClipState rightAnim;

	private Anim faceFlash;

	private Transform cylinder;

	private ParticleEmitter[] particles;

	private float cylinderOnDelay;

	private int activateCount;

	private float animDelay;

	private float lightMass;

	private float heavyMass;

	private int curAnim;

	private void Awake()
	{
		root = base.transform;
		mBody = SceneHelper.FastGetComponentInChildren<Rigidbody>(root);
		mRig = SceneHelper.FastGetComponentInChildren<Rig>(root);
		cylinder = root.Find("hoverBotRig/root/antiGravityPlatform/AntiGravityPad/m_prop_antiGravityTube");
		cylinder.gameObject.SetActive(false);
		Transform transform = root.Find("hoverBotRig/root/antiGravityPlatform/AntiGravityPad/particles");
		if (transform != null)
		{
			particles = transform.GetComponentsInChildren<ParticleEmitter>();
		}
		ParticleEmitter[] array = particles;
		foreach (ParticleEmitter particleEmitter in array)
		{
			particleEmitter.emit = false;
		}
	}

	private void Start()
	{
		activateAnim = mRig.Player.GetAnimation<ClipState>("activate");
		idleAnim = mRig.Player.GetAnimation<ClipState>("hoverBotIdle");
		leftAnim = mRig.Player.GetAnimation<ClipState>("hoverBotWalkL");
		rightAnim = mRig.Player.GetAnimation<ClipState>("hoverBotWalkR");
		mRig.Player.BlendTo(idleAnim);
		faceFlash = SceneHelper.FastGetComponentInChildren<Anim>(mRig.Root);
		lightMass = mBody.mass;
		heavyMass = lightMass;
		OnDeactivate();
	}

	private void Update()
	{
		if (cylinderOnDelay > 0f)
		{
			cylinderOnDelay -= Time.deltaTime;
			if (cylinderOnDelay <= 0f)
			{
				cylinder.gameObject.SetActive(true);
				ParticleEmitter[] array = particles;
				foreach (ParticleEmitter particleEmitter in array)
				{
					particleEmitter.emit = true;
				}
			}
		}
		if (animDelay > 0f)
		{
			animDelay -= Time.deltaTime;
			if (animDelay <= 0f)
			{
				mBody.mass = lightMass;
			}
			return;
		}
		if (mBody.velocity.y > 0f)
		{
			mBody.velocity = new Vector3(mBody.velocity.x, 0f, mBody.velocity.z);
		}
		if (mBody.velocity.x > 3f)
		{
			mBody.velocity = new Vector3(3f, mBody.velocity.y, mBody.velocity.z);
		}
		if (mBody.velocity.x < -3f)
		{
			mBody.velocity = new Vector3(-3f, mBody.velocity.y, mBody.velocity.z);
		}
		Vector3 velocity = mBody.velocity;
		if (velocity.x < -0.1f)
		{
			if (curAnim != -1)
			{
				curAnim = -1;
				mRig.Player.BlendTo(leftAnim);
				faceFlash.PlayTrack(3, 1f, LoopType.Loop);
			}
			leftAnim.speed = 0f - velocity.x;
		}
		else if (velocity.x > 0.1f)
		{
			if (curAnim != 1)
			{
				curAnim = 1;
				mRig.Player.BlendTo(rightAnim);
				faceFlash.PlayTrack(4, 1f, LoopType.Loop);
			}
			rightAnim.speed = velocity.x;
		}
		else if (curAnim != 0)
		{
			curAnim = 0;
			mRig.Player.BlendTo(idleAnim);
			faceFlash.PlayTrack(2, 1f, LoopType.Loop);
		}
	}

	public void OnEnterRegion(Dispatcher sender)
	{
		OnActivate();
	}

	public void OnExitRegion(Dispatcher sender)
	{
		OnDeactivate();
	}

	private void OnActivate()
	{
		activateAnim.speed = 1.5f;
		if (activateAnim.GetTime() <= 0f)
		{
			mRig.Player.SetTo(activateAnim);
		}
		else
		{
			mRig.Player.BlendTo(activateAnim);
		}
		faceFlash.PlayTrack(1, 1f, LoopType.Clamp);
		faceFlash.SetNextTrack(2, 1f, LoopType.Loop);
		curAnim = 0;
		cylinderOnDelay = 0.1f;
	}

	private void OnDeactivate()
	{
		mRig.Player.BlendTo(activateAnim);
		activateAnim.speed = -1.5f;
		faceFlash.PlayTrack(1, -1f, LoopType.Clamp);
		faceFlash.SetNextTrack(0, 1f, LoopType.Loop);
		mBody.mass = heavyMass;
		if (cylinder != null)
		{
			cylinder.gameObject.SetActive(false);
			ParticleEmitter[] array = particles;
			foreach (ParticleEmitter particleEmitter in array)
			{
				particleEmitter.emit = false;
			}
		}
	}
}
