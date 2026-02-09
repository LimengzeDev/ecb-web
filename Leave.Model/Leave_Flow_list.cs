using System;

namespace Leave.Model
{
	// Token: 0x02000006 RID: 6
	[Serializable]
	public class Leave_Flow_list
	{
		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000049 RID: 73 RVA: 0x00002538 File Offset: 0x00000738
		// (set) Token: 0x06000048 RID: 72 RVA: 0x0000252B File Offset: 0x0000072B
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

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600004B RID: 75 RVA: 0x0000255C File Offset: 0x0000075C
		// (set) Token: 0x0600004A RID: 74 RVA: 0x00002550 File Offset: 0x00000750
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

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600004D RID: 77 RVA: 0x00002580 File Offset: 0x00000780
		// (set) Token: 0x0600004C RID: 76 RVA: 0x00002574 File Offset: 0x00000774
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

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600004F RID: 79 RVA: 0x000025A4 File Offset: 0x000007A4
		// (set) Token: 0x0600004E RID: 78 RVA: 0x00002598 File Offset: 0x00000798
		public Guid FlowGroupId
		{
			get
			{
				return this._flowgroupid;
			}
			set
			{
				this._flowgroupid = value;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000051 RID: 81 RVA: 0x000025C8 File Offset: 0x000007C8
		// (set) Token: 0x06000050 RID: 80 RVA: 0x000025BC File Offset: 0x000007BC
		public string FlowName
		{
			get
			{
				return this._flowname;
			}
			set
			{
				this._flowname = value;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000053 RID: 83 RVA: 0x000025EC File Offset: 0x000007EC
		// (set) Token: 0x06000052 RID: 82 RVA: 0x000025E0 File Offset: 0x000007E0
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

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000055 RID: 85 RVA: 0x00002610 File Offset: 0x00000810
		// (set) Token: 0x06000054 RID: 84 RVA: 0x00002604 File Offset: 0x00000804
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

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000057 RID: 87 RVA: 0x00002634 File Offset: 0x00000834
		// (set) Token: 0x06000056 RID: 86 RVA: 0x00002628 File Offset: 0x00000828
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

		// Token: 0x04000022 RID: 34
		private Guid _id;

		// Token: 0x04000023 RID: 35
		private int? _columnid;

		// Token: 0x04000024 RID: 36
		private string _columnpath;

		// Token: 0x04000025 RID: 37
		private Guid _flowgroupid;

		// Token: 0x04000026 RID: 38
		private string _flowname;

		// Token: 0x04000027 RID: 39
		private string _flowcode;

		// Token: 0x04000028 RID: 40
		private Guid _lasteditor;

		// Token: 0x04000029 RID: 41
		private DateTime? _lastedittime;
	}
}
