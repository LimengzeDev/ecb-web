using System;

namespace XSDA.Model
{
	// Token: 0x0200000A RID: 10
	[Serializable]
	public class DA_XS_EduCommentParent
	{
		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x000025DB File Offset: 0x000007DB
		// (set) Token: 0x0600009F RID: 159 RVA: 0x000025D2 File Offset: 0x000007D2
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

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000A2 RID: 162 RVA: 0x000025EC File Offset: 0x000007EC
		// (set) Token: 0x060000A1 RID: 161 RVA: 0x000025E3 File Offset: 0x000007E3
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

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000A4 RID: 164 RVA: 0x000025FD File Offset: 0x000007FD
		// (set) Token: 0x060000A3 RID: 163 RVA: 0x000025F4 File Offset: 0x000007F4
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

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x0000260E File Offset: 0x0000080E
		// (set) Token: 0x060000A5 RID: 165 RVA: 0x00002605 File Offset: 0x00000805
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

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x0000261F File Offset: 0x0000081F
		// (set) Token: 0x060000A7 RID: 167 RVA: 0x00002616 File Offset: 0x00000816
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

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000AA RID: 170 RVA: 0x00002630 File Offset: 0x00000830
		// (set) Token: 0x060000A9 RID: 169 RVA: 0x00002627 File Offset: 0x00000827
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

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000AC RID: 172 RVA: 0x00002641 File Offset: 0x00000841
		// (set) Token: 0x060000AB RID: 171 RVA: 0x00002638 File Offset: 0x00000838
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

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000AE RID: 174 RVA: 0x00002652 File Offset: 0x00000852
		// (set) Token: 0x060000AD RID: 173 RVA: 0x00002649 File Offset: 0x00000849
		public Guid StudentId
		{
			get
			{
				return this._studentid;
			}
			set
			{
				this._studentid = value;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x00002663 File Offset: 0x00000863
		// (set) Token: 0x060000AF RID: 175 RVA: 0x0000265A File Offset: 0x0000085A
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

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x00002674 File Offset: 0x00000874
		// (set) Token: 0x060000B1 RID: 177 RVA: 0x0000266B File Offset: 0x0000086B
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

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x00002685 File Offset: 0x00000885
		// (set) Token: 0x060000B3 RID: 179 RVA: 0x0000267C File Offset: 0x0000087C
		public string Comments
		{
			get
			{
				return this._comments;
			}
			set
			{
				this._comments = value;
			}
		}

		// Token: 0x0400004B RID: 75
		private Guid _id;

		// Token: 0x0400004C RID: 76
		private int? _schoolcolumnid;

		// Token: 0x0400004D RID: 77
		private string _schoolcolumnpath;

		// Token: 0x0400004E RID: 78
		private string _schoolyear;

		// Token: 0x0400004F RID: 79
		private Guid _termid;

		// Token: 0x04000050 RID: 80
		private Guid _edurecordid;

		// Token: 0x04000051 RID: 81
		private Guid _createuserid;

		// Token: 0x04000052 RID: 82
		private Guid _studentid;

		// Token: 0x04000053 RID: 83
		private DateTime? _createtime;

		// Token: 0x04000054 RID: 84
		private string _commentvalue;

		// Token: 0x04000055 RID: 85
		private string _comments;
	}
}
