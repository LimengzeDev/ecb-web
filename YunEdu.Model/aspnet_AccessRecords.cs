using System;

namespace YunEdu.Model
{
	// Token: 0x02000004 RID: 4
	[Serializable]
	public class aspnet_AccessRecords
	{
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000037 RID: 55 RVA: 0x0000221A File Offset: 0x0000121A
		// (set) Token: 0x06000036 RID: 54 RVA: 0x00002211 File Offset: 0x00001211
		public Guid id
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

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000039 RID: 57 RVA: 0x0000222B File Offset: 0x0000122B
		// (set) Token: 0x06000038 RID: 56 RVA: 0x00002222 File Offset: 0x00001222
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

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600003B RID: 59 RVA: 0x0000223C File Offset: 0x0000123C
		// (set) Token: 0x0600003A RID: 58 RVA: 0x00002233 File Offset: 0x00001233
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

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600003D RID: 61 RVA: 0x0000224D File Offset: 0x0000124D
		// (set) Token: 0x0600003C RID: 60 RVA: 0x00002244 File Offset: 0x00001244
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

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600003F RID: 63 RVA: 0x0000225E File Offset: 0x0000125E
		// (set) Token: 0x0600003E RID: 62 RVA: 0x00002255 File Offset: 0x00001255
		public DateTime? AccessTime
		{
			get
			{
				return this._accesstime;
			}
			set
			{
				this._accesstime = value;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000041 RID: 65 RVA: 0x0000226F File Offset: 0x0000126F
		// (set) Token: 0x06000040 RID: 64 RVA: 0x00002266 File Offset: 0x00001266
		public int? AccessType
		{
			get
			{
				return this._accesstype;
			}
			set
			{
				this._accesstype = value;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000043 RID: 67 RVA: 0x00002280 File Offset: 0x00001280
		// (set) Token: 0x06000042 RID: 66 RVA: 0x00002277 File Offset: 0x00001277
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

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000045 RID: 69 RVA: 0x00002291 File Offset: 0x00001291
		// (set) Token: 0x06000044 RID: 68 RVA: 0x00002288 File Offset: 0x00001288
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

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000047 RID: 71 RVA: 0x000022A2 File Offset: 0x000012A2
		// (set) Token: 0x06000046 RID: 70 RVA: 0x00002299 File Offset: 0x00001299
		public string RoleLevel
		{
			get
			{
				return this._RoleLevel;
			}
			set
			{
				this._RoleLevel = value;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000049 RID: 73 RVA: 0x000022B3 File Offset: 0x000012B3
		// (set) Token: 0x06000048 RID: 72 RVA: 0x000022AA File Offset: 0x000012AA
		public string FromIP
		{
			get
			{
				return this._FromIP;
			}
			set
			{
				this._FromIP = value;
			}
		}

		// Token: 0x0400001A RID: 26
		private Guid _id;

		// Token: 0x0400001B RID: 27
		private string _moduleid;

		// Token: 0x0400001C RID: 28
		private Guid _appid;

		// Token: 0x0400001D RID: 29
		private Guid _userid;

		// Token: 0x0400001E RID: 30
		private DateTime? _accesstime;

		// Token: 0x0400001F RID: 31
		private int? _accesstype;

		// Token: 0x04000020 RID: 32
		private int? _columnid;

		// Token: 0x04000021 RID: 33
		private string _columnpath;

		// Token: 0x04000022 RID: 34
		private string _RoleLevel;

		// Token: 0x04000023 RID: 35
		private string _FromIP;
	}
}
