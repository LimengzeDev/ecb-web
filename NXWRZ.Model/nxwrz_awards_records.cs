using System;

namespace NXWRZ.Model
{
	// Token: 0x02000003 RID: 3
	[Serializable]
	public class nxwrz_awards_records
	{
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000012 RID: 18 RVA: 0x000020E0 File Offset: 0x000002E0
		// (set) Token: 0x06000011 RID: 17 RVA: 0x000020D7 File Offset: 0x000002D7
		public int Id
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

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000014 RID: 20 RVA: 0x000020F1 File Offset: 0x000002F1
		// (set) Token: 0x06000013 RID: 19 RVA: 0x000020E8 File Offset: 0x000002E8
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

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000016 RID: 22 RVA: 0x00002102 File Offset: 0x00000302
		// (set) Token: 0x06000015 RID: 21 RVA: 0x000020F9 File Offset: 0x000002F9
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

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000018 RID: 24 RVA: 0x00002113 File Offset: 0x00000313
		// (set) Token: 0x06000017 RID: 23 RVA: 0x0000210A File Offset: 0x0000030A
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

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002124 File Offset: 0x00000324
		// (set) Token: 0x06000019 RID: 25 RVA: 0x0000211B File Offset: 0x0000031B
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

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002135 File Offset: 0x00000335
		// (set) Token: 0x0600001B RID: 27 RVA: 0x0000212C File Offset: 0x0000032C
		public Guid PrizeId
		{
			get
			{
				return this._prizeid;
			}
			set
			{
				this._prizeid = value;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600001E RID: 30 RVA: 0x00002146 File Offset: 0x00000346
		// (set) Token: 0x0600001D RID: 29 RVA: 0x0000213D File Offset: 0x0000033D
		public Guid ReportId
		{
			get
			{
				return this._reportid;
			}
			set
			{
				this._reportid = value;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002157 File Offset: 0x00000357
		// (set) Token: 0x0600001F RID: 31 RVA: 0x0000214E File Offset: 0x0000034E
		public DateTime? AwardTime
		{
			get
			{
				return this._awardtime;
			}
			set
			{
				this._awardtime = value;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00002168 File Offset: 0x00000368
		// (set) Token: 0x06000021 RID: 33 RVA: 0x0000215F File Offset: 0x0000035F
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

		// Token: 0x04000008 RID: 8
		private int _id;

		// Token: 0x04000009 RID: 9
		private int? _columnid;

		// Token: 0x0400000A RID: 10
		private string _columnpath;

		// Token: 0x0400000B RID: 11
		private Guid _gradeid;

		// Token: 0x0400000C RID: 12
		private Guid _classid;

		// Token: 0x0400000D RID: 13
		private Guid _prizeid;

		// Token: 0x0400000E RID: 14
		private Guid _reportid;

		// Token: 0x0400000F RID: 15
		private DateTime? _awardtime;

		// Token: 0x04000010 RID: 16
		private Guid _userid;
	}
}
