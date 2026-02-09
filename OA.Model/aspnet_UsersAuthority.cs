using System;

namespace OA.Model
{
	// Token: 0x0200000D RID: 13
	[Serializable]
	public class aspnet_UsersAuthority
	{
		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060000BC RID: 188 RVA: 0x000026B7 File Offset: 0x000008B7
		// (set) Token: 0x060000BB RID: 187 RVA: 0x000026AE File Offset: 0x000008AE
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

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060000BE RID: 190 RVA: 0x000026C8 File Offset: 0x000008C8
		// (set) Token: 0x060000BD RID: 189 RVA: 0x000026BF File Offset: 0x000008BF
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

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x000026D9 File Offset: 0x000008D9
		// (set) Token: 0x060000BF RID: 191 RVA: 0x000026D0 File Offset: 0x000008D0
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

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x000026EA File Offset: 0x000008EA
		// (set) Token: 0x060000C1 RID: 193 RVA: 0x000026E1 File Offset: 0x000008E1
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

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x000026FB File Offset: 0x000008FB
		// (set) Token: 0x060000C3 RID: 195 RVA: 0x000026F2 File Offset: 0x000008F2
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

		// Token: 0x04000058 RID: 88
		private Guid _appid;

		// Token: 0x04000059 RID: 89
		private Guid _userid;

		// Token: 0x0400005A RID: 90
		private string _modulestr;

		// Token: 0x0400005B RID: 91
		private DateTime? _lasteditdate;

		// Token: 0x0400005C RID: 92
		private Guid _lasteditby;
	}
}
