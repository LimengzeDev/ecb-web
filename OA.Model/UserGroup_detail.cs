using System;

namespace OA.Model
{
	// Token: 0x02000061 RID: 97
	[Serializable]
	public class UserGroup_detail
	{
		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x060008B2 RID: 2226 RVA: 0x00006B09 File Offset: 0x00004D09
		// (set) Token: 0x060008B1 RID: 2225 RVA: 0x00006B00 File Offset: 0x00004D00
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

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x060008B4 RID: 2228 RVA: 0x00006B1A File Offset: 0x00004D1A
		// (set) Token: 0x060008B3 RID: 2227 RVA: 0x00006B11 File Offset: 0x00004D11
		public int? ColumnID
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

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x060008B6 RID: 2230 RVA: 0x00006B2B File Offset: 0x00004D2B
		// (set) Token: 0x060008B5 RID: 2229 RVA: 0x00006B22 File Offset: 0x00004D22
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

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x060008B8 RID: 2232 RVA: 0x00006B3C File Offset: 0x00004D3C
		// (set) Token: 0x060008B7 RID: 2231 RVA: 0x00006B33 File Offset: 0x00004D33
		public Guid GroupId
		{
			get
			{
				return this._groupid;
			}
			set
			{
				this._groupid = value;
			}
		}

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x060008BA RID: 2234 RVA: 0x00006B4D File Offset: 0x00004D4D
		// (set) Token: 0x060008B9 RID: 2233 RVA: 0x00006B44 File Offset: 0x00004D44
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

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x060008BC RID: 2236 RVA: 0x00006B5E File Offset: 0x00004D5E
		// (set) Token: 0x060008BB RID: 2235 RVA: 0x00006B55 File Offset: 0x00004D55
		public string UserCName
		{
			get
			{
				return this._usercname;
			}
			set
			{
				this._usercname = value;
			}
		}

		// Token: 0x04000429 RID: 1065
		private Guid _id;

		// Token: 0x0400042A RID: 1066
		private int? _columnid;

		// Token: 0x0400042B RID: 1067
		private string _columnpath;

		// Token: 0x0400042C RID: 1068
		private Guid _groupid;

		// Token: 0x0400042D RID: 1069
		private Guid _userid;

		// Token: 0x0400042E RID: 1070
		private string _usercname;
	}
}
