using System;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.OpenXmlFormats.Vml;
using NPOI.OpenXmlFormats.Vml.Spreadsheet;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.Util;
using NPOI.XSSF.Model;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x0200004E RID: 78
	public class XSSFComment : IComment
	{
		// Token: 0x060004B7 RID: 1207 RVA: 0x00014EF8 File Offset: 0x000130F8
		public XSSFComment(CommentsTable comments, CT_Comment comment, CT_Shape vmlShape)
		{
			this._comment = comment;
			this._comments = comments;
			this._vmlShape = vmlShape;
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060004B8 RID: 1208 RVA: 0x00014F15 File Offset: 0x00013115
		// (set) Token: 0x060004B9 RID: 1209 RVA: 0x00014F2E File Offset: 0x0001312E
		public string Author
		{
			get
			{
				return this._comments.GetAuthor((long)this._comment.authorId);
			}
			set
			{
				this._comment.authorId = (uint)this._comments.FindAuthor(value);
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060004BA RID: 1210 RVA: 0x00014F47 File Offset: 0x00013147
		// (set) Token: 0x060004BB RID: 1211 RVA: 0x00014F60 File Offset: 0x00013160
		public int Column
		{
			get
			{
				return (int)new CellReference(this._comment.@ref).Col;
			}
			set
			{
				string @ref = this._comment.@ref;
				CellReference cellReference = new CellReference(this.Row, value);
				this._comment.@ref = cellReference.FormatAsString();
				this._comments.ReferenceUpdated(@ref, this._comment);
				if (this._vmlShape != null)
				{
					this._vmlShape.GetClientDataArray(0).SetColumnArray(0, value);
				}
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060004BC RID: 1212 RVA: 0x00014FC4 File Offset: 0x000131C4
		// (set) Token: 0x060004BD RID: 1213 RVA: 0x00014FDC File Offset: 0x000131DC
		public int Row
		{
			get
			{
				return new CellReference(this._comment.@ref).Row;
			}
			set
			{
				string @ref = this._comment.@ref;
				string ref2 = new CellReference(value, this.Column).FormatAsString();
				this._comment.@ref = ref2;
				this._comments.ReferenceUpdated(@ref, this._comment);
				if (this._vmlShape != null)
				{
					this._vmlShape.GetClientDataArray(0).SetRowArray(0, value);
				}
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060004BE RID: 1214 RVA: 0x00015040 File Offset: 0x00013240
		// (set) Token: 0x060004BF RID: 1215 RVA: 0x000150A0 File Offset: 0x000132A0
		public bool Visible
		{
			get
			{
				bool result = false;
				if (this._vmlShape != null)
				{
					string style = this._vmlShape.style;
					if (style != null)
					{
						result = (style.IndexOf("visibility:visible") != -1);
					}
					else
					{
						if (this._vmlShape.GetClientDataArray(0) == null)
						{
							return false;
						}
						result = this._vmlShape.GetClientDataArray(0).visibleSpecified;
					}
				}
				return result;
			}
			set
			{
				if (this._vmlShape != null)
				{
					string style;
					if (value)
					{
						style = "position:absolute;visibility:visible";
						this._vmlShape.GetClientDataArray(0).visible = ST_TrueFalseBlank.@true;
						this._vmlShape.GetClientDataArray(0).visibleSpecified = true;
					}
					else
					{
						style = "position:absolute;visibility:hidden";
						this._vmlShape.GetClientDataArray(0).visible = ST_TrueFalseBlank.@false;
						this._vmlShape.GetClientDataArray(0).visibleSpecified = false;
					}
					this._vmlShape.style = style;
				}
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060004C0 RID: 1216 RVA: 0x0001511A File Offset: 0x0001331A
		// (set) Token: 0x060004C1 RID: 1217 RVA: 0x0001514D File Offset: 0x0001334D
		public IRichTextString String
		{
			get
			{
				if (this._str == null && this._comment.text != null)
				{
					this._str = new XSSFRichTextString(this._comment.text);
				}
				return this._str;
			}
			set
			{
				if (!(value is XSSFRichTextString))
				{
					throw new ArgumentException("Only XSSFRichTextString argument is supported");
				}
				this._str = (XSSFRichTextString)value;
				this._comment.text = this._str.GetCTRst();
			}
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x00015184 File Offset: 0x00013384
		public void SetString(string str)
		{
			this.String = new XSSFRichTextString(str);
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060004C3 RID: 1219 RVA: 0x00015194 File Offset: 0x00013394
		public IClientAnchor ClientAnchor
		{
			get
			{
				string anchorArray = this._vmlShape.GetClientDataArray(0).GetAnchorArray(0);
				int[] array = new int[8];
				int num = 0;
				foreach (string text in anchorArray.Split(",".ToCharArray()))
				{
					array[num++] = int.Parse(text.Trim());
				}
				return new XSSFClientAnchor(array[1] * Units.EMU_PER_PIXEL, array[3] * Units.EMU_PER_PIXEL, array[5] * Units.EMU_PER_PIXEL, array[7] * Units.EMU_PER_PIXEL, array[0], array[2], array[4], array[6]);
			}
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x00015233 File Offset: 0x00013433
		internal CT_Comment GetCTComment()
		{
			return this._comment;
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x0001523B File Offset: 0x0001343B
		internal CT_Shape GetCTShape()
		{
			return this._vmlShape;
		}

		// Token: 0x0400012C RID: 300
		private CT_Comment _comment;

		// Token: 0x0400012D RID: 301
		private CommentsTable _comments;

		// Token: 0x0400012E RID: 302
		private CT_Shape _vmlShape;

		// Token: 0x0400012F RID: 303
		private XSSFRichTextString _str;
	}
}
