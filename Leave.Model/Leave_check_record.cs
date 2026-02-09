using System;

namespace Leave.Model
{
	// Token: 0x02000003 RID: 3
	[Serializable]
	public class Leave_check_record
	{
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000014 RID: 20 RVA: 0x00002190 File Offset: 0x00000390
		// (set) Token: 0x06000013 RID: 19 RVA: 0x00002185 File Offset: 0x00000385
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

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000016 RID: 22 RVA: 0x000021B4 File Offset: 0x000003B4
		// (set) Token: 0x06000015 RID: 21 RVA: 0x000021A8 File Offset: 0x000003A8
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

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000018 RID: 24 RVA: 0x000021D8 File Offset: 0x000003D8
		// (set) Token: 0x06000017 RID: 23 RVA: 0x000021CC File Offset: 0x000003CC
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

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600001A RID: 26 RVA: 0x000021FC File Offset: 0x000003FC
		// (set) Token: 0x06000019 RID: 25 RVA: 0x000021F0 File Offset: 0x000003F0
		public Guid LeaveId
		{
			get
			{
				return this._leaveid;
			}
			set
			{
				this._leaveid = value;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002220 File Offset: 0x00000420
		// (set) Token: 0x0600001B RID: 27 RVA: 0x00002214 File Offset: 0x00000414
		public string FlowCode
		{
			get
			{
				return this._flowcode;
			}
			set
			{
				this._flowcode = value;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600001E RID: 30 RVA: 0x00002244 File Offset: 0x00000444
		// (set) Token: 0x0600001D RID: 29 RVA: 0x00002238 File Offset: 0x00000438
		public bool CheckResult
		{
			get
			{
				return this._checkresult;
			}
			set
			{
				this._checkresult = value;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002268 File Offset: 0x00000468
		// (set) Token: 0x0600001F RID: 31 RVA: 0x0000225C File Offset: 0x0000045C
		public string Reason
		{
			get
			{
				return this._reason;
			}
			set
			{
				this._reason = value;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000022 RID: 34 RVA: 0x0000228C File Offset: 0x0000048C
		// (set) Token: 0x06000021 RID: 33 RVA: 0x00002280 File Offset: 0x00000480
		public Guid LastEditor
		{
			get
			{
				return this._lasteditor;
			}
			set
			{
				this._lasteditor = value;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000024 RID: 36 RVA: 0x000022B0 File Offset: 0x000004B0
		// (set) Token: 0x06000023 RID: 35 RVA: 0x000022A4 File Offset: 0x000004A4
		public DateTime? LastEditTime
		{
			get
			{
				return this._lastedittime;
			}
			set
			{
				this._lastedittime = value;
			}
		}

		// Token: 0x04000009 RID: 9
		private Guid _id;

		// Token: 0x0400000A RID: 10
		private int? _columnid;

		// Token: 0x0400000B RID: 11
		private string _columnpath;

		// Token: 0x0400000C RID: 12
		private Guid _leaveid;

		// Token: 0x0400000D RID: 13
		private string _flowcode;

		// Token: 0x0400000E RID: 14
		private bool _checkresult;

		// Token: 0x0400000F RID: 15
		private string _reason;

		// Token: 0x04000010 RID: 16
		private Guid _lasteditor;

		// Token: 0x04000011 RID: 17
		private DateTime? _lastedittime;
	}
}
