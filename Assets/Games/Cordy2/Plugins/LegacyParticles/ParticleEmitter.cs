using System.Collections.Generic;
using UnityEngine;

// Compatibility replacement for the legacy EllipsoidParticleEmitter that Unity removed in 2018.3.
// Keeps the old serialized data and scripting API, and drives a modern ParticleSystem at runtime.
public class ParticleEmitter : MonoBehaviour
{
	[SerializeField] private bool m_Emit = true;
	public float minSize = 0.1f;
	public float maxSize = 0.1f;
	public float minEnergy = 3f;
	public float maxEnergy = 3f;
	public float minEmission = 50f;
	public float maxEmission = 50f;
	public Vector3 worldVelocity;
	public Vector3 localVelocity;
	public Vector3 rndVelocity;
	public float emitterVelocityScale;
	public Vector3 tangentVelocity;
	public float angularVelocity;
	public float rndAngularVelocity;
	public bool rndRotation;
	public bool useWorldSpace = true;
	public bool oneShot;
	public Vector3 ellipsoid = Vector3.one;
	public float minEmitterRange;

	private ParticleSystem mSystem;
	private ParticleSystemRenderer mSystemRenderer;
	private ParticleAnimator mAnimator;
	private ParticleRenderer mRenderer;
	private Vector3 mLastPosition;
	private float mAccumulator;
	private bool mOneShotFired;
	private bool mHadParticles;
	private float mSinceBurst;
	private float mLegacyMaxSize = -1f;
	private float mAppliedAspect;

	public bool emit
	{
		get { return m_Emit; }
		set
		{
			if (value && !m_Emit)
			{
				mOneShotFired = false;
			}
			m_Emit = value;
		}
	}

	public int particleCount
	{
		get { return Setup() ? mSystem.particleCount : 0; }
	}

	public ParticleSystem system
	{
		get { Setup(); return mSystem; }
	}

	private void Awake()
	{
		Setup();
	}

	private void OnEnable()
	{
		mLastPosition = transform.position;
	}

	private bool Setup()
	{
		// A destroyed emitter must answer quietly (0 particles), not throw: game code polls effects it
		// is about to destroy itself.
		if (this == null)
		{
			return false;
		}
		if (mSystem != null)
		{
			return true;
		}
		if (!Application.isPlaying)
		{
			return false;
		}
		mAnimator = GetComponent<ParticleAnimator>();
		mRenderer = GetComponent<ParticleRenderer>();
		mSystem = GetComponent<ParticleSystem>();
		if (mSystem == null)
		{
			mSystem = gameObject.AddComponent<ParticleSystem>();
		}
		mSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
		mSystemRenderer = GetComponent<ParticleSystemRenderer>();

		ParticleSystem.MainModule main = mSystem.main;
		main.playOnAwake = false;
		main.loop = true;
		main.duration = 1f;
		main.startSpeed = 0f;
		main.startColor = Color.white;
		main.gravityModifier = 0f;
		main.simulationSpace = useWorldSpace ? ParticleSystemSimulationSpace.World : ParticleSystemSimulationSpace.Local;
		main.scalingMode = ParticleSystemScalingMode.Shape;
		main.maxParticles = Mathf.Clamp(Mathf.CeilToInt(Mathf.Max(1f, maxEmission) * Mathf.Max(1f, maxEnergy) * 2f), 256, 10000);

		ParticleSystem.EmissionModule emission = mSystem.emission;
		emission.enabled = false;
		ParticleSystem.ShapeModule shape = mSystem.shape;
		shape.enabled = false;

		ApplyAnimator();
		ApplyRenderer();
		mLastPosition = transform.position;
		mSystem.Play(false);
		return true;
	}

