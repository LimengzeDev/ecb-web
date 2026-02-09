using System;

namespace YunEdu.Weixin.Entities.Model
{
	// Token: 0x02000022 RID: 34
	[Serializable]
	internal class WX_Users
	{
		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000CF RID: 207 RVA: 0x000055CB File Offset: 0x000037CB
		// (set) Token: 0x060000CE RID: 206 RVA: 0x000055C2 File Offset: 0x000037C2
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

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x000055DC File Offset: 0x000037DC
		// (set) Token: 0x060000D0 RID: 208 RVA: 0x000055D3 File Offset: 0x000037D3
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

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x000055ED File Offset: 0x000037ED
		// (set) Token: 0x060000D2 RID: 210 RVA: 0x000055E4 File Offset: 0x000037E4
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

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x000055FE File Offset: 0x000037FE
		// (set) Token: 0x060000D4 RID: 212 RVA: 0x000055F5 File Offset: 0x000037F5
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

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x0000560F File Offset: 0x0000380F
		// (set) Token: 0x060000D6 RID: 214 RVA: 0x00005606 File Offset: 0x00003806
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

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x00005620 File Offset: 0x00003820
		// (set) Token: 0x060000D8 RID: 216 RVA: 0x00005617 File Offset: 0x00003817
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

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000DB RID: 219 RVA: 0x00005631 File Offset: 0x00003831
		// (set) Token: 0x060000DA RID: 218 RVA: 0x00005628 File Offset: 0x00003828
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

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000DD RID: 221 RVA: 0x00005642 File Offset: 0x00003842
		// (set) Token: 0x060000DC RID: 220 RVA: 0x00005639 File Offset: 0x00003839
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

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000DF RID: 223 RVA: 0x00005653 File Offset: 0x00003853
		// (set) Token: 0x060000DE RID: 222 RVA: 0x0000564A File Offset: 0x0000384A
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

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x00005664 File Offset: 0x00003864
		// (set) Token: 0x060000E0 RID: 224 RVA: 0x0000565B File Offset: 0x0000385B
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

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x00005675 File Offset: 0x00003875
		// (set) Token: 0x060000E2 RID: 226 RVA: 0x0000566C File Offset: 0x0000386C
		public string RoleLevel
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

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x00005686 File Offset: 0x00003886
		// (set) Token: 0x060000E4 RID: 228 RVA: 0x0000567D File Offset: 0x0000387D
		public string Department
		{
			get
			{
				return this._department;
			}
			set
			{
				this._department = value;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x00005697 File Offset: 0x00003897
		// (set) Token: 0x060000E6 RID: 230 RVA: 0x0000568E File Offset: 0x0000388E
		public Guid CorpConfigId
		{
			get
			{
				return this._corpconfigid;
			}
			set
			{
				this._corpconfigid = value;
			}
		}

		// Token: 0x04000138 RID: 312
		private Guid _id;

		// Token: 0x04000139 RID: 313
		private string _username;

		// Token: 0x0400013A RID: 314
		private string _usercname;

		// Token: 0x0400013B RID: 315
		private Guid _userid;

		// Token: 0x0400013C RID: 316
		private int? _columnid;

		// Token: 0x0400013D RID: 317
		private string _columnpath;

		// Token: 0x0400013E RID: 318
		private string _mobile;

		// Token: 0x0400013F RID: 319
		private string _weixinid;

		// Token: 0x04000140 RID: 320
		private string _avatar;

		// Token: 0x04000141 RID: 321
		private string _status;

		// Token: 0x04000142 RID: 322
		private string _rolelevel;

		// Token: 0x04000143 RID: 323
		private string _department;

		// Token: 0x04000144 RID: 324
		private Guid _corpconfigid;
	}
}
