using System;

namespace OA.Model
{
	// Token: 0x02000004 RID: 4
	[Serializable]
	public class aspnet_Modules
	{
		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000041 RID: 65 RVA: 0x0000227A File Offset: 0x0000047A
		// (set) Token: 0x06000040 RID: 64 RVA: 0x00002271 File Offset: 0x00000471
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

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000043 RID: 67 RVA: 0x0000228B File Offset: 0x0000048B
		// (set) Token: 0x06000042 RID: 66 RVA: 0x00002282 File Offset: 0x00000482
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

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000045 RID: 69 RVA: 0x0000229C File Offset: 0x0000049C
		// (set) Token: 0x06000044 RID: 68 RVA: 0x00002293 File Offset: 0x00000493
		public string ModuleName
		{
			get
			{
				return this._modulename;
			}
			set
			{
				this._modulename = value;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000047 RID: 71 RVA: 0x000022AD File Offset: 0x000004AD
		// (set) Token: 0x06000046 RID: 70 RVA: 0x000022A4 File Offset: 0x000004A4
		public string ModuleUrl
		{
			get
			{
				return this._moduleurl;
			}
			set
			{
				this._moduleurl = value;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000049 RID: 73 RVA: 0x000022BE File Offset: 0x000004BE
		// (set) Token: 0x06000048 RID: 72 RVA: 0x000022B5 File Offset: 0x000004B5
		public string ParentModuleId
		{
			get
			{
				return this._parentmoduleid;
			}
			set
			{
				this._parentmoduleid = value;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600004B RID: 75 RVA: 0x000022CF File Offset: 0x000004CF
		// (set) Token: 0x0600004A RID: 74 RVA: 0x000022C6 File Offset: 0x000004C6
		public string ModulePath
		{
			get
			{
				return this._modulepath;
			}
			set
			{
				this._modulepath = value;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600004D RID: 77 RVA: 0x000022E0 File Offset: 0x000004E0
		// (set) Token: 0x0600004C RID: 76 RVA: 0x000022D7 File Offset: 0x000004D7
		public int? ModuleDepth
		{
			get
			{
				return this._moduledepth;
			}
			set
			{
				this._moduledepth = value;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600004F RID: 79 RVA: 0x000022F1 File Offset: 0x000004F1
		// (set) Token: 0x0600004E RID: 78 RVA: 0x000022E8 File Offset: 0x000004E8
		public bool IsButton
		{
			get
			{
				return this._isbutton;
			}
			set
			{
				this._isbutton = value;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000051 RID: 81 RVA: 0x00002302 File Offset: 0x00000502
		// (set) Token: 0x06000050 RID: 80 RVA: 0x000022F9 File Offset: 0x000004F9
		public string ButtonID
		{
			get
			{
				return this._buttonid;
			}
			set
			{
				this._buttonid = value;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00002313 File Offset: 0x00000513
		// (set) Token: 0x06000052 RID: 82 RVA: 0x0000230A File Offset: 0x0000050A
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

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000055 RID: 85 RVA: 0x00002324 File Offset: 0x00000524
		// (set) Token: 0x06000054 RID: 84 RVA: 0x0000231B File Offset: 0x0000051B
		public string ModuleImg
		{
			get
			{
				return this._moduleimg;
			}
			set
			{
				this._moduleimg = value;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000057 RID: 87 RVA: 0x00002335 File Offset: 0x00000535
		// (set) Token: 0x06000056 RID: 86 RVA: 0x0000232C File Offset: 0x0000052C
		public DateTime? LastEditDate
		{
			get
			{
				return this._lasteditdate;
			}
			set
			{
				this._lasteditdate = value;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000059 RID: 89 RVA: 0x00002346 File Offset: 0x00000546
		// (set) Token: 0x06000058 RID: 88 RVA: 0x0000233D File Offset: 0x0000053D
		public Guid LastEditBy
		{
			get
			{
				return this._lasteditby;
			}
			set
			{
				this._lasteditby = value;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600005B RID: 91 RVA: 0x00002357 File Offset: 0x00000557
		// (set) Token: 0x0600005A RID: 90 RVA: 0x0000234E File Offset: 0x0000054E
		public int ModuleType
		{
			get
			{
				return this._moduleType;
			}
			set
			{
				this._moduleType = value;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600005D RID: 93 RVA: 0x00002368 File Offset: 0x00000568
		// (set) Token: 0x0600005C RID: 92 RVA: 0x0000235F File Offset: 0x0000055F
		public string ModuleColor
		{
			get
			{
				return this._moduleColor;
			}
			set
			{
				this._moduleColor = value;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600005F RID: 95 RVA: 0x00002379 File Offset: 0x00000579
		// (set) Token: 0x0600005E RID: 94 RVA: 0x00002370 File Offset: 0x00000570
		public string ModuleDescripion
		{
			get
			{
				return this._moduleDescripion;
			}
			set
			{
				this._moduleDescripion = value;
			}
		}

		// Token: 0x0400001F RID: 31
		private Guid _appid;

		// Token: 0x04000020 RID: 32
		private string _moduleid;

		// Token: 0x04000021 RID: 33
		private string _modulename;

		// Token: 0x04000022 RID: 34
		private string _moduleurl;

		// Token: 0x04000023 RID: 35
		private string _parentmoduleid;

		// Token: 0x04000024 RID: 36
		private string _modulepath;

		// Token: 0x04000025 RID: 37
		private int? _moduledepth;

		// Token: 0x04000026 RID: 38
		private bool _isbutton;

		// Token: 0x04000027 RID: 39
		private string _buttonid;

		// Token: 0x04000028 RID: 40
		private int? _sortid;

		// Token: 0x04000029 RID: 41
		private string _moduleimg;

		// Token: 0x0400002A RID: 42
		private DateTime? _lasteditdate;

		// Token: 0x0400002B RID: 43
		private Guid _lasteditby;

		// Token: 0x0400002C RID: 44
		private int _moduleType;

		// Token: 0x0400002D RID: 45
		private string _moduleColor;

		// Token: 0x0400002E RID: 46
		private string _moduleDescripion;
	}
}
