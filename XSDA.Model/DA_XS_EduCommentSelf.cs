using System;

namespace XSDA.Model
{
	// Token: 0x0200000B RID: 11
	[Serializable]
	public class DA_XS_EduCommentSelf
	{
		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x0000269E File Offset: 0x0000089E
		// (set) Token: 0x060000B6 RID: 182 RVA: 0x00002695 File Offset: 0x00000895
		public Guid ID
		{
			get
			{
				return this._id;
			}
			set
			{
				this._id = value;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x000026AF File Offset: 0x000008AF
		// (set) Token: 0x060000B8 RID: 184 RVA: 0x000026A6 File Offset: 0x000008A6
		public int? SchoolColumnId
		{
			get
			{
				return this._schoolcolumnid;
			}
			set
			{
				this._schoolcolumnid = value;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060000BB RID: 187 RVA: 0x000026C0 File Offset: 0x000008C0
		// (set) Token: 0x060000BA RID: 186 RVA: 0x000026B7 File Offset: 0x000008B7
		public string SchoolColumnPath
		{
			get
			{
				return this._schoolcolumnpath;
			}
			set
			{
				this._schoolcolumnpath = value;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060000BD RID: 189 RVA: 0x000026D1 File Offset: 0x000008D1
		// (set) Token: 0x060000BC RID: 188 RVA: 0x000026C8 File Offset: 0x000008C8
		public string SchoolYear
		{
			get
			{
				return this._schoolyear;
			}
			set
			{
				this._schoolyear = value;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060000BF RID: 191 RVA: 0x000026E2 File Offset: 0x000008E2
		// (set) Token: 0x060000BE RID: 190 RVA: 0x000026D9 File Offset: 0x000008D9
		public Guid TermId
		{
			get
			{
				return this._termid;
			}
			set
			{
				this._termid = value;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x000026F3 File Offset: 0x000008F3
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x000026EA File Offset: 0x000008EA
		public Guid EduRecordId
		{
			get
			{
				return this._edurecordid;
			}
			set
			{
				this._edurecordid = value;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x00002704 File Offset: 0x00000904
		// (set) Token: 0x060000C2 RID: 194 RVA: 0x000026FB File Offset: 0x000008FB
		public Guid CreateUserId
		{
			get
			{
				return this._createuserid;
			}
			set
			{
				this._createuserid = value;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00002715 File Offset: 0x00000915
		// (set) Token: 0x060000C4 RID: 196 RVA: 0x0000270C File Offset: 0x0000090C
		public DateTime? CreateTime
		{
			get
			{
				return this._createtime;
			}
			set
			{
				this._createtime = value;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x00002726 File Offset: 0x00000926
		// (set) Token: 0x060000C6 RID: 198 RVA: 0x0000271D File Offset: 0x0000091D
		public string CommentValue
		{
			get
			{
				return this._commentvalue;
			}
			set
			{
				this._commentvalue = value;
			}
		}

		// Token: 0x04000056 RID: 86
		private Guid _id;

		// Token: 0x04000057 RID: 87
		private int? _schoolcolumnid;

		// Token: 0x04000058 RID: 88
		private string _schoolcolumnpath;

		// Token: 0x04000059 RID: 89
		private string _schoolyear;

		// Token: 0x0400005A RID: 90
		private Guid _termid;

		// Token: 0x0400005B RID: 91
		private Guid _edurecordid;

		// Token: 0x0400005C RID: 92
		private Guid _createuserid;

		// Token: 0x0400005D RID: 93
		private DateTime? _createtime;

		// Token: 0x0400005E RID: 94
		private string _commentvalue;
	}
}
