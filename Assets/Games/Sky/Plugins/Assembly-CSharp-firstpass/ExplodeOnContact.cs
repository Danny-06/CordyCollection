using UnityEngine;

public class ExplodeOnContact : MonoBehaviour
{
	public Transform explosionParticlePrefab;

	private bool already;

	private void OnCollisionEnter(Collision collision0)
	{
		if (already)
		{
			return;
		}
		if (collision0.relativeVelocity.sqrMagnitude > 4f)
		{
			Rigidbody rigidbody = collision0.rigidbody;
			Rigidbody rigidbody2 = base.GetComponent<Rigidbody>();
			Transform transform = SceneHelper.Duplicate(explosionParticlePrefab, base.transform.position);
			ParticleEmitter[] componentsInChildren = transform.GetComponentsInChildren<ParticleEmitter>();
			foreach (ParticleEmitter particleEmitter in componentsInChildren)
			{
				Vector3 worldVelocity = particleEmitter.worldVelocity;
				worldVelocity.x += (rigidbody2.velocity.x + rigidbody.velocity.x) * 0.5f;
				worldVelocity.z += (rigidbody2.velocity.z + rigidbody.velocity.z) * 0.5f;
				particleEmitter.worldVelocity = worldVelocity;
			}
			Vector3 velocity = rigidbody2.velocity;
			if (velocity.x > 8f)
			{
				velocity.y = 0f;
			}
			rigidbody.velocity += velocity * 0.5f;
			CordyJump controller = Cordy.Inst.GetController<CordyJump>();
			controller.DoubleJumps = ((Options.Inst.difficulty != Difficulty.Easy) ? 1 : 2);
			controller.JumpAssists = 1;
			Renderer[] componentsInChildren2 = GetComponentsInChildren<Renderer>();
			foreach (Renderer renderer in componentsInChildren2)
			{
				renderer.enabled = false;
			}
			Jukebox.Inst.PlaySFX("SFX_CS_MeteorExplodes");
			already = true;
		}
	}
}
