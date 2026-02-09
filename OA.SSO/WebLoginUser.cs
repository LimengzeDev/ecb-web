using System;

namespace OA.SSO
{
	// Token: 0x02000006 RID: 6
	public class WebLoginUser
	{
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600001F RID: 31 RVA: 0x00002E9F File Offset: 0x0000109F
		// (set) Token: 0x0600001E RID: 30 RVA: 0x00002E96 File Offset: 0x00001096
		public int OnlineID
		{
			get
			{
				return this._onlineid;
			}
			set
			{
				this._onlineid = value;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000021 RID: 33 RVA: 0x00002EB0 File Offset: 0x000010B0
		// (set) Token: 0x06000020 RID: 32 RVA: 0x00002EA7 File Offset: 0x000010A7
		public Guid UserID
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

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000023 RID: 35 RVA: 0x00002EC1 File Offset: 0x000010C1
		// (set) Token: 0x06000022 RID: 34 RVA: 0x00002EB8 File Offset: 0x000010B8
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

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000025 RID: 37 RVA: 0x00002ED2 File Offset: 0x000010D2
		// (set) Token: 0x06000024 RID: 36 RVA: 0x00002EC9 File Offset: 0x000010C9
		public string Ticket
		{
			get
			{
				return this._ticket;
			}
			set
			{
				this._ticket = value;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000027 RID: 39 RVA: 0x00002EE3 File Offset: 0x000010E3
		// (set) Token: 0x06000026 RID: 38 RVA: 0x00002EDA File Offset: 0x000010DA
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

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000029 RID: 41 RVA: 0x00002EF4 File Offset: 0x000010F4
		// (set) Token: 0x06000028 RID: 40 RVA: 0x00002EEB File Offset: 0x000010EB
		public string Email
		{
			get
			{
				return this._email;
			}
			set
			{
				this._email = value;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600002B RID: 43 RVA: 0x00002F05 File Offset: 0x00001105
		// (set) Token: 0x0600002A RID: 42 RVA: 0x00002EFC File Offset: 0x000010FC
		public string CnName
		{
			get
			{
				return this._cnname;
			}
			set
			{
				this._cnname = value;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600002D RID: 45 RVA: 0x00002F16 File Offset: 0x00001116
		// (set) Token: 0x0600002C RID: 44 RVA: 0x00002F0D File Offset: 0x0000110D
		public DateTime? LoginTime
		{
			get
			{
				return this._logintime;
			}
			set
			{
				this._logintime = value;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600002F RID: 47 RVA: 0x00002F27 File Offset: 0x00001127
		// (set) Token: 0x0600002E RID: 46 RVA: 0x00002F1E File Offset: 0x0000111E
		public DateTime? RefreshTime
		{
			get
			{
				return this._refreshtime;
			}
			set
			{
				this._refreshtime = value;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000031 RID: 49 RVA: 0x00002F38 File Offset: 0x00001138
		// (set) Token: 0x06000030 RID: 48 RVA: 0x00002F2F File Offset: 0x0000112F
		public string UserFrom
		{
			get
			{
				return this._userfrom;
			}
			set
			{
				this._userfrom = value;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000033 RID: 51 RVA: 0x00002F49 File Offset: 0x00001149
		// (set) Token: 0x06000032 RID: 50 RVA: 0x00002F40 File Offset: 0x00001140
		public string LoginIP
		{
			get
			{
				return this._loginip;
			}
			set
			{
				this._loginip = value;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000035 RID: 53 RVA: 0x00002F5A File Offset: 0x0000115A
		// (set) Token: 0x06000034 RID: 52 RVA: 0x00002F51 File Offset: 0x00001151
		public bool IsValidate
		{
			get
			{
				return this._isvalidate;
			}
			set
			{
				this._isvalidate = value;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000037 RID: 55 RVA: 0x00002F6B File Offset: 0x0000116B
		// (set) Token: 0x06000036 RID: 54 RVA: 0x00002F62 File Offset: 0x00001162
		public int ColumnID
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

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000039 RID: 57 RVA: 0x00002F7C File Offset: 0x0000117C
		// (set) Token: 0x06000038 RID: 56 RVA: 0x00002F73 File Offset: 0x00001173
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

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600003B RID: 59 RVA: 0x00002F8D File Offset: 0x0000118D
		// (set) Token: 0x0600003A RID: 58 RVA: 0x00002F84 File Offset: 0x00001184
		public string TName
		{
			get
			{
				return this._tname;
			}
			set
			{
				this._tname = value;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600003D RID: 61 RVA: 0x00002F9E File Offset: 0x0000119E
		// (set) Token: 0x0600003C RID: 60 RVA: 0x00002F95 File Offset: 0x00001195
		public string Sex
		{
			get
			{
				return this._sex;
			}
			set
			{
				this._sex = value;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600003F RID: 63 RVA: 0x00002FAF File Offset: 0x000011AF
		// (set) Token: 0x0600003E RID: 62 RVA: 0x00002FA6 File Offset: 0x000011A6
		public string Birthday
		{
			get
			{
				return this._birthday;
			}
			set
			{
				this._birthday = value;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000041 RID: 65 RVA: 0x00002FC0 File Offset: 0x000011C0
		// (set) Token: 0x06000040 RID: 64 RVA: 0x00002FB7 File Offset: 0x000011B7
		public string UserPhoto
		{
			get
			{
				return this._userphoto;
			}
			set
			{
				this._userphoto = value;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000043 RID: 67 RVA: 0x00002FD1 File Offset: 0x000011D1
		// (set) Token: 0x06000042 RID: 66 RVA: 0x00002FC8 File Offset: 0x000011C8
		public string IdCard
		{
			get
			{
				return this._idcard;
			}
			set
			{
				this._idcard = value;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000045 RID: 69 RVA: 0x00002FE2 File Offset: 0x000011E2
		// (set) Token: 0x06000044 RID: 68 RVA: 0x00002FD9 File Offset: 0x000011D9
		public string Telephone
		{
			get
			{
				return this._telephone;
			}
			set
			{
				this._telephone = value;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00002FF3 File Offset: 0x000011F3
		// (set) Token: 0x06000046 RID: 70 RVA: 0x00002FEA File Offset: 0x000011EA
		public string TeachingSubject
		{
			get
			{
				return this._teachingsubject;
			}
			set
			{
				this._teachingsubject = value;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000049 RID: 73 RVA: 0x00003004 File Offset: 0x00001204
		// (set) Token: 0x06000048 RID: 72 RVA: 0x00002FFB File Offset: 0x000011FB
		public string XueDuan
		{
			get
			{
				return this._xueduan;
			}
			set
			{
				this._xueduan = value;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600004B RID: 75 RVA: 0x00003015 File Offset: 0x00001215
		// (set) Token: 0x0600004A RID: 74 RVA: 0x0000300C File Offset: 0x0000120C
		public string ServerType
		{
			get
			{
				return this._servertype;
			}
			set
			{
				this._servertype = value;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600004C RID: 76 RVA: 0x0000301D File Offset: 0x0000121D
		// (set) Token: 0x0600004D RID: 77 RVA: 0x00003025 File Offset: 0x00001225
		public string resultStr { get; set; }

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600004E RID: 78 RVA: 0x0000302E File Offset: 0x0000122E
		// (set) Token: 0x0600004F RID: 79 RVA: 0x00003036 File Offset: 0x00001236
		public string UniqueId { get; set; }

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000050 RID: 80 RVA: 0x0000303F File Offset: 0x0000123F
		// (set) Token: 0x06000051 RID: 81 RVA: 0x00003047 File Offset: 0x00001247
		public string Token { get; set; }

		// Token: 0x0400000E RID: 14
		private int _onlineid;

		// Token: 0x0400000F RID: 15
		private Guid _userid;

		// Token: 0x04000010 RID: 16
		private string _username;

		// Token: 0x04000011 RID: 17
		private string _ticket;

		// Token: 0x04000012 RID: 18
		private string _rolename;

		// Token: 0x04000013 RID: 19
		private string _email;

		// Token: 0x04000014 RID: 20
		private string _cnname;

		// Token: 0x04000015 RID: 21
		private DateTime? _logintime = new DateTime?(DateTime.Now);

		// Token: 0x04000016 RID: 22
		private DateTime? _refreshtime = new DateTime?(DateTime.Now);

		// Token: 0x04000017 RID: 23
		private string _userfrom;

		// Token: 0x04000018 RID: 24
		private string _loginip;

		// Token: 0x04000019 RID: 25
		private bool _isvalidate;

		// Token: 0x0400001A RID: 26
		private string _tname;

		// Token: 0x0400001B RID: 27
		private int _columnid;

		// Token: 0x0400001C RID: 28
		private string _columnpath;

		// Token: 0x0400001D RID: 29
		private string _sex;

		// Token: 0x0400001E RID: 30
		private string _birthday;

		// Token: 0x0400001F RID: 31
		private string _userphoto;

		// Token: 0x04000020 RID: 32
		private string _idcard;

		// Token: 0x04000021 RID: 33
		private string _telephone;

		// Token: 0x04000022 RID: 34
		private string _teachingsubject;

		// Token: 0x04000023 RID: 35
		private string _xueduan;

		// Token: 0x04000024 RID: 36
		private string _servertype;
	}
}
