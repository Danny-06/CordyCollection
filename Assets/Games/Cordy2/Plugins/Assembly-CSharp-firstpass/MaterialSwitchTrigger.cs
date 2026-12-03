using System;
using System.Collections.Generic;
using UnityEngine;

public class MaterialSwitchTrigger : TagTrigger
{
	[Serializable]
	public class VectorParamModifier
	{
		public enum ModifyType
		{
			Replace = 0,
			Add = 1,
			Subtract = 2,
			Multiply = 3,
			Divide = 4,
			Average = 5,
			ReplaceX = 6,
			ReplaceXY = 7,
			ReplaceXZ = 8,
			ReplaceY = 9,
			ReplaceYZ = 10,
			ReplaceYW = 11,
			ReplaceZ = 12,
			ReplaceZW = 13,
			ReplaceW = 14,
			ReplaceXYZ = 15,
			ReplaceYZW = 16
		}

		public string name = "_Params";

		public Vector4 value;

		public ModifyType modifyType;
	}

	[Serializable]
	public class ColorParamModifier
	{
		public enum ModifyType
		{
			Replace = 0,
			Add = 1,
			Subtract = 2,
			Multiply = 3,
			MultiplyX8 = 4,
			Average = 5,
			ReplaceR = 6,
			ReplaceRG = 7,
			ReplaceRB = 8,
			ReplaceG = 9,
			ReplaceGB = 10,
			ReplaceGA = 11,
			ReplaceB = 12,
			ReplaceBA = 13,
			ReplaceA = 14,
			ReplaceRGB = 15,
			ReplaceGBA = 16
		}

		public string name = "_Color";

		public Color value;

		public ModifyType modifyType;
	}

	[Serializable]
	public class FloatParamModifier
	{
		public enum ModifyType
		{
			Replace = 0,
			Add = 1,
			Subtract = 2,
			Multiply = 3,
			Divide = 4,
			Average = 5
		}

		public string name = "_OutlineThickness";

		public float value;

		public ModifyType modifyType;
	}

	[Serializable]
	public class TextureParamModifier
	{
		public string name = "_MainTex";

		public Texture value;
	}

	[Serializable]
	public class Requirements
	{
		public Material materialIs;

		public Material materialIsNot;

		public Shader shaderIs;

		public Shader shaderIsNot;

		public string hasProperty;

		public string doesNotHaveProperty;

		public Texture mainTextureIs;
	}

	[Serializable]
	public class Modifiers
	{
		public Requirements requirements;

		public bool cloneMaterial = true;

		public Material newMaterial;

		public Shader newShader;

		public TextureParamModifier[] textureMods;

		public FloatParamModifier[] floatMods;

		public ColorParamModifier[] colorMods;

		public VectorParamModifier[] vectorMods;

		[NonSerialized]
		public Renderer renderer;
	}

	public Modifiers[] modifiers;

	private Dictionary<Component, List<Modifiers>> revertRecord;

	protected override void Awake()
	{
		base.Awake();
		doEnter = true;
		doExit = true;
		revertRecord = new Dictionary<Component, List<Modifiers>>();
		if (modifiers == null)
		{
			modifiers = new Modifiers[0];
		}
	}

	private bool CheckRequirements(Renderer r, Requirements reqs)
	{
		if (reqs != null)
		{
			if (reqs.materialIs != null && (r.sharedMaterial == null || r.sharedMaterial.name != reqs.materialIs.name))
			{
				return false;
			}
			if (reqs.materialIsNot != null && r.sharedMaterial != null && r.sharedMaterial.name == reqs.materialIsNot.name)
			{
				return false;
			}
			if (reqs.shaderIs != null && (r.sharedMaterial == null || r.sharedMaterial.shader != reqs.shaderIs))
			{
				return false;
			}
			if (reqs.shaderIsNot != null && r.sharedMaterial != null && r.sharedMaterial.shader == reqs.shaderIsNot)
			{
				return false;
			}
			if (reqs.hasProperty != null && reqs.hasProperty.Length != 0 && (r.sharedMaterial == null || !r.sharedMaterial.HasProperty(reqs.hasProperty)))
			{
				return false;
			}
			if (reqs.doesNotHaveProperty != null && reqs.hasProperty.Length != 0 && r.sharedMaterial != null && r.sharedMaterial.HasProperty(reqs.doesNotHaveProperty))
			{
				return false;
			}
			if (reqs.mainTextureIs != null && (r.sharedMaterial == null || r.sharedMaterial.mainTexture != reqs.mainTextureIs))
			{
				return false;
			}
		}
		return true;
	}

