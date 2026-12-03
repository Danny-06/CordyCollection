using UnityEngine;

// Compatibility replacement for the removed legacy ParticleRenderer. Holds the old data; ParticleEmitter applies it.
public class ParticleRenderer : MonoBehaviour
{
	public Material[] materials = new Material[0];
	public float cameraVelocityScale;
	// Legacy ParticleRenderMode: 0 billboard, 2 sorted billboard, 3 stretch, 4 horizontal, 5 vertical.
	public int stretchParticles;
	[SerializeField] private float m_LengthScale = 2f;
	[SerializeField] private float m_VelocityScale;
	[SerializeField] private float m_MaxParticleSize = 0.25f;
	public int uvAnimationXTile = 1;
	public int uvAnimationYTile = 1;
	public float uvAnimationCycles = 1f;

	public float lengthScale
	{
		get { return m_LengthScale; }
		set { m_LengthScale = value; Apply(); }
	}

	public float velocityScale
	{
		get { return m_VelocityScale; }
		set { m_VelocityScale = value; Apply(); }
	}

	public float maxParticleSize
	{
		get { return m_MaxParticleSize; }
		set { m_MaxParticleSize = value; Apply(); }
	}

	public Material material
	{
		get { return materials != null && materials.Length > 0 ? materials[0] : null; }
		set { materials = new Material[1] { value }; Apply(); }
	}

	public Material sharedMaterial
	{
		get { return material; }
		set { material = value; }
	}

	private void OnEnable() { Apply(); }

	private void OnDisable() { Apply(); }

	private void Apply()
	{
		ParticleEmitter emitter = GetComponent<ParticleEmitter>();
		if (emitter != null)
		{
			emitter.ApplyRenderer();
		}
	}
}
