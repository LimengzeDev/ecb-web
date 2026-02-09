using System;

namespace OA.Model
{
	// Token: 0x0200000A RID: 10
	[Serializable]
	public class aspnet_RolesAuthority
	{
		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600009B RID: 155 RVA: 0x00002595 File Offset: 0x00000795
		// (set) Token: 0x0600009A RID: 154 RVA: 0x0000258C File Offset: 0x0000078C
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

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600009D RID: 157 RVA: 0x000025A6 File Offset: 0x000007A6
		// (set) Token: 0x0600009C RID: 156 RVA: 0x0000259D File Offset: 0x0000079D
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

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600009F RID: 159 RVA: 0x000025B7 File Offset: 0x000007B7
		// (set) Token: 0x0600009E RID: 158 RVA: 0x000025AE File Offset: 0x000007AE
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

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x000025C8 File Offset: 0x000007C8
		// (set) Token: 0x060000A0 RID: 160 RVA: 0x000025BF File Offset: 0x000007BF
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

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x000025D9 File Offset: 0x000007D9
		// (set) Token: 0x060000A2 RID: 162 RVA: 0x000025D0 File Offset: 0x000007D0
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

		// Token: 0x04000049 RID: 73
		private Guid _appid;

		// Token: 0x0400004A RID: 74
		private Guid _roleid;

		// Token: 0x0400004B RID: 75
		private string _modulestr;

		// Token: 0x0400004C RID: 76
		private DateTime? _lasteditdate;

		// Token: 0x0400004D RID: 77
		private Guid _lasteditby;
	}
}
