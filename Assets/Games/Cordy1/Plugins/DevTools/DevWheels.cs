using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

// Port test helper, used by DevRemote: look at and change wheel colliders and moving bodies in the running game.
public static class DevWheels
{
	private static float Num(string text)
	{
		return float.Parse(text, System.Globalization.CultureInfo.InvariantCulture);
	}

	private static string Str(float value)
	{
		return value.ToString("0.####", System.Globalization.CultureInfo.InvariantCulture);
	}

	private static string PathOf(Transform t)
	{
		string path = t.name;
		while (t.parent != null)
		{
			t = t.parent;
			path = t.name + "/" + path;
		}
		return path;
	}

	private static string Curve(WheelFrictionCurve c)
	{
		return Str(c.extremumSlip) + "/" + Str(c.extremumValue) + " " + Str(c.asymptoteSlip) + "/" + Str(c.asymptoteValue) + " x" + Str(c.stiffness);
	}

	// wheels [name=value ...]: change every wheel collider of the scene, then list them.
	public static string Set(string[] a)
	{
		StringBuilder sb = new StringBuilder();
		WheelCollider[] wheels = UnityEngine.Object.FindObjectsOfType<WheelCollider>();
		foreach (WheelCollider w in wheels)
		{
			for (int i = 1; i < a.Length; i++)
			{
				int eq = a[i].IndexOf('=');
				if (eq < 0)
				{
					continue;
				}
				string key = a[i].Substring(0, eq);
				float v = Num(a[i].Substring(eq + 1));
				JointSpring s = w.suspensionSpring;
				WheelFrictionCurve f = w.forwardFriction;
				WheelFrictionCurve side = w.sidewaysFriction;
				switch (key)
				{
				case "spring": s.spring = v; w.suspensionSpring = s; break;
				case "damper": s.damper = v; w.suspensionSpring = s; break;
				case "target": s.targetPosition = v; w.suspensionSpring = s; break;
				case "dist": w.suspensionDistance = v; break;
				case "cy": w.center = new Vector3(w.center.x, v, w.center.z); break;
				case "motor": w.motorTorque = v; break;
				case "brake": w.brakeTorque = v; break;
				case "fstiff": f.stiffness = v; w.forwardFriction = f; break;
				case "sstiff": side.stiffness = v; w.sidewaysFriction = side; break;
				case "wdamp": w.wheelDampingRate = v; break;
				case "fapp": w.forceAppPointDistance = v; break;
				case "mass": w.mass = v; break;
				case "radius": w.radius = v; break;
				case "sub": w.ConfigureVehicleSubsteps(1000f, (int)v, (int)v); break;
				default: sb.Append("unknown wheel setting " + key + (char)10); break;
				}
			}
		}
		int shown = 0;
		foreach (WheelCollider w in wheels)
		{
			if (shown++ >= 6)
			{
				sb.Append("... " + wheels.Length + " wheels in all" + (char)10);
				break;
			}
			JointSpring s = w.suspensionSpring;
			Vector3 pos;
			Quaternion rot;
			w.GetWorldPose(out pos, out rot);
			Vector3 top = w.transform.TransformPoint(w.center);
			WheelHit hit;
			bool grounded = w.GetGroundHit(out hit);
			sb.Append(PathOf(w.transform) + ": radius " + Str(w.radius) + " travel " + Str(w.suspensionDistance) + " centre y " + Str(w.center.y)
				+ " spring " + Str(s.spring) + " damper " + Str(s.damper) + " target " + Str(s.targetPosition)
				+ " mass " + Str(w.mass) + " sprung " + Str(w.sprungMass) + " wheel damping " + Str(w.wheelDampingRate) + " force point " + Str(w.forceAppPointDistance)
				+ " | forward " + Curve(w.forwardFriction) + " sideways " + Curve(w.sidewaysFriction)
				+ " | motor " + Str(w.motorTorque) + " brake " + Str(w.brakeTorque) + " rpm " + Str(w.rpm)
				+ " | extended " + Str(Vector3.Dot(top - pos, w.transform.up)) + (grounded ? " grounded, force " + Str(hit.force) + " slip " + Str(hit.forwardSlip) + "/" + Str(hit.sidewaysSlip) : " in the air") + (char)10);
		}
		return sb.Length > 0 ? sb.ToString() : "no wheel collider in this scene";
	}

