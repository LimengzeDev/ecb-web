using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003D9 RID: 985
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_Color
	{
		// Token: 0x060026B8 RID: 9912 RVA: 0x000698C4 File Offset: 0x00067AC4
		public static CT_Color Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Color ct_Color = new CT_Color();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "scrgbClr")
				{
					ct_Color.scrgbClr = CT_ScRgbColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "srgbClr")
				{
					ct_Color.srgbClr = CT_SRgbColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "hslClr")
				{
					ct_Color.hslClr = CT_HslColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sysClr")
				{
					ct_Color.sysClr = CT_SystemColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "schemeClr")
				{
					ct_Color.schemeClr = CT_SchemeColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "prstClr")
				{
					ct_Color.prstClr = CT_PresetColor.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_Color;
		}

		// Token: 0x060026B9 RID: 9913 RVA: 0x000699F4 File Offset: 0x00067BF4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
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

		// Token: 0x17000DEC RID: 3564
		// (get) Token: 0x060026BB RID: 9915 RVA: 0x00069ACC File Offset: 0x00067CCC
		// (set) Token: 0x060026BC RID: 9916 RVA: 0x00069AD4 File Offset: 0x00067CD4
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

		// Token: 0x17000DED RID: 3565
		// (get) Token: 0x060026BD RID: 9917 RVA: 0x00069ADD File Offset: 0x00067CDD
		// (set) Token: 0x060026BE RID: 9918 RVA: 0x00069AE5 File Offset: 0x00067CE5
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

		// Token: 0x17000DEE RID: 3566
		// (get) Token: 0x060026BF RID: 9919 RVA: 0x00069AEE File Offset: 0x00067CEE
		// (set) Token: 0x060026C0 RID: 9920 RVA: 0x00069AF6 File Offset: 0x00067CF6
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

		// Token: 0x17000DEF RID: 3567
		// (get) Token: 0x060026C1 RID: 9921 RVA: 0x00069AFF File Offset: 0x00067CFF
		// (set) Token: 0x060026C2 RID: 9922 RVA: 0x00069B07 File Offset: 0x00067D07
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

		// Token: 0x17000DF0 RID: 3568
		// (get) Token: 0x060026C3 RID: 9923 RVA: 0x00069B10 File Offset: 0x00067D10
		// (set) Token: 0x060026C4 RID: 9924 RVA: 0x00069B18 File Offset: 0x00067D18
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

		// Token: 0x17000DF1 RID: 3569
		// (get) Token: 0x060026C5 RID: 9925 RVA: 0x00069B21 File Offset: 0x00067D21
		// (set) Token: 0x060026C6 RID: 9926 RVA: 0x00069B29 File Offset: 0x00067D29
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

		// Token: 0x060026C7 RID: 9927 RVA: 0x00069B32 File Offset: 0x00067D32
		public bool IsSetSrgbClr()
		{
			return this.srgbClrField != null;
		}

		// Token: 0x060026C8 RID: 9928 RVA: 0x00069B40 File Offset: 0x00067D40
		public bool IsSetSysClr()
		{
			return this.sysClrField != null;
		}

		// Token: 0x060026C9 RID: 9929 RVA: 0x00069B4E File Offset: 0x00067D4E
		public CT_SRgbColor AddNewSrgbClr()
		{
			this.srgbClrField = new CT_SRgbColor();
			return this.srgbClrField;
		}

		// Token: 0x04001893 RID: 6291
		private CT_ScRgbColor scrgbClrField;

		// Token: 0x04001894 RID: 6292
		private CT_SRgbColor srgbClrField;

		// Token: 0x04001895 RID: 6293
		private CT_HslColor hslClrField;

		// Token: 0x04001896 RID: 6294
		private CT_SystemColor sysClrField;

		// Token: 0x04001897 RID: 6295
		private CT_SchemeColor schemeClrField;

		// Token: 0x04001898 RID: 6296
		private CT_PresetColor prstClrField;
	}
}
