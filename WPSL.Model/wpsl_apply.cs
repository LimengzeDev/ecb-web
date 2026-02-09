using System;
using System.Collections.Generic;

namespace WPSL.Model
{
	// Token: 0x02000002 RID: 2
	[Serializable]
	public class wpsl_apply
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000003 RID: 3 RVA: 0x0000206C File Offset: 0x0000026C
		// (set) Token: 0x06000002 RID: 2 RVA: 0x00002063 File Offset: 0x00000263
		public string ApplyNo
		{
			get
			{
				return this._applyno;
			}
			set
			{
				this._applyno = value;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000005 RID: 5 RVA: 0x0000207D File Offset: 0x0000027D
		// (set) Token: 0x06000004 RID: 4 RVA: 0x00002074 File Offset: 0x00000274
		public int? ColumnId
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

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000007 RID: 7 RVA: 0x0000208E File Offset: 0x0000028E
		// (set) Token: 0x06000006 RID: 6 RVA: 0x00002085 File Offset: 0x00000285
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

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000009 RID: 9 RVA: 0x0000209F File Offset: 0x0000029F
		// (set) Token: 0x06000008 RID: 8 RVA: 0x00002096 File Offset: 0x00000296
		public string Title
		{
			get
			{
				return this._title;
			}
			set
			{
				this._title = value;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000B RID: 11 RVA: 0x000020B0 File Offset: 0x000002B0
		// (set) Token: 0x0600000A RID: 10 RVA: 0x000020A7 File Offset: 0x000002A7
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

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000D RID: 13 RVA: 0x000020C1 File Offset: 0x000002C1
		// (set) Token: 0x0600000C RID: 12 RVA: 0x000020B8 File Offset: 0x000002B8
		public int? DeptId
		{
			get
			{
				return this._deptid;
			}
			set
			{
				this._deptid = value;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600000F RID: 15 RVA: 0x000020D2 File Offset: 0x000002D2
		// (set) Token: 0x0600000E RID: 14 RVA: 0x000020C9 File Offset: 0x000002C9
		public string DeptPath
		{
			get
			{
				return this._deptpath;
			}
			set
			{
				this._deptpath = value;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000011 RID: 17 RVA: 0x000020E3 File Offset: 0x000002E3
		// (set) Token: 0x06000010 RID: 16 RVA: 0x000020DA File Offset: 0x000002DA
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

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000013 RID: 19 RVA: 0x000020F4 File Offset: 0x000002F4
		// (set) Token: 0x06000012 RID: 18 RVA: 0x000020EB File Offset: 0x000002EB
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

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000015 RID: 21 RVA: 0x00002105 File Offset: 0x00000305
		// (set) Token: 0x06000014 RID: 20 RVA: 0x000020FC File Offset: 0x000002FC
		public string StatusCode
		{
			get
			{
				return this._statuscode;
			}
			set
			{
				this._statuscode = value;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000017 RID: 23 RVA: 0x00002116 File Offset: 0x00000316
		// (set) Token: 0x06000016 RID: 22 RVA: 0x0000210D File Offset: 0x0000030D
		public bool IsPrint
		{
			get
			{
				return this._isprint;
			}
			set
			{
				this._isprint = value;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000019 RID: 25 RVA: 0x00002127 File Offset: 0x00000327
		// (set) Token: 0x06000018 RID: 24 RVA: 0x0000211E File Offset: 0x0000031E
		public DateTime? ApplyTime
		{
			get
			{
				return this._applytime;
			}
			set
			{
				this._applytime = value;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600001B RID: 27 RVA: 0x00002138 File Offset: 0x00000338
		// (set) Token: 0x0600001A RID: 26 RVA: 0x0000212F File Offset: 0x0000032F
		public Guid Applier
		{
			get
			{
				return this._applier;
			}
			set
			{
				this._applier = value;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002140 File Offset: 0x00000340
		// (set) Token: 0x0600001D RID: 29 RVA: 0x00002148 File Offset: 0x00000348
		public List<wpsl_apply_goods> GoodsList
		{
			get
			{
				return this._goodsList;
			}
			set
			{
				this._goodsList = value;
			}
		}

		// Token: 0x04000001 RID: 1
		private string _applyno;

		// Token: 0x04000002 RID: 2
		private int? _columnId;

		// Token: 0x04000003 RID: 3
		private string _columnpath;

		// Token: 0x04000004 RID: 4
		private string _title;

		// Token: 0x04000005 RID: 5
		private string _reason;

		// Token: 0x04000006 RID: 6
		private int? _deptid;

		// Token: 0x04000007 RID: 7
		private string _deptpath;

		// Token: 0x04000008 RID: 8
		private Guid _flowid;

		// Token: 0x04000009 RID: 9
		private string _flowcode;

		// Token: 0x0400000A RID: 10
		private string _statuscode;

		// Token: 0x0400000B RID: 11
		private bool _isprint;

		// Token: 0x0400000C RID: 12
		private DateTime? _applytime;

		// Token: 0x0400000D RID: 13
		private Guid _applier;

		// Token: 0x0400000E RID: 14
		private List<wpsl_apply_goods> _goodsList = new List<wpsl_apply_goods>();
	}
}
