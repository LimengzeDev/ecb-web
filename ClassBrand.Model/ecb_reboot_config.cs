using System;

namespace ClassBrand.Model
{
	// Token: 0x0200000C RID: 12
	[Serializable]
	public class ecb_reboot_config
	{
		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060000BF RID: 191 RVA: 0x00002D60 File Offset: 0x00000F60
		// (set) Token: 0x060000BE RID: 190 RVA: 0x00002D53 File Offset: 0x00000F53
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

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x00002D84 File Offset: 0x00000F84
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x00002D78 File Offset: 0x00000F78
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

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x00002DA8 File Offset: 0x00000FA8
		// (set) Token: 0x060000C2 RID: 194 RVA: 0x00002D9C File Offset: 0x00000F9C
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

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00002DCC File Offset: 0x00000FCC
		// (set) Token: 0x060000C4 RID: 196 RVA: 0x00002DC0 File Offset: 0x00000FC0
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

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x00002DF0 File Offset: 0x00000FF0
		// (set) Token: 0x060000C6 RID: 198 RVA: 0x00002DE4 File Offset: 0x00000FE4
		public Guid ClassId
		{
			get
			{
				return this._classid;
			}
			set
			{
				this._classid = value;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x00002E14 File Offset: 0x00001014
		// (set) Token: 0x060000C8 RID: 200 RVA: 0x00002E08 File Offset: 0x00001008
		public DateTime? BootTime
		{
			get
			{
				return this._boottime;
			}
			set
			{
				this._boottime = value;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060000CB RID: 203 RVA: 0x00002E38 File Offset: 0x00001038
		// (set) Token: 0x060000CA RID: 202 RVA: 0x00002E2C File Offset: 0x0000102C
		public DateTime? OffTime
		{
			get
			{
				return this._offtime;
			}
			set
			{
				this._offtime = value;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060000CD RID: 205 RVA: 0x00002E5C File Offset: 0x0000105C
		// (set) Token: 0x060000CC RID: 204 RVA: 0x00002E50 File Offset: 0x00001050
		public int WeekId
		{
			get
			{
				return this._weekid;
			}
			set
			{
				this._weekid = value;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060000CF RID: 207 RVA: 0x00002E80 File Offset: 0x00001080
		// (set) Token: 0x060000CE RID: 206 RVA: 0x00002E74 File Offset: 0x00001074
		public int IsEnable
		{
			get
			{
				return this._isenable;
			}
			set
			{
				this._isenable = value;
			}
		}

		// Token: 0x0400005A RID: 90
		private Guid _id;

		// Token: 0x0400005B RID: 91
		private int? _columnid;

		// Token: 0x0400005C RID: 92
		private string _columnpath;

		// Token: 0x0400005D RID: 93
		private Guid _gradeid;

		// Token: 0x0400005E RID: 94
		private Guid _classid;

		// Token: 0x0400005F RID: 95
		private DateTime? _boottime;

		// Token: 0x04000060 RID: 96
		private DateTime? _offtime;

		// Token: 0x04000061 RID: 97
		private int _weekid;

		// Token: 0x04000062 RID: 98
		private int _isenable;
	}
}
