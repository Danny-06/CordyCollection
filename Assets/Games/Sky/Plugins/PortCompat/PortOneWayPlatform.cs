using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;

// Port: a platform on a moving body that can be jumped through from below and stood on from above.
//
// Every platform of this game is a "collision plane": a flat, one-sided mesh collider. The physics engine
// reports a contact with such a plane only for a shape whose centre is on its front side, and that is what
// lets Cordy jump up through a platform and then land on it. The original engine (Unity 4) accepted such a
// plane on a moving body as well, and the seesaws are built that way. This Unity version does not: on a
// body that is not kinematic it ignores a mesh collider unless it is convex, and a convex collider is solid
// from every side (it stopped Cordy's jump from below; the widest seesaw spans the whole playfield).
//
// So a seesaw now carries a box with its top face where the plane was (PortNotes/tools/physics_scan.py
// makes that change in the prefabs), and this script gives the box the rule of the plane: a contact with
// a shape whose centre is below the top face is dropped before the physics engine acts on it. Measured in
// the running game, Cordy then passes, lands and is caught half-way exactly as on the ordinary platforms.
//
// It also sets the body's mass distribution. Worked out from the box, a seesaw's moment of inertia is 45
// to 90; with that it needed two seconds to tip under Cordy. The old engine had no way to work out a mass
// distribution from a flat plane, so such a body would have kept the defaults of a body without usable
// colliders: centre of mass at its origin, moment of inertia 1. The hinge spring and damper of the seesaws
// fit that reading (with it a plank tips within half a second and settles without swinging), so it is
// what is restored here. Untick originalMassDistribution on a prefab to get the box's own values instead.
[RequireComponent(typeof(BoxCollider))]
public class PortOneWayPlatform : MonoBehaviour
{
	public bool originalMassDistribution = true;

	// For the test remote (DevRemote): when set, the physics callback reports every pair it looks at.
	public static System.Action<string> Trace;

	// Collider instance id -> half the box's thickness in world units. Read by the physics callback, which
	// does not run on the main thread, hence the lock.
	private static readonly Dictionary<int, float> sHalfThickness = new Dictionary<int, float>();

	private int mColliderId;

	// Also runs each time the level generator wakes the piece (it switches a seesaw's objects off and on
	// after moving it into place, which re-creates the body).
	private void OnEnable()
	{
		BoxCollider box = GetComponent<BoxCollider>();
		box.hasModifiableContacts = true;
		mColliderId = box.GetInstanceID();
		float half = 0.5f * Mathf.Abs(box.size.y * transform.lossyScale.y);
		lock (sHalfThickness)
		{
			if (sHalfThickness.Count == 0)
			{
				Physics.ContactModifyEvent += OnContacts;
				Physics.ContactModifyEventCCD += OnContacts;
			}
			sHalfThickness[mColliderId] = half;
		}
		if (originalMassDistribution)
		{
			Rigidbody body = GetComponentInParent<Rigidbody>();
			if (body != null)
			{
				body.centerOfMass = Vector3.zero;
				body.inertiaTensorRotation = Quaternion.identity;
				body.inertiaTensor = Vector3.one;
			}
		}
	}

	private void OnDisable()
	{
		lock (sHalfThickness)
		{
			if (sHalfThickness.Remove(mColliderId) && sHalfThickness.Count == 0)
			{
				Physics.ContactModifyEvent -= OnContacts;
				Physics.ContactModifyEventCCD -= OnContacts;
			}
		}
	}

	// Called by the physics engine during a step, for every pair of touching shapes in which one is a
	// platform of this kind. position and rotation are those of the shapes themselves: the centre of the
	// box, and the centre of the other shape (for Cordy the middle of his capsule).
	private static void OnContacts(PhysicsScene scene, NativeArray<ModifiableContactPair> pairs)
	{
		lock (sHalfThickness)
		{
			for (int i = 0; i < pairs.Length; i++)
			{
				ModifiableContactPair pair = pairs[i];
				float half;
				float height;
				if (sHalfThickness.TryGetValue(pair.colliderInstanceID, out half))
				{
					height = Vector3.Dot(pair.otherPosition - pair.position, pair.rotation * Vector3.up) - half;
				}
				else if (sHalfThickness.TryGetValue(pair.otherColliderInstanceID, out half))
				{
					height = Vector3.Dot(pair.position - pair.otherPosition, pair.otherRotation * Vector3.up) - half;
				}
				else
				{
					continue;
				}
				// height: how far the other shape's centre is above the top face.
				if (Trace != null)
				{
					string line = (height < 0f ? "ignored" : "kept") + " height " + height.ToString("F4") + " first " + pair.position.ToString("F4") + " second " + pair.otherPosition.ToString("F4");
					for (int c = 0; c < pair.contactCount; c++)
					{
						line += " | point " + pair.GetPoint(c).ToString("F3") + " normal " + pair.GetNormal(c).ToString("F2") + " separation " + pair.GetSeparation(c).ToString("F4");
					}
					Trace(line);
				}
				if (height < 0f)
				{
					for (int c = 0; c < pair.contactCount; c++)
					{
						pair.IgnoreContact(c);
					}
				}
			}
		}
	}
}
