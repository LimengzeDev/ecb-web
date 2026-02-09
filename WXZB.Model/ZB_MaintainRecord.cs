using System;

namespace WXZB.Model
{
	// Token: 0x0200000E RID: 14
	[Serializable]
	public class ZB_MaintainRecord
	{
		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000127 RID: 295 RVA: 0x00003484 File Offset: 0x00001684
		// (set) Token: 0x06000126 RID: 294 RVA: 0x00003477 File Offset: 0x00001677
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

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000129 RID: 297 RVA: 0x000034A8 File Offset: 0x000016A8
		// (set) Token: 0x06000128 RID: 296 RVA: 0x0000349C File Offset: 0x0000169C
		public Guid MaintainId
		{
			get
			{
				return this._maintainid;
			}
			set
			{
				this._maintainid = value;
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x0600012B RID: 299 RVA: 0x000034CC File Offset: 0x000016CC
		// (set) Token: 0x0600012A RID: 298 RVA: 0x000034C0 File Offset: 0x000016C0
		public int? DeviceState
		{
			get
			{
				return this._devicestate;
			}
			set
			{
				this._devicestate = value;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x0600012D RID: 301 RVA: 0x000034F0 File Offset: 0x000016F0
		// (set) Token: 0x0600012C RID: 300 RVA: 0x000034E4 File Offset: 0x000016E4
		public string Summary
		{
			get
			{
				return this._summary;
			}
			set
			{
				this._summary = value;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x0600012F RID: 303 RVA: 0x00003514 File Offset: 0x00001714
		// (set) Token: 0x0600012E RID: 302 RVA: 0x00003508 File Offset: 0x00001708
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

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000131 RID: 305 RVA: 0x00003538 File Offset: 0x00001738
		// (set) Token: 0x06000130 RID: 304 RVA: 0x0000352C File Offset: 0x0000172C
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

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000133 RID: 307 RVA: 0x0000355C File Offset: 0x0000175C
		// (set) Token: 0x06000132 RID: 306 RVA: 0x00003550 File Offset: 0x00001750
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

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000135 RID: 309 RVA: 0x00003580 File Offset: 0x00001780
		// (set) Token: 0x06000134 RID: 308 RVA: 0x00003574 File Offset: 0x00001774
		public DateTime? Time
		{
			get
			{
				return this._time;
			}
			set
			{
				this._time = value;
			}
		}

		// Token: 0x0400008D RID: 141
		private Guid _id;

		// Token: 0x0400008E RID: 142
		private Guid _maintainid;

		// Token: 0x0400008F RID: 143
		private int? _devicestate;

		// Token: 0x04000090 RID: 144
		private string _summary;

		// Token: 0x04000091 RID: 145
		private string _columnpath;

		// Token: 0x04000092 RID: 146
		private int? _columnid;

		// Token: 0x04000093 RID: 147
		private Guid _userid;

		// Token: 0x04000094 RID: 148
		private DateTime? _time;
	}
}
