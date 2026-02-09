using System;

namespace YunEdu.Model
{
	// Token: 0x02000007 RID: 7
	[Serializable]
	public class aspnet_Modules
	{
		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600007A RID: 122 RVA: 0x00002452 File Offset: 0x00001452
		// (set) Token: 0x06000079 RID: 121 RVA: 0x00002449 File Offset: 0x00001449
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

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600007C RID: 124 RVA: 0x00002463 File Offset: 0x00001463
		// (set) Token: 0x0600007B RID: 123 RVA: 0x0000245A File Offset: 0x0000145A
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

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600007E RID: 126 RVA: 0x00002474 File Offset: 0x00001474
		// (set) Token: 0x0600007D RID: 125 RVA: 0x0000246B File Offset: 0x0000146B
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

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000080 RID: 128 RVA: 0x00002485 File Offset: 0x00001485
		// (set) Token: 0x0600007F RID: 127 RVA: 0x0000247C File Offset: 0x0000147C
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

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000082 RID: 130 RVA: 0x00002496 File Offset: 0x00001496
		// (set) Token: 0x06000081 RID: 129 RVA: 0x0000248D File Offset: 0x0000148D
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

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000084 RID: 132 RVA: 0x000024A7 File Offset: 0x000014A7
		// (set) Token: 0x06000083 RID: 131 RVA: 0x0000249E File Offset: 0x0000149E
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

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000086 RID: 134 RVA: 0x000024B8 File Offset: 0x000014B8
		// (set) Token: 0x06000085 RID: 133 RVA: 0x000024AF File Offset: 0x000014AF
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

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000088 RID: 136 RVA: 0x000024C9 File Offset: 0x000014C9
		// (set) Token: 0x06000087 RID: 135 RVA: 0x000024C0 File Offset: 0x000014C0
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

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600008A RID: 138 RVA: 0x000024DA File Offset: 0x000014DA
		// (set) Token: 0x06000089 RID: 137 RVA: 0x000024D1 File Offset: 0x000014D1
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

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600008C RID: 140 RVA: 0x000024EB File Offset: 0x000014EB
		// (set) Token: 0x0600008B RID: 139 RVA: 0x000024E2 File Offset: 0x000014E2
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

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600008E RID: 142 RVA: 0x000024FC File Offset: 0x000014FC
		// (set) Token: 0x0600008D RID: 141 RVA: 0x000024F3 File Offset: 0x000014F3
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

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000090 RID: 144 RVA: 0x0000250D File Offset: 0x0000150D
		// (set) Token: 0x0600008F RID: 143 RVA: 0x00002504 File Offset: 0x00001504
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

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000092 RID: 146 RVA: 0x0000251E File Offset: 0x0000151E
		// (set) Token: 0x06000091 RID: 145 RVA: 0x00002515 File Offset: 0x00001515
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

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000094 RID: 148 RVA: 0x0000252F File Offset: 0x0000152F
		// (set) Token: 0x06000093 RID: 147 RVA: 0x00002526 File Offset: 0x00001526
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

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000096 RID: 150 RVA: 0x00002540 File Offset: 0x00001540
		// (set) Token: 0x06000095 RID: 149 RVA: 0x00002537 File Offset: 0x00001537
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

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00002551 File Offset: 0x00001551
		// (set) Token: 0x06000097 RID: 151 RVA: 0x00002548 File Offset: 0x00001548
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

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600009A RID: 154 RVA: 0x00002562 File Offset: 0x00001562
		// (set) Token: 0x06000099 RID: 153 RVA: 0x00002559 File Offset: 0x00001559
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

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600009C RID: 156 RVA: 0x00002573 File Offset: 0x00001573
		// (set) Token: 0x0600009B RID: 155 RVA: 0x0000256A File Offset: 0x0000156A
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

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600009E RID: 158 RVA: 0x00002584 File Offset: 0x00001584
		// (set) Token: 0x0600009D RID: 157 RVA: 0x0000257B File Offset: 0x0000157B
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

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x00002595 File Offset: 0x00001595
		// (set) Token: 0x0600009F RID: 159 RVA: 0x0000258C File Offset: 0x0000158C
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

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000A2 RID: 162 RVA: 0x000025A6 File Offset: 0x000015A6
		// (set) Token: 0x060000A1 RID: 161 RVA: 0x0000259D File Offset: 0x0000159D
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

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000A4 RID: 164 RVA: 0x000025B7 File Offset: 0x000015B7
		// (set) Token: 0x060000A3 RID: 163 RVA: 0x000025AE File Offset: 0x000015AE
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

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x000025C8 File Offset: 0x000015C8
		// (set) Token: 0x060000A5 RID: 165 RVA: 0x000025BF File Offset: 0x000015BF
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

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x000025D9 File Offset: 0x000015D9
		// (set) Token: 0x060000A7 RID: 167 RVA: 0x000025D0 File Offset: 0x000015D0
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

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000AA RID: 170 RVA: 0x000025EA File Offset: 0x000015EA
		// (set) Token: 0x060000A9 RID: 169 RVA: 0x000025E1 File Offset: 0x000015E1
		public string HelpMemo
		{
			get
			{
				return this._HelpMemo;
			}
			set
			{
				this._HelpMemo = value;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000AC RID: 172 RVA: 0x000025FB File Offset: 0x000015FB
		// (set) Token: 0x060000AB RID: 171 RVA: 0x000025F2 File Offset: 0x000015F2
		public string HelpVideo
		{
			get
			{
				return this._HelpVideo;
			}
			set
			{
				this._HelpVideo = value;
			}
		}

		// Token: 0x0400003A RID: 58
		private Guid _appid;

		// Token: 0x0400003B RID: 59
		private string _moduleid;

		// Token: 0x0400003C RID: 60
		private string _modulename;

		// Token: 0x0400003D RID: 61
		private string _moduleurl;

		// Token: 0x0400003E RID: 62
		private string _parentmoduleid;

		// Token: 0x0400003F RID: 63
		private string _modulepath;

		// Token: 0x04000040 RID: 64
		private int? _moduledepth;

		// Token: 0x04000041 RID: 65
		private bool _isbutton;

		// Token: 0x04000042 RID: 66
		private string _buttonid;

		// Token: 0x04000043 RID: 67
		private int? _sortid;

		// Token: 0x04000044 RID: 68
		private string _moduleimg;

		// Token: 0x04000045 RID: 69
		private DateTime? _lasteditdate;

		// Token: 0x04000046 RID: 70
		private Guid _lasteditby;

		// Token: 0x04000047 RID: 71
		private int _moduleType;

		// Token: 0x04000048 RID: 72
		private string _moduleColor;

		// Token: 0x04000049 RID: 73
		private string _moduleDescripion;

		// Token: 0x0400004A RID: 74
		private bool _isShow;

		// Token: 0x0400004B RID: 75
		private string _HelpImg;

		// Token: 0x0400004C RID: 76
		private string _HelpUrl;

		// Token: 0x0400004D RID: 77
		private string _Helpcontent;

		// Token: 0x0400004E RID: 78
		private int _columnid;

		// Token: 0x0400004F RID: 79
		private string _columnpath;

		// Token: 0x04000050 RID: 80
		private bool _IsMessage;

		// Token: 0x04000051 RID: 81
		private string _MessageType;

		// Token: 0x04000052 RID: 82
		private string _HelpMemo;

		// Token: 0x04000053 RID: 83
		private string _HelpVideo;
	}
}
