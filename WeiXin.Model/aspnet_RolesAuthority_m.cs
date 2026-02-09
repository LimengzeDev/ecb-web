using System;

namespace WeiXin.Model
{
	// Token: 0x02000003 RID: 3
	[Serializable]
	public class aspnet_RolesAuthority_m
	{
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600002C RID: 44 RVA: 0x000021BD File Offset: 0x000003BD
		// (set) Token: 0x0600002B RID: 43 RVA: 0x000021B4 File Offset: 0x000003B4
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

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600002E RID: 46 RVA: 0x000021CE File Offset: 0x000003CE
		// (set) Token: 0x0600002D RID: 45 RVA: 0x000021C5 File Offset: 0x000003C5
		public Guid RoleId
		{
			get
			{
				return this._roleid;
			}
			set
			{
				this._roleid = value;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000030 RID: 48 RVA: 0x000021DF File Offset: 0x000003DF
		// (set) Token: 0x0600002F RID: 47 RVA: 0x000021D6 File Offset: 0x000003D6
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

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000032 RID: 50 RVA: 0x000021F0 File Offset: 0x000003F0
		// (set) Token: 0x06000031 RID: 49 RVA: 0x000021E7 File Offset: 0x000003E7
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

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000034 RID: 52 RVA: 0x00002201 File Offset: 0x00000401
		// (set) Token: 0x06000033 RID: 51 RVA: 0x000021F8 File Offset: 0x000003F8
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

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000036 RID: 54 RVA: 0x00002212 File Offset: 0x00000412
		// (set) Token: 0x06000035 RID: 53 RVA: 0x00002209 File Offset: 0x00000409
		public int ColumnID
		{
			get
			{
				return this._ColumnID;
			}
			set
			{
				this._ColumnID = value;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000038 RID: 56 RVA: 0x00002223 File Offset: 0x00000423
		// (set) Token: 0x06000037 RID: 55 RVA: 0x0000221A File Offset: 0x0000041A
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

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600003A RID: 58 RVA: 0x00002234 File Offset: 0x00000434
		// (set) Token: 0x06000039 RID: 57 RVA: 0x0000222B File Offset: 0x0000042B
		public int ColumnDepth
		{
			get
			{
				return this._ColumnDepth;
			}
			set
			{
				this._ColumnDepth = value;
			}
		}

		// Token: 0x04000015 RID: 21
		private Guid _appid;

		// Token: 0x04000016 RID: 22
		private Guid _roleid;

		// Token: 0x04000017 RID: 23
		private string _modulestr;

		// Token: 0x04000018 RID: 24
		private DateTime? _lasteditdate;

		// Token: 0x04000019 RID: 25
		private Guid _lasteditby;

		// Token: 0x0400001A RID: 26
		private int _ColumnID;

		// Token: 0x0400001B RID: 27
		private string _ColumnPath;

		// Token: 0x0400001C RID: 28
		private int _ColumnDepth;
	}
}
