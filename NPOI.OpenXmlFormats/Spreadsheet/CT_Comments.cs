using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200027B RID: 635
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", ElementName = "comments")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_Comments
	{
		// Token: 0x06001BDD RID: 7133 RVA: 0x00042B9C File Offset: 0x00040D9C
		public static CT_Comments Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Comments ct_Comments = new CT_Comments();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "authors")
				{
					ct_Comments.authors = CT_Authors.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "commentList")
				{
					ct_Comments.commentList = CT_CommentList.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_Comments.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_Comments;
		}

		// Token: 0x06001BDE RID: 7134 RVA: 0x00042C5C File Offset: 0x00040E5C
		internal void Write(StreamWriter sw)
		{
			sw.Write("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\" ?>");
			sw.Write("<comments xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">");
			if (this.authors != null)
			{
				this.authors.Write(sw, "authors");
			}
			if (this.commentList != null)
			{
				this.commentList.Write(sw, "commentList");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write("</comments>");
		}

		// Token: 0x06001BDF RID: 7135 RVA: 0x00042CD5 File Offset: 0x00040ED5
		public CT_Authors AddNewAuthors()
		{
			this.authorsField = new CT_Authors();
			return this.authorsField;
		}

		// Token: 0x06001BE0 RID: 7136 RVA: 0x00042CE8 File Offset: 0x00040EE8
		public void AddNewCommentList()
		{
			this.commentListField = new CT_CommentList();
		}

		// Token: 0x17000A67 RID: 2663
		// (get) Token: 0x06001BE1 RID: 7137 RVA: 0x00042CF5 File Offset: 0x00040EF5
		// (set) Token: 0x06001BE2 RID: 7138 RVA: 0x00042CFD File Offset: 0x00040EFD
		[XmlElement("authors", Order = 0)]
		public CT_Authors authors
		{
			get
			{
				return this.authorsField;
			}
			set
			{
				this.authorsField = value;
			}
		}

		// Token: 0x17000A68 RID: 2664
		// (get) Token: 0x06001BE3 RID: 7139 RVA: 0x00042D06 File Offset: 0x00040F06
		// (set) Token: 0x06001BE4 RID: 7140 RVA: 0x00042D0E File Offset: 0x00040F0E
		[XmlElement("commentList", Order = 1)]
		public CT_CommentList commentList
		{
			get
			{
				return this.commentListField;
			}
			set
			{
				this.commentListField = value;
			}
		}

		// Token: 0x17000A69 RID: 2665
		// (get) Token: 0x06001BE5 RID: 7141 RVA: 0x00042D17 File Offset: 0x00040F17
		// (set) Token: 0x06001BE6 RID: 7142 RVA: 0x00042D1F File Offset: 0x00040F1F
		[XmlElement("extLst", Order = 2)]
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

		// Token: 0x04000E86 RID: 3718
		private CT_Authors authorsField = new CT_Authors();

		// Token: 0x04000E87 RID: 3719
		private CT_CommentList commentListField = new CT_CommentList();

		// Token: 0x04000E88 RID: 3720
		private CT_ExtensionList extLstField;
	}
}