	// hinges [text]: every hinge joint whose path contains text, with its state.
	public static string Hinges(string filter)
	{
		StringBuilder sb = new StringBuilder();
		foreach (HingeJoint joint in UnityEngine.Object.FindObjectsOfType<HingeJoint>())
		{
			string path = PathOf(joint.transform);
			if (path.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0)
			{
				continue;
			}
			Rigidbody body = joint.GetComponent<Rigidbody>();
			JointLimits limits = joint.limits;
			sb.Append(path + ": turned " + Str(Mathf.DeltaAngle(0f, body.rotation.eulerAngles.z)) + ", joint angle " + Str(joint.angle) + " speed " + Str(joint.velocity)
				+ ", limits " + (joint.useLimits ? Str(limits.min) + ".." + Str(limits.max) + " bounce " + Str(limits.bounciness) + " contact " + Str(limits.contactDistance) : "off") + (joint.extendedLimits ? " (extended)" : "")
				+ (joint.useSpring ? ", spring " + Str(joint.spring.spring) + "/" + Str(joint.spring.damper) + " to " + Str(joint.spring.targetPosition) : "")
				+ (joint.useMotor ? ", motor " + Str(joint.motor.targetVelocity) + "/" + Str(joint.motor.force) : "")
				+ ", axis " + joint.axis.ToString("F2") + " anchor " + joint.anchor.ToString("F2") + " connected anchor " + joint.connectedAnchor.ToString("F2") + (joint.autoConfigureConnectedAnchor ? " (auto)" : "")
				+ " | body mass " + Str(body.mass) + " inertia " + body.inertiaTensor.ToString("F2") + " centre of mass " + body.centerOfMass.ToString("F2") + " turn rate " + body.angularVelocity.ToString("F2") + " constraints " + body.constraints + (body.IsSleeping() ? " asleep" : "") + (body.isKinematic ? " kinematic" : ""));
			HingeLocker locker = joint.GetComponent<HingeLocker>();
			if (locker != null)
			{
				sb.Append(" | locker " + (locker.enabled ? "waiting" : "finished") + ", at min " + locker.lockAtMin + ", at max " + locker.lockAtMax);
			}
			if (joint.GetComponent<FixedJoint>() != null)
			{
				sb.Append(" | held by a fixed joint");
			}
			sb.Append((char)10);
		}
		return sb.Length > 0 ? sb.ToString() : "no hinge matches " + filter;
	}

	// hingelimits text min max: set the limits of every hinge whose path contains text.
	public static string HingeLimits(string filter, float min, float max)
	{
		int count = 0;
		foreach (HingeJoint joint in UnityEngine.Object.FindObjectsOfType<HingeJoint>())
		{
			if (PathOf(joint.transform).IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0)
			{
				continue;
			}
			JointLimits limits = joint.limits;
			limits.min = min;
			limits.max = max;
			joint.limits = limits;
			joint.useLimits = true;
			count++;
		}
		return "limits " + Str(min) + ".." + Str(max) + " set on " + count + " hinges";
	}

	// turnbody text tz seconds: angular acceleration about the world z axis on the first matching body.
	public static IEnumerator Turn(string filter, float tz, float seconds, Action<string> output)
	{
		List<Rigidbody> found = Find(filter);
		if (found.Count == 0)
		{
			output("no moving body matches " + filter);
			yield break;
		}
		Rigidbody body = found[0];
		float from = body.rotation.eulerAngles.z;
		float most = 0f;
		float end = Time.time + seconds;
		WaitForFixedUpdate wait = new WaitForFixedUpdate();
		while (Time.time < end && body != null)
		{
			body.AddTorque(new Vector3(0f, 0f, tz), ForceMode.Acceleration);
			yield return wait;
			if (body != null)
			{
				most = Mathf.Max(most, Mathf.Abs(body.angularVelocity.z));
			}
		}
		if (body != null)
		{
			output("turned " + PathOf(body.transform) + " for " + Str(seconds) + " s: now at " + Str(Mathf.DeltaAngle(0f, body.rotation.eulerAngles.z)) + " (was " + Str(Mathf.DeltaAngle(0f, from)) + "), top turn rate " + Str(most) + ", turn rate now " + Str(body.angularVelocity.z));
		}
	}