	private void ApplyModifier(Renderer r, Modifiers mods)
	{
		if (mods.newMaterial != null)
		{
			r.sharedMaterial = mods.newMaterial;
		}
		if (mods.cloneMaterial)
		{
			r.sharedMaterial = BatchManager.Inst.GetOrCreateMutableMaterial(r.sharedMaterial);
		}
		Material sharedMaterial = r.sharedMaterial;
		if (sharedMaterial == null)
		{
			return;
		}
		if (mods.newShader != null)
		{
			sharedMaterial.shader = mods.newShader;
		}
		TextureParamModifier[] textureMods = mods.textureMods;
		foreach (TextureParamModifier textureParamModifier in textureMods)
		{
			if (textureParamModifier != null && sharedMaterial.HasProperty(textureParamModifier.name))
			{
				sharedMaterial.SetTexture(textureParamModifier.name, textureParamModifier.value);
			}
		}
		FloatParamModifier[] floatMods = mods.floatMods;
		foreach (FloatParamModifier floatParamModifier in floatMods)
		{
			if (floatParamModifier != null && sharedMaterial.HasProperty(floatParamModifier.name))
			{
				float value;
				switch (floatParamModifier.modifyType)
				{
				default:
					value = floatParamModifier.value;
					break;
				case FloatParamModifier.ModifyType.Add:
					value = sharedMaterial.GetFloat(base.name) + floatParamModifier.value;
					break;
				case FloatParamModifier.ModifyType.Subtract:
					value = sharedMaterial.GetFloat(base.name) - floatParamModifier.value;
					break;
				case FloatParamModifier.ModifyType.Multiply:
					value = sharedMaterial.GetFloat(base.name) * floatParamModifier.value;
					break;
				case FloatParamModifier.ModifyType.Divide:
					value = sharedMaterial.GetFloat(base.name) / floatParamModifier.value;
					break;
				case FloatParamModifier.ModifyType.Average:
					value = (sharedMaterial.GetFloat(base.name) + floatParamModifier.value) * 0.5f;
					break;
				}
				sharedMaterial.SetFloat(floatParamModifier.name, value);
			}
		}
		ColorParamModifier[] colorMods = mods.colorMods;
		foreach (ColorParamModifier colorParamModifier in colorMods)
		{
			if (colorParamModifier != null && sharedMaterial.HasProperty(colorParamModifier.name))
			{
				Color color;
				switch (colorParamModifier.modifyType)
				{
				default:
					color = colorParamModifier.value;
					break;
				case ColorParamModifier.ModifyType.Add:
					color = sharedMaterial.GetColor(base.name) + colorParamModifier.value;
					break;
				case ColorParamModifier.ModifyType.Subtract:
					color = sharedMaterial.GetColor(base.name) - colorParamModifier.value;
					break;
				case ColorParamModifier.ModifyType.Multiply:
					color = sharedMaterial.GetColor(base.name) * colorParamModifier.value;
					break;
				case ColorParamModifier.ModifyType.MultiplyX8:
					color = sharedMaterial.GetColor(base.name) * (colorParamModifier.value * 8f);
					break;
				case ColorParamModifier.ModifyType.Average:
					color = MathUtil.Lerp(sharedMaterial.GetColor(base.name), colorParamModifier.value, 0.5f);
					break;
				case ColorParamModifier.ModifyType.ReplaceR:
				{
					Color color10 = sharedMaterial.GetColor(base.name);
					color = new Color(colorParamModifier.value.r, color10.g, color10.b, color10.a);
					break;
				}
				case ColorParamModifier.ModifyType.ReplaceRG:
				{
					Color color9 = sharedMaterial.GetColor(base.name);
					color = new Color(colorParamModifier.value.r, colorParamModifier.value.g, color9.b, color9.a);
					break;
				}
				case ColorParamModifier.ModifyType.ReplaceRB:
				{
					Color color8 = sharedMaterial.GetColor(base.name);
					color = new Color(colorParamModifier.value.r, color8.g, colorParamModifier.value.b, color8.a);
					break;
				}
				case ColorParamModifier.ModifyType.ReplaceG:
				{
					Color color7 = sharedMaterial.GetColor(base.name);
					color = new Color(color7.r, colorParamModifier.value.g, color7.b, color7.a);
					break;
				}
				case ColorParamModifier.ModifyType.ReplaceGB:
				{
					Color color6 = sharedMaterial.GetColor(base.name);
					color = new Color(color6.r, colorParamModifier.value.g, colorParamModifier.value.b, color6.a);
					break;
				}
				case ColorParamModifier.ModifyType.ReplaceGA:
				{
					Color color5 = sharedMaterial.GetColor(base.name);
					color = new Color(color5.r, colorParamModifier.value.g, color5.b, colorParamModifier.value.a);
					break;
				}
				case ColorParamModifier.ModifyType.ReplaceB:
				{
					Color color4 = sharedMaterial.GetColor(base.name);
					color = new Color(color4.r, color4.g, colorParamModifier.value.b, color4.a);
					break;
				}
				case ColorParamModifier.ModifyType.ReplaceBA:
				{
					Color color3 = sharedMaterial.GetColor(base.name);
					color = new Color(color3.r, color3.g, colorParamModifier.value.b, colorParamModifier.value.a);
					break;
				}
				case ColorParamModifier.ModifyType.ReplaceRGB:
				{
					Color color2 = sharedMaterial.GetColor(base.name);
					color = new Color(colorParamModifier.value.r, colorParamModifier.value.g, colorParamModifier.value.b, color2.a);
					break;
				}
				case ColorParamModifier.ModifyType.ReplaceGBA:
					color = new Color(sharedMaterial.GetColor(base.name).r, colorParamModifier.value.g, colorParamModifier.value.b, colorParamModifier.value.a);
					break;
				}
				sharedMaterial.SetColor(colorParamModifier.name, color);
			}
		}
		VectorParamModifier[] vectorMods = mods.vectorMods;
		foreach (VectorParamModifier vectorParamModifier in vectorMods)
		{
			if (vectorParamModifier != null && sharedMaterial.HasProperty(vectorParamModifier.name))
			{
				Vector4 vector;
				switch (vectorParamModifier.modifyType)
				{
				default:
					vector = vectorParamModifier.value;
					break;
				case VectorParamModifier.ModifyType.Add:
					vector = sharedMaterial.GetVector(base.name) + vectorParamModifier.value;
					break;
				case VectorParamModifier.ModifyType.Subtract:
					vector = sharedMaterial.GetVector(base.name) - vectorParamModifier.value;
					break;
				case VectorParamModifier.ModifyType.Multiply:
					vector = Vector4.Scale(sharedMaterial.GetVector(base.name), vectorParamModifier.value);
					break;
				case VectorParamModifier.ModifyType.Divide:
				{
					Vector4 vector11 = sharedMaterial.GetVector(base.name);
					vector = new Vector4(vector11.x / vectorParamModifier.value.x, vector11.y / vectorParamModifier.value.y, vector11.z / vectorParamModifier.value.z, vector11.w / vectorParamModifier.value.w);
					break;
				}
				case VectorParamModifier.ModifyType.Average:
					vector = Vector4.Lerp(sharedMaterial.GetVector(base.name), vectorParamModifier.value, 0.5f);
					break;
				case VectorParamModifier.ModifyType.ReplaceX:
				{
					Vector4 vector10 = sharedMaterial.GetVector(base.name);
					vector = new Color(vectorParamModifier.value.x, vector10.y, vector10.z, vector10.w);
					break;
				}
				case VectorParamModifier.ModifyType.ReplaceXY:
				{
					Vector4 vector9 = sharedMaterial.GetVector(base.name);
					vector = new Color(vectorParamModifier.value.x, vectorParamModifier.value.y, vector9.z, vector9.w);
					break;
				}
				case VectorParamModifier.ModifyType.ReplaceXZ:
				{
					Vector4 vector8 = sharedMaterial.GetVector(base.name);
					vector = new Color(vectorParamModifier.value.x, vector8.y, vectorParamModifier.value.z, vector8.w);
					break;
				}
				case VectorParamModifier.ModifyType.ReplaceY:
				{
					Vector4 vector7 = sharedMaterial.GetVector(base.name);
					vector = new Color(vector7.x, vectorParamModifier.value.y, vector7.z, vector7.w);
					break;
				}
				case VectorParamModifier.ModifyType.ReplaceYZ:
				{
					Vector4 vector6 = sharedMaterial.GetVector(base.name);
					vector = new Color(vector6.x, vectorParamModifier.value.y, vectorParamModifier.value.z, vector6.w);
					break;
				}
				case VectorParamModifier.ModifyType.ReplaceYW:
				{
					Vector4 vector5 = sharedMaterial.GetVector(base.name);
					vector = new Color(vector5.x, vectorParamModifier.value.y, vector5.z, vectorParamModifier.value.w);
					break;
				}
				case VectorParamModifier.ModifyType.ReplaceZ:
				{
					Vector4 vector4 = sharedMaterial.GetVector(base.name);
					vector = new Color(vector4.x, vector4.y, vectorParamModifier.value.z, vector4.w);
					break;
				}
				case VectorParamModifier.ModifyType.ReplaceZW:
				{
					Vector4 vector3 = sharedMaterial.GetVector(base.name);
					vector = new Color(vector3.x, vector3.y, vectorParamModifier.value.z, vectorParamModifier.value.w);
					break;
				}
				case VectorParamModifier.ModifyType.ReplaceXYZ:
				{
					Vector4 vector2 = sharedMaterial.GetVector(base.name);
					vector = new Color(vectorParamModifier.value.x, vectorParamModifier.value.y, vectorParamModifier.value.z, vector2.w);
					break;
				}
				case VectorParamModifier.ModifyType.ReplaceYZW:
					vector = new Color(sharedMaterial.GetVector(base.name).x, vectorParamModifier.value.y, vectorParamModifier.value.z, vectorParamModifier.value.w);
					break;
				}
				sharedMaterial.SetVector(vectorParamModifier.name, vector);
			}
		}
	}

