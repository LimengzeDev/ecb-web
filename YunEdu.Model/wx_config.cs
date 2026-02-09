using System;

namespace YunEdu.Model
{
	// Token: 0x020000A2 RID: 162
	[Serializable]
	public class wx_config
	{
		// Token: 0x1700090F RID: 2319
		// (get) Token: 0x060012BF RID: 4799 RVA: 0x0000C096 File Offset: 0x0000B096
		// (set) Token: 0x060012BE RID: 4798 RVA: 0x0000C08D File Offset: 0x0000B08D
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

		// Token: 0x17000910 RID: 2320
		// (get) Token: 0x060012C1 RID: 4801 RVA: 0x0000C0A7 File Offset: 0x0000B0A7
		// (set) Token: 0x060012C0 RID: 4800 RVA: 0x0000C09E File Offset: 0x0000B09E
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

		// Token: 0x17000911 RID: 2321
		// (get) Token: 0x060012C3 RID: 4803 RVA: 0x0000C0B8 File Offset: 0x0000B0B8
		// (set) Token: 0x060012C2 RID: 4802 RVA: 0x0000C0AF File Offset: 0x0000B0AF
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

		// Token: 0x17000912 RID: 2322
		// (get) Token: 0x060012C5 RID: 4805 RVA: 0x0000C0C9 File Offset: 0x0000B0C9
		// (set) Token: 0x060012C4 RID: 4804 RVA: 0x0000C0C0 File Offset: 0x0000B0C0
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

		// Token: 0x17000913 RID: 2323
		// (get) Token: 0x060012C7 RID: 4807 RVA: 0x0000C0DA File Offset: 0x0000B0DA
		// (set) Token: 0x060012C6 RID: 4806 RVA: 0x0000C0D1 File Offset: 0x0000B0D1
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

		// Token: 0x17000914 RID: 2324
		// (get) Token: 0x060012C9 RID: 4809 RVA: 0x0000C0EB File Offset: 0x0000B0EB
		// (set) Token: 0x060012C8 RID: 4808 RVA: 0x0000C0E2 File Offset: 0x0000B0E2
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

		// Token: 0x17000915 RID: 2325
		// (get) Token: 0x060012CB RID: 4811 RVA: 0x0000C0FC File Offset: 0x0000B0FC
		// (set) Token: 0x060012CA RID: 4810 RVA: 0x0000C0F3 File Offset: 0x0000B0F3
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

		// Token: 0x17000916 RID: 2326
		// (get) Token: 0x060012CD RID: 4813 RVA: 0x0000C10D File Offset: 0x0000B10D
		// (set) Token: 0x060012CC RID: 4812 RVA: 0x0000C104 File Offset: 0x0000B104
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

		// Token: 0x17000917 RID: 2327
		// (get) Token: 0x060012CF RID: 4815 RVA: 0x0000C11E File Offset: 0x0000B11E
		// (set) Token: 0x060012CE RID: 4814 RVA: 0x0000C115 File Offset: 0x0000B115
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

		// Token: 0x04000926 RID: 2342
		private Guid _configid;

		// Token: 0x04000927 RID: 2343
		private string _configname;

		// Token: 0x04000928 RID: 2344
		private string _domainname;

		// Token: 0x04000929 RID: 2345
		private string _corpid;

		// Token: 0x0400092A RID: 2346
		private string _secret;

		// Token: 0x0400092B RID: 2347
		private bool _isenabled;

		// Token: 0x0400092C RID: 2348
		private string _indate;

		// Token: 0x0400092D RID: 2349
		private int? _columnid;

		// Token: 0x0400092E RID: 2350
		private string _columnpath;
	}
}
