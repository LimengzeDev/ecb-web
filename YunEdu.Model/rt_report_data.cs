using System;

namespace YunEdu.Model
{
	// Token: 0x02000065 RID: 101
	[Serializable]
	public class rt_report_data
	{
		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x06000B6E RID: 2926 RVA: 0x0000816D File Offset: 0x0000716D
		// (set) Token: 0x06000B6D RID: 2925 RVA: 0x00008164 File Offset: 0x00007164
		public Guid ID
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

		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x06000B70 RID: 2928 RVA: 0x0000817E File Offset: 0x0000717E
		// (set) Token: 0x06000B6F RID: 2927 RVA: 0x00008175 File Offset: 0x00007175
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

		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x06000B72 RID: 2930 RVA: 0x0000818F File Offset: 0x0000718F
		// (set) Token: 0x06000B71 RID: 2929 RVA: 0x00008186 File Offset: 0x00007186
		public int ColumnId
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

		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x06000B74 RID: 2932 RVA: 0x000081A0 File Offset: 0x000071A0
		// (set) Token: 0x06000B73 RID: 2931 RVA: 0x00008197 File Offset: 0x00007197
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

		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x06000B76 RID: 2934 RVA: 0x000081B1 File Offset: 0x000071B1
		// (set) Token: 0x06000B75 RID: 2933 RVA: 0x000081A8 File Offset: 0x000071A8
		public int ReportCode
		{
			get
			{
				return this._reportcode;
			}
			set
			{
				this._reportcode = value;
			}
		}

		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x06000B78 RID: 2936 RVA: 0x000081C2 File Offset: 0x000071C2
		// (set) Token: 0x06000B77 RID: 2935 RVA: 0x000081B9 File Offset: 0x000071B9
		public string ReportName
		{
			get
			{
				return this._reportname;
			}
			set
			{
				this._reportname = value;
			}
		}

		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x06000B7A RID: 2938 RVA: 0x000081D3 File Offset: 0x000071D3
		// (set) Token: 0x06000B79 RID: 2937 RVA: 0x000081CA File Offset: 0x000071CA
		public string ReportSql
		{
			get
			{
				return this._reportsql;
			}
			set
			{
				this._reportsql = value;
			}
		}

		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x06000B7C RID: 2940 RVA: 0x000081E4 File Offset: 0x000071E4
		// (set) Token: 0x06000B7B RID: 2939 RVA: 0x000081DB File Offset: 0x000071DB
		public string ReportTemplate
		{
			get
			{
				return this._reporttemplate;
			}
			set
			{
				this._reporttemplate = value;
			}
		}

		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x06000B7E RID: 2942 RVA: 0x000081F5 File Offset: 0x000071F5
		// (set) Token: 0x06000B7D RID: 2941 RVA: 0x000081EC File Offset: 0x000071EC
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

		// Token: 0x04000598 RID: 1432
		private Guid _id;

		// Token: 0x04000599 RID: 1433
		private Guid _appid;

		// Token: 0x0400059A RID: 1434
		private int _columnid;

		// Token: 0x0400059B RID: 1435
		private string _columnpath;

		// Token: 0x0400059C RID: 1436
		private int _reportcode;

		// Token: 0x0400059D RID: 1437
		private string _reportname;

		// Token: 0x0400059E RID: 1438
		private string _reportsql;

		// Token: 0x0400059F RID: 1439
		private string _reporttemplate;

		// Token: 0x040005A0 RID: 1440
		private bool _isenabled;
	}
}
