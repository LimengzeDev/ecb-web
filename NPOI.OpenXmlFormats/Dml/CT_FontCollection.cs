using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000158 RID: 344
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_FontCollection
	{
		// Token: 0x06000DB6 RID: 3510 RVA: 0x0001DEE0 File Offset: 0x0001C0E0
		public static CT_FontCollection Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_FontCollection ct_FontCollection = new CT_FontCollection();
			ct_FontCollection.font = new List<CT_SupplementalFont>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "latin")
				{
					ct_FontCollection.latin = CT_TextFont.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "ea")
				{
					ct_FontCollection.ea = CT_TextFont.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cs")
				{
					ct_FontCollection.cs = CT_TextFont.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_FontCollection.extLst = CT_OfficeArtExtensionList.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "font")
				{
					ct_FontCollection.font.Add(CT_SupplementalFont.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_FontCollection;
		}

		// Token: 0x06000DB7 RID: 3511 RVA: 0x0001DFFC File Offset: 0x0001C1FC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			sw.Write(">");
			if (this.latin != null)
			{
				this.latin.Write(sw, "latin");
			}
			if (this.ea != null)
			{
				this.ea.Write(sw, "ea");
			}
			if (this.cs != null)
			{
				this.cs.Write(sw, "cs");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			if (this.font != null)
			{
				foreach (CT_SupplementalFont ct_SupplementalFont in this.font)
				{
					ct_SupplementalFont.Write(sw, "font");
				}
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x06000DB9 RID: 3513 RVA: 0x0001E0F8 File Offset: 0x0001C2F8
		// (set) Token: 0x06000DBA RID: 3514 RVA: 0x0001E100 File Offset: 0x0001C300
		[XmlElement(Order = 0)]
		public CT_TextFont latin
		{
			get
			{
				return this.latinField;
			}
			set
			{
				this.latinField = value;
			}
		}

		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x06000DBB RID: 3515 RVA: 0x0001E109 File Offset: 0x0001C309
		// (set) Token: 0x06000DBC RID: 3516 RVA: 0x0001E111 File Offset: 0x0001C311
		[XmlElement(Order = 1)]
		public CT_TextFont ea
		{
			get
			{
				return this.eaField;
			}
			set
			{
				this.eaField = value;
			}
		}

		// Token: 0x17000535 RID: 1333
		// (get) Token: 0x06000DBD RID: 3517 RVA: 0x0001E11A File Offset: 0x0001C31A
		// (set) Token: 0x06000DBE RID: 3518 RVA: 0x0001E122 File Offset: 0x0001C322
		[XmlElement(Order = 2)]
		public CT_TextFont cs
		{
			get
			{
				return this.csField;
			}
			set
			{
				this.csField = value;
			}
		}

		// Token: 0x17000536 RID: 1334
		// (get) Token: 0x06000DBF RID: 3519 RVA: 0x0001E12B File Offset: 0x0001C32B
		// (set) Token: 0x06000DC0 RID: 3520 RVA: 0x0001E133 File Offset: 0x0001C333
		[XmlElement("font", Order = 3)]
		public List<CT_SupplementalFont> font
		{
			get
			{
				return this.fontField;
			}
			set
			{
				this.fontField = value;
			}
		}

		// Token: 0x17000537 RID: 1335
		// (get) Token: 0x06000DC1 RID: 3521 RVA: 0x0001E13C File Offset: 0x0001C33C
		// (set) Token: 0x06000DC2 RID: 3522 RVA: 0x0001E144 File Offset: 0x0001C344
		[XmlElement(Order = 4)]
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

		// Token: 0x04000709 RID: 1801
		private CT_TextFont latinField;

		// Token: 0x0400070A RID: 1802
		private CT_TextFont eaField;

		// Token: 0x0400070B RID: 1803
		private CT_TextFont csField;

		// Token: 0x0400070C RID: 1804
		private List<CT_SupplementalFont> fontField;

		// Token: 0x0400070D RID: 1805
		private CT_OfficeArtExtensionList extLstField;
	}
}
