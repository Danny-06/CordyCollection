using UnityEngine;

public class ConfettiFX : Dispatcher
{
	private struct Piece
	{
		public Transform t;

		public Renderer r;

		public Vector3 speed;

		public Vector3 rotationSpeed;

		public int offscreenCount;
	}

	public int numPieces = 64;

	public Vector3 speed = new Vector3(2f, 2f, 2f);

	public float rotationSpeed = 15f;

	public GameObject[] piecePrefabs;

	public float scale = 0.1f;

	public bool autoStop;

	public string sfxName = string.Empty;

	private Piece[] pieces;

	private bool stopEmitting;

	private int numPiecesActive;

	private void Start()
	{
		Transform parent = base.transform;
		pieces = new Piece[numPieces];
		int num = 0;
		int num2 = piecePrefabs.Length;
		for (int i = 0; i < numPieces; i++)
		{
			GameObject gameObject = ((num2 == 0) ? new GameObject("piece") : SceneHelper.Duplicate(piecePrefabs[num]));
			Transform transform = gameObject.transform;
			transform.localScale *= scale;
			transform.parent = parent;
			Piece piece = new Piece
			{
				t = transform,
				speed = new Vector3(Random.Range(0f - speed.x, speed.x), 0f - Mathf.Abs(speed.y), Random.Range(0f - speed.z, speed.z)),
				rotationSpeed = Random.onUnitSphere * rotationSpeed,
				offscreenCount = 0
			};
			Reposition(transform);
			piece.r = SceneHelper.FastGetComponentInChildren<Renderer>(transform);
			pieces[i] = piece;
			if (++num == num2)
			{
				num = 0;
			}
		}
		numPiecesActive = numPieces;
		if (autoStop)
		{
			stopEmitting = true;
		}
		if (sfxName != null && Jukebox.Inst != null)
		{
			Jukebox.Inst.PlaySFX(sfxName);
		}
	}

	private void Update()
	{
		float deltaTime = RealTime.DeltaTime;
		for (int i = 0; i < numPieces; i++)
		{
			Piece piece = pieces[i];
			Transform t = piece.t;
			if (!t)
			{
				continue;
			}
			t.localPosition += piece.speed * deltaTime;
			t.Rotate(piece.rotationSpeed * deltaTime);
			if ((bool)piece.r && piece.r.isVisible)
			{
				pieces[i].offscreenCount = 0;
				continue;
			}
			pieces[i].offscreenCount++;
			if (piece.offscreenCount + 1 <= 3)
			{
				continue;
			}
			if (!stopEmitting)
			{
				Reposition(t);
				pieces[i].offscreenCount = -240;
				continue;
			}
			pieces[i].offscreenCount = int.MinValue;
			if (--numPiecesActive == 0)
			{
				Suicide();
			}
		}
	}

	private void Reposition(Transform t)
	{
		t.localPosition = new Vector3(Random.Range(-3f, 3f), Random.Range(-1f, 1f), Random.Range(-3f, 3f));
	}

	public void Enable(Dispatcher sender)
	{
		base.enabled = true;
	}

	public void Stop()
	{
		stopEmitting = true;
	}

	private void Suicide()
	{
		for (int i = 0; i < numPieces; i++)
		{
			Transform t = pieces[i].t;
			Object.Destroy(t.gameObject);
		}
		numPieces = 0;
		Object.Destroy(base.gameObject);
	}
}