	// triggers [text]: the player trigger zones. Which scenes hold them and whether a zone there would keep quiet
	// as "level being closed" right now (PortCompat.IsSceneClosing: during play none may), the zones Cordy is in,
	// and the zones whose path contains text.
	public static string Triggers(string filter)
	{
		StringBuilder sb = new StringBuilder();
		PlayerTrigger[] all = UnityEngine.Object.FindObjectsOfType<PlayerTrigger>();
		List<string> scenes = new List<string>();
		List<int> zones = new List<int>();
		List<int> closing = new List<int>();
		foreach (PlayerTrigger zone in all)
		{
			UnityEngine.SceneManagement.Scene scene = zone.gameObject.scene;
			string key = scene.name + " (loaded " + scene.isLoaded + ")";
			int at = scenes.IndexOf(key);
			if (at < 0)
			{
				at = scenes.Count;
				scenes.Add(key);
				zones.Add(0);
				closing.Add(0);
			}
			zones[at]++;
			if (PortCompat.IsSceneClosing(zone.gameObject))
			{
				closing[at]++;
			}
		}
		sb.Append(all.Length + " active player trigger zones" + (char)10);
		for (int i = 0; i < scenes.Count; i++)
		{
			sb.Append("  scene " + scenes[i] + ": " + zones[i] + " zones, " + closing[i] + " treated as closing" + (char)10);
		}
		foreach (PlayerTrigger zone in all)
		{
			string path = PathOf(zone.transform);
			if (zone.InStack || (filter.Length > 0 && path.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0))
			{
				sb.Append("  " + path + (zone.ContainsPlayer ? "  <- Cordy is in this one (the current zone)" : zone.InStack ? "  <- Cordy is in this one too (below the current zone)" : "") + (zone.enabled ? "" : " (script off)") + (char)10);
			}
		}
		return sb.ToString();
	}

	// setactive text 0|1: switch one object off or on, the way a script of the game does. The object is the first
	// one in the scene whose path ends with text, or else the first whose path contains it.
	public static string SetActive(string filter, bool on)
	{
		Transform found = null;
		foreach (Transform t in Resources.FindObjectsOfTypeAll<Transform>())
		{
			// Prefabs and other assets are not in a scene.
			if (!t.gameObject.scene.IsValid() || t.gameObject.hideFlags != HideFlags.None || t.gameObject.activeSelf == on)
			{
				continue;
			}
			string path = PathOf(t);
			if (path.EndsWith(filter, StringComparison.OrdinalIgnoreCase))
			{
				found = t;
				break;
			}
			if (found == null && path.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0)
			{
				found = t;
			}
		}
		if (found == null)
		{
			return "no object that is " + (on ? "off" : "on") + " matches " + filter;
		}
		found.gameObject.SetActive(on);
		return PathOf(found) + " is now " + (on ? "on" : "off");
	}

	// find text: the active objects whose name contains text (the first 30 are listed).
	public static string FindObjects(string filter)
	{
		StringBuilder sb = new StringBuilder();
		int count = 0;
		foreach (Transform t in UnityEngine.Object.FindObjectsOfType<Transform>())
		{
			if (t.name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0)
			{
				continue;
			}
			if (count++ < 30)
			{
				sb.Append("  " + PathOf(t) + " at " + t.position.ToString("F2") + ", scene " + t.gameObject.scene.name + (char)10);
			}
		}
		return count + " active objects with " + filter + " in their name" + (char)10 + sb.ToString();
	}

	// near x y z radius: the colliders within that distance of the point.
	public static string Near(Vector3 p, float radius)
	{
		StringBuilder sb = new StringBuilder();
		Collider[] hits = Physics.OverlapSphere(p, radius, -1, QueryTriggerInteraction.Collide);
		foreach (Collider c in hits)
		{
			Bounds b = c.bounds;
			sb.Append(PathOf(c.transform) + " [" + c.GetType().Name + "] layer " + c.gameObject.layer + (c.isTrigger ? " trigger" : "")
				+ (c.attachedRigidbody != null ? (c.attachedRigidbody.isKinematic ? " on kinematic body " : " on moving body ") + c.attachedRigidbody.name : " static")
				+ " box " + b.min.ToString("F2") + ".." + b.max.ToString("F2") + (char)10);
		}
		return hits.Length + " colliders within " + Str(radius) + " of " + p.ToString("F2") + (char)10 + sb.ToString();
	}

	private static List<Rigidbody> Find(string filter)
	{
		List<Rigidbody> found = new List<Rigidbody>();
		foreach (Rigidbody body in UnityEngine.Object.FindObjectsOfType<Rigidbody>())
		{
			if (PathOf(body.transform).IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0)
			{
				found.Add(body);
			}
		}
		return found;
	}

	// movebody text x y z: put the first matching body there, at rest and upright.
	public static string Move(string filter, Vector3 p)
	{
		List<Rigidbody> found = Find(filter);
		if (found.Count == 0)
		{
			return "no moving body matches " + filter;
		}
		Rigidbody body = found[0];
		body.position = p;
		body.rotation = Quaternion.identity;
		body.velocity = Vector3.zero;
		body.angularVelocity = Vector3.zero;
		body.transform.position = p;
		body.transform.rotation = Quaternion.identity;
		return "moved " + PathOf(body.transform) + " to " + p.ToString("F3");
	}

