using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004AF RID: 1199
	[Serializable]
	public class CT_CommentList
	{
		// Token: 0x06002EB1 RID: 11953 RVA: 0x00078944 File Offset: 0x00076B44
		public static CT_CommentList Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_CommentList ct_CommentList = new CT_CommentList();
			ct_CommentList.comment = new List<CT_Comment>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "comment")
				{
					ct_CommentList.comment.Add(CT_Comment.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_CommentList;
		}

		// Token: 0x06002EB2 RID: 11954 RVA: 0x000789D4 File Offset: 0x00076BD4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}>", nodeName));
			if (this.comment != null)
			{
				foreach (CT_Comment ct_Comment in this.comment)
				{
					ct_Comment.Write(sw, "comment");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06002EB3 RID: 11955 RVA: 0x00078A58 File Offset: 0x00076C58
		public CT_Comment GetCommentArray(int index)
		{
			return this.comment[index];
		}

		// Token: 0x06002EB4 RID: 11956 RVA: 0x00078A66 File Offset: 0x00076C66
		public void RemoveComment(int index)
		{
			this.comment.RemoveAt(index);
		}

		// Token: 0x06002EB5 RID: 11957 RVA: 0x00078A74 File Offset: 0x00076C74
		public int SizeOfCommentArray()
		{
			return this.comment.Count;
		}

		// Token: 0x06002EB6 RID: 11958 RVA: 0x00078A84 File Offset: 0x00076C84
		public CT_Comment InsertNewComment(int index)
		{
			if (this.commentField == null)
			{
				this.commentField = new List<CT_Comment>();
			}
			CT_Comment ct_Comment = new CT_Comment();
			this.commentField.Insert(index, ct_Comment);
			return ct_Comment;
		}

		// Token: 0x06002EB7 RID: 11959 RVA: 0x00078AB8 File Offset: 0x00076CB8
		public CT_Comment AddNewComment()
		{
			if (this.commentField == null)
			{
				this.commentField = new List<CT_Comment>();
			}
			CT_Comment ct_Comment = new CT_Comment();
			this.commentField.Add(ct_Comment);
			return ct_Comment;
		}

		// Token: 0x170010E8 RID: 4328
		// (get) Token: 0x06002EB8 RID: 11960 RVA: 0x00078AEB File Offset: 0x00076CEB
		// (set) Token: 0x06002EB9 RID: 11961 RVA: 0x00078AF3 File Offset: 0x00076CF3
		[XmlElement("comment")]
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

		// Token: 0x04001E22 RID: 7714
		private List<CT_Comment> commentField;
	}
}