	public void ApplyAnimator()
	{
		if (mSystem == null || mAnimator == null)
		{
			return;
		}
		ParticleAnimator a = mAnimator;

		ParticleSystem.ForceOverLifetimeModule force = mSystem.forceOverLifetime;
		bool hasForce = a.force != Vector3.zero || a.rndForce != Vector3.zero;
		force.enabled = hasForce;
		if (hasForce)
		{
			Vector3 half = a.rndForce * 0.5f;
			force.space = ParticleSystemSimulationSpace.World;
			force.x = new ParticleSystem.MinMaxCurve(a.force.x - half.x, a.force.x + half.x);
			force.y = new ParticleSystem.MinMaxCurve(a.force.y - half.y, a.force.y + half.y);
			force.z = new ParticleSystem.MinMaxCurve(a.force.z - half.z, a.force.z + half.z);
			force.randomized = a.rndForce != Vector3.zero;
		}

		// Legacy damping multiplied velocity by damping^dt (1 = none).
		ParticleSystem.LimitVelocityOverLifetimeModule limit = mSystem.limitVelocityOverLifetime;
		bool hasDamping = a.damping < 0.999f;
		limit.enabled = hasDamping;
		if (hasDamping)
		{
			limit.limit = 100000f;
			limit.dampen = 0f;
			limit.drag = a.damping <= 0.0001f ? 50f : Mathf.Min(50f, -Mathf.Log(a.damping));
			limit.multiplyDragByParticleSize = false;
			limit.multiplyDragByParticleVelocity = false;
		}

		// Legacy sizeGrow grew the size by that fraction every second: after t seconds a particle is
		// e^(sizeGrow * t) times its starting size. The curve below follows that. The shock rings (and the
		// big landing made of them) grow at 48 and 80 a second and live for up to 2.4 seconds: e^115 is more
		// than a float holds (the curve then had invalid keys and setting it up threw an exception), and
		// long before that the ring is far larger than the screen. So the curve follows the growth up to
		// e^MaxGrowth and stays there for the rest of the particle's life.
		ParticleSystem.SizeOverLifetimeModule size = mSystem.sizeOverLifetime;
		bool hasGrow = Mathf.Abs(a.sizeGrow) > 0.0001f;
		size.enabled = hasGrow;
		if (hasGrow)
		{
			const float MaxGrowth = 16f;
			const int steps = 16;
			float life = Mathf.Max(0.01f, (minEnergy + maxEnergy) * 0.5f);
			float total = a.sizeGrow * life;
			float top = Mathf.Clamp(total, -MaxGrowth, MaxGrowth);
			// The part of the life in which the growth (or shrinking) reaches that limit.
			float span = Mathf.Abs(total) > MaxGrowth ? MaxGrowth / Mathf.Abs(total) : 1f;
			float peak = Mathf.Max(1f, Mathf.Exp(top));
			List<Keyframe> keys = new List<Keyframe>();
			for (int i = 0; i <= steps; i++)
			{
				float part = (float)i / steps;
				keys.Add(new Keyframe(span * part, Mathf.Exp(top * part) / peak));
			}
			if (span < 1f)
			{
				keys.Add(new Keyframe(1f, Mathf.Exp(top) / peak));
			}
			AnimationCurve curve = new AnimationCurve(keys.ToArray());
			for (int i = 0; i < curve.length; i++)
			{
				curve.SmoothTangents(i, 0f);
			}
			size.size = new ParticleSystem.MinMaxCurve(peak, curve);
		}

		ParticleSystem.ColorOverLifetimeModule color = mSystem.colorOverLifetime;
		bool hasColor = a.doesAnimateColor && a.colorAnimation != null && a.colorAnimation.Length > 1;
		color.enabled = hasColor;
		if (hasColor)
		{
			int n = Mathf.Min(8, a.colorAnimation.Length);
			GradientColorKey[] ck = new GradientColorKey[n];
			GradientAlphaKey[] ak = new GradientAlphaKey[n];
			for (int i = 0; i < n; i++)
			{
				float t = (float)i / (n - 1);
				Color c = a.colorAnimation[i];
				ck[i] = new GradientColorKey(new Color(c.r, c.g, c.b, 1f), t);
				ak[i] = new GradientAlphaKey(c.a, t);
			}
			Gradient g = new Gradient();
			g.SetKeys(ck, ak);
			color.color = new ParticleSystem.MinMaxGradient(g);
		}

		ParticleSystem.VelocityOverLifetimeModule vel = mSystem.velocityOverLifetime;
		Vector3 axis = a.localRotationAxis != Vector3.zero ? a.localRotationAxis : a.worldRotationAxis;
		bool hasOrbit = axis != Vector3.zero;
		vel.enabled = hasOrbit;
		if (hasOrbit)
		{
			vel.space = a.localRotationAxis != Vector3.zero ? ParticleSystemSimulationSpace.Local : ParticleSystemSimulationSpace.World;
			vel.x = new ParticleSystem.MinMaxCurve(0f);
			vel.y = new ParticleSystem.MinMaxCurve(0f);
			vel.z = new ParticleSystem.MinMaxCurve(0f);
			vel.orbitalX = new ParticleSystem.MinMaxCurve(axis.x);
			vel.orbitalY = new ParticleSystem.MinMaxCurve(axis.y);
			vel.orbitalZ = new ParticleSystem.MinMaxCurve(axis.z);
			vel.radial = new ParticleSystem.MinMaxCurve(0f);
		}
	}

