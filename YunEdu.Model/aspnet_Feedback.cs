using System;

namespace YunEdu.Model
{
	// Token: 0x02000006 RID: 6
	[Serializable]
	public class aspnet_Feedback
	{
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000059 RID: 89 RVA: 0x0000233A File Offset: 0x0000133A
		// (set) Token: 0x06000058 RID: 88 RVA: 0x00002331 File Offset: 0x00001331
		public Guid id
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

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600005B RID: 91 RVA: 0x0000234B File Offset: 0x0000134B
		// (set) Token: 0x0600005A RID: 90 RVA: 0x00002342 File Offset: 0x00001342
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

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600005D RID: 93 RVA: 0x0000235C File Offset: 0x0000135C
		// (set) Token: 0x0600005C RID: 92 RVA: 0x00002353 File Offset: 0x00001353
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

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600005F RID: 95 RVA: 0x0000236D File Offset: 0x0000136D
		// (set) Token: 0x0600005E RID: 94 RVA: 0x00002364 File Offset: 0x00001364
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

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000061 RID: 97 RVA: 0x0000237E File Offset: 0x0000137E
		// (set) Token: 0x06000060 RID: 96 RVA: 0x00002375 File Offset: 0x00001375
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

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000063 RID: 99 RVA: 0x0000238F File Offset: 0x0000138F
		// (set) Token: 0x06000062 RID: 98 RVA: 0x00002386 File Offset: 0x00001386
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

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000065 RID: 101 RVA: 0x000023A0 File Offset: 0x000013A0
		// (set) Token: 0x06000064 RID: 100 RVA: 0x00002397 File Offset: 0x00001397
		public string Content
		{
			get
			{
				return this._content;
			}
			set
			{
				this._content = value;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000067 RID: 103 RVA: 0x000023B1 File Offset: 0x000013B1
		// (set) Token: 0x06000066 RID: 102 RVA: 0x000023A8 File Offset: 0x000013A8
		public string MobilePhone
		{
			get
			{
				return this._mobilephone;
			}
			set
			{
				this._mobilephone = value;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000069 RID: 105 RVA: 0x000023C2 File Offset: 0x000013C2
		// (set) Token: 0x06000068 RID: 104 RVA: 0x000023B9 File Offset: 0x000013B9
		public string QQ
		{
			get
			{
				return this._qq;
			}
			set
			{
				this._qq = value;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600006B RID: 107 RVA: 0x000023D3 File Offset: 0x000013D3
		// (set) Token: 0x0600006A RID: 106 RVA: 0x000023CA File Offset: 0x000013CA
		public string Eamil
		{
			get
			{
				return this._eamil;
			}
			set
			{
				this._eamil = value;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600006D RID: 109 RVA: 0x000023E4 File Offset: 0x000013E4
		// (set) Token: 0x0600006C RID: 108 RVA: 0x000023DB File Offset: 0x000013DB
		public DateTime PostDate
		{
			get
			{
				return this._postdate;
			}
			set
			{
				this._postdate = value;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600006F RID: 111 RVA: 0x000023F5 File Offset: 0x000013F5
		// (set) Token: 0x0600006E RID: 110 RVA: 0x000023EC File Offset: 0x000013EC
		public string ReplyContent
		{
			get
			{
				return this._replycontent;
			}
			set
			{
				this._replycontent = value;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000071 RID: 113 RVA: 0x00002406 File Offset: 0x00001406
		// (set) Token: 0x06000070 RID: 112 RVA: 0x000023FD File Offset: 0x000013FD
		public Guid ReplyUserId
		{
			get
			{
				return this._replyuserid;
			}
			set
			{
				this._replyuserid = value;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00002417 File Offset: 0x00001417
		// (set) Token: 0x06000072 RID: 114 RVA: 0x0000240E File Offset: 0x0000140E
		public string ReplyUserCName
		{
			get
			{
				return this._replyusercname;
			}
			set
			{
				this._replyusercname = value;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000075 RID: 117 RVA: 0x00002428 File Offset: 0x00001428
		// (set) Token: 0x06000074 RID: 116 RVA: 0x0000241F File Offset: 0x0000141F
		public DateTime? ReplyDate
		{
			get
			{
				return this._replydate;
			}
			set
			{
				this._replydate = value;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000077 RID: 119 RVA: 0x00002439 File Offset: 0x00001439
		// (set) Token: 0x06000076 RID: 118 RVA: 0x00002430 File Offset: 0x00001430
		public int status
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

		// Token: 0x0400002A RID: 42
		private Guid _id;

		// Token: 0x0400002B RID: 43
		private Guid _appid;

		// Token: 0x0400002C RID: 44
		private Guid _userid;

		// Token: 0x0400002D RID: 45
		private string _usercname;

		// Token: 0x0400002E RID: 46
		private int? _columnid;

		// Token: 0x0400002F RID: 47
		private string _columnpath;

		// Token: 0x04000030 RID: 48
		private string _content;

		// Token: 0x04000031 RID: 49
		private string _mobilephone;

		// Token: 0x04000032 RID: 50
		private string _qq;

		// Token: 0x04000033 RID: 51
		private string _eamil;

		// Token: 0x04000034 RID: 52
		private DateTime _postdate;

		// Token: 0x04000035 RID: 53
		private string _replycontent;

		// Token: 0x04000036 RID: 54
		private Guid _replyuserid;

		// Token: 0x04000037 RID: 55
		private string _replyusercname;

		// Token: 0x04000038 RID: 56
		private DateTime? _replydate;

		// Token: 0x04000039 RID: 57
		private int _status;
	}
}
