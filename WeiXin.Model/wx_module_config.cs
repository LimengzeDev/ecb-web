using System;

namespace WeiXin.Model
{
	// Token: 0x02000007 RID: 7
	[Serializable]
	public class wx_module_config
	{
		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000084 RID: 132 RVA: 0x000024A7 File Offset: 0x000006A7
		// (set) Token: 0x06000083 RID: 131 RVA: 0x0000249E File Offset: 0x0000069E
		public Guid Id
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

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000086 RID: 134 RVA: 0x000024B8 File Offset: 0x000006B8
		// (set) Token: 0x06000085 RID: 133 RVA: 0x000024AF File Offset: 0x000006AF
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

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000088 RID: 136 RVA: 0x000024C9 File Offset: 0x000006C9
		// (set) Token: 0x06000087 RID: 135 RVA: 0x000024C0 File Offset: 0x000006C0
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

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600008A RID: 138 RVA: 0x000024DA File Offset: 0x000006DA
		// (set) Token: 0x06000089 RID: 137 RVA: 0x000024D1 File Offset: 0x000006D1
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

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600008C RID: 140 RVA: 0x000024EB File Offset: 0x000006EB
		// (set) Token: 0x0600008B RID: 139 RVA: 0x000024E2 File Offset: 0x000006E2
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

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600008E RID: 142 RVA: 0x000024FC File Offset: 0x000006FC
		// (set) Token: 0x0600008D RID: 141 RVA: 0x000024F3 File Offset: 0x000006F3
		public bool IsFree
		{
			get
			{
				return this._isfree;
			}
			set
			{
				this._isfree = value;
			}
		}

		// Token: 0x0400003F RID: 63
		private Guid _id;

		// Token: 0x04000040 RID: 64
		private int _columnid;

		// Token: 0x04000041 RID: 65
		private string _columnpath;

		// Token: 0x04000042 RID: 66
		private string _moduleid;

		// Token: 0x04000043 RID: 67
		private Guid _appid;

		// Token: 0x04000044 RID: 68
		private bool _isfree;
	}
}
