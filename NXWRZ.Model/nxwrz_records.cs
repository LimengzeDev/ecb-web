using System;

namespace NXWRZ.Model
{
	// Token: 0x0200000F RID: 15
	[Serializable]
	public class nxwrz_records
	{
		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x0000275C File Offset: 0x0000095C
		// (set) Token: 0x060000D5 RID: 213 RVA: 0x00002753 File Offset: 0x00000953
		public Guid Id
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

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x0000276D File Offset: 0x0000096D
		// (set) Token: 0x060000D7 RID: 215 RVA: 0x00002764 File Offset: 0x00000964
		public int? ColumnId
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

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060000DA RID: 218 RVA: 0x0000277E File Offset: 0x0000097E
		// (set) Token: 0x060000D9 RID: 217 RVA: 0x00002775 File Offset: 0x00000975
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

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060000DC RID: 220 RVA: 0x0000278F File Offset: 0x0000098F
		// (set) Token: 0x060000DB RID: 219 RVA: 0x00002786 File Offset: 0x00000986
		public Guid GradeId
		{
			get
			{
				return this._gradeid;
			}
			set
			{
				this._gradeid = value;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060000DE RID: 222 RVA: 0x000027A0 File Offset: 0x000009A0
		// (set) Token: 0x060000DD RID: 221 RVA: 0x00002797 File Offset: 0x00000997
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

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060000E0 RID: 224 RVA: 0x000027B1 File Offset: 0x000009B1
		// (set) Token: 0x060000DF RID: 223 RVA: 0x000027A8 File Offset: 0x000009A8
		public Guid ItemId
		{
			get
			{
				return this._itemid;
			}
			set
			{
				this._itemid = value;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x000027C2 File Offset: 0x000009C2
		// (set) Token: 0x060000E1 RID: 225 RVA: 0x000027B9 File Offset: 0x000009B9
		public int? Week
		{
			get
			{
				return this._week;
			}
			set
			{
				this._week = value;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x000027D3 File Offset: 0x000009D3
		// (set) Token: 0x060000E3 RID: 227 RVA: 0x000027CA File Offset: 0x000009CA
		public Guid DutyId
		{
			get
			{
				return this._dutyid;
			}
			set
			{
				this._dutyid = value;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060000E6 RID: 230 RVA: 0x000027E4 File Offset: 0x000009E4
		// (set) Token: 0x060000E5 RID: 229 RVA: 0x000027DB File Offset: 0x000009DB
		public Guid UserId
		{
			get
			{
				return this._userid;
			}
			set
			{
				this._userid = value;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060000E8 RID: 232 RVA: 0x000027F5 File Offset: 0x000009F5
		// (set) Token: 0x060000E7 RID: 231 RVA: 0x000027EC File Offset: 0x000009EC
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

		// Token: 0x04000065 RID: 101
		private Guid _id;

		// Token: 0x04000066 RID: 102
		private int? _columnid;

		// Token: 0x04000067 RID: 103
		private string _columnpath;

		// Token: 0x04000068 RID: 104
		private Guid _gradeid;

		// Token: 0x04000069 RID: 105
		private Guid _classid;

		// Token: 0x0400006A RID: 106
		private Guid _itemid;

		// Token: 0x0400006B RID: 107
		private int? _week;

		// Token: 0x0400006C RID: 108
		private Guid _dutyid;

		// Token: 0x0400006D RID: 109
		private Guid _userid;

		// Token: 0x0400006E RID: 110
		private DateTime? _createtime;

		// Token: 0x0400006F RID: 111
		public string ItemValue;

		// Token: 0x04000070 RID: 112
		public int ItemScore;

		// Token: 0x04000071 RID: 113
		public string Comment;
	}
}
