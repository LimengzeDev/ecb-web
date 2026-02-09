using System;

namespace NXWRZ.Model
{
	// Token: 0x0200000B RID: 11
	[Serializable]
	public class nxwrz_months
	{
		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000A2 RID: 162 RVA: 0x000025A4 File Offset: 0x000007A4
		// (set) Token: 0x060000A1 RID: 161 RVA: 0x0000259B File Offset: 0x0000079B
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

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000A4 RID: 164 RVA: 0x000025B5 File Offset: 0x000007B5
		// (set) Token: 0x060000A3 RID: 163 RVA: 0x000025AC File Offset: 0x000007AC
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

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x000025C6 File Offset: 0x000007C6
		// (set) Token: 0x060000A5 RID: 165 RVA: 0x000025BD File Offset: 0x000007BD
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

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x000025D7 File Offset: 0x000007D7
		// (set) Token: 0x060000A7 RID: 167 RVA: 0x000025CE File Offset: 0x000007CE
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
		// (get) Token: 0x060000AA RID: 170 RVA: 0x000025E8 File Offset: 0x000007E8
		// (set) Token: 0x060000A9 RID: 169 RVA: 0x000025DF File Offset: 0x000007DF
		public string DutyIds
		{
			get
			{
				return this._dutyids;
			}
			set
			{
				this._dutyids = value;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000AC RID: 172 RVA: 0x000025F9 File Offset: 0x000007F9
		// (set) Token: 0x060000AB RID: 171 RVA: 0x000025F0 File Offset: 0x000007F0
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

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000AE RID: 174 RVA: 0x0000260A File Offset: 0x0000080A
		// (set) Token: 0x060000AD RID: 173 RVA: 0x00002601 File Offset: 0x00000801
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

		// Token: 0x0400004D RID: 77
		private Guid _id;

		// Token: 0x0400004E RID: 78
		private int? _columnid;

		// Token: 0x0400004F RID: 79
		private string _columnpath;

		// Token: 0x04000050 RID: 80
		private Guid _termid;

		// Token: 0x04000051 RID: 81
		private string _dutyids;

		// Token: 0x04000052 RID: 82
		private DateTime? _starttime;

		// Token: 0x04000053 RID: 83
		private DateTime? _endtime;
	}
}
