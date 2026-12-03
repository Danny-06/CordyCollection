using UnityEngine;

public class LocalizationScaleFX : MonoBehaviour
{
	public float English = 1f;

	public float Japanese = 1.3f;

	public float Korean = 1f;

	public float Chinese = 1f;

	public float French = 1.2f;

	public float German = 1.5f;

	public float Italian = 1.3f;

	public float Spanish = 1.3f;

	public float Russian = 1.6f;

	private Sprite mSprite;

	private Vector3 mOriginalPos;

	private float mWidth = 1f;

	private void Start()
	{
		mSprite = GetComponent<Sprite>();
		if (!(mSprite == null))
		{
			mOriginalPos = base.transform.localPosition;
			mWidth = mSprite.Symbol.Right - mSprite.Symbol.Left;
			float num = 1f;
			switch (Text.Inst.currentLanguage)
			{
			case Language.English:
				num = English;
				break;
			case Language.Japanese:
				num = Japanese;
				break;
			case Language.Korean:
				num = Korean;
				break;
			case Language.Chinese:
				num = Chinese;
				break;
			case Language.French:
				num = French;
				break;
			case Language.German:
				num = German;
				break;
			case Language.Italian:
				num = Italian;
				break;
			case Language.Spanish:
				num = Spanish;
				break;
			case Language.Russian:
				num = Russian;
				break;
			}
			base.transform.localPosition = mOriginalPos + new Vector3(-0.5f * mWidth * (num - 1f), 0f, 0f);
			base.transform.localScale = new Vector3(num, 1f, 1f);
		}
	}
}
