using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000160 RID: 352
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_BaseStyles
	{
		// Token: 0x06000E0A RID: 3594 RVA: 0x0001F020 File Offset: 0x0001D220
		public static CT_BaseStyles Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_BaseStyles ct_BaseStyles = new CT_BaseStyles();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "clrScheme")
				{
					ct_BaseStyles.clrScheme = CT_ColorScheme.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "fontScheme")
				{
					ct_BaseStyles.fontScheme = CT_FontScheme.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "fmtScheme")
				{
					ct_BaseStyles.fmtScheme = CT_StyleMatrix.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_BaseStyles.extLst = CT_OfficeArtExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_BaseStyles;
		}

		// Token: 0x06000E0B RID: 3595 RVA: 0x0001F108 File Offset: 0x0001D308
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			sw.Write(">");
			if (this.clrScheme != null)
			{
				this.clrScheme.Write(sw, "clrScheme");
			}
			if (this.fontScheme != null)
			{
				this.fontScheme.Write(sw, "fontScheme");
			}
			if (this.fmtScheme != null)
			{
				this.fmtScheme.Write(sw, "fmtScheme");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x06000E0D RID: 3597 RVA: 0x0001F1AE File Offset: 0x0001D3AE
		// (set) Token: 0x06000E0E RID: 3598 RVA: 0x0001F1B6 File Offset: 0x0001D3B6
		[XmlElement(Order = 0)]
		public CT_ColorScheme clrScheme
		{
			get
			{
				return this.clrSchemeField;
			}
			set
			{
				this.clrSchemeField = value;
			}
		}

		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x06000E0F RID: 3599 RVA: 0x0001F1BF File Offset: 0x0001D3BF
		// (set) Token: 0x06000E10 RID: 3600 RVA: 0x0001F1C7 File Offset: 0x0001D3C7
		[XmlElement(Order = 1)]
		public CT_FontScheme fontScheme
		{
			get
			{
				return this.fontSchemeField;
			}
			set
			{
				this.fontSchemeField = value;
			}
		}

		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x06000E11 RID: 3601 RVA: 0x0001F1D0 File Offset: 0x0001D3D0
		// (set) Token: 0x06000E12 RID: 3602 RVA: 0x0001F1D8 File Offset: 0x0001D3D8
		[XmlElement(Order = 2)]
		public CT_StyleMatrix fmtScheme
		{
			get
			{
				return this.fmtSchemeField;
			}
			set
			{
				this.fmtSchemeField = value;
			}
		}

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x06000E13 RID: 3603 RVA: 0x0001F1E1 File Offset: 0x0001D3E1
		// (set) Token: 0x06000E14 RID: 3604 RVA: 0x0001F1E9 File Offset: 0x0001D3E9
		[XmlElement(Order = 3)]
		public CT_OfficeArtExtensionList extLst
		{
			get
			{
				return this.extLstField;
			}
			set
			{
				this.extLstField = value;
			}
		}

		// Token: 0x04000729 RID: 1833
		private CT_ColorScheme clrSchemeField;

		// Token: 0x0400072A RID: 1834
		private CT_FontScheme fontSchemeField;

		// Token: 0x0400072B RID: 1835
		private CT_StyleMatrix fmtSchemeField;

		// Token: 0x0400072C RID: 1836
		private CT_OfficeArtExtensionList extLstField;
	}
}
