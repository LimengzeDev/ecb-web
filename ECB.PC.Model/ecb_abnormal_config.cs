using System;

namespace ECB.PC.Model
{
	// Token: 0x02000004 RID: 4
	[Serializable]
	public class ecb_abnormal_config
	{
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000057 RID: 87 RVA: 0x00002604 File Offset: 0x00000804
		// (set) Token: 0x06000056 RID: 86 RVA: 0x000025F8 File Offset: 0x000007F8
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

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000059 RID: 89 RVA: 0x00002628 File Offset: 0x00000828
		// (set) Token: 0x06000058 RID: 88 RVA: 0x0000261C File Offset: 0x0000081C
		public string ColumnId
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

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600005B RID: 91 RVA: 0x0000264C File Offset: 0x0000084C
		// (set) Token: 0x0600005A RID: 90 RVA: 0x00002640 File Offset: 0x00000840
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

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600005D RID: 93 RVA: 0x00002670 File Offset: 0x00000870
		// (set) Token: 0x0600005C RID: 92 RVA: 0x00002664 File Offset: 0x00000864
		public decimal? Leave
		{
			get
			{
				return this._leave;
			}
			set
			{
				this._leave = value;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600005F RID: 95 RVA: 0x00002694 File Offset: 0x00000894
		// (set) Token: 0x0600005E RID: 94 RVA: 0x00002688 File Offset: 0x00000888
		public decimal? TimeTable
		{
			get
			{
				return this._timetable;
			}
			set
			{
				this._timetable = value;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000061 RID: 97 RVA: 0x000026B8 File Offset: 0x000008B8
		// (set) Token: 0x06000060 RID: 96 RVA: 0x000026AC File Offset: 0x000008AC
		public decimal? Device
		{
			get
			{
				return this._device;
			}
			set
			{
				this._device = value;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000063 RID: 99 RVA: 0x000026DC File Offset: 0x000008DC
		// (set) Token: 0x06000062 RID: 98 RVA: 0x000026D0 File Offset: 0x000008D0
		public decimal? Attendance
		{
			get
			{
				return this._attendance;
			}
			set
			{
				this._attendance = value;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000065 RID: 101 RVA: 0x00002700 File Offset: 0x00000900
		// (set) Token: 0x06000064 RID: 100 RVA: 0x000026F4 File Offset: 0x000008F4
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

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000067 RID: 103 RVA: 0x00002724 File Offset: 0x00000924
		// (set) Token: 0x06000066 RID: 102 RVA: 0x00002718 File Offset: 0x00000918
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

		// Token: 0x04000030 RID: 48
		private Guid _id;

		// Token: 0x04000031 RID: 49
		private string _columnid;

		// Token: 0x04000032 RID: 50
		private string _columnpath;

		// Token: 0x04000033 RID: 51
		private decimal? _leave;

		// Token: 0x04000034 RID: 52
		private decimal? _timetable;

		// Token: 0x04000035 RID: 53
		private decimal? _device;

		// Token: 0x04000036 RID: 54
		private decimal? _attendance;

		// Token: 0x04000037 RID: 55
		private DateTime? _lastedittime;

		// Token: 0x04000038 RID: 56
		private Guid _lasteditor;
	}
}