	private Modifiers GenerateReversion(Renderer r, Modifiers mods)
	{
		Material sharedMaterial = r.sharedMaterial;
		Modifiers modifiers = new Modifiers();
		modifiers.renderer = r;
		modifiers.requirements = new Requirements
		{
			materialIs = sharedMaterial,
			shaderIs = ((!(sharedMaterial != null)) ? null : sharedMaterial.shader),
			mainTextureIs = ((!(sharedMaterial != null) || !sharedMaterial.HasProperty("_MainTex")) ? null : sharedMaterial.mainTexture)
		};
		modifiers.cloneMaterial = false;
		if (mods.newMaterial != null)
		{
			modifiers.newMaterial = sharedMaterial;
		}
		if (mods.newShader != null && sharedMaterial != null)
		{
			modifiers.newShader = sharedMaterial.shader;
		}
		modifiers.textureMods = new TextureParamModifier[mods.textureMods.Length];
		modifiers.floatMods = new FloatParamModifier[mods.floatMods.Length];
		modifiers.colorMods = new ColorParamModifier[mods.colorMods.Length];
		modifiers.vectorMods = new VectorParamModifier[mods.vectorMods.Length];
		for (int i = 0; i < mods.textureMods.Length; i++)
		{
			string propertyName = mods.textureMods[i].name;
			if (!(sharedMaterial == null) && sharedMaterial.HasProperty(propertyName))
			{
				modifiers.textureMods[i] = new TextureParamModifier
				{
					name = propertyName,
					value = sharedMaterial.GetTexture(propertyName)
				};
			}
		}
		for (int j = 0; j < mods.floatMods.Length; j++)
		{
			string propertyName2 = mods.floatMods[j].name;
			if (!(sharedMaterial == null) && sharedMaterial.HasProperty(propertyName2))
			{
				modifiers.floatMods[j] = new FloatParamModifier
				{
					name = propertyName2,
					value = sharedMaterial.GetFloat(propertyName2)
				};
			}
		}
		for (int k = 0; k < mods.colorMods.Length; k++)
		{
			string propertyName3 = mods.colorMods[k].name;
			if (!(sharedMaterial == null) && sharedMaterial.HasProperty(propertyName3))
			{
				modifiers.colorMods[k] = new ColorParamModifier
				{
					name = propertyName3,
					value = sharedMaterial.GetColor(propertyName3)
				};
			}
		}
		for (int l = 0; l < mods.vectorMods.Length; l++)
		{
			string propertyName4 = mods.vectorMods[l].name;
			if (!(sharedMaterial == null) && sharedMaterial.HasProperty(propertyName4))
			{
				modifiers.vectorMods[l] = new VectorParamModifier
				{
					name = propertyName4,
					value = sharedMaterial.GetVector(propertyName4)
				};
			}
		}
		return modifiers;
	}

