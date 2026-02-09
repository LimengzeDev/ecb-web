using System;

namespace YunEdu.Model
{
	// Token: 0x0200000A RID: 10
	[Serializable]
	public class aspnet_RolesAuthorityDefault
	{
		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x00002844 File Offset: 0x00001844
		// (set) Token: 0x060000F0 RID: 240 RVA: 0x0000283B File Offset: 0x0000183B
		public Guid ApplicationId
		{
			get
			{
				return this._applicationid;
			}
			set
			{
				this._applicationid = value;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x00002855 File Offset: 0x00001855
		// (set) Token: 0x060000F2 RID: 242 RVA: 0x0000284C File Offset: 0x0000184C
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

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x00002866 File Offset: 0x00001866
		// (set) Token: 0x060000F4 RID: 244 RVA: 0x0000285D File Offset: 0x0000185D
		public string RoleName
		{
			get
			{
				return this._rolename;
			}
			set
			{
				this._rolename = value;
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x00002877 File Offset: 0x00001877
		// (set) Token: 0x060000F6 RID: 246 RVA: 0x0000286E File Offset: 0x0000186E
		public string LoweredRoleName
		{
			get
			{
				return this._loweredrolename;
			}
			set
			{
				this._loweredrolename = value;
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x00002888 File Offset: 0x00001888
		// (set) Token: 0x060000F8 RID: 248 RVA: 0x0000287F File Offset: 0x0000187F
		public string Description
		{
			get
			{
				return this._description;
			}
			set
			{
				this._description = value;
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060000FB RID: 251 RVA: 0x00002899 File Offset: 0x00001899
		// (set) Token: 0x060000FA RID: 250 RVA: 0x00002890 File Offset: 0x00001890
		public int RoleDepth
		{
			get
			{
				return this._roledepth;
			}
			set
			{
				this._roledepth = value;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060000FD RID: 253 RVA: 0x000028AA File Offset: 0x000018AA
		// (set) Token: 0x060000FC RID: 252 RVA: 0x000028A1 File Offset: 0x000018A1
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

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060000FF RID: 255 RVA: 0x000028BB File Offset: 0x000018BB
		// (set) Token: 0x060000FE RID: 254 RVA: 0x000028B2 File Offset: 0x000018B2
		public string ModuleStrWelcome
		{
			get
			{
				return this._modulestrwelcome;
			}
			set
			{
				this._modulestrwelcome = value;
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000101 RID: 257 RVA: 0x000028CC File Offset: 0x000018CC
		// (set) Token: 0x06000100 RID: 256 RVA: 0x000028C3 File Offset: 0x000018C3
		public string ModuleStrWelcomeSchool
		{
			get
			{
				return this._modulestrwelcomeschool;
			}
			set
			{
				this._modulestrwelcomeschool = value;
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000103 RID: 259 RVA: 0x000028DD File Offset: 0x000018DD
		// (set) Token: 0x06000102 RID: 258 RVA: 0x000028D4 File Offset: 0x000018D4
		public string AppStr
		{
			get
			{
				return this._appstr;
			}
			set
			{
				this._appstr = value;
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000105 RID: 261 RVA: 0x000028EE File Offset: 0x000018EE
		// (set) Token: 0x06000104 RID: 260 RVA: 0x000028E5 File Offset: 0x000018E5
		public int IsSys
		{
			get
			{
				return this._isSys;
			}
			set
			{
				this._isSys = value;
			}
		}

		// Token: 0x04000074 RID: 116
		private Guid _applicationid;

		// Token: 0x04000075 RID: 117
		private Guid _roleid;

		// Token: 0x04000076 RID: 118
		private string _rolename;

		// Token: 0x04000077 RID: 119
		private string _loweredrolename;

		// Token: 0x04000078 RID: 120
		private string _description;

		// Token: 0x04000079 RID: 121
		private int _roledepth;

		// Token: 0x0400007A RID: 122
		private string _modulestr;

		// Token: 0x0400007B RID: 123
		private string _modulestrwelcome;

		// Token: 0x0400007C RID: 124
		private string _modulestrwelcomeschool;

		// Token: 0x0400007D RID: 125
		private string _appstr;

		// Token: 0x0400007E RID: 126
		private int _isSys;
	}
}
