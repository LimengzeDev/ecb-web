using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000154 RID: 340
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_ColorScheme
	{
		// Token: 0x06000D7D RID: 3453 RVA: 0x0001D664 File Offset: 0x0001B864
		public static CT_ColorScheme Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ColorScheme ct_ColorScheme = new CT_ColorScheme();
			ct_ColorScheme.name = XmlHelper.ReadString(node.Attributes["name"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "dk1")
				{
					ct_ColorScheme.dk1 = CT_Color.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "lt1")
				{
					ct_ColorScheme.lt1 = CT_Color.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "dk2")
				{
					ct_ColorScheme.dk2 = CT_Color.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "lt2")
				{
					ct_ColorScheme.lt2 = CT_Color.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "accent1")
				{
					ct_ColorScheme.accent1 = CT_Color.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "accent2")
				{
					ct_ColorScheme.accent2 = CT_Color.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "accent3")
				{
					ct_ColorScheme.accent3 = CT_Color.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "accent4")
				{
					ct_ColorScheme.accent4 = CT_Color.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "accent5")
				{
					ct_ColorScheme.accent5 = CT_Color.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "accent6")
				{
					ct_ColorScheme.accent6 = CT_Color.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "hlink")
				{
					ct_ColorScheme.hlink = CT_Color.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "folHlink")
				{
					ct_ColorScheme.folHlink = CT_Color.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_ColorScheme.extLst = CT_OfficeArtExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_ColorScheme;
		}

		// Token: 0x06000D7E RID: 3454 RVA: 0x0001D8B8 File Offset: 0x0001BAB8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "name", this.name);
			sw.Write(">");
			if (this.dk1 != null)
			{
				this.dk1.Write(sw, "dk1");
			}
			if (this.lt1 != null)
			{
				this.lt1.Write(sw, "lt1");
			}
			if (this.dk2 != null)
			{
				this.dk2.Write(sw, "dk2");
			}
			if (this.lt2 != null)
			{
				this.lt2.Write(sw, "lt2");
			}
			if (this.accent1 != null)
			{
				this.accent1.Write(sw, "accent1");
			}
			if (this.accent2 != null)
			{
				this.accent2.Write(sw, "accent2");
			}
			if (this.accent3 != null)
			{
				this.accent3.Write(sw, "accent3");
			}
			if (this.accent4 != null)
			{
				this.accent4.Write(sw, "accent4");
			}
			if (this.accent5 != null)
			{
				this.accent5.Write(sw, "accent5");
			}
			if (this.accent6 != null)
			{
				this.accent6.Write(sw, "accent6");
			}
			if (this.hlink != null)
			{
				this.hlink.Write(sw, "hlink");
			}
			if (this.folHlink != null)
			{
				this.folHlink.Write(sw, "folHlink");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x06000D7F RID: 3455 RVA: 0x0001DA48 File Offset: 0x0001BC48
		// (set) Token: 0x06000D80 RID: 3456 RVA: 0x0001DA50 File Offset: 0x0001BC50
		[XmlElement(Order = 0)]
		public CT_Color dk1
		{
			get
			{
				return this.dk1Field;
			}
			set
			{
				this.dk1Field = value;
			}
		}

		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x06000D81 RID: 3457 RVA: 0x0001DA59 File Offset: 0x0001BC59
		// (set) Token: 0x06000D82 RID: 3458 RVA: 0x0001DA61 File Offset: 0x0001BC61
		[XmlElement(Order = 1)]
		public CT_Color lt1
		{
			get
			{
				return this.lt1Field;
			}
			set
			{
				this.lt1Field = value;
			}
		}

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x06000D83 RID: 3459 RVA: 0x0001DA6A File Offset: 0x0001BC6A
		// (set) Token: 0x06000D84 RID: 3460 RVA: 0x0001DA72 File Offset: 0x0001BC72
		[XmlElement(Order = 2)]
		public CT_Color dk2
		{
			get
			{
				return this.dk2Field;
			}
			set
			{
				this.dk2Field = value;
			}
		}

		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x06000D85 RID: 3461 RVA: 0x0001DA7B File Offset: 0x0001BC7B
		// (set) Token: 0x06000D86 RID: 3462 RVA: 0x0001DA83 File Offset: 0x0001BC83
		[XmlElement(Order = 3)]
		public CT_Color lt2
		{
			get
			{
				return this.lt2Field;
			}
			set
			{
				this.lt2Field = value;
			}
		}

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x06000D87 RID: 3463 RVA: 0x0001DA8C File Offset: 0x0001BC8C
		// (set) Token: 0x06000D88 RID: 3464 RVA: 0x0001DA94 File Offset: 0x0001BC94
		[XmlElement(Order = 4)]
		public CT_Color accent1
		{
			get
			{
				return this.accent1Field;
			}
			set
			{
				this.accent1Field = value;
			}
		}

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x06000D89 RID: 3465 RVA: 0x0001DA9D File Offset: 0x0001BC9D
		// (set) Token: 0x06000D8A RID: 3466 RVA: 0x0001DAA5 File Offset: 0x0001BCA5
		[XmlElement(Order = 5)]
		public CT_Color accent2
		{
			get
			{
				return this.accent2Field;
			}
			set
			{
				this.accent2Field = value;
			}
		}

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x06000D8B RID: 3467 RVA: 0x0001DAAE File Offset: 0x0001BCAE
		// (set) Token: 0x06000D8C RID: 3468 RVA: 0x0001DAB6 File Offset: 0x0001BCB6
		[XmlElement(Order = 6)]
		public CT_Color accent3
		{
			get
			{
				return this.accent3Field;
			}
			set
			{
				this.accent3Field = value;
			}
		}

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x06000D8D RID: 3469 RVA: 0x0001DABF File Offset: 0x0001BCBF
		// (set) Token: 0x06000D8E RID: 3470 RVA: 0x0001DAC7 File Offset: 0x0001BCC7
		[XmlElement(Order = 7)]
		public CT_Color accent4
		{
			get
			{
				return this.accent4Field;
			}
			set
			{
				this.accent4Field = value;
			}
		}

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x06000D8F RID: 3471 RVA: 0x0001DAD0 File Offset: 0x0001BCD0
		// (set) Token: 0x06000D90 RID: 3472 RVA: 0x0001DAD8 File Offset: 0x0001BCD8
		[XmlElement(Order = 8)]
		public CT_Color accent5
		{
			get
			{
				return this.accent5Field;
			}
			set
			{
				this.accent5Field = value;
			}
		}

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x06000D91 RID: 3473 RVA: 0x0001DAE1 File Offset: 0x0001BCE1
		// (set) Token: 0x06000D92 RID: 3474 RVA: 0x0001DAE9 File Offset: 0x0001BCE9
		[XmlElement(Order = 9)]
		public CT_Color accent6
		{
			get
			{
				return this.accent6Field;
			}
			set
			{
				this.accent6Field = value;
			}
		}

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x06000D93 RID: 3475 RVA: 0x0001DAF2 File Offset: 0x0001BCF2
		// (set) Token: 0x06000D94 RID: 3476 RVA: 0x0001DAFA File Offset: 0x0001BCFA
		[XmlElement(Order = 10)]
		public CT_Color hlink
		{
			get
			{
				return this.hlinkField;
			}
			set
			{
				this.hlinkField = value;
			}
		}

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x06000D95 RID: 3477 RVA: 0x0001DB03 File Offset: 0x0001BD03
		// (set) Token: 0x06000D96 RID: 3478 RVA: 0x0001DB0B File Offset: 0x0001BD0B
		[XmlElement(Order = 11)]
		public CT_Color folHlink
		{
			get
			{
				return this.folHlinkField;
			}
			set
			{
				this.folHlinkField = value;
			}
		}

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x06000D97 RID: 3479 RVA: 0x0001DB14 File Offset: 0x0001BD14
		// (set) Token: 0x06000D98 RID: 3480 RVA: 0x0001DB1C File Offset: 0x0001BD1C
		[XmlElement(Order = 12)]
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

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x06000D99 RID: 3481 RVA: 0x0001DB25 File Offset: 0x0001BD25
		// (set) Token: 0x06000D9A RID: 3482 RVA: 0x0001DB2D File Offset: 0x0001BD2D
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

		// Token: 0x040006F1 RID: 1777
		private CT_Color dk1Field;

		// Token: 0x040006F2 RID: 1778
		private CT_Color lt1Field;

		// Token: 0x040006F3 RID: 1779
		private CT_Color dk2Field;

		// Token: 0x040006F4 RID: 1780
		private CT_Color lt2Field;

		// Token: 0x040006F5 RID: 1781
		private CT_Color accent1Field;

		// Token: 0x040006F6 RID: 1782
		private CT_Color accent2Field;

		// Token: 0x040006F7 RID: 1783
		private CT_Color accent3Field;

		// Token: 0x040006F8 RID: 1784
		private CT_Color accent4Field;

		// Token: 0x040006F9 RID: 1785
		private CT_Color accent5Field;

		// Token: 0x040006FA RID: 1786
		private CT_Color accent6Field;

		// Token: 0x040006FB RID: 1787
		private CT_Color hlinkField;

		// Token: 0x040006FC RID: 1788
		private CT_Color folHlinkField;

		// Token: 0x040006FD RID: 1789
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x040006FE RID: 1790
		private string nameField;
	}
}
