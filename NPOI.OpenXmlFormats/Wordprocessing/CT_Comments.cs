using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002B8 RID: 696
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot("comments", Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = false)]
	[Serializable]
	public class CT_Comments
	{
		// Token: 0x06001EFB RID: 7931 RVA: 0x000496FC File Offset: 0x000478FC
		public static CT_Comments Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Comments ct_Comments = new CT_Comments();
			ct_Comments.comment = new List<CT_Comment>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "comment")
				{
					ct_Comments.comment.Add(CT_Comment.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Comments;
		}

		// Token: 0x06001EFC RID: 7932 RVA: 0x0004978C File Offset: 0x0004798C
		internal void Write(StreamWriter sw)
		{
			sw.Write("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
			sw.Write(string.Format("<w:comments ", new object[0]));
			sw.Write("xmlns:ve=\"http://schemas.openxmlformats.org/markup-compatibility/2006\" xmlns:o=\"urn:schemas-microsoft-com:office:office\" ");
			sw.Write("xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\" xmlns:m=\"http://schemas.openxmlformats.org/officeDocument/2006/math\" ");
			sw.Write("xmlns:v=\"urn:schemas-microsoft-com:vml\" xmlns:wp=\"http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing\" ");
			sw.Write("xmlns:w10=\"urn:schemas-microsoft-com:office:word\" xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\" ");
			sw.Write("xmlns:wne=\"http://schemas.microsoft.com/office/word/2006/wordml\">");
			sw.Write(">");
			if (this.comment != null)
			{
				foreach (CT_Comment ct_Comment in this.comment)
				{
					ct_Comment.Write(sw, "comment");
				}
			}
			sw.Write("</w:comments>");
		}

		// Token: 0x17000B63 RID: 2915
		// (get) Token: 0x06001EFD RID: 7933 RVA: 0x0004985C File Offset: 0x00047A5C
		// (set) Token: 0x06001EFE RID: 7934 RVA: 0x00049864 File Offset: 0x00047A64
		[XmlElement("comment", Order = 0)]
		public List<CT_Comment> comment
		{
			get
			{
				return this.commentField;
			}
			set
			{
				this.commentField = value;
			}
		}

		// Token: 0x04000FA9 RID: 4009
		private List<CT_Comment> commentField;
	}
}
