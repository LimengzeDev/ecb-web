using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003C7 RID: 967
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_ScRgbColor
	{
		// Token: 0x06002629 RID: 9769 RVA: 0x000668B9 File Offset: 0x00064AB9
		public CT_ScRgbColor()
		{
			this.itemsElementNameField = new List<EG_ColorTransform>();
			this.itemsValueField = new List<string>();
		}

		// Token: 0x0600262A RID: 9770 RVA: 0x000668D8 File Offset: 0x00064AD8
		public static CT_ScRgbColor Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ScRgbColor ct_ScRgbColor = new CT_ScRgbColor();
			ct_ScRgbColor.r = XmlHelper.ReadInt(node.Attributes["r"]);
			ct_ScRgbColor.g = XmlHelper.ReadInt(node.Attributes["g"]);
			ct_ScRgbColor.b = XmlHelper.ReadInt(node.Attributes["b"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "alpha")
				{
					ct_ScRgbColor.ItemsElementName.Add(EG_ColorTransform.alpha);
				}
				else if (xmlNode.LocalName == "alphaMod")
				{
					ct_ScRgbColor.ItemsElementName.Add(EG_ColorTransform.alphaMod);
				}
				else if (xmlNode.LocalName == "alphaOff")
				{
					ct_ScRgbColor.ItemsElementName.Add(EG_ColorTransform.alphaOff);
				}
				else if (xmlNode.LocalName == "blue")
				{
					ct_ScRgbColor.ItemsElementName.Add(EG_ColorTransform.blue);
				}
				else if (xmlNode.LocalName == "blueMod")
				{
					ct_ScRgbColor.ItemsElementName.Add(EG_ColorTransform.blueMod);
				}
				else if (xmlNode.LocalName == "blueOff")
				{
					ct_ScRgbColor.ItemsElementName.Add(EG_ColorTransform.blueOff);
				}
				else if (xmlNode.LocalName == "comp")
				{
					ct_ScRgbColor.ItemsElementName.Add(EG_ColorTransform.comp);
				}
				else if (xmlNode.LocalName == "gamma")
				{
					ct_ScRgbColor.ItemsElementName.Add(EG_ColorTransform.gamma);
				}
				else if (xmlNode.LocalName == "gray")
				{
					ct_ScRgbColor.ItemsElementName.Add(EG_ColorTransform.gray);
				}
				else if (xmlNode.LocalName == "green")
				{
					ct_ScRgbColor.ItemsElementName.Add(EG_ColorTransform.green);
				}
				else if (xmlNode.LocalName == "greenMod")
				{
					ct_ScRgbColor.ItemsElementName.Add(EG_ColorTransform.greenMod);
				}
				else if (xmlNode.LocalName == "greenOff")
				{
					ct_ScRgbColor.ItemsElementName.Add(EG_ColorTransform.greenOff);
				}
				else if (xmlNode.LocalName == "hue")
				{
					ct_ScRgbColor.ItemsElementName.Add(EG_ColorTransform.hue);
				}
				else if (xmlNode.LocalName == "hueMod")
				{
					ct_ScRgbColor.ItemsElementName.Add(EG_ColorTransform.hueMod);
				}
				else if (xmlNode.LocalName == "hueOff")
				{
					ct_ScRgbColor.ItemsElementName.Add(EG_ColorTransform.hueOff);
				}
				else if (xmlNode.LocalName == "inv")
				{
					ct_ScRgbColor.ItemsElementName.Add(EG_ColorTransform.inv);
				}
				else if (xmlNode.LocalName == "invGamma")
				{
					ct_ScRgbColor.ItemsElementName.Add(EG_ColorTransform.invGamma);
				}
				else if (xmlNode.LocalName == "lum")
				{
					ct_ScRgbColor.ItemsElementName.Add(EG_ColorTransform.lum);
				}
				else if (xmlNode.LocalName == "lumMod")
				{
					ct_ScRgbColor.ItemsElementName.Add(EG_ColorTransform.lumMod);
				}
				else if (xmlNode.LocalName == "lumOff")
				{
					ct_ScRgbColor.ItemsElementName.Add(EG_ColorTransform.lumOff);
				}
				else if (xmlNode.LocalName == "red")
				{
					ct_ScRgbColor.ItemsElementName.Add(EG_ColorTransform.red);
				}
				else if (xmlNode.LocalName == "redMod")
				{
					ct_ScRgbColor.ItemsElementName.Add(EG_ColorTransform.redMod);
				}
				else if (xmlNode.LocalName == "redOff")
				{
					ct_ScRgbColor.ItemsElementName.Add(EG_ColorTransform.redOff);
				}
				else if (xmlNode.LocalName == "sat")
				{
					ct_ScRgbColor.ItemsElementName.Add(EG_ColorTransform.sat);
				}
				else if (xmlNode.LocalName == "satMod")
				{
					ct_ScRgbColor.ItemsElementName.Add(EG_ColorTransform.satMod);
				}
				else if (xmlNode.LocalName == "satOff")
				{
					ct_ScRgbColor.ItemsElementName.Add(EG_ColorTransform.satOff);
				}
				else if (xmlNode.LocalName == "shade")
				{
					ct_ScRgbColor.ItemsElementName.Add(EG_ColorTransform.shade);
				}
				else if (xmlNode.LocalName == "tint")
				{
					ct_ScRgbColor.ItemsElementName.Add(EG_ColorTransform.tint);
				}
				if (xmlNode.Attributes["val"] != null)
				{
					ct_ScRgbColor.itemsValueField.Add(xmlNode.Attributes["val"].Value);
				}
				else
				{
					ct_ScRgbColor.itemsValueField.Add(null);
				}
			}
			return ct_ScRgbColor;
		}

		// Token: 0x0600262B RID: 9771 RVA: 0x00066DB4 File Offset: 0x00064FB4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "r", this.r, true);
			XmlHelper.WriteAttribute(sw, "g", this.g, true);
			XmlHelper.WriteAttribute(sw, "b", this.b, true);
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

		// Token: 0x17000DBA RID: 3514
		// (get) Token: 0x0600262C RID: 9772 RVA: 0x00066E96 File Offset: 0x00065096
		// (set) Token: 0x0600262D RID: 9773 RVA: 0x00066E9E File Offset: 0x0006509E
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

		// Token: 0x17000DBB RID: 3515
		// (get) Token: 0x0600262E RID: 9774 RVA: 0x00066EA7 File Offset: 0x000650A7
		// (set) Token: 0x0600262F RID: 9775 RVA: 0x00066EAF File Offset: 0x000650AF
		[XmlAttribute]
		public int r
		{
			get
			{
				return this.rField;
			}
			set
			{
				this.rField = value;
			}
		}

		// Token: 0x17000DBC RID: 3516
		// (get) Token: 0x06002630 RID: 9776 RVA: 0x00066EB8 File Offset: 0x000650B8
		// (set) Token: 0x06002631 RID: 9777 RVA: 0x00066EC0 File Offset: 0x000650C0
		[XmlAttribute]
		public int g
		{
			get
			{
				return this.gField;
			}
			set
			{
				this.gField = value;
			}
		}

		// Token: 0x17000DBD RID: 3517
		// (get) Token: 0x06002632 RID: 9778 RVA: 0x00066EC9 File Offset: 0x000650C9
		// (set) Token: 0x06002633 RID: 9779 RVA: 0x00066ED1 File Offset: 0x000650D1
		[XmlAttribute]
		public int b
		{
			get
			{
				return this.bField;
			}
			set
			{
				this.bField = value;
			}
		}

		// Token: 0x04001784 RID: 6020
		private List<string> itemsValueField;

		// Token: 0x04001785 RID: 6021
		private List<EG_ColorTransform> itemsElementNameField;

		// Token: 0x04001786 RID: 6022
		private int rField;

		// Token: 0x04001787 RID: 6023
		private int gField;

		// Token: 0x04001788 RID: 6024
		private int bField;
	}
}
