using UnityEngine;

public class GenCubes : MonoBehaviour
{
	public enum TexEnum
	{
		Tex512 = 0,
		Tex1024 = 1,
		Tex2048 = 2
	}

	public GUIText fpsDisplay;

	public Texture2D[] textures;

	public TexEnum currentTexture;

	public bool duplicateTexture;

	public int cubeCount;

	public int[] texCount = new int[3];

	private void Start()
	{
		fpsDisplay.material.color = Color.red;
		for (int i = 0; i < 3; i++)
		{
			texCount[i] = 0;
		}
	}

	private void OnGUI()
	{
		string text = "Cube: " + cubeCount;
		if (GUI.Button(new Rect(10f, 10f, 120f, 50f), text))
		{
			GenCube();
		}
		int num = (int)currentTexture;
		string text2 = "Tex: " + currentTexture.ToString() + " : " + texCount[num];
		if (GUI.Button(new Rect(130f, 10f, 120f, 50f), text2))
		{
			num++;
			if (num > 2)
			{
				num = 0;
			}
			currentTexture = (TexEnum)num;
		}
		string text3 = "Enable DupTex";
		if (duplicateTexture)
		{
			text3 = "Disable DupTex";
		}
		if (GUI.Button(new Rect(250f, 10f, 120f, 50f), text3))
		{
			duplicateTexture = !duplicateTexture;
		}
	}

	private void Update()
	{
	}

	private Texture2D DuplicateTexture(Texture2D src)
	{
		Texture2D texture2D = new Texture2D(src.width, src.height, TextureFormat.ARGB32, false);
		texture2D.wrapMode = TextureWrapMode.Clamp;
		texture2D.filterMode = FilterMode.Bilinear;
		texture2D.PackTextures(new Texture2D[1] { src }, 0, src.width);
		for (int i = 0; i < src.width; i++)
		{
			for (int j = src.width / 2; j < src.width / 2 + 100; j++)
			{
				texture2D.SetPixel(i, j, Color.white);
			}
		}
		texture2D.Apply();
		return texture2D;
	}

	public void GenCube()
	{
		Texture2D texture2D = null;
		int num = (int)currentTexture;
		cubeCount++;
		if (duplicateTexture)
		{
			texCount[num]++;
			texture2D = DuplicateTexture(textures[num]);
		}
		else
		{
			texture2D = textures[num];
		}
		GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
		Material material = new Material(GameScope.FindShader("Diffuse"));
		material.SetTexture("_MainTex", texture2D);
		gameObject.GetComponent<Renderer>().material = material;
		gameObject.transform.localPosition = new Vector3(0f, 10f, 0f);
		gameObject.transform.parent = base.transform;
		Rigidbody rigidbody = gameObject.AddComponent<Rigidbody>();
		rigidbody.mass = 0.1f;
	}
}
