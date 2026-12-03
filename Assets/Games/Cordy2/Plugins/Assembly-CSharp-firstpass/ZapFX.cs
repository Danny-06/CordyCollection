using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZapFX : Dispatcher
{
	public enum Axis
	{
		X = 0,
		Y = 1,
		Z = 2,
		negativeX = 3,
		negativeY = 4,
		negativeZ = 5
	}

	public LightningController lightningPrefab;

	public ParticleEmitter emitterPrefab;

	public Transform travelObjectPrefab;

	public Transform[] travelObjectPrefabs;

	public Transform alternateRoot;

	public float duration = 1f;

	public float cameraDelay;

	public float emitterDurationMultiplier = 1f;

	public float emitterFrequencyMultiplier = 1f;

	public bool doDamp = true;

	public Axis travelObjectAxis = Axis.Y;

	private List<Parametric> mSplines;

	private TubeFX[] mTubes;

	private bool mFirstTime = true;

	private float mCurrentU;

	public bool setCameraZ;

	public float cameraZValue;

	public bool IsInitialized
	{
		get
		{
			return mSplines != null;
		}
	}

	public event Callback onComplete;

	public void Zap(Dispatcher sender)
	{
		UpdateMgr.Inst.StartSequence(null, DoZap(mFirstTime, false, false), SequenceType.Normal, true);
		mFirstTime = false;
	}

	public void TravelForward(Dispatcher sender)
	{
		UpdateMgr.Inst.StartSequence(null, DoTravel(false, false, false), SequenceType.Normal, true);
	}

	public void TravelBackward(Dispatcher sender)
	{
		UpdateMgr.Inst.StartSequence(null, DoTravel(true, false, false), SequenceType.Normal, true);
	}

	public void TravelForwardAndLight(Dispatcher sender)
	{
		UpdateMgr.Inst.StartSequence(null, DoTravel(false, true, false), SequenceType.Normal, true);
	}

	public void TravelBackwardAndLight(Dispatcher sender)
	{
		UpdateMgr.Inst.StartSequence(null, DoTravel(true, true, false), SequenceType.Normal, true);
	}

	public void TravelForwardWithCam(Dispatcher sender)
	{
		UpdateMgr.Inst.StartSequence(null, DoTravel(false, false, true), SequenceType.Normal, true);
	}

	public void TravelBackwardWithCam(Dispatcher sender)
	{
		UpdateMgr.Inst.StartSequence(null, DoTravel(true, false, true), SequenceType.Normal, true);
	}

	public void TravelForwardAndLightWithCam(Dispatcher sender)
	{
		UpdateMgr.Inst.StartSequence(null, DoTravel(false, true, true), SequenceType.Normal, true);
	}

	public void TravelBackwardAndLightWithCam(Dispatcher sender)
	{
		UpdateMgr.Inst.StartSequence(null, DoTravel(true, true, true), SequenceType.Normal, true);
	}

	public void SetOn(Dispatcher sender)
	{
		for (int i = 0; i < mTubes.Length; i++)
		{
			mTubes[i].SetGlowRatio(1f);
		}
		mFirstTime = false;
	}

	public void SetOff(Dispatcher sender)
	{
		for (int i = 0; i < mTubes.Length; i++)
		{
			mTubes[i].SetGlowRatio(0f);
		}
		mFirstTime = true;
	}

	private void Start()
	{
		if ((bool)alternateRoot)
		{
			InitFrom(alternateRoot);
		}
		else
		{
			InitFrom(base.transform);
		}
	}

	private void InitFrom(Transform root)
	{
		mTubes = root.GetComponentsInChildren<TubeFX>();
		mSplines = new List<Parametric>(root.GetComponentsInChildren<Parametric>());
		CompositeSpline[] composites = root.GetComponentsInChildren<CompositeSpline>();
		mSplines.RemoveAll((Parametric spline) =>
		{
			for (int i = 0; i < composites.Length; i++)
			{
				if (composites[i].Contains(spline))
				{
					return true;
				}
			}
			return false;
		});
	}

	public IEnumerator DoTravel(bool reverse, bool lightAtEnd, bool forceMoveCam)
	{
		if (mTubes == null)
		{
			yield return null;
		}
		for (int i = 0; i < mTubes.Length; i++)
		{
			mTubes[i].SetGlowRatio(1f);
		}
		mFirstTime = false;
		yield return UpdateMgr.Inst.StartSequence(null, DoZap(false, reverse, forceMoveCam), SequenceType.Normal, true);
		for (int j = 0; j < mTubes.Length; j++)
		{
			mTubes[j].SetGlowRatio((!lightAtEnd) ? 0f : 1f);
		}
		mFirstTime = true;
	}

	public Vector3 GetPrimaryPosition()
	{
		for (int i = 0; i < mSplines.Count; i++)
		{
			if (!(mSplines[i] == null))
			{
				return mSplines[i].PositionAt(mCurrentU);
			}
		}
		return base.transform.position;
	}

	public Vector3 GetPrimaryDirection()
	{
		for (int i = 0; i < mSplines.Count; i++)
		{
			if (!(mSplines[i] == null))
			{
				return mSplines[i].DirectionAt(mCurrentU);
			}
		}
		return base.transform.forward;
	}

	public float GetPrimaryArcLength()
	{
		for (int i = 0; i < mSplines.Count; i++)
		{
			if (!(mSplines[i] == null))
			{
				return mSplines[i].GetArcLength();
			}
		}
		return 0f;
	}

	private IEnumerator DoZap(bool firstTime, bool reverse, bool forceMoveCam)
	{
		bool inputWasEnabled = true;
		if (forceMoveCam)
		{
			inputWasEnabled = CordyInput.Inst.enabled;
			CordyInput.Inst.enabled = false;
			if (!Cordy.Inst.Body.isKinematic)
			{
				Cordy.Inst.Body.velocity = Vector3.zero;
				Cordy.Inst.HiddenVelocity = Vector3.zero;
				Cordy.Inst.Body.isKinematic = true;
			}
		}
		ParticleEmitter[] emitters = new ParticleEmitter[mSplines.Count];
		LightningController[] controllers = new LightningController[mSplines.Count];
		Transform[] travelObjects = new Transform[mSplines.Count];
		for (int i = 0; i < mSplines.Count; i++)
		{
			if (!(mSplines[i] == null))
			{
				Vector3 pos = mSplines[i].PositionAt(0f);
				Quaternion rot = Quaternion.LookRotation(mSplines[i].DirectionAt(0f));
				Transform curTravelObjectPrefab = ((travelObjectPrefabs.Length == 0) ? travelObjectPrefab : travelObjectPrefabs[i % travelObjectPrefabs.Length]);
				controllers[i] = ((!(lightningPrefab != null)) ? null : SceneHelper.Duplicate(lightningPrefab, pos, rot));
				travelObjects[i] = ((!(curTravelObjectPrefab != null)) ? null : SceneHelper.Duplicate(curTravelObjectPrefab, pos, rot));
				ParticleEmitter emitter = (emitters[i] = ((!(emitterPrefab != null)) ? null : SceneHelper.Duplicate(emitterPrefab, pos, rot)));
				if (emitter != null)
				{
					emitter.minEnergy *= emitterDurationMultiplier;
					emitter.maxEnergy *= emitterDurationMultiplier;
					emitter.minEmission *= emitterFrequencyMultiplier;
					emitter.maxEmission *= emitterFrequencyMultiplier;
				}
			}
		}
		float oldCameraZ = 0f;
		if (setCameraZ)
		{
			oldCameraZ = CordyCamera.Inst.attribs.position.z;
			CordyCamera.Inst.attribs.position.z = cameraZValue;
		}
		Color c = Color.white;
		float dInv = 1f / duration;
		for (float t = 0f; t < duration; t += Time.deltaTime)
		{
			if (forceMoveCam)
			{
				Cordy.Inst.Body.isKinematic = true;
			}
			float u = t * dInv;
			if (reverse)
			{
				u = 1f - u;
			}
			mCurrentU = u;
			c.a = 1f - u * u;
			for (int j = 0; j < controllers.Length; j++)
			{
				LightningController controller = controllers[j];
				if (controller != null)
				{
					controller.Root.position = mSplines[j].PositionAt(u);
					if (!doDamp)
					{
						controller.Mat.SetColor("_Color", c);
					}
				}
			}
			for (int k = 0; k < emitters.Length; k++)
			{
				ParticleEmitter emitter2 = emitters[k];
				if (emitter2 != null)
				{
					Vector3 pos2 = mSplines[k].PositionAt(u);
					Vector3 nextPos = mSplines[k].PositionAt(u + 0.02f * dInv);
					Vector3 dir = (nextPos - pos2).normalized;
					Transform et = emitter2.transform;
					et.position = pos2;
					emitter2.worldVelocity = dir * 3f;
					if (forceMoveCam)
					{
						CordyCamera.Inst.GetCurAttrib().target = et;
					}
				}
			}
			for (int l = 0; l < travelObjects.Length; l++)
			{
				Transform ot = travelObjects[l];
				if (ot != null)
				{
					Vector3 pos3 = mSplines[l].PositionAt(u);
					Vector3 nextPos2 = mSplines[l].PositionAt(u + 0.02f * dInv);
					Vector3 dir2 = (nextPos2 - pos3).normalized;
					ot.position = pos3;
					switch (travelObjectAxis)
					{
					case Axis.X:
						ot.right = dir2;
						break;
					case Axis.Y:
						ot.up = dir2;
						break;
					case Axis.Z:
						ot.forward = dir2;
						break;
					case Axis.negativeX:
						ot.right = -dir2;
						break;
					case Axis.negativeY:
						ot.up = -dir2;
						break;
					case Axis.negativeZ:
						ot.forward = -dir2;
						break;
					}
				}
			}
			if (firstTime)
			{
				for (int m = 0; m < mTubes.Length; m++)
				{
					mTubes[m].SetGlowRatio(u);
				}
			}
			yield return null;
			if (!this)
			{
				break;
			}
		}
		mCurrentU = ((!reverse) ? 1f : 0f);
		if (doDamp)
		{
			for (int n = 0; n < controllers.Length; n++)
			{
				if (controllers[n] != null)
				{
					controllers[n].DampAndDestroy();
				}
				controllers[n] = null;
			}
			for (int num = 0; num < emitters.Length; num++)
			{
				if (emitters[num] != null)
				{
					emitters[num].emit = false;
				}
			}
		}
		else
		{
			for (int num2 = 0; num2 < controllers.Length; num2++)
			{
				if (controllers[num2] != null)
				{
					Object.Destroy(controllers[num2].gameObject);
				}
				controllers[num2] = null;
			}
			for (int num3 = 0; num3 < emitters.Length; num3++)
			{
				if (emitters[num3] != null)
				{
					Object.Destroy(emitters[num3].gameObject);
				}
				emitters[num3] = null;
			}
		}
		List<ParticleEmitter> allLeftoverEmitters = null;
		if (doDamp)
		{
			allLeftoverEmitters = new List<ParticleEmitter>();
		}
		foreach (Transform ot2 in travelObjects)
		{
			if (!(ot2 != null))
			{
				continue;
			}
			if (doDamp)
			{
				ParticleEmitter[] leftoverEmitters = ot2.GetComponentsInChildren<ParticleEmitter>();
				allLeftoverEmitters.AddRange(leftoverEmitters);
				ParticleEmitter[] array = leftoverEmitters;
				foreach (ParticleEmitter p in array)
				{
					p.emit = false;
					p.transform.parent = null;
				}
			}
			Object.Destroy(ot2.gameObject);
		}
		if (onComplete != null)
		{
			onComplete(this);
		}
		for (float t2 = 0f; t2 < cameraDelay; t2 += Time.deltaTime)
		{
			if (forceMoveCam)
			{
				Cordy.Inst.Body.isKinematic = true;
			}
			yield return null;
		}
		if (doDamp)
		{
			UpdateMgr.Inst.StartSequence(null, DoDampEmitters(emitters));
			if (allLeftoverEmitters.Count != 0)
			{
				UpdateMgr.Inst.StartSequence(null, DoDampEmitters(allLeftoverEmitters.ToArray()));
			}
		}
		if (setCameraZ && CordyCamera.Inst.attribs.position.z == cameraZValue)
		{
			CordyCamera.Inst.attribs.position.z = oldCameraZ;
		}
		if (forceMoveCam)
		{
			CordyCamera.Inst.GetCurAttrib().target = null;
			if (!CordyInput.Inst.enabled)
			{
				CordyInput.Inst.enabled = inputWasEnabled;
			}
			Cordy.Inst.Body.isKinematic = false;
		}
	}

	private IEnumerator DoDampEmitters(ParticleEmitter[] emitters)
	{
		bool anyActive;
		do
		{
			yield return null;
			anyActive = false;
			for (int i = 0; i < emitters.Length; i++)
			{
				if (emitters[i] != null && emitters[i].particleCount > 0)
				{
					anyActive = true;
					break;
				}
			}
		}
		while (anyActive);
		for (int j = 0; j < emitters.Length; j++)
		{
			if (emitters[j] != null)
			{
				Object.Destroy(emitters[j].gameObject);
			}
			emitters[j] = null;
		}
	}
}
