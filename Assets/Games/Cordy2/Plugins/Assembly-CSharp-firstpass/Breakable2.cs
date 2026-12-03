using System.Collections;
using UnityEngine;

public class Breakable2 : Dispatcher
{
	public enum BlockStyle
	{
		Small = 0,
		Normal = 1,
		Large = 2,
		Huge = 3
	}

	public enum NeighborEffect
	{
		None = 0,
		Dislodge = 1,
		Break = 2,
		UnBreak = 3
	}

	public BlockStyle style = BlockStyle.Normal;

	public bool physicalSmash = true;

	public bool specialOnly;

	public bool startBroken;

	public NeighborEffect upEffect = NeighborEffect.Dislodge;

	public NeighborEffect leftEffect;

	public NeighborEffect rightEffect;

	public NeighborEffect downEffect;

	private Transform root;

	private Transform[] transforms;

	private Renderer[] renderers;

	private new Rigidbody rigidbody;

	private Breakable2[] neighborsToDislodge;

	private Breakable2[] neighborsToBreak;

	private Breakable2[] neighborsToUnBreak;

	private Vector3 origLocalPosition;

	private Quaternion origLocalRotation;

	private bool broken;

	private bool intialized;

	private float dislodgeTime;

	private int processedFrame;

	private bool enableFX;

	private CoroutineHandle showSequence;

	private bool unbreaking;

	private bool impendingBreakActive;

	public event Callback onBreak;

	public event Callback onUnBreak;

	private void Start()
	{
		if (!intialized)
		{
			Init();
		}
		if (startBroken)
		{
			Break();
			startBroken = false;
		}
		enableFX = true;
	}

	private void Init()
	{
		root = base.transform;
		transforms = GetComponentsInChildren<Transform>(true);
		renderers = GetComponentsInChildren<Renderer>(true);
		rigidbody = base.GetComponent<Rigidbody>();
		broken = !root.gameObject.activeInHierarchy;
		neighborsToDislodge = new Breakable2[0];
		neighborsToBreak = new Breakable2[0];
		neighborsToUnBreak = new Breakable2[0];
		PopulateNeighborArray(base.transform.up, upEffect);
		PopulateNeighborArray(-base.transform.right, leftEffect);
		PopulateNeighborArray(base.transform.right, rightEffect);
		PopulateNeighborArray(-base.transform.up, downEffect);
		origLocalPosition = root.localPosition;
		origLocalRotation = root.localRotation;
		intialized = true;
	}

	private void PopulateNeighborArray(Vector3 direction, NeighborEffect effect)
	{
		if (effect == NeighborEffect.None)
		{
			return;
		}
		RaycastHit[] array = Physics.SphereCastAll(root.position, 0.25f, direction, 0.5f);
		RaycastHit[] array2 = array;
		foreach (RaycastHit raycastHit in array2)
		{
			Breakable2 component = raycastHit.collider.GetComponent<Breakable2>();
			if ((bool)component && component != this)
			{
				if (effect == NeighborEffect.Dislodge)
				{
					ArrayHelper.AddIfUnique(ref neighborsToDislodge, component);
				}
				if (effect == NeighborEffect.Break)
				{
					ArrayHelper.AddIfUnique(ref neighborsToBreak, component);
				}
				if (effect == NeighborEffect.UnBreak)
				{
					ArrayHelper.AddIfUnique(ref neighborsToUnBreak, component);
				}
			}
		}
	}

	public void Dislodge(Dispatcher sender = null)
	{
		if (!intialized)
		{
			Init();
		}
		if (broken || !rigidbody.isKinematic)
		{
			return;
		}
		rigidbody.isKinematic = false;
		rigidbody.WakeUp();
		if (specialOnly)
		{
			rigidbody.AddForce(-(Random.onUnitSphere * 3f + rigidbody.position - Cordy.Inst.Body.position) + new Vector3(0f, 10f, 0f), ForceMode.VelocityChange);
			if (Random.value < 0.25f)
			{
				rigidbody.AddTorque(Vector3.forward * 2f, ForceMode.VelocityChange);
			}
		}
		else
		{
			rigidbody.AddForceAtPosition(MathUtil.Rescale(rigidbody.position - Cordy.Inst.Body.position, 12f), Cordy.Inst.Body.position, ForceMode.VelocityChange);
		}
		dislodgeTime = Time.time;
		Breakable2[] array = neighborsToDislodge;
		foreach (Breakable2 breakable in array)
		{
			breakable.Dislodge();
		}
		PlanarStream.DisableAutomaticDespawn(root);
	}

	private void OnCollisionEnter(Collision collision)
	{
		Rigidbody rigidbody = collision.rigidbody;
		if (rigidbody != null)
		{
			OnBreakerCollided(rigidbody.GetComponent<BreakerHook>());
		}
		if (this.rigidbody.isKinematic)
		{
			return;
		}
		if (rigidbody == Cordy.Inst.Body)
		{
			Break();
			impendingBreakActive = false;
		}
		else if (collision.relativeVelocity.sqrMagnitude > 1f)
		{
			if (Time.time - dislodgeTime > 0.2f)
			{
				Break();
				impendingBreakActive = false;
			}
			else if (!impendingBreakActive)
			{
				UpdateMgr.Inst.StartSequence(base.gameObject, DoImpendingBreak(), SequenceType.Normal, true);
			}
		}
	}

	private IEnumerator DoImpendingBreak()
	{
		impendingBreakActive = true;
		while (Time.time - dislodgeTime <= 2f && rigidbody.velocity.sqrMagnitude > 0.040000003f)
		{
			yield return null;
		}
		if (impendingBreakActive)
		{
			Break();
			impendingBreakActive = false;
		}
	}

