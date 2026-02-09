using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003CD RID: 973
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_SchemeColor
	{
		// Token: 0x0600264F RID: 9807 RVA: 0x000680AF File Offset: 0x000662AF
		public CT_SchemeColor()
		{
			this.itemsElementNameField = new List<EG_ColorTransform>();
			this.itemsValueField = new List<string>();
		}

		// Token: 0x06002650 RID: 9808 RVA: 0x000680D0 File Offset: 0x000662D0
		public CT_PositiveFixedPercentage AddNewShade()
		{
			CT_PositiveFixedPercentage result = new CT_PositiveFixedPercentage();
			this.itemsElementNameField.Add(EG_ColorTransform.shade);
			this.itemsValueField.Add(null);
			return result;
		}

		// Token: 0x06002651 RID: 9809 RVA: 0x00068100 File Offset: 0x00066300
		public static CT_SchemeColor Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SchemeColor ct_SchemeColor = new CT_SchemeColor();
			if (node.Attributes["val"] != null)
			{
				ct_SchemeColor.val = (ST_SchemeColorVal)Enum.Parse(typeof(ST_SchemeColorVal), node.Attributes["val"].Value);
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "alpha")
				{
					ct_SchemeColor.ItemsElementName.Add(EG_ColorTransform.alpha);
				}
				else if (xmlNode.LocalName == "alphaMod")
				{
					ct_SchemeColor.ItemsElementName.Add(EG_ColorTransform.alphaMod);
				}
				else if (xmlNode.LocalName == "alphaOff")
				{
					ct_SchemeColor.ItemsElementName.Add(EG_ColorTransform.alphaOff);
				}
				else if (xmlNode.LocalName == "blue")
				{
					ct_SchemeColor.ItemsElementName.Add(EG_ColorTransform.blue);
				}
				else if (xmlNode.LocalName == "blueMod")
				{
					ct_SchemeColor.ItemsElementName.Add(EG_ColorTransform.blueMod);
				}
				else if (xmlNode.LocalName == "blueOff")
				{
					ct_SchemeColor.ItemsElementName.Add(EG_ColorTransform.blueOff);
				}
				else if (xmlNode.LocalName == "comp")
				{
					ct_SchemeColor.ItemsElementName.Add(EG_ColorTransform.comp);
				}
				else if (xmlNode.LocalName == "gamma")
				{
					ct_SchemeColor.ItemsElementName.Add(EG_ColorTransform.gamma);
				}
				else if (xmlNode.LocalName == "gray")
				{
					ct_SchemeColor.ItemsElementName.Add(EG_ColorTransform.gray);
				}
				else if (xmlNode.LocalName == "green")
				{
					ct_SchemeColor.ItemsElementName.Add(EG_ColorTransform.green);
				}
				else if (xmlNode.LocalName == "greenMod")
				{
					ct_SchemeColor.ItemsElementName.Add(EG_ColorTransform.greenMod);
				}
				else if (xmlNode.LocalName == "greenOff")
				{
					ct_SchemeColor.ItemsElementName.Add(EG_ColorTransform.greenOff);
				}
				else if (xmlNode.LocalName == "hue")
				{
					ct_SchemeColor.ItemsElementName.Add(EG_ColorTransform.hue);
				}
				else if (xmlNode.LocalName == "hueMod")
				{
					ct_SchemeColor.ItemsElementName.Add(EG_ColorTransform.hueMod);
				}
				else if (xmlNode.LocalName == "hueOff")
				{
					ct_SchemeColor.ItemsElementName.Add(EG_ColorTransform.hueOff);
				}
				else if (xmlNode.LocalName == "inv")
				{
					ct_SchemeColor.ItemsElementName.Add(EG_ColorTransform.inv);
				}
				else if (xmlNode.LocalName == "invGamma")
				{
					ct_SchemeColor.ItemsElementName.Add(EG_ColorTransform.invGamma);
				}
				else if (xmlNode.LocalName == "lum")
				{
					ct_SchemeColor.ItemsElementName.Add(EG_ColorTransform.lum);
				}
				else if (xmlNode.LocalName == "lumMod")
				{
					ct_SchemeColor.ItemsElementName.Add(EG_ColorTransform.lumMod);
				}
				else if (xmlNode.LocalName == "lumOff")
				{
					ct_SchemeColor.ItemsElementName.Add(EG_ColorTransform.lumOff);
				}
				else if (xmlNode.LocalName == "red")
				{
					ct_SchemeColor.ItemsElementName.Add(EG_ColorTransform.red);
				}
				else if (xmlNode.LocalName == "redMod")
				{
					ct_SchemeColor.ItemsElementName.Add(EG_ColorTransform.redMod);
				}
				else if (xmlNode.LocalName == "redOff")
				{
					ct_SchemeColor.ItemsElementName.Add(EG_ColorTransform.redOff);
				}
				else if (xmlNode.LocalName == "sat")
				{
					ct_SchemeColor.ItemsElementName.Add(EG_ColorTransform.sat);
				}
				else if (xmlNode.LocalName == "satMod")
				{
					ct_SchemeColor.ItemsElementName.Add(EG_ColorTransform.satMod);
				}
				else if (xmlNode.LocalName == "satOff")
				{
					ct_SchemeColor.ItemsElementName.Add(EG_ColorTransform.satOff);
				}
				else if (xmlNode.LocalName == "shade")
				{
					ct_SchemeColor.ItemsElementName.Add(EG_ColorTransform.shade);
				}
				else if (xmlNode.LocalName == "tint")
				{
					ct_SchemeColor.ItemsElementName.Add(EG_ColorTransform.tint);
				}
				if (xmlNode.Attributes["val"] != null)
				{
					ct_SchemeColor.itemsValueField.Add(xmlNode.Attributes["val"].Value);
				}
				else
				{
					ct_SchemeColor.itemsValueField.Add(null);
				}
			}
			return ct_SchemeColor;
		}

		// Token: 0x06002652 RID: 9810 RVA: 0x000685CC File Offset: 0x000667CC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val.ToString());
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

		// Token: 0x17000DC7 RID: 3527
		// (get) Token: 0x06002653 RID: 9811 RVA: 0x00068693 File Offset: 0x00066893
		// (set) Token: 0x06002654 RID: 9812 RVA: 0x0006869B File Offset: 0x0006689B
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

		// Token: 0x17000DC8 RID: 3528
		// (get) Token: 0x06002655 RID: 9813 RVA: 0x000686A4 File Offset: 0x000668A4
		// (set) Token: 0x06002656 RID: 9814 RVA: 0x000686AC File Offset: 0x000668AC
		[XmlAttribute]
		public ST_SchemeColorVal val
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

		// Token: 0x040017D1 RID: 6097
		private List<string> itemsValueField;

		// Token: 0x040017D2 RID: 6098
		private List<EG_ColorTransform> itemsElementNameField;

		// Token: 0x040017D3 RID: 6099
		private ST_SchemeColorVal valField;
	}
}
