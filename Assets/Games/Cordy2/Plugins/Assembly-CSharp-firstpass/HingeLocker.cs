using UnityEngine;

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
		if (lockAtMin && angle - 0.25f < hingeJoint.limits.min)
		{
			JointLimits limits = hingeJoint.limits;
			limits.max = limits.min;
			hingeJoint.limits = limits;
			if (onLocked != null)
			{
				onLocked(this);
			}
			base.enabled = false;
		}
		else if (lockAtMax && angle + 0.25f > hingeJoint.limits.max)
		{
			JointLimits limits2 = hingeJoint.limits;
			limits2.min = limits2.max;
			hingeJoint.limits = limits2;
			if (onLocked != null)
			{
				onLocked(this);
			}
			base.enabled = false;
		}
	}
}
