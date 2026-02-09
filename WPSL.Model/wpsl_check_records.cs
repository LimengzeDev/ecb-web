using System;

namespace WPSL.Model
{
	// Token: 0x02000005 RID: 5
	[Serializable]
	public class wpsl_check_records
	{
		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000042 RID: 66 RVA: 0x00002282 File Offset: 0x00000482
		// (set) Token: 0x06000041 RID: 65 RVA: 0x00002279 File Offset: 0x00000479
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

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000044 RID: 68 RVA: 0x00002293 File Offset: 0x00000493
		// (set) Token: 0x06000043 RID: 67 RVA: 0x0000228A File Offset: 0x0000048A
		public int ColumnId
		{
			get
			{
				return this._columnId;
			}
			set
			{
				this._columnId = value;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000046 RID: 70 RVA: 0x000022A4 File Offset: 0x000004A4
		// (set) Token: 0x06000045 RID: 69 RVA: 0x0000229B File Offset: 0x0000049B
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

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000048 RID: 72 RVA: 0x000022B5 File Offset: 0x000004B5
		// (set) Token: 0x06000047 RID: 71 RVA: 0x000022AC File Offset: 0x000004AC
		public string MapNo
		{
			get
			{
				return this._mapno;
			}
			set
			{
				this._mapno = value;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600004A RID: 74 RVA: 0x000022C6 File Offset: 0x000004C6
		// (set) Token: 0x06000049 RID: 73 RVA: 0x000022BD File Offset: 0x000004BD
		public Guid FlowId
		{
			get
			{
				return this._flowid;
			}
			set
			{
				this._flowid = value;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600004C RID: 76 RVA: 0x000022D7 File Offset: 0x000004D7
		// (set) Token: 0x0600004B RID: 75 RVA: 0x000022CE File Offset: 0x000004CE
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

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600004E RID: 78 RVA: 0x000022E8 File Offset: 0x000004E8
		// (set) Token: 0x0600004D RID: 77 RVA: 0x000022DF File Offset: 0x000004DF
		public int? CheckResult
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

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000050 RID: 80 RVA: 0x000022F9 File Offset: 0x000004F9
		// (set) Token: 0x0600004F RID: 79 RVA: 0x000022F0 File Offset: 0x000004F0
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

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000052 RID: 82 RVA: 0x0000230A File Offset: 0x0000050A
		// (set) Token: 0x06000051 RID: 81 RVA: 0x00002301 File Offset: 0x00000501
		public Guid Checker
		{
			get
			{
				return this._checker;
			}
			set
			{
				this._checker = value;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000054 RID: 84 RVA: 0x0000231B File Offset: 0x0000051B
		// (set) Token: 0x06000053 RID: 83 RVA: 0x00002312 File Offset: 0x00000512
		public DateTime? CheckTime
		{
			get
			{
				return this._checktime;
			}
			set
			{
				this._checktime = value;
			}
		}

		// Token: 0x0400001F RID: 31
		private Guid _id;

		// Token: 0x04000020 RID: 32
		private int _columnId;

		// Token: 0x04000021 RID: 33
		private string _columnpath;

		// Token: 0x04000022 RID: 34
		private string _mapno;

		// Token: 0x04000023 RID: 35
		private Guid _flowid;

		// Token: 0x04000024 RID: 36
		private string _flowcode;

		// Token: 0x04000025 RID: 37
		private int? _checkresult;

		// Token: 0x04000026 RID: 38
		private string _reason;

		// Token: 0x04000027 RID: 39
		private Guid _checker;

		// Token: 0x04000028 RID: 40
		private DateTime? _checktime;
	}
}
