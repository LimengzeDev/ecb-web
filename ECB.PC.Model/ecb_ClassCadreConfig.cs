using System;

namespace ECB.PC.Model
{
	// Token: 0x0200000B RID: 11
	[Serializable]
	public class ecb_ClassCadreConfig
	{
		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060000DE RID: 222 RVA: 0x00002F04 File Offset: 0x00001104
		// (set) Token: 0x060000DD RID: 221 RVA: 0x00002EF8 File Offset: 0x000010F8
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

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060000E0 RID: 224 RVA: 0x00002F28 File Offset: 0x00001128
		// (set) Token: 0x060000DF RID: 223 RVA: 0x00002F1C File Offset: 0x0000111C
		public Guid CadreId
		{
			get
			{
				return this._cadreid;
			}
			set
			{
				this._cadreid = value;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x00002F4C File Offset: 0x0000114C
		// (set) Token: 0x060000E1 RID: 225 RVA: 0x00002F40 File Offset: 0x00001140
		public Guid ClassId
		{
			get
			{
				return this._classid;
			}
			set
			{
				this._classid = value;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x00002F70 File Offset: 0x00001170
		// (set) Token: 0x060000E3 RID: 227 RVA: 0x00002F64 File Offset: 0x00001164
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

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060000E6 RID: 230 RVA: 0x00002F94 File Offset: 0x00001194
		// (set) Token: 0x060000E5 RID: 229 RVA: 0x00002F88 File Offset: 0x00001188
		public DateTime CreateDate
		{
			get
			{
				return this._createdate;
			}
			set
			{
				this._createdate = value;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060000E8 RID: 232 RVA: 0x00002FB8 File Offset: 0x000011B8
		// (set) Token: 0x060000E7 RID: 231 RVA: 0x00002FAC File Offset: 0x000011AC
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

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060000EA RID: 234 RVA: 0x00002FDC File Offset: 0x000011DC
		// (set) Token: 0x060000E9 RID: 233 RVA: 0x00002FD0 File Offset: 0x000011D0
		public int ColumnId
		{
			get
			{
				return this._columnid;
			}
			set
			{
				this._columnid = value;
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060000EC RID: 236 RVA: 0x00003000 File Offset: 0x00001200
		// (set) Token: 0x060000EB RID: 235 RVA: 0x00002FF4 File Offset: 0x000011F4
		public string ColumnPath
		{
			get
			{
				return this._columnpath;
			}
			set
			{
				this._columnpath = value;
			}
		}

		// Token: 0x04000070 RID: 112
		private Guid _id;

		// Token: 0x04000071 RID: 113
		private Guid _cadreid;

		// Token: 0x04000072 RID: 114
		private Guid _classid;

		// Token: 0x04000073 RID: 115
		private Guid _studentid;

		// Token: 0x04000074 RID: 116
		private DateTime _createdate;

		// Token: 0x04000075 RID: 117
		private Guid _createuserid;

		// Token: 0x04000076 RID: 118
		private int _columnid;

		// Token: 0x04000077 RID: 119
		private string _columnpath;
	}
}
