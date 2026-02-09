using System;

namespace WPSL.Model
{
	// Token: 0x0200000B RID: 11
	[Serializable]
	public class wpsl_flow_checker
	{
		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000AC RID: 172 RVA: 0x0000260F File Offset: 0x0000080F
		// (set) Token: 0x060000AB RID: 171 RVA: 0x00002606 File Offset: 0x00000806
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

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000AE RID: 174 RVA: 0x00002620 File Offset: 0x00000820
		// (set) Token: 0x060000AD RID: 173 RVA: 0x00002617 File Offset: 0x00000817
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

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x00002631 File Offset: 0x00000831
		// (set) Token: 0x060000AF RID: 175 RVA: 0x00002628 File Offset: 0x00000828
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

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x00002642 File Offset: 0x00000842
		// (set) Token: 0x060000B1 RID: 177 RVA: 0x00002639 File Offset: 0x00000839
		public Guid CheckUserId
		{
			get
			{
				return this._checkuserid;
			}
			set
			{
				this._checkuserid = value;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x00002653 File Offset: 0x00000853
		// (set) Token: 0x060000B3 RID: 179 RVA: 0x0000264A File Offset: 0x0000084A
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

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x00002664 File Offset: 0x00000864
		// (set) Token: 0x060000B5 RID: 181 RVA: 0x0000265B File Offset: 0x0000085B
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

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x00002675 File Offset: 0x00000875
		// (set) Token: 0x060000B7 RID: 183 RVA: 0x0000266C File Offset: 0x0000086C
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

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060000BA RID: 186 RVA: 0x00002686 File Offset: 0x00000886
		// (set) Token: 0x060000B9 RID: 185 RVA: 0x0000267D File Offset: 0x0000087D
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

		// Token: 0x04000051 RID: 81
		private Guid _id;

		// Token: 0x04000052 RID: 82
		private int _columnId;

		// Token: 0x04000053 RID: 83
		private string _columnpath;

		// Token: 0x04000054 RID: 84
		private Guid _checkuserid;

		// Token: 0x04000055 RID: 85
		private Guid _flowid;

		// Token: 0x04000056 RID: 86
		private string _flowcode;

		// Token: 0x04000057 RID: 87
		private Guid _lasteditor;

		// Token: 0x04000058 RID: 88
		private DateTime? _lastedittime;
	}
}
