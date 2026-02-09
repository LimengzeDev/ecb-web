using System;

namespace YunEdu.Model
{
	// Token: 0x0200000D RID: 13
	[Serializable]
	public class aspnet_Welcome
	{
		// Token: 0x17000091 RID: 145
		// (get) Token: 0x0600012E RID: 302 RVA: 0x00002A49 File Offset: 0x00001A49
		// (set) Token: 0x0600012D RID: 301 RVA: 0x00002A40 File Offset: 0x00001A40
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

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000130 RID: 304 RVA: 0x00002A5A File Offset: 0x00001A5A
		// (set) Token: 0x0600012F RID: 303 RVA: 0x00002A51 File Offset: 0x00001A51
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

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000132 RID: 306 RVA: 0x00002A6B File Offset: 0x00001A6B
		// (set) Token: 0x06000131 RID: 305 RVA: 0x00002A62 File Offset: 0x00001A62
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

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000134 RID: 308 RVA: 0x00002A7C File Offset: 0x00001A7C
		// (set) Token: 0x06000133 RID: 307 RVA: 0x00002A73 File Offset: 0x00001A73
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

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000136 RID: 310 RVA: 0x00002A8D File Offset: 0x00001A8D
		// (set) Token: 0x06000135 RID: 309 RVA: 0x00002A84 File Offset: 0x00001A84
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

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000138 RID: 312 RVA: 0x00002A9E File Offset: 0x00001A9E
		// (set) Token: 0x06000137 RID: 311 RVA: 0x00002A95 File Offset: 0x00001A95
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

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x0600013A RID: 314 RVA: 0x00002AAF File Offset: 0x00001AAF
		// (set) Token: 0x06000139 RID: 313 RVA: 0x00002AA6 File Offset: 0x00001AA6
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

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x0600013C RID: 316 RVA: 0x00002AC0 File Offset: 0x00001AC0
		// (set) Token: 0x0600013B RID: 315 RVA: 0x00002AB7 File Offset: 0x00001AB7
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

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x0600013E RID: 318 RVA: 0x00002AD1 File Offset: 0x00001AD1
		// (set) Token: 0x0600013D RID: 317 RVA: 0x00002AC8 File Offset: 0x00001AC8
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

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000140 RID: 320 RVA: 0x00002AE2 File Offset: 0x00001AE2
		// (set) Token: 0x0600013F RID: 319 RVA: 0x00002AD9 File Offset: 0x00001AD9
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

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000142 RID: 322 RVA: 0x00002AF3 File Offset: 0x00001AF3
		// (set) Token: 0x06000141 RID: 321 RVA: 0x00002AEA File Offset: 0x00001AEA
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

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000144 RID: 324 RVA: 0x00002B04 File Offset: 0x00001B04
		// (set) Token: 0x06000143 RID: 323 RVA: 0x00002AFB File Offset: 0x00001AFB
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

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000146 RID: 326 RVA: 0x00002B15 File Offset: 0x00001B15
		// (set) Token: 0x06000145 RID: 325 RVA: 0x00002B0C File Offset: 0x00001B0C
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

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000148 RID: 328 RVA: 0x00002B26 File Offset: 0x00001B26
		// (set) Token: 0x06000147 RID: 327 RVA: 0x00002B1D File Offset: 0x00001B1D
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

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x0600014A RID: 330 RVA: 0x00002B37 File Offset: 0x00001B37
		// (set) Token: 0x06000149 RID: 329 RVA: 0x00002B2E File Offset: 0x00001B2E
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

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x0600014C RID: 332 RVA: 0x00002B48 File Offset: 0x00001B48
		// (set) Token: 0x0600014B RID: 331 RVA: 0x00002B3F File Offset: 0x00001B3F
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

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x0600014E RID: 334 RVA: 0x00002B59 File Offset: 0x00001B59
		// (set) Token: 0x0600014D RID: 333 RVA: 0x00002B50 File Offset: 0x00001B50
		public bool IsShow
		{
			get
			{
				return this._isShow;
			}
			set
			{
				this._isShow = value;
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000150 RID: 336 RVA: 0x00002B6A File Offset: 0x00001B6A
		// (set) Token: 0x0600014F RID: 335 RVA: 0x00002B61 File Offset: 0x00001B61
		public string HelpImg
		{
			get
			{
				return this._HelpImg;
			}
			set
			{
				this._HelpImg = value;
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000152 RID: 338 RVA: 0x00002B7B File Offset: 0x00001B7B
		// (set) Token: 0x06000151 RID: 337 RVA: 0x00002B72 File Offset: 0x00001B72
		public string HelpUrl
		{
			get
			{
				return this._HelpUrl;
			}
			set
			{
				this._HelpUrl = value;
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000154 RID: 340 RVA: 0x00002B8C File Offset: 0x00001B8C
		// (set) Token: 0x06000153 RID: 339 RVA: 0x00002B83 File Offset: 0x00001B83
		public string HelpContent
		{
			get
			{
				return this._Helpcontent;
			}
			set
			{
				this._Helpcontent = value;
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000156 RID: 342 RVA: 0x00002B9D File Offset: 0x00001B9D
		// (set) Token: 0x06000155 RID: 341 RVA: 0x00002B94 File Offset: 0x00001B94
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

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000158 RID: 344 RVA: 0x00002BAE File Offset: 0x00001BAE
		// (set) Token: 0x06000157 RID: 343 RVA: 0x00002BA5 File Offset: 0x00001BA5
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

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x0600015A RID: 346 RVA: 0x00002BBF File Offset: 0x00001BBF
		// (set) Token: 0x06000159 RID: 345 RVA: 0x00002BB6 File Offset: 0x00001BB6
		public bool IsMessage
		{
			get
			{
				return this._IsMessage;
			}
			set
			{
				this._IsMessage = value;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600015C RID: 348 RVA: 0x00002BD0 File Offset: 0x00001BD0
		// (set) Token: 0x0600015B RID: 347 RVA: 0x00002BC7 File Offset: 0x00001BC7
		public string MessageType
		{
			get
			{
				return this._MessageType;
			}
			set
			{
				this._MessageType = value;
			}
		}

		// Token: 0x04000091 RID: 145
		private Guid _appid;

		// Token: 0x04000092 RID: 146
		private string _moduleid;

		// Token: 0x04000093 RID: 147
		private string _modulename;

		// Token: 0x04000094 RID: 148
		private string _moduleurl;

		// Token: 0x04000095 RID: 149
		private string _parentmoduleid;

		// Token: 0x04000096 RID: 150
		private string _modulepath;

		// Token: 0x04000097 RID: 151
		private int? _moduledepth;

		// Token: 0x04000098 RID: 152
		private bool _isbutton;

		// Token: 0x04000099 RID: 153
		private string _buttonid;

		// Token: 0x0400009A RID: 154
		private int? _sortid;

		// Token: 0x0400009B RID: 155
		private string _moduleimg;

		// Token: 0x0400009C RID: 156
		private DateTime? _lasteditdate;

		// Token: 0x0400009D RID: 157
		private Guid _lasteditby;

		// Token: 0x0400009E RID: 158
		private int _moduleType;

		// Token: 0x0400009F RID: 159
		private string _moduleColor;

		// Token: 0x040000A0 RID: 160
		private string _moduleDescripion;

		// Token: 0x040000A1 RID: 161
		private bool _isShow;

		// Token: 0x040000A2 RID: 162
		private string _HelpImg;

		// Token: 0x040000A3 RID: 163
		private string _HelpUrl;

		// Token: 0x040000A4 RID: 164
		private string _Helpcontent;

		// Token: 0x040000A5 RID: 165
		private int _columnid;

		// Token: 0x040000A6 RID: 166
		private string _columnpath;

		// Token: 0x040000A7 RID: 167
		private bool _IsMessage;

		// Token: 0x040000A8 RID: 168
		private string _MessageType;
	}
}
