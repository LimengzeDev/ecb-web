using System;

namespace ECB.PC.Model
{
	// Token: 0x02000003 RID: 3
	[Serializable]
	public class aspnet_Welcome
	{
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00002280 File Offset: 0x00000480
		// (set) Token: 0x06000023 RID: 35 RVA: 0x00002274 File Offset: 0x00000474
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

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000026 RID: 38 RVA: 0x000022A4 File Offset: 0x000004A4
		// (set) Token: 0x06000025 RID: 37 RVA: 0x00002298 File Offset: 0x00000498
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

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000028 RID: 40 RVA: 0x000022C8 File Offset: 0x000004C8
		// (set) Token: 0x06000027 RID: 39 RVA: 0x000022BC File Offset: 0x000004BC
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

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600002A RID: 42 RVA: 0x000022EC File Offset: 0x000004EC
		// (set) Token: 0x06000029 RID: 41 RVA: 0x000022E0 File Offset: 0x000004E0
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

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00002310 File Offset: 0x00000510
		// (set) Token: 0x0600002B RID: 43 RVA: 0x00002304 File Offset: 0x00000504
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

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00002334 File Offset: 0x00000534
		// (set) Token: 0x0600002D RID: 45 RVA: 0x00002328 File Offset: 0x00000528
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

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000030 RID: 48 RVA: 0x00002358 File Offset: 0x00000558
		// (set) Token: 0x0600002F RID: 47 RVA: 0x0000234C File Offset: 0x0000054C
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

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000032 RID: 50 RVA: 0x0000237C File Offset: 0x0000057C
		// (set) Token: 0x06000031 RID: 49 RVA: 0x00002370 File Offset: 0x00000570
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

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000034 RID: 52 RVA: 0x000023A0 File Offset: 0x000005A0
		// (set) Token: 0x06000033 RID: 51 RVA: 0x00002394 File Offset: 0x00000594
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

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000036 RID: 54 RVA: 0x000023C4 File Offset: 0x000005C4
		// (set) Token: 0x06000035 RID: 53 RVA: 0x000023B8 File Offset: 0x000005B8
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

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000038 RID: 56 RVA: 0x000023E8 File Offset: 0x000005E8
		// (set) Token: 0x06000037 RID: 55 RVA: 0x000023DC File Offset: 0x000005DC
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

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600003A RID: 58 RVA: 0x0000240C File Offset: 0x0000060C
		// (set) Token: 0x06000039 RID: 57 RVA: 0x00002400 File Offset: 0x00000600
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

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600003C RID: 60 RVA: 0x00002430 File Offset: 0x00000630
		// (set) Token: 0x0600003B RID: 59 RVA: 0x00002424 File Offset: 0x00000624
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

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600003E RID: 62 RVA: 0x00002454 File Offset: 0x00000654
		// (set) Token: 0x0600003D RID: 61 RVA: 0x00002448 File Offset: 0x00000648
		public int ModuleType
		{
			get
			{
				return this._moduletype;
			}
			set
			{
				this._moduletype = value;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000040 RID: 64 RVA: 0x00002478 File Offset: 0x00000678
		// (set) Token: 0x0600003F RID: 63 RVA: 0x0000246C File Offset: 0x0000066C
		public string ModuleColor
		{
			get
			{
				return this._modulecolor;
			}
			set
			{
				this._modulecolor = value;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000042 RID: 66 RVA: 0x0000249C File Offset: 0x0000069C
		// (set) Token: 0x06000041 RID: 65 RVA: 0x00002490 File Offset: 0x00000690
		public string ModuleDescripion
		{
			get
			{
				return this._moduledescripion;
			}
			set
			{
				this._moduledescripion = value;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000044 RID: 68 RVA: 0x000024C0 File Offset: 0x000006C0
		// (set) Token: 0x06000043 RID: 67 RVA: 0x000024B4 File Offset: 0x000006B4
		public bool IsShow
		{
			get
			{
				return this._isshow;
			}
			set
			{
				this._isshow = value;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000046 RID: 70 RVA: 0x000024E4 File Offset: 0x000006E4
		// (set) Token: 0x06000045 RID: 69 RVA: 0x000024D8 File Offset: 0x000006D8
		public string HelpUrl
		{
			get
			{
				return this._helpurl;
			}
			set
			{
				this._helpurl = value;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000048 RID: 72 RVA: 0x00002508 File Offset: 0x00000708
		// (set) Token: 0x06000047 RID: 71 RVA: 0x000024FC File Offset: 0x000006FC
		public string HelpImg
		{
			get
			{
				return this._helpimg;
			}
			set
			{
				this._helpimg = value;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600004A RID: 74 RVA: 0x0000252C File Offset: 0x0000072C
		// (set) Token: 0x06000049 RID: 73 RVA: 0x00002520 File Offset: 0x00000720
		public string HelpContent
		{
			get
			{
				return this._helpcontent;
			}
			set
			{
				this._helpcontent = value;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600004C RID: 76 RVA: 0x00002550 File Offset: 0x00000750
		// (set) Token: 0x0600004B RID: 75 RVA: 0x00002544 File Offset: 0x00000744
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

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600004E RID: 78 RVA: 0x00002574 File Offset: 0x00000774
		// (set) Token: 0x0600004D RID: 77 RVA: 0x00002568 File Offset: 0x00000768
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

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000050 RID: 80 RVA: 0x00002598 File Offset: 0x00000798
		// (set) Token: 0x0600004F RID: 79 RVA: 0x0000258C File Offset: 0x0000078C
		public bool IsMessage
		{
			get
			{
				return this._ismessage;
			}
			set
			{
				this._ismessage = value;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000052 RID: 82 RVA: 0x000025BC File Offset: 0x000007BC
		// (set) Token: 0x06000051 RID: 81 RVA: 0x000025B0 File Offset: 0x000007B0
		public string MessageType
		{
			get
			{
				return this._messagetype;
			}
			set
			{
				this._messagetype = value;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000054 RID: 84 RVA: 0x000025E0 File Offset: 0x000007E0
		// (set) Token: 0x06000053 RID: 83 RVA: 0x000025D4 File Offset: 0x000007D4
		public string oldModuleId
		{
			get
			{
				return this._oldmoduleid;
			}
			set
			{
				this._oldmoduleid = value;
			}
		}

		// Token: 0x04000017 RID: 23
		private Guid _appid;

		// Token: 0x04000018 RID: 24
		private string _moduleid;

		// Token: 0x04000019 RID: 25
		private string _modulename;

		// Token: 0x0400001A RID: 26
		private string _moduleurl;

		// Token: 0x0400001B RID: 27
		private string _parentmoduleid;

		// Token: 0x0400001C RID: 28
		private string _modulepath;

		// Token: 0x0400001D RID: 29
		private int? _moduledepth;

		// Token: 0x0400001E RID: 30
		private bool _isbutton;

		// Token: 0x0400001F RID: 31
		private string _buttonid;

		// Token: 0x04000020 RID: 32
		private int? _sortid;

		// Token: 0x04000021 RID: 33
		private string _moduleimg;

		// Token: 0x04000022 RID: 34
		private DateTime? _lasteditdate;

		// Token: 0x04000023 RID: 35
		private Guid _lasteditby;

		// Token: 0x04000024 RID: 36
		private int _moduletype;

		// Token: 0x04000025 RID: 37
		private string _modulecolor;

		// Token: 0x04000026 RID: 38
		private string _moduledescripion;

		// Token: 0x04000027 RID: 39
		private bool _isshow;

		// Token: 0x04000028 RID: 40
		private string _helpurl;

		// Token: 0x04000029 RID: 41
		private string _helpimg;

		// Token: 0x0400002A RID: 42
		private string _helpcontent;

		// Token: 0x0400002B RID: 43
		private int _columnid;

		// Token: 0x0400002C RID: 44
		private string _columnpath;

		// Token: 0x0400002D RID: 45
		private bool _ismessage;

		// Token: 0x0400002E RID: 46
		private string _messagetype;

		// Token: 0x0400002F RID: 47
		private string _oldmoduleid;
	}
}
