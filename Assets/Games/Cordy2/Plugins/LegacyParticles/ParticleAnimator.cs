using UnityEngine;

// Compatibility replacement for the removed legacy ParticleAnimator. Holds the old data; ParticleEmitter applies it.
public class ParticleAnimator : MonoBehaviour
{
	public bool doesAnimateColor = true;
	public Color[] colorAnimation = new Color[5];
	public Vector3 worldRotationAxis;
	public Vector3 localRotationAxis;
	public float sizeGrow;
	public Vector3 rndForce;
	public Vector3 force;
	[SerializeField] private float m_Damping = 1f;
	public bool autodestruct;

	public float damping
	{
		get { return m_Damping; }
		set
		{
			m_Damping = value;
			ParticleEmitter emitter = GetComponent<ParticleEmitter>();
			if (emitter != null)
			{
				emitter.ApplyAnimator();
			}
		}
	}
}
