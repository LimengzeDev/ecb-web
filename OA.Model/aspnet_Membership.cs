using System;

namespace OA.Model
{
	// Token: 0x02000003 RID: 3
	[Serializable]
	public class aspnet_Membership
	{
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000E RID: 14 RVA: 0x000020C9 File Offset: 0x000002C9
		// (set) Token: 0x0600000D RID: 13 RVA: 0x000020C0 File Offset: 0x000002C0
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

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000010 RID: 16 RVA: 0x000020DA File Offset: 0x000002DA
		// (set) Token: 0x0600000F RID: 15 RVA: 0x000020D1 File Offset: 0x000002D1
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

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000012 RID: 18 RVA: 0x000020EB File Offset: 0x000002EB
		// (set) Token: 0x06000011 RID: 17 RVA: 0x000020E2 File Offset: 0x000002E2
		public string Password
		{
			get
			{
				return this._password;
			}
			set
			{
				this._password = value;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000014 RID: 20 RVA: 0x000020FC File Offset: 0x000002FC
		// (set) Token: 0x06000013 RID: 19 RVA: 0x000020F3 File Offset: 0x000002F3
		public int PasswordFormat
		{
			get
			{
				return this._passwordformat;
			}
			set
			{
				this._passwordformat = value;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000016 RID: 22 RVA: 0x0000210D File Offset: 0x0000030D
		// (set) Token: 0x06000015 RID: 21 RVA: 0x00002104 File Offset: 0x00000304
		public string PasswordSalt
		{
			get
			{
				return this._passwordsalt;
			}
			set
			{
				this._passwordsalt = value;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000018 RID: 24 RVA: 0x0000211E File Offset: 0x0000031E
		// (set) Token: 0x06000017 RID: 23 RVA: 0x00002115 File Offset: 0x00000315
		public string MobilePIN
		{
			get
			{
				return this._mobilepin;
			}
			set
			{
				this._mobilepin = value;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600001A RID: 26 RVA: 0x0000212F File Offset: 0x0000032F
		// (set) Token: 0x06000019 RID: 25 RVA: 0x00002126 File Offset: 0x00000326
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

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002140 File Offset: 0x00000340
		// (set) Token: 0x0600001B RID: 27 RVA: 0x00002137 File Offset: 0x00000337
		public string LoweredEmail
		{
			get
			{
				return this._loweredemail;
			}
			set
			{
				this._loweredemail = value;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600001E RID: 30 RVA: 0x00002151 File Offset: 0x00000351
		// (set) Token: 0x0600001D RID: 29 RVA: 0x00002148 File Offset: 0x00000348
		public string PasswordQuestion
		{
			get
			{
				return this._passwordquestion;
			}
			set
			{
				this._passwordquestion = value;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002162 File Offset: 0x00000362
		// (set) Token: 0x0600001F RID: 31 RVA: 0x00002159 File Offset: 0x00000359
		public string PasswordAnswer
		{
			get
			{
				return this._passwordanswer;
			}
			set
			{
				this._passwordanswer = value;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00002173 File Offset: 0x00000373
		// (set) Token: 0x06000021 RID: 33 RVA: 0x0000216A File Offset: 0x0000036A
		public bool IsApproved
		{
			get
			{
				return this._isapproved;
			}
			set
			{
				this._isapproved = value;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00002184 File Offset: 0x00000384
		// (set) Token: 0x06000023 RID: 35 RVA: 0x0000217B File Offset: 0x0000037B
		public bool IsLockedOut
		{
			get
			{
				return this._islockedout;
			}
			set
			{
				this._islockedout = value;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000026 RID: 38 RVA: 0x00002195 File Offset: 0x00000395
		// (set) Token: 0x06000025 RID: 37 RVA: 0x0000218C File Offset: 0x0000038C
		public DateTime CreateDate
		{
			get
			{
				return this._createdate;
			}
			set
			{
				this._createdate = value;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000028 RID: 40 RVA: 0x000021A6 File Offset: 0x000003A6
		// (set) Token: 0x06000027 RID: 39 RVA: 0x0000219D File Offset: 0x0000039D
		public DateTime LastLoginDate
		{
			get
			{
				return this._lastlogindate;
			}
			set
			{
				this._lastlogindate = value;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600002A RID: 42 RVA: 0x000021B7 File Offset: 0x000003B7
		// (set) Token: 0x06000029 RID: 41 RVA: 0x000021AE File Offset: 0x000003AE
		public DateTime LastPasswordChangedDate
		{
			get
			{
				return this._lastpasswordchangeddate;
			}
			set
			{
				this._lastpasswordchangeddate = value;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600002C RID: 44 RVA: 0x000021C8 File Offset: 0x000003C8
		// (set) Token: 0x0600002B RID: 43 RVA: 0x000021BF File Offset: 0x000003BF
		public DateTime LastLockoutDate
		{
			get
			{
				return this._lastlockoutdate;
			}
			set
			{
				this._lastlockoutdate = value;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600002E RID: 46 RVA: 0x000021D9 File Offset: 0x000003D9
		// (set) Token: 0x0600002D RID: 45 RVA: 0x000021D0 File Offset: 0x000003D0
		public int FailedPasswordAttemptCount
		{
			get
			{
				return this._failedpasswordattemptcount;
			}
			set
			{
				this._failedpasswordattemptcount = value;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000030 RID: 48 RVA: 0x000021EA File Offset: 0x000003EA
		// (set) Token: 0x0600002F RID: 47 RVA: 0x000021E1 File Offset: 0x000003E1
		public DateTime FailedPasswordAttemptWindowStart
		{
			get
			{
				return this._failedpasswordattemptwindowstart;
			}
			set
			{
				this._failedpasswordattemptwindowstart = value;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000032 RID: 50 RVA: 0x000021FB File Offset: 0x000003FB
		// (set) Token: 0x06000031 RID: 49 RVA: 0x000021F2 File Offset: 0x000003F2
		public int FailedPasswordAnswerAttemptCount
		{
			get
			{
				return this._failedpasswordanswerattemptcount;
			}
			set
			{
				this._failedpasswordanswerattemptcount = value;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000034 RID: 52 RVA: 0x0000220C File Offset: 0x0000040C
		// (set) Token: 0x06000033 RID: 51 RVA: 0x00002203 File Offset: 0x00000403
		public DateTime FailedPasswordAnswerAttemptWindowStart
		{
			get
			{
				return this._failedpasswordanswerattemptwindowstart;
			}
			set
			{
				this._failedpasswordanswerattemptwindowstart = value;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000036 RID: 54 RVA: 0x0000221D File Offset: 0x0000041D
		// (set) Token: 0x06000035 RID: 53 RVA: 0x00002214 File Offset: 0x00000414
		public string Comment
		{
			get
			{
				return this._comment;
			}
			set
			{
				this._comment = value;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000038 RID: 56 RVA: 0x0000222E File Offset: 0x0000042E
		// (set) Token: 0x06000037 RID: 55 RVA: 0x00002225 File Offset: 0x00000425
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

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600003A RID: 58 RVA: 0x0000223F File Offset: 0x0000043F
		// (set) Token: 0x06000039 RID: 57 RVA: 0x00002236 File Offset: 0x00000436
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

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600003B RID: 59 RVA: 0x00002247 File Offset: 0x00000447
		// (set) Token: 0x0600003C RID: 60 RVA: 0x0000224F File Offset: 0x0000044F
		public string MobilePhone
		{
			get
			{
				return this._mobilePhone;
			}
			set
			{
				this._mobilePhone = value;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600003D RID: 61 RVA: 0x00002258 File Offset: 0x00000458
		// (set) Token: 0x0600003E RID: 62 RVA: 0x00002260 File Offset: 0x00000460
		public string DPassword
		{
			get
			{
				return this._dPassword;
			}
			set
			{
				this._dPassword = value;
			}
		}

		// Token: 0x04000006 RID: 6
		private Guid _applicationid;

		// Token: 0x04000007 RID: 7
		private Guid _userid;

		// Token: 0x04000008 RID: 8
		private string _password;

		// Token: 0x04000009 RID: 9
		private int _passwordformat;

		// Token: 0x0400000A RID: 10
		private string _passwordsalt;

		// Token: 0x0400000B RID: 11
		private string _mobilepin;

		// Token: 0x0400000C RID: 12
		private string _email;

		// Token: 0x0400000D RID: 13
		private string _loweredemail;

		// Token: 0x0400000E RID: 14
		private string _passwordquestion;

		// Token: 0x0400000F RID: 15
		private string _passwordanswer;

		// Token: 0x04000010 RID: 16
		private bool _isapproved;

		// Token: 0x04000011 RID: 17
		private bool _islockedout;

		// Token: 0x04000012 RID: 18
		private DateTime _createdate;

		// Token: 0x04000013 RID: 19
		private DateTime _lastlogindate;

		// Token: 0x04000014 RID: 20
		private DateTime _lastpasswordchangeddate;

		// Token: 0x04000015 RID: 21
		private DateTime _lastlockoutdate;

		// Token: 0x04000016 RID: 22
		private int _failedpasswordattemptcount;

		// Token: 0x04000017 RID: 23
		private DateTime _failedpasswordattemptwindowstart;

		// Token: 0x04000018 RID: 24
		private int _failedpasswordanswerattemptcount;

		// Token: 0x04000019 RID: 25
		private DateTime _failedpasswordanswerattemptwindowstart;

		// Token: 0x0400001A RID: 26
		private string _comment;

		// Token: 0x0400001B RID: 27
		private int _columnid;

		// Token: 0x0400001C RID: 28
		private string _columnpath;

		// Token: 0x0400001D RID: 29
		private string _mobilePhone;

		// Token: 0x0400001E RID: 30
		private string _dPassword;
	}
}
