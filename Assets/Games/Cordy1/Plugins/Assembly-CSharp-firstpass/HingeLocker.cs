using UnityEngine;

[RequireComponent(typeof(HingeJoint))]
public class HingeLocker : Dispatcher
{
	public bool lockAtMin = true;

	public bool lockAtMax = true;

	private HingeJoint hingeJoint;

	public event Callback onLocked;

	private void Start()
	{
		hingeJoint = GetComponent<HingeJoint>();
		if (!hingeJoint)
		{
			base.enabled = false;
		}
	}

	private void Update()
	{
		if (!hingeJoint.useLimits)
		{
			return;
		}
		float angle = hingeJoint.angle;
		// Port: a stop beyond 177 degrees is reached at 177 in this Unity version (PortCompat.HingeStop).
		if (lockAtMin && angle - 0.25f < PortCompat.HingeStop(hingeJoint.limits.min))
		{
			// Port: the original made both limits equal here, which held the hinge at this angle. In this
			// Unity version that sends the hinge back to its starting angle: see PortCompat.LockHinge.
			PortCompat.LockHinge(hingeJoint, hingeJoint.limits.min);
			if (onLocked != null)
			{
				onLocked(this);
			}
			base.enabled = false;
		}
		else if (lockAtMax && angle + 0.25f > PortCompat.HingeStop(hingeJoint.limits.max))
		{
			// Port: as above.
			PortCompat.LockHinge(hingeJoint, hingeJoint.limits.max);
			if (onLocked != null)
			{
				onLocked(this);
			}
			base.enabled = false;
		}
	}
}