	public void ApplyRenderer()
	{
		if (mSystemRenderer == null)
		{
			return;
		}
		if (mRenderer == null)
		{
			mSystemRenderer.enabled = false;
			return;
		}
		ParticleRenderer r = mRenderer;
		mSystemRenderer.enabled = r.enabled;
		if (r.materials != null && r.materials.Length > 0)
		{
			mSystemRenderer.sharedMaterial = r.materials[0];
		}
		mSystemRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
		mSystemRenderer.receiveShadows = false;
		mSystemRenderer.sortMode = ParticleSystemSortMode.None;
		mSystemRenderer.cameraVelocityScale = r.cameraVelocityScale;
		mLegacyMaxSize = r.maxParticleSize;
		ApplyMaxParticleSize();
		switch (r.stretchParticles)
		{
		case 2:
			mSystemRenderer.renderMode = ParticleSystemRenderMode.Billboard;
			mSystemRenderer.sortMode = ParticleSystemSortMode.Distance;
			break;
		case 3:
			mSystemRenderer.renderMode = ParticleSystemRenderMode.Stretch;
			mSystemRenderer.lengthScale = r.lengthScale;
			mSystemRenderer.velocityScale = r.velocityScale;
			break;
		case 4:
			mSystemRenderer.renderMode = ParticleSystemRenderMode.HorizontalBillboard;
			break;
		case 5:
			mSystemRenderer.renderMode = ParticleSystemRenderMode.VerticalBillboard;
			break;
		default:
			mSystemRenderer.renderMode = ParticleSystemRenderMode.Billboard;
			break;
		}
		if (mSystem != null)
		{
			ParticleSystem.TextureSheetAnimationModule sheet = mSystem.textureSheetAnimation;
			bool animated = r.uvAnimationXTile > 1 || r.uvAnimationYTile > 1;
			sheet.enabled = animated;
			if (animated)
			{
				sheet.numTilesX = Mathf.Max(1, r.uvAnimationXTile);
				sheet.numTilesY = Mathf.Max(1, r.uvAnimationYTile);
				sheet.animation = ParticleSystemAnimationType.WholeSheet;
				sheet.cycleCount = Mathf.Max(1, Mathf.RoundToInt(r.uvAnimationCycles));
			}
		}
	}

	// The legacy maxParticleSize was a fraction of the view's HEIGHT; the ParticleSystem's is a fraction of its
	// WIDTH (measured in both orientations). Passed on unchanged, capped effects (the shock rings of jumps and
	// landings, glows) were 1.8x too big on a 16:9 screen and 2.2x on a 22:9 phone, and too small in portrait.
	private void ApplyMaxParticleSize()
	{
		if (mSystemRenderer == null || mLegacyMaxSize < 0f)
		{
			return;
		}
		mAppliedAspect = ViewAspect();
		mSystemRenderer.maxParticleSize = Mathf.Max(0.0001f, mLegacyMaxSize / mAppliedAspect);
	}

	private static float ViewAspect()
	{
		Camera cam = Camera.main;
		Rect r = cam != null ? cam.pixelRect : new Rect(0f, 0f, Screen.width, Screen.height);
		return r.width > 0f && r.height > 0f ? r.width / r.height : 1f;
	}

	private void LateUpdate()
	{
		if (!Setup())
		{
			return;
		}
		if (Mathf.Abs(ViewAspect() - mAppliedAspect) > 0.001f)
		{
			ApplyMaxParticleSize();   // the window or the phone turned
		}
		if (Time.timeScale > 0f)
		{
			if (mSystem.isPaused || !mSystem.isPlaying)
			{
				mSystem.Play(false);
			}
			Tick(Time.deltaTime);
		}
	}

