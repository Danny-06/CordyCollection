using UnityEngine;

public class LightningArc : ReloadableMonoBehaviour
{
	public Transform target;

	public int zigs = 100;

	public float speed = 1f;

	public float scale = 1f;

	public float xMod = 0.1365143f;

	public float yMod = 2.21688f;

	public float zMod = 2.5564f;

	private Perlin noise;

	private float oneOverZigs;

	// Port: the legacy Particle API is gone; the particles of the ParticleSystem that the ParticleEmitter shim
	// drives are moved instead.
	private ParticleSystem.Particle[] particles;

	private ParticleEmitter emitter;

	private void Start()
	{
		oneOverZigs = 1f / (float)zigs;
		emitter = GetComponent<ParticleEmitter>();
		emitter.emit = false;
		emitter.Emit(zigs);
		particles = new ParticleSystem.Particle[zigs];
	}

	private void Update()
	{
		if (noise == null)
		{
			noise = new Perlin();
		}
		ParticleSystem system = emitter != null ? emitter.system : null;
		if (system == null)
		{
			return;
		}
		int count = system.GetParticles(particles);
		float num = Time.time * speed * xMod;
		float num2 = Time.time * speed * yMod;
		float num3 = Time.time * speed * zMod;
		for (int i = 0; i < count; i++)
		{
			Vector3 vector = Vector3.Lerp(Vector3.zero, target.localPosition - base.transform.localPosition, oneOverZigs * (float)i);
			Vector3 vector2 = new Vector3(noise.Noise(num + vector.x, num + vector.y, num + vector.z), noise.Noise(num2 + vector.x, num2 + vector.y, num2 + vector.z), noise.Noise(num3 + vector.x, num3 + vector.y, num3 + vector.z));
			vector += vector2 * scale * ((float)i * oneOverZigs);
			vector = Vector3.Lerp(vector, target.localPosition - base.transform.localPosition, oneOverZigs * (float)i);
			particles[i].position = vector;
		}
		system.SetParticles(particles, count);
	}
}
