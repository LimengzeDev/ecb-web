using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using NPOI.OpenXml4Net.OPC;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.XSSF.UserModel;

namespace NPOI.XSSF.Model
{
	// Token: 0x02000018 RID: 24
	public class CommentsTable : POIXMLDocumentPart
	{
		// Token: 0x06000108 RID: 264 RVA: 0x0000772F File Offset: 0x0000592F
		public CommentsTable()
		{
			this.comments = new CT_Comments();
			this.comments.AddNewCommentList();
			this.comments.AddNewAuthors().AddAuthor("");
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00007764 File Offset: 0x00005964
		internal CommentsTable(PackagePart part, PackageRelationship rel) : base(part, rel)
		{
			XmlDocument xmlDoc = POIXMLDocumentPart.ConvertStreamToXml(part.GetInputStream());
			this.ReadFrom(xmlDoc);
		}

		// Token: 0x0600010A RID: 266 RVA: 0x0000778C File Offset: 0x0000598C
		public void ReadFrom(XmlDocument xmlDoc)
		{
			try
			{
				CommentsDocument commentsDocument = CommentsDocument.Parse(xmlDoc, POIXMLDocumentPart.NamespaceManager);
				this.comments = commentsDocument.GetComments();
			}
			catch (XmlException ex)
			{
				throw new IOException(ex.Message);
			}
		}

		// Token: 0x0600010B RID: 267 RVA: 0x000077D0 File Offset: 0x000059D0
		public void WriteTo(Stream out1)
		{
			CommentsDocument commentsDocument = new CommentsDocument();
			commentsDocument.SetComments(this.comments);
			commentsDocument.Save(out1);
		}

		// Token: 0x0600010C RID: 268 RVA: 0x000077F8 File Offset: 0x000059F8
		protected internal override void Commit()
		{
			PackagePart packagePart = base.GetPackagePart();
			Stream outputStream = packagePart.GetOutputStream();
			this.WriteTo(outputStream);
			outputStream.Close();
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00007820 File Offset: 0x00005A20
		public void ReferenceUpdated(string oldReference, CT_Comment comment)
		{
			if (this.commentRefs != null)
			{
				this.commentRefs.Remove(oldReference);
				this.commentRefs[comment.@ref] = comment;
			}
		}

		// Token: 0x0600010E RID: 270 RVA: 0x0000784C File Offset: 0x00005A4C
		public void RecreateReference()
		{
			this.commentRefs.Clear();
			foreach (CT_Comment ct_Comment in this.comments.commentList.comment)
			{
				this.commentRefs.Add(ct_Comment.@ref, ct_Comment);
			}
		}

		// Token: 0x0600010F RID: 271 RVA: 0x000078C0 File Offset: 0x00005AC0
		public int GetNumberOfComments()
		{
			return this.comments.commentList.SizeOfCommentArray();
		}

		// Token: 0x06000110 RID: 272 RVA: 0x000078D2 File Offset: 0x00005AD2
		public int GetNumberOfAuthors()
		{
			return this.comments.authors.SizeOfAuthorArray();
		}

		// Token: 0x06000111 RID: 273 RVA: 0x000078E4 File Offset: 0x00005AE4
		public string GetAuthor(long authorId)
		{
			return this.comments.authors.GetAuthorArray((int)authorId);
		}

		// Token: 0x06000112 RID: 274 RVA: 0x000078F8 File Offset: 0x00005AF8
		public int FindAuthor(string author)
		{
			for (int i = 0; i < this.comments.authors.SizeOfAuthorArray(); i++)
			{
				if (this.comments.authors.GetAuthorArray(i).Equals(author))
				{
					return i;
				}
			}
			return this.AddNewAuthor(author);
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00007944 File Offset: 0x00005B44
		public XSSFComment FindCellComment(string cellRef)
		{
			CT_Comment ctcomment = this.GetCTComment(cellRef);
			if (ctcomment != null)
			{
				return new XSSFComment(this, ctcomment, null);
			}
			return null;
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00007968 File Offset: 0x00005B68
		public CT_Comment GetCTComment(string cellRef)
		{
			if (this.commentRefs == null)
			{
				this.commentRefs = new Dictionary<string, CT_Comment>();
				if (this.comments.commentList.comment != null)
				{
					foreach (CT_Comment ct_Comment in this.comments.commentList.comment)
					{
						this.commentRefs.Add(ct_Comment.@ref, ct_Comment);
					}
				}
			}
			if (!this.commentRefs.ContainsKey(cellRef))
			{
				return null;
			}
			return this.commentRefs[cellRef];
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00007A14 File Offset: 0x00005C14
		[Obsolete]
		public CT_Comment NewComment()
		{
			return this.NewComment("A1");
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00007A24 File Offset: 0x00005C24
		public CT_Comment NewComment(string ref1)
		{
			CT_Comment ct_Comment = this.comments.commentList.AddNewComment();
			ct_Comment.@ref = ref1;
			ct_Comment.authorId = 0U;
			if (this.commentRefs != null)
			{
				this.commentRefs[ct_Comment.@ref] = ct_Comment;
			}
			return ct_Comment;
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00007A6C File Offset: 0x00005C6C
		public bool RemoveComment(string cellRef)
		{
			CT_CommentList commentList = this.comments.commentList;
			if (commentList != null)
			{
				for (int i = 0; i < commentList.SizeOfCommentArray(); i++)
				{
					CT_Comment commentArray = commentList.GetCommentArray(i);
					if (cellRef.Equals(commentArray.@ref))
					{
						commentList.RemoveComment(i);
						if (this.commentRefs != null)
						{
							this.commentRefs.Remove(cellRef);
						}
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00007AD0 File Offset: 0x00005CD0
		private int AddNewAuthor(string author)
		{
			int num = this.comments.authors.SizeOfAuthorArray();
			this.comments.authors.Insert(num, author);
			return num;
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00007B01 File Offset: 0x00005D01
		public CT_Comments GetCTComments()
		{
			return this.comments;
		}

		// Token: 0x04000076 RID: 118
		private CT_Comments comments;

		// Token: 0x04000077 RID: 119
		private Dictionary<string, CT_Comment> commentRefs;
	}
}