	// pushbody text ax ay az seconds: accelerate the first matching body for that long (as the pull does).
	public static IEnumerator Push(string filter, Vector3 acceleration, float seconds, Action<string> output)
	{
		List<Rigidbody> found = Find(filter);
		if (found.Count == 0)
		{
			output("no moving body matches " + filter);
			yield break;
		}
		Rigidbody body = found[0];
		Vector3 from = body.position;
		float maxSpeed = 0f;
		float end = Time.time + seconds;
		WaitForFixedUpdate wait = new WaitForFixedUpdate();
		while (Time.time < end && body != null)
		{
			body.AddForce(acceleration, ForceMode.Acceleration);
			yield return wait;
			if (body != null)
			{
				maxSpeed = Mathf.Max(maxSpeed, body.velocity.magnitude);
			}
		}
		if (body != null)
		{
			output("pushed " + PathOf(body.transform) + " for " + Str(seconds) + " s: moved " + (body.position - from).ToString("F3") + ", top speed " + Str(maxSpeed) + ", speed now " + Str(body.velocity.magnitude));
		}
	}

	// shake text seconds: how much the matching bodies move while they are supposed to rest.
	public static IEnumerator Shake(string filter, float seconds, Action<string> output)
	{
		List<Rigidbody> bodies = Find(filter);
		int n = bodies.Count;
		if (n == 0)
		{
			output("no moving body matches " + filter);
			yield break;
		}
		float[] minX = new float[n], maxX = new float[n], minY = new float[n], maxY = new float[n], minA = new float[n], maxA = new float[n];
		float[] maxV = new float[n], maxW = new float[n], sumVy = new float[n], lastVy = new float[n], lastY = new float[n], maxStep = new float[n];
		int[] flips = new int[n];
		for (int i = 0; i < n; i++)
		{
			Vector3 p = bodies[i].position;
			float angle = Mathf.DeltaAngle(0f, bodies[i].rotation.eulerAngles.z);
			minX[i] = maxX[i] = p.x;
			minY[i] = maxY[i] = lastY[i] = p.y;
			minA[i] = maxA[i] = angle;
			lastVy[i] = bodies[i].velocity.y;
		}
		int steps = 0;
		float end = Time.time + seconds;
		WaitForFixedUpdate wait = new WaitForFixedUpdate();
		while (Time.time < end)
		{
			yield return wait;
			steps++;
			for (int i = 0; i < n; i++)
			{
				Rigidbody body = bodies[i];
				if (body == null)
				{
					continue;
				}
				Vector3 p = body.position;
				Vector3 v = body.velocity;
				float angle = Mathf.DeltaAngle(0f, body.rotation.eulerAngles.z);
				minX[i] = Mathf.Min(minX[i], p.x);
				maxX[i] = Mathf.Max(maxX[i], p.x);
				minY[i] = Mathf.Min(minY[i], p.y);
				maxY[i] = Mathf.Max(maxY[i], p.y);
				minA[i] = Mathf.Min(minA[i], angle);
				maxA[i] = Mathf.Max(maxA[i], angle);
				maxV[i] = Mathf.Max(maxV[i], v.magnitude);
				maxW[i] = Mathf.Max(maxW[i], body.angularVelocity.magnitude);
				maxStep[i] = Mathf.Max(maxStep[i], Mathf.Abs(p.y - lastY[i]));
				sumVy[i] += Mathf.Abs(v.y);
				if (v.y * lastVy[i] < 0f)
				{
					flips[i]++;
				}
				lastVy[i] = v.y;
				lastY[i] = p.y;
			}
		}
		StringBuilder sb = new StringBuilder();
		sb.Append("shake over " + steps + " physics steps" + (char)10);
		for (int i = 0; i < n; i++)
		{
			if (bodies[i] == null)
			{
				continue;
			}
			sb.Append(PathOf(bodies[i].transform) + ": x " + Str(minX[i]) + ".." + Str(maxX[i]) + " (" + Str(maxX[i] - minX[i]) + ")  y " + Str(minY[i]) + ".." + Str(maxY[i]) + " (" + Str(maxY[i] - minY[i]) + ")  tilt " + Str(minA[i]) + ".." + Str(maxA[i])
				+ "  top speed " + Str(maxV[i]) + "  top turn rate " + Str(maxW[i]) + "  mean |vy| " + Str(sumVy[i] / Mathf.Max(1, steps)) + "  largest step in y " + Str(maxStep[i]) + "  vy sign changes " + flips[i] + (char)10);
		}
		output(sb.ToString());
	}
}
