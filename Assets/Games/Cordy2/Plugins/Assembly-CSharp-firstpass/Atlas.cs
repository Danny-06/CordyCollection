using UnityEngine;

public class Atlas : ReloadableMonoBehaviour
{
	internal struct SymbolImpl
	{
		public float xMin;

		public float xMax;

		public float yMin;

		public float yMax;

		public Vector3 bl;

		public Vector3 br;

		public Vector3 tl;

		public Vector3 tr;

		public SymbolImpl(Symbol s)
		{
			Rect uVs = s.UVs;
			xMin = uVs.xMin;
			xMax = uVs.xMax;
			yMin = uVs.yMin;
			yMax = uVs.yMax;
			bl = s.BottomLeft;
			br = s.BottomRight;
			tl = s.TopLeft;
			tr = s.TopRight;
		}
	}

	public Texture2D textureSheet;

	public Symbol[] symbols;

	internal SymbolImpl[] mSymbolBuffer;

	public Symbol FindSymbol(string name)
	{
		for (int i = 0; i < symbols.Length; i++)
		{
			if (symbols[i].name == name)
			{
				return symbols[i];
			}
		}
		return null;
	}

	public void Initialize()
	{
		SpriteBatch component = GetComponent<SpriteBatch>();
		for (int i = 0; i < symbols.Length; i++)
		{
			symbols[i].Initialize(component);
		}
		mSymbolBuffer = new SymbolImpl[symbols.Length];
		for (int j = 0; j < symbols.Length; j++)
		{
			mSymbolBuffer[j] = new SymbolImpl(symbols[j]);
		}
	}
}
