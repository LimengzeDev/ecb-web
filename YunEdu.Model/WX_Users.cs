using System;

namespace YunEdu.Model
{
	// Token: 0x020000A3 RID: 163
	[Serializable]
	public class WX_Users
	{
		// Token: 0x17000918 RID: 2328
		// (get) Token: 0x060012D1 RID: 4817 RVA: 0x0000C12E File Offset: 0x0000B12E
		// (set) Token: 0x060012D2 RID: 4818 RVA: 0x0000C136 File Offset: 0x0000B136
		public string RoleLevel
		{
			get
			{
				return this._roleLevel;
			}
			set
			{
				this._roleLevel = value;
			}
		}

		// Token: 0x17000919 RID: 2329
		// (get) Token: 0x060012D4 RID: 4820 RVA: 0x0000C148 File Offset: 0x0000B148
		// (set) Token: 0x060012D3 RID: 4819 RVA: 0x0000C13F File Offset: 0x0000B13F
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

		// Token: 0x1700091A RID: 2330
		// (get) Token: 0x060012D6 RID: 4822 RVA: 0x0000C159 File Offset: 0x0000B159
		// (set) Token: 0x060012D5 RID: 4821 RVA: 0x0000C150 File Offset: 0x0000B150
		public string UserName
		{
			get
			{
				return this._username;
			}
			set
			{
				this._username = value;
			}
		}

		// Token: 0x1700091B RID: 2331
		// (get) Token: 0x060012D8 RID: 4824 RVA: 0x0000C16A File Offset: 0x0000B16A
		// (set) Token: 0x060012D7 RID: 4823 RVA: 0x0000C161 File Offset: 0x0000B161
		public string UserCName
		{
			get
			{
				return this._usercname;
			}
			set
			{
				this._usercname = value;
			}
		}

		// Token: 0x1700091C RID: 2332
		// (get) Token: 0x060012DA RID: 4826 RVA: 0x0000C17B File Offset: 0x0000B17B
		// (set) Token: 0x060012D9 RID: 4825 RVA: 0x0000C172 File Offset: 0x0000B172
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

		// Token: 0x1700091D RID: 2333
		// (get) Token: 0x060012DC RID: 4828 RVA: 0x0000C18C File Offset: 0x0000B18C
		// (set) Token: 0x060012DB RID: 4827 RVA: 0x0000C183 File Offset: 0x0000B183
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

		// Token: 0x1700091E RID: 2334
		// (get) Token: 0x060012DE RID: 4830 RVA: 0x0000C19D File Offset: 0x0000B19D
		// (set) Token: 0x060012DD RID: 4829 RVA: 0x0000C194 File Offset: 0x0000B194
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

		// Token: 0x1700091F RID: 2335
		// (get) Token: 0x060012E0 RID: 4832 RVA: 0x0000C1AE File Offset: 0x0000B1AE
		// (set) Token: 0x060012DF RID: 4831 RVA: 0x0000C1A5 File Offset: 0x0000B1A5
		public string Mobile
		{
			get
			{
				return this._mobile;
			}
			set
			{
				this._mobile = value;
			}
		}

		// Token: 0x17000920 RID: 2336
		// (get) Token: 0x060012E2 RID: 4834 RVA: 0x0000C1BF File Offset: 0x0000B1BF
		// (set) Token: 0x060012E1 RID: 4833 RVA: 0x0000C1B6 File Offset: 0x0000B1B6
		public string WeixinId
		{
			get
			{
				return this._weixinid;
			}
			set
			{
				this._weixinid = value;
			}
		}

		// Token: 0x17000921 RID: 2337
		// (get) Token: 0x060012E4 RID: 4836 RVA: 0x0000C1D0 File Offset: 0x0000B1D0
		// (set) Token: 0x060012E3 RID: 4835 RVA: 0x0000C1C7 File Offset: 0x0000B1C7
		public string Avatar
		{
			get
			{
				return this._avatar;
			}
			set
			{
				this._avatar = value;
			}
		}

		// Token: 0x17000922 RID: 2338
		// (get) Token: 0x060012E6 RID: 4838 RVA: 0x0000C1E1 File Offset: 0x0000B1E1
		// (set) Token: 0x060012E5 RID: 4837 RVA: 0x0000C1D8 File Offset: 0x0000B1D8
		public string Status
		{
			get
			{
				return this._status;
			}
			set
			{
				this._status = value;
			}
		}

		// Token: 0x0400092F RID: 2351
		private Guid _id;

		// Token: 0x04000930 RID: 2352
		private string _username;

		// Token: 0x04000931 RID: 2353
		private string _usercname;

		// Token: 0x04000932 RID: 2354
		private Guid _userid;

		// Token: 0x04000933 RID: 2355
		private int? _columnid;

		// Token: 0x04000934 RID: 2356
		private string _columnpath;

		// Token: 0x04000935 RID: 2357
		private string _mobile;

		// Token: 0x04000936 RID: 2358
		private string _weixinid;

		// Token: 0x04000937 RID: 2359
		private string _avatar;

		// Token: 0x04000938 RID: 2360
		private string _status;

		// Token: 0x04000939 RID: 2361
		private string _roleLevel;
	}
}
