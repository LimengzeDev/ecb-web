using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200045E RID: 1118
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_EffectContainer
	{
		// Token: 0x06002C61 RID: 11361 RVA: 0x0007537B File Offset: 0x0007357B
		public CT_EffectContainer()
		{
			this.itemsField = new List<object>();
			this.typeField = ST_EffectContainerType.sib;
		}

		// Token: 0x06002C62 RID: 11362 RVA: 0x00075398 File Offset: 0x00073598
		public static CT_EffectContainer Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_EffectContainer ct_EffectContainer = new CT_EffectContainer();
			if (node.Attributes["type"] != null)
			{
				ct_EffectContainer.type = (ST_EffectContainerType)Enum.Parse(typeof(ST_EffectContainerType), node.Attributes["type"].Value);
			}
			ct_EffectContainer.name = XmlHelper.ReadString(node.Attributes["name"]);
			return ct_EffectContainer;
		}

		// Token: 0x06002C63 RID: 11363 RVA: 0x00075410 File Offset: 0x00073610
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "type", this.type.ToString());
			XmlHelper.WriteAttribute(sw, "name", this.name);
			sw.Write(">");
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17001005 RID: 4101
		// (get) Token: 0x06002C64 RID: 11364 RVA: 0x00075476 File Offset: 0x00073676
		// (set) Token: 0x06002C65 RID: 11365 RVA: 0x0007547E File Offset: 0x0007367E
		[XmlElement("fill", typeof(CT_FillEffect), Order = 0)]
		[XmlElement("grayscl", typeof(CT_GrayscaleEffect), Order = 0)]
		[XmlElement("alphaBiLevel", typeof(CT_AlphaBiLevelEffect), Order = 0)]
		[XmlElement("alphaCeiling", typeof(CT_AlphaCeilingEffect), Order = 0)]
		[XmlElement("alphaFloor", typeof(CT_AlphaFloorEffect), Order = 0)]
		[XmlElement("alphaInv", typeof(CT_AlphaInverseEffect), Order = 0)]
		[XmlElement("alphaMod", typeof(CT_AlphaModulateEffect), Order = 0)]
		[XmlElement("alphaModFix", typeof(CT_AlphaModulateFixedEffect), Order = 0)]
		[XmlElement("alphaOutset", typeof(CT_AlphaOutsetEffect), Order = 0)]
		[XmlElement("alphaRepl", typeof(CT_AlphaReplaceEffect), Order = 0)]
		[XmlElement("xfrm", typeof(CT_TransformEffect), Order = 0)]
		[XmlElement("blend", typeof(CT_BlendEffect), Order = 0)]
		[XmlElement("blur", typeof(CT_BlurEffect), Order = 0)]
		[XmlElement("clrChange", typeof(CT_ColorChangeEffect), Order = 0)]
		[XmlElement("clrRepl", typeof(CT_ColorReplaceEffect), Order = 0)]
		[XmlElement("cont", typeof(CT_EffectContainer), Order = 0)]
		[XmlElement("duotone", typeof(CT_DuotoneEffect), Order = 0)]
		[XmlElement("effect", typeof(CT_EffectReference), Order = 0)]
		[XmlElement("fillOverlay", typeof(CT_FillOverlayEffect), Order = 0)]
		[XmlElement("glow", typeof(CT_GlowEffect), Order = 0)]
		[XmlElement("biLevel", typeof(CT_BiLevelEffect), Order = 0)]
		[XmlElement("hsl", typeof(CT_HSLEffect), Order = 0)]
		[XmlElement("innerShdw", typeof(CT_InnerShadowEffect), Order = 0)]
		[XmlElement("lum", typeof(CT_LuminanceEffect), Order = 0)]
		[XmlElement("outerShdw", typeof(CT_OuterShadowEffect), Order = 0)]
		[XmlElement("prstShdw", typeof(CT_PresetShadowEffect), Order = 0)]
		[XmlElement("reflection", typeof(CT_ReflectionEffect), Order = 0)]
		[XmlElement("relOff", typeof(CT_RelativeOffsetEffect), Order = 0)]
		[XmlElement("softEdge", typeof(CT_SoftEdgesEffect), Order = 0)]
		[XmlElement("tint", typeof(CT_TintEffect), Order = 0)]
		public List<object> Items
		{
			get
			{
				return this.itemsField;
			}
			set
			{
				this.itemsField = value;
			}
		}

		// Token: 0x17001006 RID: 4102
		// (get) Token: 0x06002C66 RID: 11366 RVA: 0x00075487 File Offset: 0x00073687
		// (set) Token: 0x06002C67 RID: 11367 RVA: 0x0007548F File Offset: 0x0007368F
		[DefaultValue(ST_EffectContainerType.sib)]
		[XmlAttribute]
		public ST_EffectContainerType type
		{
			get
			{
				return this.typeField;
			}
			set
			{
				this.typeField = value;
			}
		}

		// Token: 0x17001007 RID: 4103
		// (get) Token: 0x06002C68 RID: 11368 RVA: 0x00075498 File Offset: 0x00073698
		// (set) Token: 0x06002C69 RID: 11369 RVA: 0x000754A0 File Offset: 0x000736A0
		[XmlAttribute(DataType = "token")]
		public string name
		{
			get
			{
				return this.nameField;
			}
			set
			{
				this.nameField = value;
			}
		}

		// Token: 0x04001C6E RID: 7278
		private List<object> itemsField;

		// Token: 0x04001C6F RID: 7279
		private ST_EffectContainerType typeField;

		// Token: 0x04001C70 RID: 7280
		private string nameField;
	}
}
