using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003C9 RID: 969
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_SRgbColor
	{
		// Token: 0x06002634 RID: 9780 RVA: 0x00066EDA File Offset: 0x000650DA
		public CT_SRgbColor()
		{
			this.itemsElementNameField = new List<EG_ColorTransform>();
			this.itemsValueField = new List<string>();
		}

		// Token: 0x17000DBE RID: 3518
		// (get) Token: 0x06002635 RID: 9781 RVA: 0x00066EF8 File Offset: 0x000650F8
		// (set) Token: 0x06002636 RID: 9782 RVA: 0x00066F00 File Offset: 0x00065100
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

		// Token: 0x17000DBF RID: 3519
		// (get) Token: 0x06002637 RID: 9783 RVA: 0x00066F09 File Offset: 0x00065109
		// (set) Token: 0x06002638 RID: 9784 RVA: 0x00066F11 File Offset: 0x00065111
		[XmlAttribute(DataType = "hexBinary")]
		public byte[] val
		{
			get
			{
				return this.valField;
			}
			set
			{
				this.valField = value;
			}
		}

		// Token: 0x06002639 RID: 9785 RVA: 0x00066F1C File Offset: 0x0006511C
		public static CT_SRgbColor Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SRgbColor ct_SRgbColor = new CT_SRgbColor();
			ct_SRgbColor.val = XmlHelper.ReadBytes(node.Attributes["val"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "alpha")
				{
					ct_SRgbColor.ItemsElementName.Add(EG_ColorTransform.alpha);
				}
				else if (xmlNode.LocalName == "alphaMod")
				{
					ct_SRgbColor.ItemsElementName.Add(EG_ColorTransform.alphaMod);
				}
				else if (xmlNode.LocalName == "alphaOff")
				{
					ct_SRgbColor.ItemsElementName.Add(EG_ColorTransform.alphaOff);
				}
				else if (xmlNode.LocalName == "blue")
				{
					ct_SRgbColor.ItemsElementName.Add(EG_ColorTransform.blue);
				}
				else if (xmlNode.LocalName == "blueMod")
				{
					ct_SRgbColor.ItemsElementName.Add(EG_ColorTransform.blueMod);
				}
				else if (xmlNode.LocalName == "blueOff")
				{
					ct_SRgbColor.ItemsElementName.Add(EG_ColorTransform.blueOff);
				}
				else if (xmlNode.LocalName == "comp")
				{
					ct_SRgbColor.ItemsElementName.Add(EG_ColorTransform.comp);
				}
				else if (xmlNode.LocalName == "gamma")
				{
					ct_SRgbColor.ItemsElementName.Add(EG_ColorTransform.gamma);
				}
				else if (xmlNode.LocalName == "gray")
				{
					ct_SRgbColor.ItemsElementName.Add(EG_ColorTransform.gray);
				}
				else if (xmlNode.LocalName == "green")
				{
					ct_SRgbColor.ItemsElementName.Add(EG_ColorTransform.green);
				}
				else if (xmlNode.LocalName == "greenMod")
				{
					ct_SRgbColor.ItemsElementName.Add(EG_ColorTransform.greenMod);
				}
				else if (xmlNode.LocalName == "greenOff")
				{
					ct_SRgbColor.ItemsElementName.Add(EG_ColorTransform.greenOff);
				}
				else if (xmlNode.LocalName == "hue")
				{
					ct_SRgbColor.ItemsElementName.Add(EG_ColorTransform.hue);
				}
				else if (xmlNode.LocalName == "hueMod")
				{
					ct_SRgbColor.ItemsElementName.Add(EG_ColorTransform.hueMod);
				}
				else if (xmlNode.LocalName == "hueOff")
				{
					ct_SRgbColor.ItemsElementName.Add(EG_ColorTransform.hueOff);
				}
				else if (xmlNode.LocalName == "inv")
				{
					ct_SRgbColor.ItemsElementName.Add(EG_ColorTransform.inv);
				}
				else if (xmlNode.LocalName == "invGamma")
				{
					ct_SRgbColor.ItemsElementName.Add(EG_ColorTransform.invGamma);
				}
				else if (xmlNode.LocalName == "lum")
				{
					ct_SRgbColor.ItemsElementName.Add(EG_ColorTransform.lum);
				}
				else if (xmlNode.LocalName == "lumMod")
				{
					ct_SRgbColor.ItemsElementName.Add(EG_ColorTransform.lumMod);
				}
				else if (xmlNode.LocalName == "lumOff")
				{
					ct_SRgbColor.ItemsElementName.Add(EG_ColorTransform.lumOff);
				}
				else if (xmlNode.LocalName == "red")
				{
					ct_SRgbColor.ItemsElementName.Add(EG_ColorTransform.red);
				}
				else if (xmlNode.LocalName == "redMod")
				{
					ct_SRgbColor.ItemsElementName.Add(EG_ColorTransform.redMod);
				}
				else if (xmlNode.LocalName == "redOff")
				{
					ct_SRgbColor.ItemsElementName.Add(EG_ColorTransform.redOff);
				}
				else if (xmlNode.LocalName == "sat")
				{
					ct_SRgbColor.ItemsElementName.Add(EG_ColorTransform.sat);
				}
				else if (xmlNode.LocalName == "satMod")
				{
					ct_SRgbColor.ItemsElementName.Add(EG_ColorTransform.satMod);
				}
				else if (xmlNode.LocalName == "satOff")
				{
					ct_SRgbColor.ItemsElementName.Add(EG_ColorTransform.satOff);
				}
				else if (xmlNode.LocalName == "shade")
				{
					ct_SRgbColor.ItemsElementName.Add(EG_ColorTransform.shade);
				}
				else if (xmlNode.LocalName == "tint")
				{
					ct_SRgbColor.ItemsElementName.Add(EG_ColorTransform.tint);
				}
				if (xmlNode.Attributes["val"] != null)
				{
					ct_SRgbColor.itemsValueField.Add(xmlNode.Attributes["val"].Value);
				}
				else
				{
					ct_SRgbColor.itemsValueField.Add(null);
				}
			}
			return ct_SRgbColor;
		}

		// Token: 0x0600263A RID: 9786 RVA: 0x000673C0 File Offset: 0x000655C0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val);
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

		// Token: 0x040017A6 RID: 6054
		private List<string> itemsValueField;

		// Token: 0x040017A7 RID: 6055
		private List<EG_ColorTransform> itemsElementNameField;

		// Token: 0x040017A8 RID: 6056
		private byte[] valField;
	}
}
