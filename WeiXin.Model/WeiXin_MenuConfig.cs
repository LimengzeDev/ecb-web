using System;

namespace WeiXin.Model
{
	// Token: 0x02000004 RID: 4
	[Serializable]
	public class WeiXin_MenuConfig
	{
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600003C RID: 60 RVA: 0x00002244 File Offset: 0x00000444
		// (set) Token: 0x0600003D RID: 61 RVA: 0x0000224C File Offset: 0x0000044C
		public string CustomUrl { get; set; }

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600003E RID: 62 RVA: 0x00002255 File Offset: 0x00000455
		// (set) Token: 0x0600003F RID: 63 RVA: 0x0000225D File Offset: 0x0000045D
		public string EventKey { get; set; }

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000040 RID: 64 RVA: 0x00002266 File Offset: 0x00000466
		// (set) Token: 0x06000041 RID: 65 RVA: 0x0000226E File Offset: 0x0000046E
		public int ChildNum
		{
			get
			{
				return this._childNum;
			}
			set
			{
				this._childNum = value;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000042 RID: 66 RVA: 0x00002277 File Offset: 0x00000477
		// (set) Token: 0x06000043 RID: 67 RVA: 0x0000227F File Offset: 0x0000047F
		public int SortId
		{
			get
			{
				return this._sortId;
			}
			set
			{
				this._sortId = value;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000045 RID: 69 RVA: 0x00002291 File Offset: 0x00000491
		// (set) Token: 0x06000044 RID: 68 RVA: 0x00002288 File Offset: 0x00000488
		public int Id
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

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000047 RID: 71 RVA: 0x000022A2 File Offset: 0x000004A2
		// (set) Token: 0x06000046 RID: 70 RVA: 0x00002299 File Offset: 0x00000499
		public string MenuName
		{
			get
			{
				return this._menuname;
			}
			set
			{
				this._menuname = value;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000049 RID: 73 RVA: 0x000022B3 File Offset: 0x000004B3
		// (set) Token: 0x06000048 RID: 72 RVA: 0x000022AA File Offset: 0x000004AA
		public int ParentId
		{
			get
			{
				return this._parentid;
			}
			set
			{
				this._parentid = value;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600004B RID: 75 RVA: 0x000022C4 File Offset: 0x000004C4
		// (set) Token: 0x0600004A RID: 74 RVA: 0x000022BB File Offset: 0x000004BB
		public int? Depth
		{
			get
			{
				return this._depth;
			}
			set
			{
				this._depth = value;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600004D RID: 77 RVA: 0x000022D5 File Offset: 0x000004D5
		// (set) Token: 0x0600004C RID: 76 RVA: 0x000022CC File Offset: 0x000004CC
		public string Path
		{
			get
			{
				return this._path;
			}
			set
			{
				this._path = value;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600004F RID: 79 RVA: 0x000022E6 File Offset: 0x000004E6
		// (set) Token: 0x0600004E RID: 78 RVA: 0x000022DD File Offset: 0x000004DD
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

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000051 RID: 81 RVA: 0x000022F7 File Offset: 0x000004F7
		// (set) Token: 0x06000050 RID: 80 RVA: 0x000022EE File Offset: 0x000004EE
		public int? AgentId
		{
			get
			{
				return this._agentid;
			}
			set
			{
				this._agentid = value;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00002308 File Offset: 0x00000508
		// (set) Token: 0x06000052 RID: 82 RVA: 0x000022FF File Offset: 0x000004FF
		public string MenuType
		{
			get
			{
				return this._menutype;
			}
			set
			{
				this._menutype = value;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000055 RID: 85 RVA: 0x00002319 File Offset: 0x00000519
		// (set) Token: 0x06000054 RID: 84 RVA: 0x00002310 File Offset: 0x00000510
		public bool IsRelateModule
		{
			get
			{
				return this._isrelatemodule;
			}
			set
			{
				this._isrelatemodule = value;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000057 RID: 87 RVA: 0x0000232A File Offset: 0x0000052A
		// (set) Token: 0x06000056 RID: 86 RVA: 0x00002321 File Offset: 0x00000521
		public string RelateModuleId
		{
			get
			{
				return this._relatemoduleid;
			}
			set
			{
				this._relatemoduleid = value;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000058 RID: 88 RVA: 0x00002332 File Offset: 0x00000532
		// (set) Token: 0x06000059 RID: 89 RVA: 0x0000233A File Offset: 0x0000053A
		public Guid AppId
		{
			get
			{
				return this._appId;
			}
			set
			{
				this._appId = value;
			}
		}

		// Token: 0x0400001D RID: 29
		private int _id;

		// Token: 0x0400001E RID: 30
		private string _menuname;

		// Token: 0x0400001F RID: 31
		private int _parentid;

		// Token: 0x04000020 RID: 32
		private int? _depth;

		// Token: 0x04000021 RID: 33
		private string _path;

		// Token: 0x04000022 RID: 34
		private Guid _configid;

		// Token: 0x04000023 RID: 35
		private int? _agentid;

		// Token: 0x04000024 RID: 36
		private string _menutype;

		// Token: 0x04000025 RID: 37
		private bool _isrelatemodule;

		// Token: 0x04000026 RID: 38
		private string _relatemoduleid;

		// Token: 0x04000027 RID: 39
		private Guid _appId;

		// Token: 0x04000028 RID: 40
		private int _sortId;

		// Token: 0x04000029 RID: 41
		private int _childNum;
	}
}
