using UnityEngine;

public class TextFieldModifier : MonoBehaviour
{
	public Text text;

	private TextField[] textFields;

	private string[] textFieldOrigKeys;

	private bool enableReady;

	public string ConvertTextKey(string textID)
	{
		string foundKey = string.Empty;
		if (DeviceInfo.IsPlaystationPhone && DeviceInfo.IsSlideOpen)
		{
			text.SetIfContains(textID + "Xperia", ref foundKey);
			if (foundKey == string.Empty)
			{
				text.SetIfContains(textID, ref foundKey);
			}
		}
		if (foundKey == string.Empty && Options.Inst.controlScheme == ControlScheme.TouchSlide)
		{
			text.SetIfContains(textID + "Slider", ref foundKey);
		}
		if (foundKey == string.Empty && Options.Inst.controlScheme == ControlScheme.Accelerometer)
		{
			text.SetIfContains(textID + "Accel", ref foundKey);
		}
		if (foundKey == string.Empty && Options.Inst.controlScheme == ControlScheme.VirtualGamePad)
		{
			text.SetIfContains(textID + "Classic", ref foundKey);
		}
		if (foundKey == string.Empty)
		{
			text.SetIfContains(textID, ref foundKey);
		}
		if (foundKey == string.Empty)
		{
			return textID;
		}
		return foundKey;
	}

	public void Apply()
	{
		int num = textFields.Length;
		for (int i = 0; i < num; i++)
		{
			TextField textField = textFields[i];
			string text = ConvertTextKey(textFieldOrigKeys[i]);
			if (text != textField.text)
			{
				textField.DrawLocalizedText(this.text[text]);
			}
		}
	}

	public void UpdateOrigKeys()
	{
		textFields = GetComponentsInChildren<TextField>(true);
		textFieldOrigKeys = new string[textFields.Length];
		int num = textFields.Length;
		for (int i = 0; i < num; i++)
		{
			textFieldOrigKeys[i] = textFields[i].text.Replace(" ", "_").Replace("\t", "_").Replace("\n", "_");
		}
	}

	public void AddMissingTextFieldHack(TextField tf)
	{
		bool flag = false;
		TextField[] array = textFields;
		foreach (TextField textField in array)
		{
			if (textField == tf)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			ArrayHelper.Add(ref textFields, tf);
			textFieldOrigKeys = new string[textFields.Length];
			int num = textFields.Length;
			for (int j = 0; j < num; j++)
			{
				textFieldOrigKeys[j] = textFields[j].text.Replace(" ", "_").Replace("\t", "_").Replace("\n", "_");
			}
		}
	}

	private void Awake()
	{
		if (text == null)
		{
			text = Text.Inst;
		}
		UpdateOrigKeys();
	}

	private void Start()
	{
		if (text == null)
		{
			text = Text.Inst;
		}
		Apply();
		enableReady = true;
		OnEnable();
	}

	private void OnEnable()
	{
		if (enableReady)
		{
			enableReady = false;
			if (Options.Inst != null)
			{
				Options.Inst.onControlSchemeChanged += Apply;
			}
		}
	}

	private void OnDisable()
	{
		if (!enableReady)
		{
			enableReady = true;
			if (Options.Inst != null)
			{
				Options.Inst.onControlSchemeChanged -= Apply;
			}
		}
	}
}
