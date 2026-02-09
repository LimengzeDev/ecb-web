using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003CF RID: 975
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_PresetColor
	{
		// Token: 0x06002657 RID: 9815 RVA: 0x000686B5 File Offset: 0x000668B5
		public CT_PresetColor()
		{
			this.itemsElementNameField = new List<EG_ColorTransform>();
			this.itemsValueField = new List<string>();
		}

		// Token: 0x17000DC9 RID: 3529
		// (get) Token: 0x06002658 RID: 9816 RVA: 0x000686D3 File Offset: 0x000668D3
		// (set) Token: 0x06002659 RID: 9817 RVA: 0x000686DB File Offset: 0x000668DB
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

		// Token: 0x17000DCA RID: 3530
		// (get) Token: 0x0600265A RID: 9818 RVA: 0x000686E4 File Offset: 0x000668E4
		// (set) Token: 0x0600265B RID: 9819 RVA: 0x000686EC File Offset: 0x000668EC
		[XmlAttribute]
		public ST_PresetColorVal val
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

		// Token: 0x17000DCB RID: 3531
		// (get) Token: 0x0600265C RID: 9820 RVA: 0x000686F5 File Offset: 0x000668F5
		// (set) Token: 0x0600265D RID: 9821 RVA: 0x000686FD File Offset: 0x000668FD
		[XmlIgnore]
		public bool valSpecified
		{
			get
			{
				return this.valFieldSpecified;
			}
			set
			{
				this.valFieldSpecified = value;
			}
		}

		// Token: 0x0600265E RID: 9822 RVA: 0x00068708 File Offset: 0x00066908
		public static CT_PresetColor Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PresetColor ct_PresetColor = new CT_PresetColor();
			if (node.Attributes["val"] != null)
			{
				ct_PresetColor.val = (ST_PresetColorVal)Enum.Parse(typeof(ST_PresetColorVal), node.Attributes["val"].Value);
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "alpha")
				{
					ct_PresetColor.ItemsElementName.Add(EG_ColorTransform.alpha);
				}
				else if (xmlNode.LocalName == "alphaMod")
				{
					ct_PresetColor.ItemsElementName.Add(EG_ColorTransform.alphaMod);
				}
				else if (xmlNode.LocalName == "alphaOff")
				{
					ct_PresetColor.ItemsElementName.Add(EG_ColorTransform.alphaOff);
				}
				else if (xmlNode.LocalName == "blue")
				{
					ct_PresetColor.ItemsElementName.Add(EG_ColorTransform.blue);
				}
				else if (xmlNode.LocalName == "blueMod")
				{
					ct_PresetColor.ItemsElementName.Add(EG_ColorTransform.blueMod);
				}
				else if (xmlNode.LocalName == "blueOff")
				{
					ct_PresetColor.ItemsElementName.Add(EG_ColorTransform.blueOff);
				}
				else if (xmlNode.LocalName == "comp")
				{
					ct_PresetColor.ItemsElementName.Add(EG_ColorTransform.comp);
				}
				else if (xmlNode.LocalName == "gamma")
				{
					ct_PresetColor.ItemsElementName.Add(EG_ColorTransform.gamma);
				}
				else if (xmlNode.LocalName == "gray")
				{
					ct_PresetColor.ItemsElementName.Add(EG_ColorTransform.gray);
				}
				else if (xmlNode.LocalName == "green")
				{
					ct_PresetColor.ItemsElementName.Add(EG_ColorTransform.green);
				}
				else if (xmlNode.LocalName == "greenMod")
				{
					ct_PresetColor.ItemsElementName.Add(EG_ColorTransform.greenMod);
				}
				else if (xmlNode.LocalName == "greenOff")
				{
					ct_PresetColor.ItemsElementName.Add(EG_ColorTransform.greenOff);
				}
				else if (xmlNode.LocalName == "hue")
				{
					ct_PresetColor.ItemsElementName.Add(EG_ColorTransform.hue);
				}
				else if (xmlNode.LocalName == "hueMod")
				{
					ct_PresetColor.ItemsElementName.Add(EG_ColorTransform.hueMod);
				}
				else if (xmlNode.LocalName == "hueOff")
				{
					ct_PresetColor.ItemsElementName.Add(EG_ColorTransform.hueOff);
				}
				else if (xmlNode.LocalName == "inv")
				{
					ct_PresetColor.ItemsElementName.Add(EG_ColorTransform.inv);
				}
				else if (xmlNode.LocalName == "invGamma")
				{
					ct_PresetColor.ItemsElementName.Add(EG_ColorTransform.invGamma);
				}
				else if (xmlNode.LocalName == "lum")
				{
					ct_PresetColor.ItemsElementName.Add(EG_ColorTransform.lum);
				}
				else if (xmlNode.LocalName == "lumMod")
				{
					ct_PresetColor.ItemsElementName.Add(EG_ColorTransform.lumMod);
				}
				else if (xmlNode.LocalName == "lumOff")
				{
					ct_PresetColor.ItemsElementName.Add(EG_ColorTransform.lumOff);
				}
				else if (xmlNode.LocalName == "red")
				{
					ct_PresetColor.ItemsElementName.Add(EG_ColorTransform.red);
				}
				else if (xmlNode.LocalName == "redMod")
				{
					ct_PresetColor.ItemsElementName.Add(EG_ColorTransform.redMod);
				}
				else if (xmlNode.LocalName == "redOff")
				{
					ct_PresetColor.ItemsElementName.Add(EG_ColorTransform.redOff);
				}
				else if (xmlNode.LocalName == "sat")
				{
					ct_PresetColor.ItemsElementName.Add(EG_ColorTransform.sat);
				}
				else if (xmlNode.LocalName == "satMod")
				{
					ct_PresetColor.ItemsElementName.Add(EG_ColorTransform.satMod);
				}
				else if (xmlNode.LocalName == "satOff")
				{
					ct_PresetColor.ItemsElementName.Add(EG_ColorTransform.satOff);
				}
				else if (xmlNode.LocalName == "shade")
				{
					ct_PresetColor.ItemsElementName.Add(EG_ColorTransform.shade);
				}
				else if (xmlNode.LocalName == "tint")
				{
					ct_PresetColor.ItemsElementName.Add(EG_ColorTransform.tint);
				}
				if (xmlNode.Attributes["val"] != null)
				{
					ct_PresetColor.itemsValueField.Add(xmlNode.Attributes["val"].Value);
				}
				else
				{
					ct_PresetColor.itemsValueField.Add(null);
				}
			}
			return ct_PresetColor;
		}

		// Token: 0x0600265F RID: 9823 RVA: 0x00068BD4 File Offset: 0x00066DD4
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

		// Token: 0x040017E6 RID: 6118
		private List<string> itemsValueField;

		// Token: 0x040017E7 RID: 6119
		private List<EG_ColorTransform> itemsElementNameField;

		// Token: 0x040017E8 RID: 6120
		private ST_PresetColorVal valField;

		// Token: 0x040017E9 RID: 6121
		private bool valFieldSpecified;
	}
}
