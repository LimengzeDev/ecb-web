using System;

namespace NXWRZ.Model
{
	// Token: 0x0200000E RID: 14
	[Serializable]
	public class nxwrz_push_users
	{
		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x000026EE File Offset: 0x000008EE
		// (set) Token: 0x060000C8 RID: 200 RVA: 0x000026E5 File Offset: 0x000008E5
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

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060000CB RID: 203 RVA: 0x000026FF File Offset: 0x000008FF
		// (set) Token: 0x060000CA RID: 202 RVA: 0x000026F6 File Offset: 0x000008F6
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

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060000CD RID: 205 RVA: 0x00002710 File Offset: 0x00000910
		// (set) Token: 0x060000CC RID: 204 RVA: 0x00002707 File Offset: 0x00000907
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

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060000CF RID: 207 RVA: 0x00002721 File Offset: 0x00000921
		// (set) Token: 0x060000CE RID: 206 RVA: 0x00002718 File Offset: 0x00000918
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

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x00002732 File Offset: 0x00000932
		// (set) Token: 0x060000D0 RID: 208 RVA: 0x00002729 File Offset: 0x00000929
		public string UserName
		{
			get
			{
				return this._username;
			}
			set
			{
				this._username = value;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x00002743 File Offset: 0x00000943
		// (set) Token: 0x060000D2 RID: 210 RVA: 0x0000273A File Offset: 0x0000093A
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

		// Token: 0x0400005F RID: 95
		private Guid _id;

		// Token: 0x04000060 RID: 96
		private int? _columnid;

		// Token: 0x04000061 RID: 97
		private string _columnpath;

		// Token: 0x04000062 RID: 98
		private Guid _configid;

		// Token: 0x04000063 RID: 99
		private string _username;

		// Token: 0x04000064 RID: 100
		private Guid _userid;
	}
}
