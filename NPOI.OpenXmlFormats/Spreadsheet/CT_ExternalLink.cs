using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000577 RID: 1399
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true, ElementName = "externalLink")]
	[Serializable]
	public class CT_ExternalLink
	{
		// Token: 0x1700149C RID: 5276
		// (get) Token: 0x06003791 RID: 14225 RVA: 0x00087070 File Offset: 0x00085270
		// (set) Token: 0x06003792 RID: 14226 RVA: 0x00087078 File Offset: 0x00085278
		public ExternalLinkItem itemType { get; set; }

		// Token: 0x1700149D RID: 5277
		// (get) Token: 0x06003793 RID: 14227 RVA: 0x00087081 File Offset: 0x00085281
		// (set) Token: 0x06003794 RID: 14228 RVA: 0x00087089 File Offset: 0x00085289
		[XmlElement("extLst", typeof(CT_ExtensionList))]
		[XmlElement("externalBook", typeof(CT_ExternalBook))]
		[XmlElement("ddeLink", typeof(CT_DdeLink))]
		[XmlElement("oleLink", typeof(CT_OleLink))]
		public object Item
		{
			get
			{
				return this.itemField;
			}
			set
			{
				this.itemField = value;
			}
		}

		// Token: 0x1700149E RID: 5278
		// (get) Token: 0x06003795 RID: 14229 RVA: 0x00087092 File Offset: 0x00085292
		// (set) Token: 0x06003796 RID: 14230 RVA: 0x0008709A File Offset: 0x0008529A
		public CT_ExternalBook externalBook
		{
			get
			{
				return this.externalBookField;
			}
			set
			{
				this.externalBookField = value;
			}
		}

		// Token: 0x1700149F RID: 5279
		// (get) Token: 0x06003797 RID: 14231 RVA: 0x000870A3 File Offset: 0x000852A3
		// (set) Token: 0x06003798 RID: 14232 RVA: 0x000870AB File Offset: 0x000852AB
		public CT_DdeLink ddlLink
		{
			get
			{
				return this.ddeLinkField;
			}
			set
			{
				this.ddeLinkField = value;
			}
		}

		// Token: 0x170014A0 RID: 5280
		// (get) Token: 0x06003799 RID: 14233 RVA: 0x000870B4 File Offset: 0x000852B4
		// (set) Token: 0x0600379A RID: 14234 RVA: 0x000870BC File Offset: 0x000852BC
		public CT_OleLink oleLink
		{
			get
			{
				return this.oleLinkField;
			}
			set
			{
				this.oleLinkField = value;
			}
		}

		// Token: 0x170014A1 RID: 5281
		// (get) Token: 0x0600379B RID: 14235 RVA: 0x000870C5 File Offset: 0x000852C5
		// (set) Token: 0x0600379C RID: 14236 RVA: 0x000870CD File Offset: 0x000852CD
		public CT_ExtensionList extLst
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

		// Token: 0x0600379D RID: 14237 RVA: 0x000870D8 File Offset: 0x000852D8
		public static CT_ExternalLink Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ExternalLink ct_ExternalLink = new CT_ExternalLink();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "externalBook")
				{
					ct_ExternalLink.externalBookField = CT_ExternalBook.Parse(xmlNode, namespaceManager);
					ct_ExternalLink.itemField = ct_ExternalLink.externalBookField;
					ct_ExternalLink.itemType = ExternalLinkItem.externalBook;
				}
				else if (xmlNode.LocalName == "ddeLink")
				{
					ct_ExternalLink.ddeLinkField = CT_DdeLink.Parse(xmlNode, namespaceManager);
					ct_ExternalLink.itemField = ct_ExternalLink.ddeLinkField;
					ct_ExternalLink.itemType = ExternalLinkItem.ddeLink;
				}
				else if (xmlNode.LocalName == "oleLink")
				{
					ct_ExternalLink.oleLinkField = CT_OleLink.Parse(xmlNode, namespaceManager);
					ct_ExternalLink.itemField = ct_ExternalLink.oleLinkField;
					ct_ExternalLink.itemType = ExternalLinkItem.oleLink;
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_ExternalLink.extLstField = CT_ExtensionList.Parse(xmlNode, namespaceManager);
					ct_ExternalLink.itemField = ct_ExternalLink.extLstField;
					ct_ExternalLink.itemType = ExternalLinkItem.extLst;
				}
			}
			return ct_ExternalLink;
		}

		// Token: 0x0600379E RID: 14238 RVA: 0x00087210 File Offset: 0x00085410
		internal void Write(StreamWriter sw)
		{
			sw.Write("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
			sw.Write("<externalLink xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\" xmlns:mc=\"http://schemas.openxmlformats.org/markup-compatibility/2006\" mc:Ignorable=\"x14\" xmlns:x14=\"http://schemas.microsoft.com/office/spreadsheetml/2009/9/main\">");
			if (this.externalBookField != null)
			{
				this.externalBookField.Write(sw, "externalBook");
			}
			if (this.ddeLinkField != null)
			{
				this.ddeLinkField.Write(sw, "ddeLink");
			}
			if (this.extLstField != null)
			{
				this.extLstField.Write(sw, "extLst");
			}
			if (this.oleLinkField != null)
			{
				this.oleLinkField.Write(sw, "oleLink");
			}
			sw.Write("</externalLink>");
		}

		// Token: 0x0600379F RID: 14239 RVA: 0x000872A2 File Offset: 0x000854A2
		public void AddNewExternalBook()
		{
			this.externalBookField = new CT_ExternalBook();
		}

		// Token: 0x0400233F RID: 9023
		private object itemField;

		// Token: 0x04002340 RID: 9024
		private CT_ExternalBook externalBookField;

		// Token: 0x04002341 RID: 9025
		private CT_DdeLink ddeLinkField;

		// Token: 0x04002342 RID: 9026
		private CT_OleLink oleLinkField;

		// Token: 0x04002343 RID: 9027
		private CT_ExtensionList extLstField;
	}
}
