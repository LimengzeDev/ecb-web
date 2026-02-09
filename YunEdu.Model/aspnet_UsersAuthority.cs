using System;

namespace YunEdu.Model
{
	// Token: 0x0200000C RID: 12
	[Serializable]
	public class aspnet_UsersAuthority
	{
		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000118 RID: 280 RVA: 0x0000298E File Offset: 0x0000198E
		// (set) Token: 0x06000119 RID: 281 RVA: 0x00002996 File Offset: 0x00001996
		public string WelcomeSchoolMenu
		{
			get
			{
				return this._WelcomeSchoolMenu;
			}
			set
			{
				this._WelcomeSchoolMenu = value;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x0600011A RID: 282 RVA: 0x0000299F File Offset: 0x0000199F
		// (set) Token: 0x0600011B RID: 283 RVA: 0x000029A7 File Offset: 0x000019A7
		public string WelcomeMenu
		{
			get
			{
				return this._WelcomeMenu;
			}
			set
			{
				this._WelcomeMenu = value;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x0600011C RID: 284 RVA: 0x000029B0 File Offset: 0x000019B0
		// (set) Token: 0x0600011D RID: 285 RVA: 0x000029B8 File Offset: 0x000019B8
		public int ColumnId
		{
			get
			{
				return this._ColumnId;
			}
			set
			{
				this._ColumnId = value;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x0600011E RID: 286 RVA: 0x000029C1 File Offset: 0x000019C1
		// (set) Token: 0x0600011F RID: 287 RVA: 0x000029C9 File Offset: 0x000019C9
		public string ColumnPath
		{
			get
			{
				return this._ColumnPath;
			}
			set
			{
				this._ColumnPath = value;
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000121 RID: 289 RVA: 0x000029DB File Offset: 0x000019DB
		// (set) Token: 0x06000120 RID: 288 RVA: 0x000029D2 File Offset: 0x000019D2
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

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000123 RID: 291 RVA: 0x000029EC File Offset: 0x000019EC
		// (set) Token: 0x06000122 RID: 290 RVA: 0x000029E3 File Offset: 0x000019E3
		public Guid UserId
		{
			get
			{
				return this._userid;
			}
			set
			{
				this._userid = value;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000125 RID: 293 RVA: 0x000029FD File Offset: 0x000019FD
		// (set) Token: 0x06000124 RID: 292 RVA: 0x000029F4 File Offset: 0x000019F4
		public string ModuleStr
		{
			get
			{
				return this._modulestr;
			}
			set
			{
				this._modulestr = value;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000127 RID: 295 RVA: 0x00002A0E File Offset: 0x00001A0E
		// (set) Token: 0x06000126 RID: 294 RVA: 0x00002A05 File Offset: 0x00001A05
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

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000129 RID: 297 RVA: 0x00002A1F File Offset: 0x00001A1F
		// (set) Token: 0x06000128 RID: 296 RVA: 0x00002A16 File Offset: 0x00001A16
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

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x0600012B RID: 299 RVA: 0x00002A30 File Offset: 0x00001A30
		// (set) Token: 0x0600012A RID: 298 RVA: 0x00002A27 File Offset: 0x00001A27
		public string AppStr
		{
			get
			{
				return this._AppStr;
			}
			set
			{
				this._AppStr = value;
			}
		}

		// Token: 0x04000087 RID: 135
		private Guid _appid;

		// Token: 0x04000088 RID: 136
		private Guid _userid;

		// Token: 0x04000089 RID: 137
		private string _modulestr;

		// Token: 0x0400008A RID: 138
		private DateTime? _lasteditdate;

		// Token: 0x0400008B RID: 139
		private Guid _lasteditby;

		// Token: 0x0400008C RID: 140
		private string _AppStr;

		// Token: 0x0400008D RID: 141
		private string _WelcomeSchoolMenu;

		// Token: 0x0400008E RID: 142
		private string _WelcomeMenu;

		// Token: 0x0400008F RID: 143
		private int _ColumnId;

		// Token: 0x04000090 RID: 144
		private string _ColumnPath;
	}
}
