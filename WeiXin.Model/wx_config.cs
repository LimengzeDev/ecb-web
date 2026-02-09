using System;

namespace WeiXin.Model
{
	// Token: 0x02000006 RID: 6
	[Serializable]
	public class wx_config
	{
		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600006B RID: 107 RVA: 0x000023D3 File Offset: 0x000005D3
		// (set) Token: 0x0600006A RID: 106 RVA: 0x000023CA File Offset: 0x000005CA
		public Guid ConfigId
		{
			get
			{
				return this._configid;
			}
			set
			{
				this._configid = value;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600006D RID: 109 RVA: 0x000023E4 File Offset: 0x000005E4
		// (set) Token: 0x0600006C RID: 108 RVA: 0x000023DB File Offset: 0x000005DB
		public string ConfigName
		{
			get
			{
				return this._configname;
			}
			set
			{
				this._configname = value;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600006F RID: 111 RVA: 0x000023F5 File Offset: 0x000005F5
		// (set) Token: 0x0600006E RID: 110 RVA: 0x000023EC File Offset: 0x000005EC
		public string DomainName
		{
			get
			{
				return this._domainname;
			}
			set
			{
				this._domainname = value;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000071 RID: 113 RVA: 0x00002406 File Offset: 0x00000606
		// (set) Token: 0x06000070 RID: 112 RVA: 0x000023FD File Offset: 0x000005FD
		public string CorpID
		{
			get
			{
				return this._corpid;
			}
			set
			{
				this._corpid = value;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00002417 File Offset: 0x00000617
		// (set) Token: 0x06000072 RID: 114 RVA: 0x0000240E File Offset: 0x0000060E
		public string Secret
		{
			get
			{
				return this._secret;
			}
			set
			{
				this._secret = value;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000075 RID: 117 RVA: 0x00002428 File Offset: 0x00000628
		// (set) Token: 0x06000074 RID: 116 RVA: 0x0000241F File Offset: 0x0000061F
		public bool IsEnabled
		{
			get
			{
				return this._isenabled;
			}
			set
			{
				this._isenabled = value;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000077 RID: 119 RVA: 0x00002439 File Offset: 0x00000639
		// (set) Token: 0x06000076 RID: 118 RVA: 0x00002430 File Offset: 0x00000630
		public string Indate
		{
			get
			{
				return this._indate;
			}
			set
			{
				this._indate = value;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000079 RID: 121 RVA: 0x0000244A File Offset: 0x0000064A
		// (set) Token: 0x06000078 RID: 120 RVA: 0x00002441 File Offset: 0x00000641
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

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600007B RID: 123 RVA: 0x0000245B File Offset: 0x0000065B
		// (set) Token: 0x0600007A RID: 122 RVA: 0x00002452 File Offset: 0x00000652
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

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600007D RID: 125 RVA: 0x0000246C File Offset: 0x0000066C
		// (set) Token: 0x0600007C RID: 124 RVA: 0x00002463 File Offset: 0x00000663
		public string CorpToken
		{
			get
			{
				return this._corptoken;
			}
			set
			{
				this._corptoken = value;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600007F RID: 127 RVA: 0x0000247D File Offset: 0x0000067D
		// (set) Token: 0x0600007E RID: 126 RVA: 0x00002474 File Offset: 0x00000674
		public string EncodingAESKey
		{
			get
			{
				return this._encodingaeskey;
			}
			set
			{
				this._encodingaeskey = value;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000080 RID: 128 RVA: 0x00002485 File Offset: 0x00000685
		// (set) Token: 0x06000081 RID: 129 RVA: 0x0000248D File Offset: 0x0000068D
		public DateTime UserdTimeLimit { get; set; }

		// Token: 0x04000033 RID: 51
		private Guid _configid;

		// Token: 0x04000034 RID: 52
		private string _configname;

		// Token: 0x04000035 RID: 53
		private string _domainname;

		// Token: 0x04000036 RID: 54
		private string _corpid;

		// Token: 0x04000037 RID: 55
		private string _secret;

		// Token: 0x04000038 RID: 56
		private bool _isenabled;

		// Token: 0x04000039 RID: 57
		private string _indate;

		// Token: 0x0400003A RID: 58
		private int? _columnid;

		// Token: 0x0400003B RID: 59
		private string _columnpath;

		// Token: 0x0400003C RID: 60
		private string _corptoken;

		// Token: 0x0400003D RID: 61
		private string _encodingaeskey;
	}
}
