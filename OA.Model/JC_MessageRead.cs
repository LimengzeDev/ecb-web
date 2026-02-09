using System;

namespace OA.Model
{
	// Token: 0x02000035 RID: 53
	[Serializable]
	public class JC_MessageRead
	{
		// Token: 0x17000247 RID: 583
		// (get) Token: 0x060004C2 RID: 1218 RVA: 0x0000490A File Offset: 0x00002B0A
		// (set) Token: 0x060004C1 RID: 1217 RVA: 0x00004901 File Offset: 0x00002B01
		public Guid MessageId
		{
			get
			{
				return this._messageid;
			}
			set
			{
				this._messageid = value;
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x060004C4 RID: 1220 RVA: 0x0000491B File Offset: 0x00002B1B
		// (set) Token: 0x060004C3 RID: 1219 RVA: 0x00004912 File Offset: 0x00002B12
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

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x060004C6 RID: 1222 RVA: 0x0000492C File Offset: 0x00002B2C
		// (set) Token: 0x060004C5 RID: 1221 RVA: 0x00004923 File Offset: 0x00002B23
		public bool IsRead
		{
			get
			{
				return this._isread;
			}
			set
			{
				this._isread = value;
			}
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x060004C8 RID: 1224 RVA: 0x0000493D File Offset: 0x00002B3D
		// (set) Token: 0x060004C7 RID: 1223 RVA: 0x00004934 File Offset: 0x00002B34
		public DateTime? ReadTime
		{
			get
			{
				return this._readtime;
			}
			set
			{
				this._readtime = value;
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x060004CA RID: 1226 RVA: 0x0000494E File Offset: 0x00002B4E
		// (set) Token: 0x060004C9 RID: 1225 RVA: 0x00004945 File Offset: 0x00002B45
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

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x060004CC RID: 1228 RVA: 0x0000495F File Offset: 0x00002B5F
		// (set) Token: 0x060004CB RID: 1227 RVA: 0x00004956 File Offset: 0x00002B56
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

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x060004CE RID: 1230 RVA: 0x00004970 File Offset: 0x00002B70
		// (set) Token: 0x060004CD RID: 1229 RVA: 0x00004967 File Offset: 0x00002B67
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

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x060004CF RID: 1231 RVA: 0x00004978 File Offset: 0x00002B78
		// (set) Token: 0x060004D0 RID: 1232 RVA: 0x00004980 File Offset: 0x00002B80
		public string SchoolYear
		{
			get
			{
				return this._schoolYear;
			}
			set
			{
				this._schoolYear = value;
			}
		}

		// Token: 0x04000247 RID: 583
		private Guid _messageid;

		// Token: 0x04000248 RID: 584
		private Guid _userid;

		// Token: 0x04000249 RID: 585
		private bool _isread;

		// Token: 0x0400024A RID: 586
		private DateTime? _readtime;

		// Token: 0x0400024B RID: 587
		private Guid _roleid;

		// Token: 0x0400024C RID: 588
		private int? _columnid;

		// Token: 0x0400024D RID: 589
		private string _columnpath;

		// Token: 0x0400024E RID: 590
		private string _schoolYear;
	}
}
