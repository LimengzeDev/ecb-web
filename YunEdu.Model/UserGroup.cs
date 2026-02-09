using System;

namespace YunEdu.Model
{
	// Token: 0x02000092 RID: 146
	[Serializable]
	public class UserGroup
	{
		// Token: 0x170007EB RID: 2027
		// (get) Token: 0x06001067 RID: 4199 RVA: 0x0000AC31 File Offset: 0x00009C31
		// (set) Token: 0x06001066 RID: 4198 RVA: 0x0000AC28 File Offset: 0x00009C28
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

		// Token: 0x170007EC RID: 2028
		// (get) Token: 0x06001069 RID: 4201 RVA: 0x0000AC42 File Offset: 0x00009C42
		// (set) Token: 0x06001068 RID: 4200 RVA: 0x0000AC39 File Offset: 0x00009C39
		public int? ColumnID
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

		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x0600106B RID: 4203 RVA: 0x0000AC53 File Offset: 0x00009C53
		// (set) Token: 0x0600106A RID: 4202 RVA: 0x0000AC4A File Offset: 0x00009C4A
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

		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x0600106D RID: 4205 RVA: 0x0000AC64 File Offset: 0x00009C64
		// (set) Token: 0x0600106C RID: 4204 RVA: 0x0000AC5B File Offset: 0x00009C5B
		public string GroupName
		{
			get
			{
				return this._groupname;
			}
			set
			{
				this._groupname = value;
			}
		}

		// Token: 0x170007EF RID: 2031
		// (get) Token: 0x0600106F RID: 4207 RVA: 0x0000AC75 File Offset: 0x00009C75
		// (set) Token: 0x0600106E RID: 4206 RVA: 0x0000AC6C File Offset: 0x00009C6C
		public int? RoleLevel
		{
			get
			{
				return this._rolelevel;
			}
			set
			{
				this._rolelevel = value;
			}
		}

		// Token: 0x170007F0 RID: 2032
		// (get) Token: 0x06001070 RID: 4208 RVA: 0x0000AC7D File Offset: 0x00009C7D
		// (set) Token: 0x06001071 RID: 4209 RVA: 0x0000AC85 File Offset: 0x00009C85
		public Guid Creator
		{
			get
			{
				return this._creator;
			}
			set
			{
				this._creator = value;
			}
		}

		// Token: 0x040007FF RID: 2047
		private Guid _id;

		// Token: 0x04000800 RID: 2048
		private int? _columnid;

		// Token: 0x04000801 RID: 2049
		private string _columnpath;

		// Token: 0x04000802 RID: 2050
		private string _groupname;

		// Token: 0x04000803 RID: 2051
		private int? _rolelevel;

		// Token: 0x04000804 RID: 2052
		private Guid _creator;
	}
}
