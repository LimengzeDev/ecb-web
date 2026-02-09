using System;

namespace WeiXin.Model
{
	// Token: 0x02000008 RID: 8
	[Serializable]
	public class WX_Users
	{
		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000091 RID: 145 RVA: 0x00002515 File Offset: 0x00000715
		// (set) Token: 0x06000090 RID: 144 RVA: 0x0000250C File Offset: 0x0000070C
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

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000093 RID: 147 RVA: 0x00002526 File Offset: 0x00000726
		// (set) Token: 0x06000092 RID: 146 RVA: 0x0000251D File Offset: 0x0000071D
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

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000095 RID: 149 RVA: 0x00002537 File Offset: 0x00000737
		// (set) Token: 0x06000094 RID: 148 RVA: 0x0000252E File Offset: 0x0000072E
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

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000097 RID: 151 RVA: 0x00002548 File Offset: 0x00000748
		// (set) Token: 0x06000096 RID: 150 RVA: 0x0000253F File Offset: 0x0000073F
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

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000099 RID: 153 RVA: 0x00002559 File Offset: 0x00000759
		// (set) Token: 0x06000098 RID: 152 RVA: 0x00002550 File Offset: 0x00000750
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

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600009B RID: 155 RVA: 0x0000256A File Offset: 0x0000076A
		// (set) Token: 0x0600009A RID: 154 RVA: 0x00002561 File Offset: 0x00000761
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

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600009D RID: 157 RVA: 0x0000257B File Offset: 0x0000077B
		// (set) Token: 0x0600009C RID: 156 RVA: 0x00002572 File Offset: 0x00000772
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

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600009F RID: 159 RVA: 0x0000258C File Offset: 0x0000078C
		// (set) Token: 0x0600009E RID: 158 RVA: 0x00002583 File Offset: 0x00000783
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

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x0000259D File Offset: 0x0000079D
		// (set) Token: 0x060000A0 RID: 160 RVA: 0x00002594 File Offset: 0x00000794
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

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x000025AE File Offset: 0x000007AE
		// (set) Token: 0x060000A2 RID: 162 RVA: 0x000025A5 File Offset: 0x000007A5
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

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x000025BF File Offset: 0x000007BF
		// (set) Token: 0x060000A4 RID: 164 RVA: 0x000025B6 File Offset: 0x000007B6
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

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x000025D0 File Offset: 0x000007D0
		// (set) Token: 0x060000A6 RID: 166 RVA: 0x000025C7 File Offset: 0x000007C7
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

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x000025E1 File Offset: 0x000007E1
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x000025D8 File Offset: 0x000007D8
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

		// Token: 0x04000045 RID: 69
		private Guid _id;

		// Token: 0x04000046 RID: 70
		private string _username;

		// Token: 0x04000047 RID: 71
		private string _usercname;

		// Token: 0x04000048 RID: 72
		private Guid _userid;

		// Token: 0x04000049 RID: 73
		private int? _columnid;

		// Token: 0x0400004A RID: 74
		private string _columnpath;

		// Token: 0x0400004B RID: 75
		private string _mobile;

		// Token: 0x0400004C RID: 76
		private string _weixinid;

		// Token: 0x0400004D RID: 77
		private string _avatar;

		// Token: 0x0400004E RID: 78
		private string _status;

		// Token: 0x0400004F RID: 79
		private string _rolelevel;

		// Token: 0x04000050 RID: 80
		private string _department;

		// Token: 0x04000051 RID: 81
		private Guid _corpconfigid;
	}
}
