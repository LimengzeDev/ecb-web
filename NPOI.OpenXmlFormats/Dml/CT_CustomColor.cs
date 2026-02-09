using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000155 RID: 341
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_CustomColor
	{
		// Token: 0x06000D9B RID: 3483 RVA: 0x0001DB38 File Offset: 0x0001BD38
		public static CT_CustomColor Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_CustomColor ct_CustomColor = new CT_CustomColor();
			ct_CustomColor.name = XmlHelper.ReadString(node.Attributes["name"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "scrgbClr")
				{
					ct_CustomColor.scrgbClr = CT_ScRgbColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "srgbClr")
				{
					ct_CustomColor.srgbClr = CT_SRgbColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "hslClr")
				{
					ct_CustomColor.hslClr = CT_HslColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sysClr")
				{
					ct_CustomColor.sysClr = CT_SystemColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "schemeClr")
				{
					ct_CustomColor.schemeClr = CT_SchemeColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "prstClr")
				{
					ct_CustomColor.prstClr = CT_PresetColor.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_CustomColor;
		}

		// Token: 0x06000D9C RID: 3484 RVA: 0x0001DC84 File Offset: 0x0001BE84
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "name", this.name);
			sw.Write(">");
			if (this.scrgbClr != null)
			{
				this.scrgbClr.Write(sw, "scrgbClr");
			}
			if (this.srgbClr != null)
			{
				this.srgbClr.Write(sw, "srgbClr");
			}
			if (this.hslClr != null)
			{
				this.hslClr.Write(sw, "hslClr");
			}
			if (this.sysClr != null)
			{
				this.sysClr.Write(sw, "sysClr");
			}
			if (this.schemeClr != null)
			{
				this.schemeClr.Write(sw, "schemeClr");
			}
			if (this.prstClr != null)
			{
				this.prstClr.Write(sw, "prstClr");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x06000D9E RID: 3486 RVA: 0x0001DD6D File Offset: 0x0001BF6D
		// (set) Token: 0x06000D9F RID: 3487 RVA: 0x0001DD75 File Offset: 0x0001BF75
		[XmlElement(Order = 0)]
		public CT_ScRgbColor scrgbClr
		{
			get
			{
				return this.scrgbClrField;
			}
			set
			{
				this.scrgbClrField = value;
			}
		}

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x06000DA0 RID: 3488 RVA: 0x0001DD7E File Offset: 0x0001BF7E
		// (set) Token: 0x06000DA1 RID: 3489 RVA: 0x0001DD86 File Offset: 0x0001BF86
		[XmlElement(Order = 1)]
		public CT_SRgbColor srgbClr
		{
			get
			{
				return this.srgbClrField;
			}
			set
			{
				this.srgbClrField = value;
			}
		}

		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x06000DA2 RID: 3490 RVA: 0x0001DD8F File Offset: 0x0001BF8F
		// (set) Token: 0x06000DA3 RID: 3491 RVA: 0x0001DD97 File Offset: 0x0001BF97
		[XmlElement(Order = 2)]
		public CT_HslColor hslClr
		{
			get
			{
				return this.hslClrField;
			}
			set
			{
				this.hslClrField = value;
			}
		}

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x06000DA4 RID: 3492 RVA: 0x0001DDA0 File Offset: 0x0001BFA0
		// (set) Token: 0x06000DA5 RID: 3493 RVA: 0x0001DDA8 File Offset: 0x0001BFA8
		[XmlElement(Order = 3)]
		public CT_SystemColor sysClr
		{
			get
			{
				return this.sysClrField;
			}
			set
			{
				this.sysClrField = value;
			}
		}

		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x06000DA6 RID: 3494 RVA: 0x0001DDB1 File Offset: 0x0001BFB1
		// (set) Token: 0x06000DA7 RID: 3495 RVA: 0x0001DDB9 File Offset: 0x0001BFB9
		[XmlElement(Order = 4)]
		public CT_SchemeColor schemeClr
		{
			get
			{
				return this.schemeClrField;
			}
			set
			{
				this.schemeClrField = value;
			}
		}

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x06000DA8 RID: 3496 RVA: 0x0001DDC2 File Offset: 0x0001BFC2
		// (set) Token: 0x06000DA9 RID: 3497 RVA: 0x0001DDCA File Offset: 0x0001BFCA
		[XmlElement(Order = 5)]
		public CT_PresetColor prstClr
		{
			get
			{
				return this.prstClrField;
			}
			set
			{
				this.prstClrField = value;
			}
		}

		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x06000DAA RID: 3498 RVA: 0x0001DDD3 File Offset: 0x0001BFD3
		// (set) Token: 0x06000DAB RID: 3499 RVA: 0x0001DDDB File Offset: 0x0001BFDB
		[DefaultValue("")]
		[XmlAttribute]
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

		// Token: 0x040006FF RID: 1791
		private CT_ScRgbColor scrgbClrField;

		// Token: 0x04000700 RID: 1792
		private CT_SRgbColor srgbClrField;

		// Token: 0x04000701 RID: 1793
		private CT_HslColor hslClrField;

		// Token: 0x04000702 RID: 1794
		private CT_SystemColor sysClrField;

		// Token: 0x04000703 RID: 1795
		private CT_SchemeColor schemeClrField;

		// Token: 0x04000704 RID: 1796
		private CT_PresetColor prstClrField;

		// Token: 0x04000705 RID: 1797
		private string nameField;
	}
}
