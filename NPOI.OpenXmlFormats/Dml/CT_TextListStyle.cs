using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000433 RID: 1075
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_TextListStyle
	{
		// Token: 0x06002A2D RID: 10797 RVA: 0x00071144 File Offset: 0x0006F344
		public static CT_TextListStyle Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TextListStyle ct_TextListStyle = new CT_TextListStyle();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "defPPr")
				{
					ct_TextListStyle.defPPr = CT_TextParagraphProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "lvl1pPr")
				{
					ct_TextListStyle.lvl1pPr = CT_TextParagraphProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "lvl2pPr")
				{
					ct_TextListStyle.lvl2pPr = CT_TextParagraphProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "lvl3pPr")
				{
					ct_TextListStyle.lvl3pPr = CT_TextParagraphProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "lvl4pPr")
				{
					ct_TextListStyle.lvl4pPr = CT_TextParagraphProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "lvl5pPr")
				{
					ct_TextListStyle.lvl5pPr = CT_TextParagraphProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "lvl6pPr")
				{
					ct_TextListStyle.lvl6pPr = CT_TextParagraphProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "lvl7pPr")
				{
					ct_TextListStyle.lvl7pPr = CT_TextParagraphProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "lvl8pPr")
				{
					ct_TextListStyle.lvl8pPr = CT_TextParagraphProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "lvl9pPr")
				{
					ct_TextListStyle.lvl9pPr = CT_TextParagraphProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_TextListStyle.extLst = CT_OfficeArtExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_TextListStyle;
		}

		// Token: 0x06002A2E RID: 10798 RVA: 0x00071334 File Offset: 0x0006F534
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			sw.Write(">");
			if (this.defPPr != null)
			{
				this.defPPr.Write(sw, "defPPr");
			}
			if (this.lvl1pPr != null)
			{
				this.lvl1pPr.Write(sw, "lvl1pPr");
			}
			if (this.lvl2pPr != null)
			{
				this.lvl2pPr.Write(sw, "lvl2pPr");
			}
			if (this.lvl3pPr != null)
			{
				this.lvl3pPr.Write(sw, "lvl3pPr");
			}
			if (this.lvl4pPr != null)
			{
				this.lvl4pPr.Write(sw, "lvl4pPr");
			}
			if (this.lvl5pPr != null)
			{
				this.lvl5pPr.Write(sw, "lvl5pPr");
			}
			if (this.lvl6pPr != null)
			{
				this.lvl6pPr.Write(sw, "lvl6pPr");
			}
			if (this.lvl7pPr != null)
			{
				this.lvl7pPr.Write(sw, "lvl7pPr");
			}
			if (this.lvl8pPr != null)
			{
				this.lvl8pPr.Write(sw, "lvl8pPr");
			}
			if (this.lvl9pPr != null)
			{
				this.lvl9pPr.Write(sw, "lvl9pPr");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17000F2C RID: 3884
		// (get) Token: 0x06002A2F RID: 10799 RVA: 0x00071481 File Offset: 0x0006F681
		// (set) Token: 0x06002A30 RID: 10800 RVA: 0x00071489 File Offset: 0x0006F689
		public CT_TextParagraphProperties defPPr
		{
			get
			{
				return this.defPPrField;
			}
			set
			{
				this.defPPrField = value;
			}
		}

		// Token: 0x17000F2D RID: 3885
		// (get) Token: 0x06002A31 RID: 10801 RVA: 0x00071492 File Offset: 0x0006F692
		// (set) Token: 0x06002A32 RID: 10802 RVA: 0x0007149A File Offset: 0x0006F69A
		public CT_TextParagraphProperties lvl1pPr
		{
			get
			{
				return this.lvl1pPrField;
			}
			set
			{
				this.lvl1pPrField = value;
			}
		}

		// Token: 0x17000F2E RID: 3886
		// (get) Token: 0x06002A33 RID: 10803 RVA: 0x000714A3 File Offset: 0x0006F6A3
		// (set) Token: 0x06002A34 RID: 10804 RVA: 0x000714AB File Offset: 0x0006F6AB
		public CT_TextParagraphProperties lvl2pPr
		{
			get
			{
				return this.lvl2pPrField;
			}
			set
			{
				this.lvl2pPrField = value;
			}
		}

		// Token: 0x17000F2F RID: 3887
		// (get) Token: 0x06002A35 RID: 10805 RVA: 0x000714B4 File Offset: 0x0006F6B4
		// (set) Token: 0x06002A36 RID: 10806 RVA: 0x000714BC File Offset: 0x0006F6BC
		public CT_TextParagraphProperties lvl3pPr
		{
			get
			{
				return this.lvl3pPrField;
			}
			set
			{
				this.lvl3pPrField = value;
			}
		}

		// Token: 0x17000F30 RID: 3888
		// (get) Token: 0x06002A37 RID: 10807 RVA: 0x000714C5 File Offset: 0x0006F6C5
		// (set) Token: 0x06002A38 RID: 10808 RVA: 0x000714CD File Offset: 0x0006F6CD
		public CT_TextParagraphProperties lvl4pPr
		{
			get
			{
				return this.lvl4pPrField;
			}
			set
			{
				this.lvl4pPrField = value;
			}
		}

		// Token: 0x17000F31 RID: 3889
		// (get) Token: 0x06002A39 RID: 10809 RVA: 0x000714D6 File Offset: 0x0006F6D6
		// (set) Token: 0x06002A3A RID: 10810 RVA: 0x000714DE File Offset: 0x0006F6DE
		public CT_TextParagraphProperties lvl5pPr
		{
			get
			{
				return this.lvl5pPrField;
			}
			set
			{
				this.lvl5pPrField = value;
			}
		}

		// Token: 0x17000F32 RID: 3890
		// (get) Token: 0x06002A3B RID: 10811 RVA: 0x000714E7 File Offset: 0x0006F6E7
		// (set) Token: 0x06002A3C RID: 10812 RVA: 0x000714EF File Offset: 0x0006F6EF
		public CT_TextParagraphProperties lvl6pPr
		{
			get
			{
				return this.lvl6pPrField;
			}
			set
			{
				this.lvl6pPrField = value;
			}
		}

		// Token: 0x17000F33 RID: 3891
		// (get) Token: 0x06002A3D RID: 10813 RVA: 0x000714F8 File Offset: 0x0006F6F8
		// (set) Token: 0x06002A3E RID: 10814 RVA: 0x00071500 File Offset: 0x0006F700
		public CT_TextParagraphProperties lvl7pPr
		{
			get
			{
				return this.lvl7pPrField;
			}
			set
			{
				this.lvl7pPrField = value;
			}
		}

		// Token: 0x17000F34 RID: 3892
		// (get) Token: 0x06002A3F RID: 10815 RVA: 0x00071509 File Offset: 0x0006F709
		// (set) Token: 0x06002A40 RID: 10816 RVA: 0x00071511 File Offset: 0x0006F711
		public CT_TextParagraphProperties lvl8pPr
		{
			get
			{
				return this.lvl8pPrField;
			}
			set
			{
				this.lvl8pPrField = value;
			}
		}

		// Token: 0x17000F35 RID: 3893
		// (get) Token: 0x06002A41 RID: 10817 RVA: 0x0007151A File Offset: 0x0006F71A
		// (set) Token: 0x06002A42 RID: 10818 RVA: 0x00071522 File Offset: 0x0006F722
		public CT_TextParagraphProperties lvl9pPr
		{
			get
			{
				return this.lvl9pPrField;
			}
			set
			{
				this.lvl9pPrField = value;
			}
		}

		// Token: 0x17000F36 RID: 3894
		// (get) Token: 0x06002A43 RID: 10819 RVA: 0x0007152B File Offset: 0x0006F72B
		// (set) Token: 0x06002A44 RID: 10820 RVA: 0x00071533 File Offset: 0x0006F733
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

		// Token: 0x04001B3A RID: 6970
		private CT_TextParagraphProperties defPPrField;

		// Token: 0x04001B3B RID: 6971
		private CT_TextParagraphProperties lvl1pPrField;

		// Token: 0x04001B3C RID: 6972
		private CT_TextParagraphProperties lvl2pPrField;

		// Token: 0x04001B3D RID: 6973
		private CT_TextParagraphProperties lvl3pPrField;

		// Token: 0x04001B3E RID: 6974
		private CT_TextParagraphProperties lvl4pPrField;

		// Token: 0x04001B3F RID: 6975
		private CT_TextParagraphProperties lvl5pPrField;

		// Token: 0x04001B40 RID: 6976
		private CT_TextParagraphProperties lvl6pPrField;

		// Token: 0x04001B41 RID: 6977
		private CT_TextParagraphProperties lvl7pPrField;

		// Token: 0x04001B42 RID: 6978
		private CT_TextParagraphProperties lvl8pPrField;

		// Token: 0x04001B43 RID: 6979
		private CT_TextParagraphProperties lvl9pPrField;

		// Token: 0x04001B44 RID: 6980
		private CT_OfficeArtExtensionList extLstField;
	}
}