	private void OnTriggerEnter(Collider c)
	{
		if (c.isTrigger)
		{
			OnBreakerCollided(c.GetComponent<BreakerHook>());
		}
	}

	private void OnBreakerCollided(BreakerHook breaker)
	{
		if (!(breaker != null) || unbreaking)
		{
			return;
		}
		Vector3 position = root.position;
		if (!breaker.Break(position) || specialOnly)
		{
			return;
		}
		if (!physicalSmash || !rigidbody.isKinematic || Random.value < 0.25f)
		{
			Break();
		}
		else
		{
			Vector3 position2 = Cordy.Inst.Root.position;
			if ((position2 - position).sqrMagnitude < 1f)
			{
				Break();
			}
			else
			{
				Dislodge();
			}
		}
		breaker.OnBreak();
	}

	public void Break(Dispatcher sender = null)
	{
		if (!intialized)
		{
			Init();
		}
		if (broken)
		{
			return;
		}
		broken = true;
		if (!rigidbody.isKinematic)
		{
			rigidbody.isKinematic = true;
		}
		if (enableFX)
		{
			if (GlobalEmitters.Inst != null)
			{
				GlobalEmitters.Emitter emitter;
				switch (style)
				{
				default:
					emitter = GlobalEmitters.Inst.blockBreakSmall;
					break;
				case BlockStyle.Normal:
					emitter = GlobalEmitters.Inst.blockBreak;
					break;
				case BlockStyle.Large:
					emitter = GlobalEmitters.Inst.blockBreakLarge;
					break;
				case BlockStyle.Huge:
					emitter = GlobalEmitters.Inst.blockBreakHuge;
					break;
				}
				GlobalEmitters.Inst.EmitAt(emitter, root.position);
			}
			Jukebox.Inst.PlaySFX("SFX_SmashBox", GetPitch());
		}
		if (showSequence != null)
		{
			UpdateMgr.Inst.StopSequence(showSequence);
			showSequence = null;
		}
		Activate(false);
		Breakable2[] array = neighborsToDislodge;
		foreach (Breakable2 breakable in array)
		{
			breakable.Dislodge();
		}
		Breakable2[] array2 = neighborsToBreak;
		foreach (Breakable2 breakable2 in array2)
		{
			breakable2.Break();
		}
		if (onBreak != null && !startBroken)
		{
			onBreak(this);
		}
	}

	public void UnBreak(Dispatcher sender = null)
	{
		int frameCount = Time.frameCount;
		if (processedFrame == frameCount)
		{
			return;
		}
		processedFrame = frameCount;
		if (!intialized)
		{
			Init();
		}
		if (broken || !rigidbody.isKinematic || impendingBreakActive)
		{
			broken = false;
			if (!rigidbody.isKinematic)
			{
				rigidbody.isKinematic = true;
				PlanarStream.ReEnableAutomaticDespawn(root);
			}
			impendingBreakActive = false;
			root.localPosition = origLocalPosition;
			root.localRotation = origLocalRotation;
			float num = 0f;
			if (enableFX)
			{
				if (GlobalEmitters.Inst != null)
				{
					GlobalEmitters.Emitter emitter;
					switch (style)
					{
					default:
						emitter = GlobalEmitters.Inst.blockUnBreakSmall;
						break;
					case BlockStyle.Normal:
						emitter = GlobalEmitters.Inst.blockUnBreak;
						break;
					case BlockStyle.Large:
						emitter = GlobalEmitters.Inst.blockUnBreakLarge;
						break;
					case BlockStyle.Huge:
						emitter = GlobalEmitters.Inst.blockUnBreakHuge;
						break;
					}
					num = emitter.emitter.maxEnergy;
					GlobalEmitters.Inst.EmitAt(emitter, root.position);
				}
				Jukebox.Inst.PlaySFX("SFX_SmashBox", 0f - GetPitch());
			}
			if (base.gameObject.activeInHierarchy)
			{
				ActivateCollidersOnly(true);
				unbreaking = true;
				UpdateMgr.Inst.StartSequence(base.gameObject, DoShowAfterDelay(num * 0.85f), SequenceType.Normal, true);
			}
			else
			{
				Activate(true);
			}
			if (onUnBreak != null)
			{
				onUnBreak(this);
			}
		}
		Breakable2[] array = neighborsToUnBreak;
		foreach (Breakable2 breakable in array)
		{
			breakable.UnBreak();
		}
	}

	private IEnumerator DoShowAfterDelay(float duration)
	{
		yield return WaitTimer.Wait(duration);
		ActivateGraphicsOnly(true);
		unbreaking = false;
	}

	private void ActivateCollidersOnly(bool flag)
	{
		int layer = ((!flag) ? 8 : 0);
		Transform[] array = transforms;
		foreach (Transform transform in array)
		{
			transform.gameObject.layer = layer;
		}
	}

	private void ActivateGraphicsOnly(bool flag)
	{
		Renderer[] array = renderers;
		foreach (Renderer renderer in array)
		{
			renderer.enabled = flag;
		}
	}

	private void Activate(bool flag)
	{
		int layer = ((!flag) ? 8 : 0);
		Transform[] array = transforms;
		foreach (Transform transform in array)
		{
			transform.gameObject.layer = layer;
		}
		Renderer[] array2 = renderers;
		foreach (Renderer renderer in array2)
		{
			renderer.enabled = flag;
		}
	}

	protected void OnEnable()
	{
		if (unbreaking)
		{
			ActivateGraphicsOnly(true);
			unbreaking = false;
		}
	}

	private float GetPitch()
	{
		return Random.Range(1.325f, 1.575f) + ((style != BlockStyle.Small) ? 0f : 0.3f);
	}
}
