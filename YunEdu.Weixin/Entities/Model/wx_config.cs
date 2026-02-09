using System;

namespace YunEdu.Weixin.Entities.Model
{
	// Token: 0x02000021 RID: 33
	[Serializable]
	internal class wx_config
	{
		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x000054F7 File Offset: 0x000036F7
		// (set) Token: 0x060000B5 RID: 181 RVA: 0x000054EE File Offset: 0x000036EE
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

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x00005508 File Offset: 0x00003708
		// (set) Token: 0x060000B7 RID: 183 RVA: 0x000054FF File Offset: 0x000036FF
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

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000BA RID: 186 RVA: 0x00005519 File Offset: 0x00003719
		// (set) Token: 0x060000B9 RID: 185 RVA: 0x00005510 File Offset: 0x00003710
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

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000BC RID: 188 RVA: 0x0000552A File Offset: 0x0000372A
		// (set) Token: 0x060000BB RID: 187 RVA: 0x00005521 File Offset: 0x00003721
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

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000BE RID: 190 RVA: 0x0000553B File Offset: 0x0000373B
		// (set) Token: 0x060000BD RID: 189 RVA: 0x00005532 File Offset: 0x00003732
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

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x0000554C File Offset: 0x0000374C
		// (set) Token: 0x060000BF RID: 191 RVA: 0x00005543 File Offset: 0x00003743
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

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x0000555D File Offset: 0x0000375D
		// (set) Token: 0x060000C1 RID: 193 RVA: 0x00005554 File Offset: 0x00003754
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

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x0000556E File Offset: 0x0000376E
		// (set) Token: 0x060000C3 RID: 195 RVA: 0x00005565 File Offset: 0x00003765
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

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x0000557F File Offset: 0x0000377F
		// (set) Token: 0x060000C5 RID: 197 RVA: 0x00005576 File Offset: 0x00003776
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

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x00005590 File Offset: 0x00003790
		// (set) Token: 0x060000C7 RID: 199 RVA: 0x00005587 File Offset: 0x00003787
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

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000CA RID: 202 RVA: 0x000055A1 File Offset: 0x000037A1
		// (set) Token: 0x060000C9 RID: 201 RVA: 0x00005598 File Offset: 0x00003798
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

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000CB RID: 203 RVA: 0x000055A9 File Offset: 0x000037A9
		// (set) Token: 0x060000CC RID: 204 RVA: 0x000055B1 File Offset: 0x000037B1
		public DateTime UserdTimeLimit { get; set; }

		// Token: 0x0400012C RID: 300
		private Guid _configid;

		// Token: 0x0400012D RID: 301
		private string _configname;

		// Token: 0x0400012E RID: 302
		private string _domainname;

		// Token: 0x0400012F RID: 303
		private string _corpid;

		// Token: 0x04000130 RID: 304
		private string _secret;

		// Token: 0x04000131 RID: 305
		private bool _isenabled;

		// Token: 0x04000132 RID: 306
		private string _indate;

		// Token: 0x04000133 RID: 307
		private int? _columnid;

		// Token: 0x04000134 RID: 308
		private string _columnpath;

		// Token: 0x04000135 RID: 309
		private string _corptoken;

		// Token: 0x04000136 RID: 310
		private string _encodingaeskey;
	}
}