	// Legacy API: advance the effect manually (the game calls this while paused).
	public void Simulate(float deltaTime)
	{
		if (!Setup() || deltaTime <= 0f)
		{
			return;
		}
		Tick(deltaTime);
		if (mSystem != null)
		{
			mSystem.Simulate(deltaTime, false, false, false);
		}
	}

	private void Tick(float dt)
	{
		Vector3 position = transform.position;
		Vector3 emitterVelocity = dt > 0f ? (position - mLastPosition) / dt : Vector3.zero;
		mLastPosition = position;
		int alive = mSystem.particleCount;
		if (alive > 0)
		{
			mHadParticles = true;
		}
		mSinceBurst += dt;
		bool autodestruct = mAnimator != null && mAnimator.autodestruct;
		if (autodestruct && mHadParticles && alive == 0 && (!m_Emit || oneShot))
		{
			// Legacy autodestruct: remove the object once all of its particles have died.
			Destroy(gameObject);
			return;
		}
		if (!m_Emit)
		{
			return;
		}
		if (oneShot)
		{
			if (!mOneShotFired || (alive == 0 && mSinceBurst > minEnergy))
			{
				EmitParticles(RandomCount(), emitterVelocity);
				mOneShotFired = true;
				mSinceBurst = 0f;
			}
		}
		else
		{
			mAccumulator += Random.Range(minEmission, maxEmission) * dt;
			int count = (int)mAccumulator;
			mAccumulator -= count;
			EmitParticles(count, emitterVelocity);
		}
	}

	private int RandomCount()
	{
		return Mathf.Max(0, Mathf.RoundToInt(Random.Range(minEmission, maxEmission)));
	}

	public void Emit()
	{
		Emit(RandomCount());
	}

	public void Emit(int count)
	{
		if (Setup())
		{
			EmitParticles(count, Vector3.zero);
			mOneShotFired = true;
			mSinceBurst = 0f;
		}
	}

	public void ClearParticles()
	{
		if (Setup())
		{
			mSystem.Clear(false);
			mHadParticles = false;
		}
	}

	private void EmitParticles(int count, Vector3 emitterVelocity)
	{
		if (count <= 0)
		{
			return;
		}
		Transform t = transform;
		Quaternion rotation = t.rotation;
		Quaternion inverse = Quaternion.Inverse(rotation);
		float range = Mathf.Clamp01(minEmitterRange);
		for (int i = 0; i < count; i++)
		{
			Vector3 dir = Random.onUnitSphere;
			float radius = Mathf.Lerp(range, 1f, Mathf.Pow(Random.value, 1f / 3f));
			Vector3 local = Vector3.Scale(dir * radius, ellipsoid);

			Vector3 localVel = localVelocity + new Vector3(
				rndVelocity.x * (Random.value - 0.5f),
				rndVelocity.y * (Random.value - 0.5f),
				rndVelocity.z * (Random.value - 0.5f));
			if (tangentVelocity != Vector3.zero)
			{
				Vector3 up = Mathf.Abs(dir.y) > 0.99f ? Vector3.forward : Vector3.up;
				Vector3 tangent = Vector3.Cross(up, dir).normalized;
				Vector3 bitangent = Vector3.Cross(dir, tangent);
				localVel += tangent * tangentVelocity.x + bitangent * tangentVelocity.y + dir * tangentVelocity.z;
			}
			Vector3 worldVel = worldVelocity + rotation * localVel + emitterVelocity * emitterVelocityScale;

			ParticleSystem.EmitParams p = new ParticleSystem.EmitParams();
			if (useWorldSpace)
			{
				p.position = t.position + rotation * local;
				p.velocity = worldVel;
			}
			else
			{
				p.position = local;
				p.velocity = inverse * worldVel;
			}
			p.startSize = Random.Range(minSize, maxSize);
			p.startLifetime = Mathf.Max(0.01f, Random.Range(minEnergy, maxEnergy));
			p.startColor = Color.white;
			p.rotation = rndRotation ? Random.Range(0f, 360f) : 0f;
			p.angularVelocity = angularVelocity + (rndAngularVelocity != 0f ? Random.Range(-rndAngularVelocity, rndAngularVelocity) : 0f);
			mSystem.Emit(p, 1);
		}
	}
}
