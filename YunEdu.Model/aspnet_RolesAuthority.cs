using System;

namespace YunEdu.Model
{
	// Token: 0x02000009 RID: 9
	[Serializable]
	public class aspnet_RolesAuthority
	{
		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x00002770 File Offset: 0x00001770
		// (set) Token: 0x060000D7 RID: 215 RVA: 0x00002767 File Offset: 0x00001767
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

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060000DA RID: 218 RVA: 0x00002781 File Offset: 0x00001781
		// (set) Token: 0x060000D9 RID: 217 RVA: 0x00002778 File Offset: 0x00001778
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

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060000DC RID: 220 RVA: 0x00002792 File Offset: 0x00001792
		// (set) Token: 0x060000DB RID: 219 RVA: 0x00002789 File Offset: 0x00001789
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

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060000DE RID: 222 RVA: 0x000027A3 File Offset: 0x000017A3
		// (set) Token: 0x060000DD RID: 221 RVA: 0x0000279A File Offset: 0x0000179A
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

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060000E0 RID: 224 RVA: 0x000027B4 File Offset: 0x000017B4
		// (set) Token: 0x060000DF RID: 223 RVA: 0x000027AB File Offset: 0x000017AB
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

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x000027C5 File Offset: 0x000017C5
		// (set) Token: 0x060000E1 RID: 225 RVA: 0x000027BC File Offset: 0x000017BC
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

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x000027D6 File Offset: 0x000017D6
		// (set) Token: 0x060000E3 RID: 227 RVA: 0x000027CD File Offset: 0x000017CD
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

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060000E6 RID: 230 RVA: 0x000027E7 File Offset: 0x000017E7
		// (set) Token: 0x060000E5 RID: 229 RVA: 0x000027DE File Offset: 0x000017DE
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

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060000E8 RID: 232 RVA: 0x000027F8 File Offset: 0x000017F8
		// (set) Token: 0x060000E7 RID: 231 RVA: 0x000027EF File Offset: 0x000017EF
		public string ModuleStrWelcome
		{
			get
			{
				return this._ModuleStrWelcome;
			}
			set
			{
				this._ModuleStrWelcome = value;
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060000EA RID: 234 RVA: 0x00002809 File Offset: 0x00001809
		// (set) Token: 0x060000E9 RID: 233 RVA: 0x00002800 File Offset: 0x00001800
		public string ModuleStrWelcomeSchool
		{
			get
			{
				return this._ModuleStrWelcomeSchool;
			}
			set
			{
				this._ModuleStrWelcomeSchool = value;
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060000EC RID: 236 RVA: 0x0000281A File Offset: 0x0000181A
		// (set) Token: 0x060000EB RID: 235 RVA: 0x00002811 File Offset: 0x00001811
		public string AppStr
		{
			get
			{
				return this._AppStr;
			}
			set
			{
				this._AppStr = value;
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060000EE RID: 238 RVA: 0x0000282B File Offset: 0x0000182B
		// (set) Token: 0x060000ED RID: 237 RVA: 0x00002822 File Offset: 0x00001822
		public string MobileStr
		{
			get
			{
				return this._MobileStr;
			}
			set
			{
				this._MobileStr = value;
			}
		}

		// Token: 0x04000068 RID: 104
		private Guid _appid;

		// Token: 0x04000069 RID: 105
		private Guid _roleid;

		// Token: 0x0400006A RID: 106
		private string _modulestr;

		// Token: 0x0400006B RID: 107
		private DateTime? _lasteditdate;

		// Token: 0x0400006C RID: 108
		private Guid _lasteditby;

		// Token: 0x0400006D RID: 109
		private int _ColumnID;

		// Token: 0x0400006E RID: 110
		private string _ColumnPath;

		// Token: 0x0400006F RID: 111
		private int _ColumnDepth;

		// Token: 0x04000070 RID: 112
		private string _ModuleStrWelcome;

		// Token: 0x04000071 RID: 113
		private string _ModuleStrWelcomeSchool;

		// Token: 0x04000072 RID: 114
		private string _AppStr;

		// Token: 0x04000073 RID: 115
		private string _MobileStr;
	}
}
