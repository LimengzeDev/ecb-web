using System;

namespace WPSL.Model
{
	// Token: 0x0200000C RID: 12
	[Serializable]
	public class wpsl_flow_detail
	{
		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060000BD RID: 189 RVA: 0x0000269F File Offset: 0x0000089F
		// (set) Token: 0x060000BC RID: 188 RVA: 0x00002696 File Offset: 0x00000896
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

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060000BF RID: 191 RVA: 0x000026B0 File Offset: 0x000008B0
		// (set) Token: 0x060000BE RID: 190 RVA: 0x000026A7 File Offset: 0x000008A7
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

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x000026C1 File Offset: 0x000008C1
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x000026B8 File Offset: 0x000008B8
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

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x000026D2 File Offset: 0x000008D2
		// (set) Token: 0x060000C2 RID: 194 RVA: 0x000026C9 File Offset: 0x000008C9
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

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x000026E3 File Offset: 0x000008E3
		// (set) Token: 0x060000C4 RID: 196 RVA: 0x000026DA File Offset: 0x000008DA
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

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x000026F4 File Offset: 0x000008F4
		// (set) Token: 0x060000C6 RID: 198 RVA: 0x000026EB File Offset: 0x000008EB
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

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x00002705 File Offset: 0x00000905
		// (set) Token: 0x060000C8 RID: 200 RVA: 0x000026FC File Offset: 0x000008FC
		public decimal? PriceLine
		{
			get
			{
				return this._priceline;
			}
			set
			{
				this._priceline = value;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060000CB RID: 203 RVA: 0x00002716 File Offset: 0x00000916
		// (set) Token: 0x060000CA RID: 202 RVA: 0x0000270D File Offset: 0x0000090D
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

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060000CD RID: 205 RVA: 0x00002727 File Offset: 0x00000927
		// (set) Token: 0x060000CC RID: 204 RVA: 0x0000271E File Offset: 0x0000091E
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

		// Token: 0x04000059 RID: 89
		private Guid _id;

		// Token: 0x0400005A RID: 90
		private int _columnId;

		// Token: 0x0400005B RID: 91
		private string _columnpath;

		// Token: 0x0400005C RID: 92
		private Guid _flowid;

		// Token: 0x0400005D RID: 93
		private string _flowname;

		// Token: 0x0400005E RID: 94
		private string _flowcode;

		// Token: 0x0400005F RID: 95
		private decimal? _priceline;

		// Token: 0x04000060 RID: 96
		private Guid _lasteditor;

		// Token: 0x04000061 RID: 97
		private DateTime? _lastedittime;
	}
}
