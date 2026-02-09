using System;

namespace YunEdu.Model
{
	// Token: 0x02000067 RID: 103
	[Serializable]
	public class rt_report_subsys
	{
		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x06000BA0 RID: 2976 RVA: 0x00008315 File Offset: 0x00007315
		// (set) Token: 0x06000B9F RID: 2975 RVA: 0x0000830C File Offset: 0x0000730C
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

		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x06000BA2 RID: 2978 RVA: 0x00008326 File Offset: 0x00007326
		// (set) Token: 0x06000BA1 RID: 2977 RVA: 0x0000831D File Offset: 0x0000731D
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

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x06000BA4 RID: 2980 RVA: 0x00008337 File Offset: 0x00007337
		// (set) Token: 0x06000BA3 RID: 2979 RVA: 0x0000832E File Offset: 0x0000732E
		public string ModuleId
		{
			get
			{
				return this._moduleid;
			}
			set
			{
				this._moduleid = value;
			}
		}

		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x06000BA6 RID: 2982 RVA: 0x00008348 File Offset: 0x00007348
		// (set) Token: 0x06000BA5 RID: 2981 RVA: 0x0000833F File Offset: 0x0000733F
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

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x06000BA8 RID: 2984 RVA: 0x00008359 File Offset: 0x00007359
		// (set) Token: 0x06000BA7 RID: 2983 RVA: 0x00008350 File Offset: 0x00007350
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

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x06000BAA RID: 2986 RVA: 0x0000836A File Offset: 0x0000736A
		// (set) Token: 0x06000BA9 RID: 2985 RVA: 0x00008361 File Offset: 0x00007361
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

		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x06000BAC RID: 2988 RVA: 0x0000837B File Offset: 0x0000737B
		// (set) Token: 0x06000BAB RID: 2987 RVA: 0x00008372 File Offset: 0x00007372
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

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x06000BAE RID: 2990 RVA: 0x0000838C File Offset: 0x0000738C
		// (set) Token: 0x06000BAD RID: 2989 RVA: 0x00008383 File Offset: 0x00007383
		public int? SortId
		{
			get
			{
				return this._sortid;
			}
			set
			{
				this._sortid = value;
			}
		}

		// Token: 0x040005B0 RID: 1456
		private Guid _id;

		// Token: 0x040005B1 RID: 1457
		private Guid _appid;

		// Token: 0x040005B2 RID: 1458
		private string _moduleid;

		// Token: 0x040005B3 RID: 1459
		private int _columnid;

		// Token: 0x040005B4 RID: 1460
		private string _columnpath;

		// Token: 0x040005B5 RID: 1461
		private int _reportcode;

		// Token: 0x040005B6 RID: 1462
		private string _reportname;

		// Token: 0x040005B7 RID: 1463
		private int? _sortid;
	}
}
