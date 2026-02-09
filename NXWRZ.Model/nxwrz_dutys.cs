using System;

namespace NXWRZ.Model
{
	// Token: 0x02000006 RID: 6
	[Serializable]
	public class nxwrz_dutys
	{
		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000045 RID: 69 RVA: 0x00002290 File Offset: 0x00000490
		// (set) Token: 0x06000044 RID: 68 RVA: 0x00002287 File Offset: 0x00000487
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

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000047 RID: 71 RVA: 0x000022A1 File Offset: 0x000004A1
		// (set) Token: 0x06000046 RID: 70 RVA: 0x00002298 File Offset: 0x00000498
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

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000049 RID: 73 RVA: 0x000022B2 File Offset: 0x000004B2
		// (set) Token: 0x06000048 RID: 72 RVA: 0x000022A9 File Offset: 0x000004A9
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

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600004B RID: 75 RVA: 0x000022C3 File Offset: 0x000004C3
		// (set) Token: 0x0600004A RID: 74 RVA: 0x000022BA File Offset: 0x000004BA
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

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600004D RID: 77 RVA: 0x000022D4 File Offset: 0x000004D4
		// (set) Token: 0x0600004C RID: 76 RVA: 0x000022CB File Offset: 0x000004CB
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

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600004F RID: 79 RVA: 0x000022E5 File Offset: 0x000004E5
		// (set) Token: 0x0600004E RID: 78 RVA: 0x000022DC File Offset: 0x000004DC
		public DateTime? StartTime
		{
			get
			{
				return this._starttime;
			}
			set
			{
				this._starttime = value;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000051 RID: 81 RVA: 0x000022F6 File Offset: 0x000004F6
		// (set) Token: 0x06000050 RID: 80 RVA: 0x000022ED File Offset: 0x000004ED
		public DateTime? EndTime
		{
			get
			{
				return this._endtime;
			}
			set
			{
				this._endtime = value;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00002307 File Offset: 0x00000507
		// (set) Token: 0x06000052 RID: 82 RVA: 0x000022FE File Offset: 0x000004FE
		public int? WeekNum
		{
			get
			{
				return this._weeknum;
			}
			set
			{
				this._weeknum = value;
			}
		}

		// Token: 0x04000020 RID: 32
		private Guid _id;

		// Token: 0x04000021 RID: 33
		private int? _columnid;

		// Token: 0x04000022 RID: 34
		private string _columnpath;

		// Token: 0x04000023 RID: 35
		private Guid _termid;

		// Token: 0x04000024 RID: 36
		private Guid _gradeid;

		// Token: 0x04000025 RID: 37
		private DateTime? _starttime;

		// Token: 0x04000026 RID: 38
		private DateTime? _endtime;

		// Token: 0x04000027 RID: 39
		private int? _weeknum;
	}
}
