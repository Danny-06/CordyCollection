using System.Collections;
using UnityEngine;

public class ConstrainedPushBlock : Dispatcher
{
	public Rigidbody pushDetectBody;

	public Vector3 pushVector;

	public Interpolator pushMovement = new Interpolator(1f, Interpolator.SlopeType.Slow, Interpolator.SlopeType.Linear);

	public float bounceDist = 0.2f;

	public float bounceDuration = 0.4f;

	public bool dragPusherAlong = true;

	public string forcePusherAnimName = "push";

	public bool alreadyPushed;

	private Rigidbody pusher;

	private Vector3 origPos;

	private Transform root;

	public event Callback onPushStarted;

	public event Callback onPushEnded;

	private void Start()
	{
		root = base.transform;
		origPos = root.position;
		if (!pushDetectBody)
		{
			pushDetectBody = SceneHelper.GetComponentInChildrenIncludingDisabled<Rigidbody>(root);
		}
		if ((bool)pushDetectBody)
		{
			ConstrainedPushBlockHelper orAddComponent = SceneHelper.GetOrAddComponent<ConstrainedPushBlockHelper>(pushDetectBody.gameObject);
			orAddComponent.owner = this;
		}
		if (alreadyPushed)
		{
			if (onPushStarted != null)
			{
				onPushStarted(this);
			}
			root.position = origPos + pushVector;
			if (onPushEnded != null)
			{
				onPushEnded(this);
			}
			base.enabled = false;
		}
	}

	public void OnChildTrigger(Collider collider)
	{
		if (alreadyPushed || !Cordy.Inst)
		{
			return;
		}
		float num = Vector3.Dot(Cordy.Inst.Body.velocity, pushVector.normalized);
		if (num < 0.0001f)
		{
			return;
		}
		pusher = SceneHelper.SearchUpwardsFor<Rigidbody>(collider.transform);
		if (!(pusher == null) && pusher.gameObject.layer == 11)
		{
			UpdateMgr.Inst.StartSequence(base.gameObject, DoGetPushed());
			alreadyPushed = true;
			if (onPushStarted != null)
			{
				onPushStarted(this);
			}
		}
	}

	public void OnChildCollision(Collision collision)
	{
		if (alreadyPushed)
		{
			return;
		}
		float num = -1f;
		ContactPoint[] contacts = collision.contacts;
		foreach (ContactPoint contactPoint in contacts)
		{
			float num2 = Vector3.Dot(contactPoint.normal, pushVector.normalized);
			if (num2 > num)
			{
				num = num2;
			}
		}
		float num3 = Vector3.Dot(collision.relativeVelocity.normalized, pushVector.normalized);
		if (num3 < 0.0001f || num < 0.85f)
		{
			return;
		}
		pusher = collision.rigidbody;
		if (pusher == null)
		{
			pusher = SceneHelper.SearchUpwardsFor<Rigidbody>(collision.collider.transform);
		}
		if (!(pusher == null) && pusher.gameObject.layer == 11 && !(collision.collider.transform.position.y > base.transform.position.y + 0.25f))
		{
			UpdateMgr.Inst.StartSequence(base.gameObject, DoGetPushed());
			alreadyPushed = true;
			if (onPushStarted != null)
			{
				onPushStarted(this);
			}
		}
	}

	private IEnumerator DoGetPushed()
	{
		if ((bool)Jukebox.Inst)
		{
			Jukebox.Inst.PlaySFX("SFX_C2_Throw", 0.5f);
		}
		if (forcePusherAnimName.Length != 0 || dragPusherAlong)
		{
			Cordy.Inst.Rig.BeginManualFX(null);
			if (forcePusherAnimName.Length != 0)
			{
				Cordy.Inst.Rig.Player.BlendTo(forcePusherAnimName);
			}
			Cordy.Inst.Rig.tipsy = false;
			Cordy.Inst.GetComponent<CordyFX>().SetIdleWeight(0f);
			pusher.velocity *= 0.5f;
		}
		Vector3 pushDir = pushVector.normalized;
		Transform pusherTransform = ((!pusher) ? null : pusher.transform);
		Vector3 prevPos = origPos;
		pushMovement.Init();
		while (!pushMovement.AtEnd)
		{
			Vector3 newPos = pushMovement.Advance(Time.deltaTime, origPos, origPos + pushVector);
			root.position = newPos;
			if (dragPusherAlong && (bool)pusherTransform)
			{
				pusherTransform.position += newPos - prevPos + pusher.velocity * Time.deltaTime;
				if (MathUtil.Abs(pushDir.x) > MathUtil.Abs(pushDir.y))
				{
					float movingAwayDot = MathUtil.Max(0f, 0f - Vector3.Dot(pusher.velocity, pushDir));
					if (movingAwayDot > 0.0001f)
					{
						pusher.velocity += movingAwayDot * pushDir;
					}
				}
				else
				{
					pusher.velocity = Vector3.zero;
				}
			}
			prevPos = newPos;
			yield return null;
		}
		root.position = origPos + pushVector;
		if (onPushEnded != null)
		{
			onPushEnded(this);
		}
		if ((bool)Jukebox.Inst)
		{
			Jukebox.Inst.PlaySFX("SFX_C2_Connect", 2f);
		}
		if (forcePusherAnimName.Length != 0 || dragPusherAlong)
		{
			Cordy.Inst.Rig.EndManualFX(null);
		}
		Vector3 backMax = pushDir * (0f - bounceDist);
		float invBounceDuration = 1f / bounceDuration;
		for (float t = 0f; t < 1f; t += invBounceDuration * Time.deltaTime)
		{
			root.position = origPos + pushVector + backMax * (4f * (t - t * t));
			if ((bool)pusher && !pusher.isKinematic)
			{
				pusher.velocity = Vector3.zero;
			}
			yield return null;
		}
		root.position = origPos + pushVector;
		if ((bool)Jukebox.Inst)
		{
			Jukebox.Inst.PlaySFX("SFX_C2_Connect");
		}
		base.enabled = false;
	}
}