	protected override void OnTagEnter(Collider c)
	{
		if (HintBot.hintbotActive)
		{
			return;
		}
		Component component = c.attachedRigidbody;
		if (component == null)
		{
			component = c.transform.parent;
			if (component == null)
			{
				component = c;
			}
		}
		ActivateWithin(component);
	}

	protected override void OnTagExit(Collider c)
	{
		if (HintBot.hintbotActive)
		{
			return;
		}
		Component component = c.attachedRigidbody;
		if (component == null)
		{
			component = c.transform.parent;
			if (component == null)
			{
				component = c;
			}
		}
		DeactivateWithin(component);
	}

	protected override bool CallOnTagExitOnNullC()
	{
		return false;
	}

	public void ActivateWithin(Component component)
	{
		if (!this)
		{
			return;
		}
		if ((bool)Cordy.Inst && component == Cordy.Inst.Body)
		{
			Cordy.Inst.activeMaterialSwitchTrigger = this;
		}
		Renderer[] componentsInChildren = component.GetComponentsInChildren<Renderer>();
		foreach (Renderer r in componentsInChildren)
		{
			Modifiers[] array = this.modifiers;
			foreach (Modifiers modifiers in array)
			{
				if (CheckRequirements(r, modifiers.requirements))
				{
					Modifiers item = GenerateReversion(r, modifiers);
					List<Modifiers> value;
					if (!revertRecord.TryGetValue(component, out value))
					{
						value = new List<Modifiers>();
						revertRecord.Add(component, value);
					}
					value.Add(item);
					ApplyModifier(r, modifiers);
					break;
				}
			}
		}
	}

	public void DeactivateWithin(Component component)
	{
		if (!this)
		{
			return;
		}
		if ((bool)Cordy.Inst && component == Cordy.Inst.Body)
		{
			Cordy.Inst.activeMaterialSwitchTrigger = null;
		}
		if (revertRecord == null)
		{
			return;
		}
		List<Modifiers> value;
		if (revertRecord.TryGetValue(component, out value))
		{
			int count = value.Count;
			for (int i = 0; i < count; i++)
			{
				Modifiers modifiers = value[i];
				ApplyModifier(modifiers.renderer, modifiers);
			}
			value.Clear();
		}
		revertRecord.Remove(component);
	}
}
