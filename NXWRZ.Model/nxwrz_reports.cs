using System;

namespace NXWRZ.Model
{
	// Token: 0x02000011 RID: 17
	[Serializable]
	public class nxwrz_reports
	{
		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060000FA RID: 250 RVA: 0x0000288D File Offset: 0x00000A8D
		// (set) Token: 0x060000F9 RID: 249 RVA: 0x00002884 File Offset: 0x00000A84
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

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060000FC RID: 252 RVA: 0x0000289E File Offset: 0x00000A9E
		// (set) Token: 0x060000FB RID: 251 RVA: 0x00002895 File Offset: 0x00000A95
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

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060000FE RID: 254 RVA: 0x000028AF File Offset: 0x00000AAF
		// (set) Token: 0x060000FD RID: 253 RVA: 0x000028A6 File Offset: 0x00000AA6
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

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000100 RID: 256 RVA: 0x000028C0 File Offset: 0x00000AC0
		// (set) Token: 0x060000FF RID: 255 RVA: 0x000028B7 File Offset: 0x00000AB7
		public Guid DutyMonthId
		{
			get
			{
				return this._dutymonthid;
			}
			set
			{
				this._dutymonthid = value;
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000102 RID: 258 RVA: 0x000028D1 File Offset: 0x00000AD1
		// (set) Token: 0x06000101 RID: 257 RVA: 0x000028C8 File Offset: 0x00000AC8
		public Guid BracketId
		{
			get
			{
				return this._bracketid;
			}
			set
			{
				this._bracketid = value;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000104 RID: 260 RVA: 0x000028E2 File Offset: 0x00000AE2
		// (set) Token: 0x06000103 RID: 259 RVA: 0x000028D9 File Offset: 0x00000AD9
		public DateTime? AddTime
		{
			get
			{
				return this._addtime;
			}
			set
			{
				this._addtime = value;
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000106 RID: 262 RVA: 0x000028F3 File Offset: 0x00000AF3
		// (set) Token: 0x06000105 RID: 261 RVA: 0x000028EA File Offset: 0x00000AEA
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

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000107 RID: 263 RVA: 0x000028FB File Offset: 0x00000AFB
		// (set) Token: 0x06000108 RID: 264 RVA: 0x00002903 File Offset: 0x00000B03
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

		// Token: 0x0400007B RID: 123
		private Guid _id;

		// Token: 0x0400007C RID: 124
		private int? _columnid;

		// Token: 0x0400007D RID: 125
		private string _columnpath;

		// Token: 0x0400007E RID: 126
		private Guid _dutymonthid;

		// Token: 0x0400007F RID: 127
		private Guid _bracketid;

		// Token: 0x04000080 RID: 128
		private DateTime? _addtime;

		// Token: 0x04000081 RID: 129
		private Guid _userid;

		// Token: 0x04000082 RID: 130
		private Guid _gradeid;
	}
}
