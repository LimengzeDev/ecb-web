using System;

namespace YunEdu.Model
{
	// Token: 0x0200000B RID: 11
	[Serializable]
	public class aspnet_RolesAuthority_m
	{
		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000108 RID: 264 RVA: 0x00002907 File Offset: 0x00001907
		// (set) Token: 0x06000107 RID: 263 RVA: 0x000028FE File Offset: 0x000018FE
		public Guid AppId
		{
			get
			{
				return this._appid;
			}
			set
			{
				this._appid = value;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x0600010A RID: 266 RVA: 0x00002918 File Offset: 0x00001918
		// (set) Token: 0x06000109 RID: 265 RVA: 0x0000290F File Offset: 0x0000190F
		public Guid RoleId
		{
			get
			{
				return this._roleid;
			}
			set
			{
				this._roleid = value;
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x0600010C RID: 268 RVA: 0x00002929 File Offset: 0x00001929
		// (set) Token: 0x0600010B RID: 267 RVA: 0x00002920 File Offset: 0x00001920
		public string ModuleStr
		{
			get
			{
				return this._modulestr;
			}
			set
			{
				this._modulestr = value;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x0600010E RID: 270 RVA: 0x0000293A File Offset: 0x0000193A
		// (set) Token: 0x0600010D RID: 269 RVA: 0x00002931 File Offset: 0x00001931
		public DateTime? LastEditDate
		{
			get
			{
				return this._lasteditdate;
			}
			set
			{
				this._lasteditdate = value;
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000110 RID: 272 RVA: 0x0000294B File Offset: 0x0000194B
		// (set) Token: 0x0600010F RID: 271 RVA: 0x00002942 File Offset: 0x00001942
		public Guid LastEditBy
		{
			get
			{
				return this._lasteditby;
			}
			set
			{
				this._lasteditby = value;
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000112 RID: 274 RVA: 0x0000295C File Offset: 0x0000195C
		// (set) Token: 0x06000111 RID: 273 RVA: 0x00002953 File Offset: 0x00001953
		public int ColumnID
		{
			get
			{
				return this._ColumnID;
			}
			set
			{
				this._ColumnID = value;
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000114 RID: 276 RVA: 0x0000296D File Offset: 0x0000196D
		// (set) Token: 0x06000113 RID: 275 RVA: 0x00002964 File Offset: 0x00001964
		public string ColumnPath
		{
			get
			{
				return this._ColumnPath;
			}
			set
			{
				this._ColumnPath = value;
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000116 RID: 278 RVA: 0x0000297E File Offset: 0x0000197E
		// (set) Token: 0x06000115 RID: 277 RVA: 0x00002975 File Offset: 0x00001975
		public int ColumnDepth
		{
			get
			{
				return this._ColumnDepth;
			}
			set
			{
				this._ColumnDepth = value;
			}
		}

		// Token: 0x0400007F RID: 127
		private Guid _appid;

		// Token: 0x04000080 RID: 128
		private Guid _roleid;

		// Token: 0x04000081 RID: 129
		private string _modulestr;

		// Token: 0x04000082 RID: 130
		private DateTime? _lasteditdate;

		// Token: 0x04000083 RID: 131
		private Guid _lasteditby;

		// Token: 0x04000084 RID: 132
		private int _ColumnID;

		// Token: 0x04000085 RID: 133
		private string _ColumnPath;

		// Token: 0x04000086 RID: 134
		private int _ColumnDepth;
	}
}
