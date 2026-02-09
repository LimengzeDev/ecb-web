using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003CA RID: 970
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_HslColor
	{
		// Token: 0x0600263B RID: 9787 RVA: 0x0006747D File Offset: 0x0006567D
		public CT_HslColor()
		{
			this.itemsElementNameField = new List<EG_ColorTransform>();
			this.itemsValueField = new List<string>();
		}

		// Token: 0x17000DC0 RID: 3520
		// (get) Token: 0x0600263C RID: 9788 RVA: 0x0006749B File Offset: 0x0006569B
		// (set) Token: 0x0600263D RID: 9789 RVA: 0x000674A3 File Offset: 0x000656A3
		[XmlElement("ItemsElementName", Order = 1)]
		[XmlIgnore]
		public List<EG_ColorTransform> ItemsElementName
		{
			get
			{
				return this.itemsElementNameField;
			}
			set
			{
				this.itemsElementNameField = value;
			}
		}

		// Token: 0x17000DC1 RID: 3521
		// (get) Token: 0x0600263E RID: 9790 RVA: 0x000674AC File Offset: 0x000656AC
		// (set) Token: 0x0600263F RID: 9791 RVA: 0x000674B4 File Offset: 0x000656B4
		[XmlAttribute]
		public int hue
		{
			get
			{
				return this.hueField;
			}
			set
			{
				this.hueField = value;
			}
		}

		// Token: 0x17000DC2 RID: 3522
		// (get) Token: 0x06002640 RID: 9792 RVA: 0x000674BD File Offset: 0x000656BD
		// (set) Token: 0x06002641 RID: 9793 RVA: 0x000674C5 File Offset: 0x000656C5
		[XmlAttribute]
		public int sat
		{
			get
			{
				return this.satField;
			}
			set
			{
				this.satField = value;
			}
		}

		// Token: 0x17000DC3 RID: 3523
		// (get) Token: 0x06002642 RID: 9794 RVA: 0x000674CE File Offset: 0x000656CE
		// (set) Token: 0x06002643 RID: 9795 RVA: 0x000674D6 File Offset: 0x000656D6
		[XmlAttribute]
		public int lum
		{
			get
			{
				return this.lumField;
			}
			set
			{
				this.lumField = value;
			}
		}

		// Token: 0x06002644 RID: 9796 RVA: 0x000674E0 File Offset: 0x000656E0
		public static CT_HslColor Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_HslColor ct_HslColor = new CT_HslColor();
			ct_HslColor.hue = XmlHelper.ReadInt(node.Attributes["hue"]);
			ct_HslColor.sat = XmlHelper.ReadInt(node.Attributes["sat"]);
			ct_HslColor.lum = XmlHelper.ReadInt(node.Attributes["lum"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "alpha")
				{
					ct_HslColor.ItemsElementName.Add(EG_ColorTransform.alpha);
				}
				else if (xmlNode.LocalName == "alphaMod")
				{
					ct_HslColor.ItemsElementName.Add(EG_ColorTransform.alphaMod);
				}
				else if (xmlNode.LocalName == "alphaOff")
				{
					ct_HslColor.ItemsElementName.Add(EG_ColorTransform.alphaOff);
				}
				else if (xmlNode.LocalName == "blue")
				{
					ct_HslColor.ItemsElementName.Add(EG_ColorTransform.blue);
				}
				else if (xmlNode.LocalName == "blueMod")
				{
					ct_HslColor.ItemsElementName.Add(EG_ColorTransform.blueMod);
				}
				else if (xmlNode.LocalName == "blueOff")
				{
					ct_HslColor.ItemsElementName.Add(EG_ColorTransform.blueOff);
				}
				else if (xmlNode.LocalName == "comp")
				{
					ct_HslColor.ItemsElementName.Add(EG_ColorTransform.comp);
				}
				else if (xmlNode.LocalName == "gamma")
				{
					ct_HslColor.ItemsElementName.Add(EG_ColorTransform.gamma);
				}
				else if (xmlNode.LocalName == "gray")
				{
					ct_HslColor.ItemsElementName.Add(EG_ColorTransform.gray);
				}
				else if (xmlNode.LocalName == "green")
				{
					ct_HslColor.ItemsElementName.Add(EG_ColorTransform.green);
				}
				else if (xmlNode.LocalName == "greenMod")
				{
					ct_HslColor.ItemsElementName.Add(EG_ColorTransform.greenMod);
				}
				else if (xmlNode.LocalName == "greenOff")
				{
					ct_HslColor.ItemsElementName.Add(EG_ColorTransform.greenOff);
				}
				else if (xmlNode.LocalName == "hue")
				{
					ct_HslColor.ItemsElementName.Add(EG_ColorTransform.hue);
				}
				else if (xmlNode.LocalName == "hueMod")
				{
					ct_HslColor.ItemsElementName.Add(EG_ColorTransform.hueMod);
				}
				else if (xmlNode.LocalName == "hueOff")
				{
					ct_HslColor.ItemsElementName.Add(EG_ColorTransform.hueOff);
				}
				else if (xmlNode.LocalName == "inv")
				{
					ct_HslColor.ItemsElementName.Add(EG_ColorTransform.inv);
				}
				else if (xmlNode.LocalName == "invGamma")
				{
					ct_HslColor.ItemsElementName.Add(EG_ColorTransform.invGamma);
				}
				else if (xmlNode.LocalName == "lum")
				{
					ct_HslColor.ItemsElementName.Add(EG_ColorTransform.lum);
				}
				else if (xmlNode.LocalName == "lumMod")
				{
					ct_HslColor.ItemsElementName.Add(EG_ColorTransform.lumMod);
				}
				else if (xmlNode.LocalName == "lumOff")
				{
					ct_HslColor.ItemsElementName.Add(EG_ColorTransform.lumOff);
				}
				else if (xmlNode.LocalName == "red")
				{
					ct_HslColor.ItemsElementName.Add(EG_ColorTransform.red);
				}
				else if (xmlNode.LocalName == "redMod")
				{
					ct_HslColor.ItemsElementName.Add(EG_ColorTransform.redMod);
				}
				else if (xmlNode.LocalName == "redOff")
				{
					ct_HslColor.ItemsElementName.Add(EG_ColorTransform.redOff);
				}
				else if (xmlNode.LocalName == "sat")
				{
					ct_HslColor.ItemsElementName.Add(EG_ColorTransform.sat);
				}
				else if (xmlNode.LocalName == "satMod")
				{
					ct_HslColor.ItemsElementName.Add(EG_ColorTransform.satMod);
				}
				else if (xmlNode.LocalName == "satOff")
				{
					ct_HslColor.ItemsElementName.Add(EG_ColorTransform.satOff);
				}
				else if (xmlNode.LocalName == "shade")
				{
					ct_HslColor.ItemsElementName.Add(EG_ColorTransform.shade);
				}
				else if (xmlNode.LocalName == "tint")
				{
					ct_HslColor.ItemsElementName.Add(EG_ColorTransform.tint);
				}
				if (xmlNode.Attributes["val"] != null)
				{
					ct_HslColor.itemsValueField.Add(xmlNode.Attributes["val"].Value);
				}
				else
				{
					ct_HslColor.itemsValueField.Add(null);
				}
			}
			return ct_HslColor;
		}

		// Token: 0x06002645 RID: 9797 RVA: 0x000679BC File Offset: 0x00065BBC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "hue", this.hue);
			XmlHelper.WriteAttribute(sw, "sat", this.sat);
			XmlHelper.WriteAttribute(sw, "lum", this.lum);
			sw.Write(">");
			if (this.ItemsElementName != null)
			{
				for (int i = 0; i < this.itemsElementNameField.Count; i++)
				{
					EG_ColorTransform eg_ColorTransform = this.itemsElementNameField[i];
					string text = this.itemsValueField[i];
					sw.Write(string.Format("<a:{0}", eg_ColorTransform));
					if (text != null)
					{
						sw.Write(" val=\"" + text + "\"");
					}
					sw.Write("/>");
				}
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x040017A9 RID: 6057
		private List<string> itemsValueField;

		// Token: 0x040017AA RID: 6058
		private List<EG_ColorTransform> itemsElementNameField;

		// Token: 0x040017AB RID: 6059
		private int hueField;

		// Token: 0x040017AC RID: 6060
		private int satField;

		// Token: 0x040017AD RID: 6061
		private int lumField;
	}
}
