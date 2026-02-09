using System;

namespace YunEdu.Model
{
	// Token: 0x02000066 RID: 102
	[Serializable]
	public class rt_report_params
	{
		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x06000B81 RID: 2945 RVA: 0x0000820E File Offset: 0x0000720E
		// (set) Token: 0x06000B80 RID: 2944 RVA: 0x00008205 File Offset: 0x00007205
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

		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x06000B83 RID: 2947 RVA: 0x0000821F File Offset: 0x0000721F
		// (set) Token: 0x06000B82 RID: 2946 RVA: 0x00008216 File Offset: 0x00007216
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

		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x06000B85 RID: 2949 RVA: 0x00008230 File Offset: 0x00007230
		// (set) Token: 0x06000B84 RID: 2948 RVA: 0x00008227 File Offset: 0x00007227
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

		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x06000B87 RID: 2951 RVA: 0x00008241 File Offset: 0x00007241
		// (set) Token: 0x06000B86 RID: 2950 RVA: 0x00008238 File Offset: 0x00007238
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

		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x06000B89 RID: 2953 RVA: 0x00008252 File Offset: 0x00007252
		// (set) Token: 0x06000B88 RID: 2952 RVA: 0x00008249 File Offset: 0x00007249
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

		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x06000B8B RID: 2955 RVA: 0x00008263 File Offset: 0x00007263
		// (set) Token: 0x06000B8A RID: 2954 RVA: 0x0000825A File Offset: 0x0000725A
		public string ParamName
		{
			get
			{
				return this._paramname;
			}
			set
			{
				this._paramname = value;
			}
		}

		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x06000B8D RID: 2957 RVA: 0x00008274 File Offset: 0x00007274
		// (set) Token: 0x06000B8C RID: 2956 RVA: 0x0000826B File Offset: 0x0000726B
		public string ParamLabel
		{
			get
			{
				return this._paramlabel;
			}
			set
			{
				this._paramlabel = value;
			}
		}

		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x06000B8F RID: 2959 RVA: 0x00008285 File Offset: 0x00007285
		// (set) Token: 0x06000B8E RID: 2958 RVA: 0x0000827C File Offset: 0x0000727C
		public string ParamDataType
		{
			get
			{
				return this._paramdatatype;
			}
			set
			{
				this._paramdatatype = value;
			}
		}

		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x06000B91 RID: 2961 RVA: 0x00008296 File Offset: 0x00007296
		// (set) Token: 0x06000B90 RID: 2960 RVA: 0x0000828D File Offset: 0x0000728D
		public string DefaultValue
		{
			get
			{
				return this._defaultvalue;
			}
			set
			{
				this._defaultvalue = value;
			}
		}

		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x06000B93 RID: 2963 RVA: 0x000082A7 File Offset: 0x000072A7
		// (set) Token: 0x06000B92 RID: 2962 RVA: 0x0000829E File Offset: 0x0000729E
		public string logicName
		{
			get
			{
				return this._logicname;
			}
			set
			{
				this._logicname = value;
			}
		}

		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x06000B95 RID: 2965 RVA: 0x000082B8 File Offset: 0x000072B8
		// (set) Token: 0x06000B94 RID: 2964 RVA: 0x000082AF File Offset: 0x000072AF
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

		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x06000B97 RID: 2967 RVA: 0x000082C9 File Offset: 0x000072C9
		// (set) Token: 0x06000B96 RID: 2966 RVA: 0x000082C0 File Offset: 0x000072C0
		public string ParamDisplayType
		{
			get
			{
				return this._paramdisplaytype;
			}
			set
			{
				this._paramdisplaytype = value;
			}
		}

		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x06000B99 RID: 2969 RVA: 0x000082DA File Offset: 0x000072DA
		// (set) Token: 0x06000B98 RID: 2968 RVA: 0x000082D1 File Offset: 0x000072D1
		public string ParamDataSql
		{
			get
			{
				return this._paramdatasql;
			}
			set
			{
				this._paramdatasql = value;
			}
		}

		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x06000B9B RID: 2971 RVA: 0x000082EB File Offset: 0x000072EB
		// (set) Token: 0x06000B9A RID: 2970 RVA: 0x000082E2 File Offset: 0x000072E2
		public Guid LinkParamId
		{
			get
			{
				return this._linkparamid;
			}
			set
			{
				this._linkparamid = value;
			}
		}

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x06000B9D RID: 2973 RVA: 0x000082FC File Offset: 0x000072FC
		// (set) Token: 0x06000B9C RID: 2972 RVA: 0x000082F3 File Offset: 0x000072F3
		public string GlobalVar
		{
			get
			{
				return this._globalvar;
			}
			set
			{
				this._globalvar = value;
			}
		}

		// Token: 0x040005A1 RID: 1441
		private Guid _id;

		// Token: 0x040005A2 RID: 1442
		private Guid _appid;

		// Token: 0x040005A3 RID: 1443
		private int _columnid;

		// Token: 0x040005A4 RID: 1444
		private string _columnpath;

		// Token: 0x040005A5 RID: 1445
		private int _reportcode;

		// Token: 0x040005A6 RID: 1446
		private string _paramname;

		// Token: 0x040005A7 RID: 1447
		private string _paramlabel;

		// Token: 0x040005A8 RID: 1448
		private string _paramdatatype;

		// Token: 0x040005A9 RID: 1449
		private string _defaultvalue;

		// Token: 0x040005AA RID: 1450
		private string _logicname;

		// Token: 0x040005AB RID: 1451
		private int? _sortid;

		// Token: 0x040005AC RID: 1452
		private string _paramdisplaytype;

		// Token: 0x040005AD RID: 1453
		private string _paramdatasql;

		// Token: 0x040005AE RID: 1454
		private Guid _linkparamid;

		// Token: 0x040005AF RID: 1455
		private string _globalvar;
	}
}
